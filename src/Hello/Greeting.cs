namespace Hello;

/// <summary>What the app says, in English unless given another language.</summary>
public static class Greeting
{
    /// <summary>Greets <paramref name="name"/>, or the world when it is null or blank.</summary>
    public static string Text(string? name = null, Language? language = null)
    {
        language ??= Language.English;
        return Say(language.Hello, name, language.World);
    }

    /// <summary>Says goodbye to <paramref name="name"/>, or the world when it is null or blank.</summary>
    public static string Farewell(string? name = null, Language? language = null)
    {
        language ??= Language.English;
        return Say(language.Goodbye, name, language.World);
    }

    private static string Say(string word, string? name, string world) =>
        string.IsNullOrWhiteSpace(name) ? $"{word}, {world}!" : $"{word}, {name.Trim()}!";
}
