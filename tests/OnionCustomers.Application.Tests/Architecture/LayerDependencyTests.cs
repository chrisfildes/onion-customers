using OnionCustomers.Application;

namespace OnionCustomers.Application.Tests.Architecture;

public class LayerDependencyTests
{
    // Application depends inward on Domain only, never on Infrastructure or Api
    [Fact]
    public void Application_ReferencesOnlyDomain()
    {
        var layers = typeof(DependencyInjection).Assembly
            .GetReferencedAssemblies()
            .Select(name => name.Name)
            .Where(name => name!.StartsWith("OnionCustomers.", StringComparison.Ordinal));

        Assert.All(layers, name => Assert.Equal("OnionCustomers.Domain", name));
    }
}
