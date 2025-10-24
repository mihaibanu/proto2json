using Google.Protobuf;
using Proto2Json.ProtoCompilation;
using Proto2Json.TypeHandler;

namespace Proto2Json;

internal class Proto2Json : IProto2Json
{
    private readonly IProtoToCSharpCompiler _protoToCSharpCompiler;
    private readonly IAssemblyLoader _assemblyTypeCache;

    public Proto2Json(IProtoToCSharpCompiler protoToCSharpCompiler, IAssemblyLoader assemblyTypeCache)
    {
        _protoToCSharpCompiler = protoToCSharpCompiler;
        _assemblyTypeCache = assemblyTypeCache;
    }

    public Proto2JsonAssembly CompileProto(IEnumerable<Stream> protoFiles)
    {
        var protoFileContents = protoFiles.Select(pf =>
        {
            if (pf == null || pf.Length == 0)
            {
                return string.Empty;
            }
            pf.Position = 0;

            using var streamReader = new StreamReader(pf);
            return streamReader.ReadToEnd();
        }).ToArray();

        return CompileProto(protoFileContents);
    }

    public Proto2JsonAssembly CompileProto(IEnumerable<string> protoFileContents)
    {
        var csFiles = _protoToCSharpCompiler.CompileToCShap(protoFileContents);
        var proto2JsonAssembly = _assemblyTypeCache.LoadCsFile(csFiles);
        return proto2JsonAssembly;
    }

    public IEnumerable<Proto2JsonAssembly> GetAllCompiledAssemblies()
    {
        return _assemblyTypeCache.GetAllAssemblies();
    }

    public Proto2JsonAssembly GetCompiledAssembly(string messageName)
    {
        return _assemblyTypeCache.GetAssembly(messageName);
    }

    public string GetJsonFromProtobufMessage(Proto2JsonAssembly assembly, string messageName, byte[] protobufMessage, JsonFormatter.Settings? serializerSettings)
    {
        throw new NotImplementedException();
    }

    public string GetJsonFromProtobufMessage(string messageName, byte[] protobufMessage, JsonFormatter.Settings? serializerSettings)
    {
        throw new NotImplementedException();
    }

    public byte[] GetProtobufByteArrayFromJson(Proto2JsonAssembly assembly, string messageName, string jsonMessage)
    {
        throw new NotImplementedException();
    }

    public byte[] GetProtobufByteArrayFromJson(string messageName, string jsonMessage)
    {
        throw new NotImplementedException();
    }

    public IMessage GetProtobufMessageFromJson(Proto2JsonAssembly assembly, string messageName, string jsonMessage)
    {
        throw new NotImplementedException();
    }

    public IMessage GetProtobufMessageFromJson(string messageName, string jsonMessage)
    {
        throw new NotImplementedException();
    }

    public bool TryUnloadAssembly(Proto2JsonAssembly assembly, out string errorReason)
    {
        return _assemblyTypeCache.TryUnloadAssembly(assembly, out errorReason);
    }

    public bool TryUnloadAssembly(string messageName, out string errorReason)
    {
        throw new NotImplementedException();
    }
}
