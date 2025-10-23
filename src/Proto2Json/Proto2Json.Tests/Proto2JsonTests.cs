using Microsoft.Extensions.DependencyInjection;
using Proto2Json.IOC;

namespace Proto2Json.Tests;

public class Proto2JsonTests
{
    private readonly IProto2Json _sut;
    public Proto2JsonTests()
    {
        var services = new ServiceCollection();
        services.RegisterProto2Json();
        var provider = services.BuildServiceProvider();

        _sut = provider.GetRequiredService<IProto2Json>();
    }

    [Fact]
    public void Test1()
    {
        //_sut.CompileProto();
    }
}