using System.Diagnostics;
using System.Text;

namespace Hello.Tests;

/// <summary>Runs the built app as a separate process, in a temporary folder of its own, to test <c>--out</c>.</summary>
public sealed class OutFileTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("hello-out-").FullName;

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public void Out_writes_the_greeting_to_the_file_and_says_so()
    {
        var run = RunApp("--name", "Ada", "--out", "greeting.txt");

        Assert.Equal(new AppRun(0, Line("Saved to greeting.txt"), ""), run);
        // The bytes, so that a byte order mark would fail the test.
        Assert.Equal(Encoding.UTF8.GetBytes(Line("Hello, Ada!")), File.ReadAllBytes(PathOf("greeting.txt")));
    }

    [Theory]
    [InlineData("--out greeting.txt")]
    [InlineData("--out greeting.txt --name Ada")]
    [InlineData("--times 3 --out greeting.txt")]
    [InlineData("--out greeting.txt --shout")]
    [InlineData("--bye --out greeting.txt")]
    [InlineData("--out greeting.txt --lang es --bye")]
    [InlineData("--json --out greeting.txt")]
    [InlineData("--out greeting.txt --name Zoë --times 3 --shout --bye --lang es --json")]
    [InlineData("--json --lang es --bye --out greeting.txt --shout --times 3 --name Zoë")]
    [InlineData("--name Zoë --times 3 --shout --bye --lang es --json --out greeting.txt")]
    public void Out_file_holds_exactly_what_the_console_would_have_shown(string commandLine)
    {
        // "--out" alone is ignored but still counts as an argument, so this is the same run on the console.
        var console = RunApp(commandLine.Replace("--out greeting.txt", "--out").Split(' '));

        var run = RunApp(commandLine.Split(' '));

        Assert.Equal(new AppRun(0, Line("Saved to greeting.txt"), ""), run);
        Assert.Equal(Encoding.UTF8.GetBytes(console.Output), File.ReadAllBytes(PathOf("greeting.txt")));
    }

    [Fact]
    public void Out_refuses_a_file_that_exists_and_leaves_it_as_it_was()
    {
        File.WriteAllText(PathOf("notes.txt"), "My notes.");

        var run = RunApp("--name", "Ada", "--out", "notes.txt");

        Assert.Equal(new AppRun(1, "", Line("Could not write notes.txt")), run);
        Assert.Equal("My notes.", File.ReadAllText(PathOf("notes.txt")));
        Assert.Equal([PathOf("notes.txt")], Directory.GetFileSystemEntries(_folder));
    }

    [Fact]
    public void Out_replaces_a_character_that_is_not_valid_as_the_console_does()
    {
        // In this process: half a surrogate pair may not survive being passed to another one.
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = App.Run(["--name", "A\ud800", "--out", PathOf("greeting.txt")], output, error);

        Assert.Equal(
            new AppRun(0, Line($"Saved to {PathOf("greeting.txt")}"), ""),
            new AppRun(exitCode, output.ToString(), error.ToString()));
        Assert.Equal(Encoding.UTF8.GetBytes(Line("Hello, A\ufffd!")), File.ReadAllBytes(PathOf("greeting.txt")));
    }

    [Fact]
    public void Out_given_twice_writes_only_the_last_file()
    {
        var run = RunApp("--out", "first.txt", "--out", "last.txt");

        Assert.Equal(new AppRun(0, Line("Saved to last.txt"), ""), run);
        Assert.Equal([PathOf("last.txt")], Directory.GetFileSystemEntries(_folder));
    }

    [Theory]
    [InlineData("--out", "Hello, world!")]
    [InlineData("--name Ada --out", "Hello, Ada!")]
    [InlineData("--out --name Ada", "Hello, Ada!")]
    [InlineData("--name Ada --out --shout", "HELLO, ADA!")]
    public void Out_without_a_value_is_ignored(string commandLine, string expected)
    {
        var run = RunApp(commandLine.Split(' '));

        Assert.Equal(new AppRun(0, Line(expected), ""), run);
        Assert.Empty(Directory.GetFileSystemEntries(_folder));
    }

    [Theory]
    [InlineData("missing/greeting.txt")] // a folder that does not exist
    [InlineData(".")] // a folder, not a file
    [InlineData("")]
    public void Out_that_cannot_be_written_is_reported_without_a_stack_trace(string file)
    {
        var run = RunApp("--name", "Ada", "--out", file);

        // All of standard error, so a stack trace would fail the test.
        Assert.Equal(new AppRun(1, "", Line($"Could not write {file}")), run);
        Assert.Empty(Directory.GetFileSystemEntries(_folder));
    }

    private string PathOf(string file) => Path.Combine(_folder, file);

    private static string Line(string text) => text + Environment.NewLine;

    private AppRun RunApp(params string[] args)
    {
        var start = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
            UseShellExecute = false,
            CreateNoWindow = true,
            WorkingDirectory = _folder,
        };
        start.ArgumentList.Add(typeof(Greeting).Assembly.Location);
        foreach (var arg in args)
        {
            start.ArgumentList.Add(arg);
        }

        using var app = Process.Start(start)!;
        var error = app.StandardError.ReadToEndAsync();
        var output = app.StandardOutput.ReadToEnd();
        app.WaitForExit();
        return new AppRun(app.ExitCode, output, error.GetAwaiter().GetResult());
    }

    private sealed record AppRun(int ExitCode, string Output, string Error);
}
