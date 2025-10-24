using Microsoft.Extensions.DependencyInjection;
using Proto2Json.IOC;
using Proto2Json.ProtoCompilation;
using Proto2Json.TypeHandler;

namespace Proto2Json.Tests.IOC;

public class IoCExtensionsTests
{
    [Fact]
    public void RegisterProto2Json_Should_Register_IProto2Json()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.RegisterProto2Json();

        // Assert
        var serviceDescriptor = services.FirstOrDefault(x => x.ServiceType == typeof(IProto2Json));
        Assert.NotNull(serviceDescriptor);
        Assert.Equal(ServiceLifetime.Singleton, serviceDescriptor.Lifetime);
        Assert.Equal(typeof(Proto2Json), serviceDescriptor.ImplementationType);
    }

    [Fact]
    public void RegisterProto2Json_Should_Register_IProtoToCSharpCompiler()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.RegisterProto2Json();

        // Assert
        var serviceDescriptor = services.FirstOrDefault(x => x.ServiceType == typeof(IProtoToCSharpCompiler));
        Assert.NotNull(serviceDescriptor);
        Assert.Equal(ServiceLifetime.Singleton, serviceDescriptor.Lifetime);
        Assert.Equal(typeof(ProtoToCSharpCompiler), serviceDescriptor.ImplementationType);
    }

    [Fact]
    public void RegisterProto2Json_Should_Register_IAssemblyLoader()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.RegisterProto2Json();

        // Assert
        var serviceDescriptor = services.FirstOrDefault(x => x.ServiceType == typeof(IAssemblyLoader));
        Assert.NotNull(serviceDescriptor);
        Assert.Equal(ServiceLifetime.Singleton, serviceDescriptor.Lifetime);
        Assert.Equal(typeof(AssemblyLoader), serviceDescriptor.ImplementationType);
    }

    [Fact]
    public void RegisterProto2Json_Should_Return_Same_ServiceCollection()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        var result = services.RegisterProto2Json();

        // Assert
        Assert.Same(services, result);
    }

    [Fact]
    public void RegisterProto2Json_Should_Register_All_Required_Services()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.RegisterProto2Json();

        // Assert
        Assert.Contains(services, x => x.ServiceType == typeof(IProto2Json));
        Assert.Contains(services, x => x.ServiceType == typeof(IProtoToCSharpCompiler));
        Assert.Contains(services, x => x.ServiceType == typeof(IAssemblyLoader));

        // Verify all are singleton instances
        var proto2JsonDescriptor = services.First(x => x.ServiceType == typeof(IProto2Json));
        var compilerDescriptor = services.First(x => x.ServiceType == typeof(IProtoToCSharpCompiler));
        var loaderDescriptor = services.First(x => x.ServiceType == typeof(IAssemblyLoader));

        Assert.Equal(ServiceLifetime.Singleton, proto2JsonDescriptor.Lifetime);
        Assert.Equal(ServiceLifetime.Singleton, compilerDescriptor.Lifetime);
        Assert.Equal(ServiceLifetime.Singleton, loaderDescriptor.Lifetime);
    }

    [Fact]
    public void RegisterProto2Json_Should_Not_Throw_When_Called_Multiple_Times()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act & Assert
        // This will pass if no exception is thrown
        var exception = Record.Exception(() => {
            services.RegisterProto2Json();
            services.RegisterProto2Json();
        });

        Assert.Null(exception);
    }

    [Fact]
    public void RegisterProto2Json_Should_Register_Services_With_Correct_Lifetimes()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.RegisterProto2Json();

        // Assert
        var descriptors = services.Where(x =>
            x.ServiceType == typeof(IProto2Json) ||
            x.ServiceType == typeof(IProtoToCSharpCompiler) ||
            x.ServiceType == typeof(IAssemblyLoader)
        );

        foreach (var descriptor in descriptors)
        {
            Assert.Equal(ServiceLifetime.Singleton, descriptor.Lifetime);
        }
    }
}
