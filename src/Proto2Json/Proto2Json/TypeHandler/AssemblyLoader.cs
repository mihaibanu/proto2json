using Google.Protobuf;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using System.Linq;
using System.Runtime.Loader;

namespace Proto2Json.TypeHandler;

internal class AssemblyLoader : IAssemblyLoader
{
    private readonly Object _lock = new Object();
    private readonly List<Proto2JsonAssembly> _assemblies = new List<Proto2JsonAssembly>();

    public Proto2JsonAssembly LoadCsFile(IEnumerable<string> csFiles)
    {
        //make sure this is thread safe as we do not want assemblies to get corrupted somehow
        lock (_lock)
        {
            string assemblyName = Path.GetRandomFileName();
            var references = AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => !a.IsDynamic && !string.IsNullOrEmpty(a.Location))
                .Select(a => MetadataReference.CreateFromFile(a.Location))
                .Cast<MetadataReference>()
                .ToList();
            string protobufDllPath = typeof(MessageParser).Assembly.Location;
            if (File.Exists(protobufDllPath)) 
            { 
                references.Add(MetadataReference.CreateFromFile(protobufDllPath));
            }

            var syntaxTrees = csFiles.Select(csFile => CSharpSyntaxTree.ParseText(csFile)).ToArray();

            CSharpCompilation compilation = CSharpCompilation.Create(
                assemblyName,
                syntaxTrees,
                references,
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

            using var ms = new MemoryStream();
            EmitResult result = compilation.Emit(ms);
            if (!result.Success)
            {
                var failures = result.Diagnostics
                    .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
                    .Select(diagnostic => diagnostic.ToString());

                throw new Exception("Compilation failed: " + string.Join(Environment.NewLine, failures));
            }
            ms.Seek(0, SeekOrigin.Begin);

            var assemblyLoadContext = new AssemblyLoadContext(name: assemblyName, isCollectible: true);
            if (assemblyLoadContext == null) 
            {
                throw new Exception("Could not load assembly from memory stream");
            }

            var protoJsonType = new Proto2JsonAssembly
            {
                DynamicAssemblyName = assemblyName,
                MessageNames = new List<string>(), //TODO
                Types = assemblyLoadContext.Assemblies.First(a => string.IsNullOrEmpty(a.FullName) ? false : a.FullName.Contains(assemblyName)).ExportedTypes,
                AssemblyLoadContext = assemblyLoadContext
            };

            _assemblies.Add(protoJsonType);

            return protoJsonType;

        }
    }

    public List<Proto2JsonAssembly> GetAllAssemblies()
    {
        lock (_lock)
        {
            return _assemblies.ToList();
        }
    }

    public Proto2JsonAssembly GetAssembly(string messageName)
    {
        lock (_lock) 
        { 
            return _assemblies.FirstOrDefault(a => a.MessageNames.Contains(messageName));
        }
    }

    public bool TryUnloadAssembly(string messageName, out string errorReason)
    {
        lock (_lock)
        {
            var assembly = _assemblies.FirstOrDefault(a => a.MessageNames.Contains(messageName));
            if (assembly == null)
            {
                errorReason = "Identifier not found while atempting to remove";
                return false;
            }

            assembly.AssemblyLoadContext.Unload();
            _assemblies.Remove(assembly);
        }
        errorReason = string.Empty;
        return true;
    }

    public bool TryUnloadAssembly(Proto2JsonAssembly assembly, out string errorReason)
    {
        lock (_lock)
        {
            assembly.AssemblyLoadContext.Unload();
            _assemblies.Remove(assembly);
        }
        errorReason = string.Empty;
        return true;
    }
}
