using System.Text.Encodings.Web;

namespace Hello;

/// <summary>Writes a greeting as a JSON object on a single line.</summary>
public static class JsonLine
{
    /// <summary>An object such as <c>{"greeting": "Hello, Ada!"}</c>, with a space after the colon.</summary>
    /// <remarks>
    /// Built by hand because System.Text.Json writes no space after the colon on a single line. The relaxed
    /// encoder keeps letters such as "ó" as they are; its output is not safe to embed in HTML.
    /// </remarks>
    public static string Format(string greeting) =>
        $$"""{"greeting": "{{JavaScriptEncoder.UnsafeRelaxedJsonEscaping.Encode(greeting)}}"}""";
}
