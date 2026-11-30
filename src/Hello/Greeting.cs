namespace Hello;

/// <summary>What the app says.</summary>
public static class Greeting
{
    /// <summary>Greets <paramref name="name"/>, or the world when it is null or blank.</summary>
    public static string Text(string? name = null) => Say("Hello", name);

    /// <summary>Says goodbye to <paramref name="name"/>, or the world when it is null or blank.</summary>
    public static string Farewell(string? name = null) => Say("Goodbye", name);

    private static string Say(string word, string? name) =>
        string.IsNullOrWhiteSpace(name) ? $"{word}, world!" : $"{word}, {name.Trim()}!";
}
