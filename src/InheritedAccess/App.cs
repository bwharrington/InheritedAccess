namespace InheritedAccess;

public class App
{
    private readonly TextWriter _output;

    public App(TextWriter output)
    {
        _output = output;
    }

    public int Run(string[] args)
    {
        _output.WriteLine("Hello, World!");
        return 0;
    }
}
