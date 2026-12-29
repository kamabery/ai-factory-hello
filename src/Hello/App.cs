using System.Text;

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
            // With the line end the console would have had.
            WriteNewFile(file, request.Text + Environment.NewLine);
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

    /// <summary>Writes a file that must not exist yet: one that does is left as it was, with an <see cref="IOException"/>.</summary>
    private static void WriteNewFile(string file, string text)
    {
        // The console's encoding: no byte order mark, and an invalid character is replaced, not an error.
        var bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(text);

        // Outside the try: when this fails, the file is not ours to delete.
        var stream = new FileStream(file, FileMode.CreateNew, FileAccess.Write);
        try
        {
            using (stream)
            {
                stream.Write(bytes);
            }
        }
        catch (IOException)
        {
            // Half a file (a full disk, say) would make the next try fail because the file exists.
            File.Delete(file);
            throw;
        }
    }
}
