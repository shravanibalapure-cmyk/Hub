namespace Hub.Domain.Tests;

public class ArchitectureTests
{
    [Fact]
    public void Domain_DependsOnNothingButTheFramework()
    {
        var domain = typeof(Hub.Domain.AssemblyMarker).Assembly;
        var hubRefs = domain.GetReferencedAssemblies().Where(a => a.Name!.StartsWith("Hub.", StringComparison.Ordinal));
        Assert.Empty(hubRefs);
    }
}
