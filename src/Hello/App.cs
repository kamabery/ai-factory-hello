namespace Hello;

/// <summary>Runs the app: the greeting goes to the console, or to the file given with <c>--out</c>.</summary>
public static class App
{
    /// <returns>The exit code: 0, or 1 when the file could not be written.</returns>
    public static int Run(IReadOnlyList<string> args, TextWriter output, TextWriter error)
    {
        var request = GreeterArgs.Parse(args);
        if (request.OutFile is not { } file)
        {
            output.WriteLine(request.Text);
            return 0;
        }

        try
        {
            // UTF-8 without a byte order mark, and the line end the console would have had.
            File.WriteAllText(file, request.Text + Environment.NewLine);
        }
        // ArgumentException is what an empty path gives.
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            error.WriteLine($"Could not write {file}");
            return 1;
        }

        output.WriteLine($"Saved to {file}");
        return 0;
    }
}
