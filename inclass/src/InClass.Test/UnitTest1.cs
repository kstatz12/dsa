namespace InClass.Test;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {

    }

    [Fact]
    public void EchoTest()
    {
        var result = Basics.Echo("test");
        Assert.Equal("test", result);
    }

    [Fact]
    public void TruncateTest()
    {
        var result = Basics.Truncate("abcd", 3);
        Assert.Equal("abc", result);
    }
}
