namespace SolarSystem.Tests;

public class SmokeTests
{
    [Fact]
    public void TestFrameworkRuns()
    {
        Assert.True(1 + 1 == 2);
    }

    [Fact]
    public void SrcProjectReferenceIsWired()
    {
        // 能解析 src 项目的类型 = 项目引用与程序集加载正常
        Assert.NotNull(typeof(SolarSystem.Scripts.Main));
    }
}
