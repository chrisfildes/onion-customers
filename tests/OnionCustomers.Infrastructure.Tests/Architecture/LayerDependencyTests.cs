using OnionCustomers.Infrastructure;

namespace OnionCustomers.Infrastructure.Tests.Architecture;

public class LayerDependencyTests
{
    // Infrastructure implements inner interfaces and never depends on the Api
    [Fact]
    public void Infrastructure_DoesNotReferenceApi()
    {
        var layers = typeof(DependencyInjection).Assembly
            .GetReferencedAssemblies()
            .Select(name => name.Name);

        Assert.DoesNotContain("OnionCustomers.Api", layers);
    }
}
