namespace ElSilbon.Core.Tests;

public class ArchitectureTests
{
    [Fact]
    public void T_GEN_3_CoreHasNoGodot() =>
        Assert.DoesNotContain(typeof(Vec2).Assembly.GetReferencedAssemblies(), a => a.Name!.Contains("Godot"));
}
