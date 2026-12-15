namespace Hello;

/// <summary>Turns the command-line arguments into the text the app prints.</summary>
public static class GreeterArgs
{
    public static string Run(IReadOnlyList<string> args)
    {
        string? name = null;
        var shout = false;
        var bye = false;
        var json = false;
        var language = Language.English;
        // No arguments at all greets three times; any argument (even an unrecognised one) keeps the default of 1.
        var times = args.Count == 0 ? 3 : 1;
        for (var i = 0; i < args.Count; i++)
        {
            if (args[i] == "--name" && i + 1 < args.Count)
            {
                name = args[++i];
            }
            else if (args[i] == "--shout")
            {
                shout = true;
            }
            else if (args[i] == "--bye")
            {
                bye = true;
            }
            else if (args[i] == "--json")
            {
                json = true;
            }
            else if (args[i] == "--times")
            {
                // A following flag (e.g. "--shout") is not a value: leave it for the loop.
                if (i + 1 < args.Count && !args[i + 1].StartsWith("--", StringComparison.Ordinal))
                {
                    times = ParseTimes(args[++i]);
                }
            }
            else if (args[i] == "--lang")
            {
                // As with --times, a following flag is not a value, and a missing one keeps what was set before.
                if (i + 1 < args.Count && !args[i + 1].StartsWith("--", StringComparison.Ordinal))
                {
                    language = Language.FromCode(args[++i]);
                }
            }
        }

        var line = bye ? Greeting.Farewell(name, language) : Greeting.Text(name, language);
        if (shout)
        {
            line = line.ToUpperInvariant();
        }

        // After the shouting, which must not reach the key or the escapes.
        if (json)
        {
            line = JsonLine.Format(line);
        }

        return string.Join(Environment.NewLine, Enumerable.Repeat(line, times));
    }

    /// <summary>A positive whole number, or 1 for anything else (zero, negative, non-number, overflow).</summary>
    private static int ParseTimes(string value) =>
        int.TryParse(value, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var n) && n > 0
            ? n
            : 1;
}
