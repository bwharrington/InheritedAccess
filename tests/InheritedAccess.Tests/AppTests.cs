namespace InheritedAccess.Tests;

public class AppTests
{
    [Fact]
    public void Run_WritesGreeting_AndReturnsZero()
    {
        var output = new StringWriter();
        var app = new App(output);

        var exitCode = app.Run([]);

        Assert.Equal(0, exitCode);
        Assert.Equal("Hello, World!", output.ToString().Trim());
    }
}
