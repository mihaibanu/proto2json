using System.Runtime.Loader;

namespace Proto2Json;

public record Proto2JsonAssembly
{
    public required string DynamicAssemblyName { get; set; }
    public required IEnumerable<Type> Types { get; set; }
    public required IEnumerable<string> MessageNames { get; set; }
    public required AssemblyLoadContext AssemblyLoadContext { get; set; }
}
