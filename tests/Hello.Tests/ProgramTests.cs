using System.Diagnostics;

namespace Hello.Tests;

/// <summary>Runs the built app as a separate process.</summary>
public class ProgramTests
{
    [Fact]
    public void Output_is_utf8()
    {
        var start = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            UseShellExecute = false,
            // On Windows this gives the app its own console, on the system's code page and not the caller's.
            CreateNoWindow = true,
        };
        // On Linux and macOS .NET takes the default encoding from the locale: pick one that is not UTF-8.
        start.Environment["LC_ALL"] = "en_US.ISO-8859-1";
        start.ArgumentList.Add(typeof(Greeting).Assembly.Location);
        start.ArgumentList.Add("--lang");
        start.ArgumentList.Add("es");
        start.ArgumentList.Add("--bye");

        using var app = Process.Start(start)!;
        using var output = new MemoryStream();
        app.StandardOutput.BaseStream.CopyTo(output);
        app.WaitForExit();

        Assert.Equal(0, app.ExitCode);
        byte[] expected = [.. "Adi"u8, 0xC3, 0xB3, .. "s, mundo!"u8, .. Environment.NewLine.Select(c => (byte)c)];
        Assert.Equal(expected, output.ToArray());
    }
}
