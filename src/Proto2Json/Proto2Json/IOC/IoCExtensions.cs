using Microsoft.Extensions.DependencyInjection;
using Proto2Json.ProtoCompilation;
using Proto2Json.TypeHandler;

namespace Proto2Json.IOC;

public static class IoCExtensions
{
    public static IServiceCollection RegisterProto2Json(this IServiceCollection services)
    {
        services.AddSingleton<IProto2Json, Proto2Json>();
        services.AddSingleton<IProtoToCSharpCompiler, ProtoToCSharpCompiler>();
        services.AddSingleton<IAssemblyLoader, AssemblyLoader>();
        return services;
    }
}
