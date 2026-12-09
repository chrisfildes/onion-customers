using OnionCustomers.Domain.Common;

namespace OnionCustomers.Domain.Tests.Architecture;

public class LayerDependencyTests
{
    // The core of the onion depends on nothing else in the solution
    [Fact]
    public void Domain_ReferencesNoOtherLayer()
    {
        var layers = typeof(Entity).Assembly
            .GetReferencedAssemblies()
            .Select(name => name.Name)
            .Where(name => name!.StartsWith("OnionCustomers.", StringComparison.Ordinal));

        Assert.Empty(layers);
    }
}
