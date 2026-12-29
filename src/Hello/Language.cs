namespace Hello;

/// <summary>The words the app uses in one language.</summary>
public sealed record Language(string Hello, string Goodbye, string World)
{
    public static readonly Language English = new("Hello", "Goodbye", "world");
    public static readonly Language French = new("Bonjour", "Au revoir", "monde");
    public static readonly Language Spanish = new("Hola", "Adiós", "mundo");
    public static readonly Language Italian = new("Ciao", "Arrivederci", "mondo");

    /// <summary>The language for a code in any case, or English for a code the app does not support.</summary>
    public static Language FromCode(string code) => code.ToLowerInvariant() switch
    {
        "fr" => French,
        "es" => Spanish,
        "it" => Italian,
        _ => English,
    };
}
