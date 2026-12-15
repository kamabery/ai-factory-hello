namespace Hello.Tests;

public class GreeterArgsTests
{
    [Fact]
    public void Name_argument_greets_that_name() =>
        Assert.Equal("Hello, Ada!", GreeterArgs.Run(["--name", "Ada"]));

    [Fact]
    public void No_arguments_greets_the_world_three_times()
    {
        var lines = Lines(GreeterArgs.Run([]));
        Assert.Equal(["Hello, world!", "Hello, world!", "Hello, world!"], lines);
    }

    [Fact]
    public void Unrecognised_argument_greets_once()
    {
        var lines = Lines(GreeterArgs.Run(["foo"]));
        Assert.Equal(["Hello, world!"], lines);
    }

    [Fact]
    public void Name_flag_without_value_greets_the_world() =>
        Assert.Equal("Hello, world!", GreeterArgs.Run(["--name"]));

    [Fact]
    public void Shout_without_name_shouts_at_the_world() =>
        Assert.Equal("HELLO, WORLD!", GreeterArgs.Run(["--shout"]));

    [Fact]
    public void Shout_after_name_shouts_the_whole_line() =>
        Assert.Equal("HELLO, ADA!", GreeterArgs.Run(["--name", "Ada", "--shout"]));

    [Fact]
    public void Shout_before_name_shouts_the_whole_line() =>
        Assert.Equal("HELLO, ADA!", GreeterArgs.Run(["--shout", "--name", "Ada"]));

    private static string[] Lines(string output) =>
        output.Split(["\r\n", "\n"], StringSplitOptions.None);

    [Fact]
    public void Times_three_greets_three_times()
    {
        var lines = Lines(GreeterArgs.Run(["--times", "3"]));
        Assert.Equal(3, lines.Length);
        Assert.All(lines, line => Assert.Equal("Hello, world!", line));
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-2")]
    public void Times_zero_or_negative_greets_once(string value)
    {
        var lines = Lines(GreeterArgs.Run(["--times", value]));
        Assert.Equal(["Hello, world!"], lines);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("99999999999")]
    public void Times_non_number_greets_once(string value)
    {
        var lines = Lines(GreeterArgs.Run(["--times", value]));
        Assert.Equal(["Hello, world!"], lines);
    }

    [Fact]
    public void Times_without_value_greets_once()
    {
        var lines = Lines(GreeterArgs.Run(["--times"]));
        Assert.Equal(["Hello, world!"], lines);
    }

    [Fact]
    public void Times_followed_by_shout_does_not_swallow_shout()
    {
        var lines = Lines(GreeterArgs.Run(["--times", "--shout"]));
        Assert.Equal(["HELLO, WORLD!"], lines);
    }

    [Fact]
    public void Name_shout_times_greets_shouting_three_times()
    {
        var lines = Lines(GreeterArgs.Run(["--name", "Ada", "--shout", "--times", "3"]));
        Assert.Equal(3, lines.Length);
        Assert.All(lines, line => Assert.Equal("HELLO, ADA!", line));
    }

    [Fact]
    public void Times_shout_name_greets_shouting_three_times()
    {
        var lines = Lines(GreeterArgs.Run(["--times", "3", "--shout", "--name", "Ada"]));
        Assert.Equal(3, lines.Length);
        Assert.All(lines, line => Assert.Equal("HELLO, ADA!", line));
    }

    [Fact]
    public void Bye_alone_says_goodbye_to_the_world_once()
    {
        var lines = Lines(GreeterArgs.Run(["--bye"]));
        Assert.Equal(["Goodbye, world!"], lines);
    }

    [Fact]
    public void Bye_with_name_says_goodbye_to_that_name() =>
        Assert.Equal("Goodbye, Ada!", GreeterArgs.Run(["--bye", "--name", "Ada"]));

    [Fact]
    public void Bye_with_shout_after_name_shouts_the_whole_farewell() =>
        Assert.Equal("GOODBYE, ADA!", GreeterArgs.Run(["--bye", "--name", "Ada", "--shout"]));

    [Fact]
    public void Bye_with_shout_before_name_shouts_the_whole_farewell() =>
        Assert.Equal("GOODBYE, ADA!", GreeterArgs.Run(["--bye", "--shout", "--name", "Ada"]));

    [Fact]
    public void Bye_times_three_says_goodbye_three_times()
    {
        var lines = Lines(GreeterArgs.Run(["--bye", "--times", "3"]));
        Assert.Equal(["Goodbye, world!", "Goodbye, world!", "Goodbye, world!"], lines);
    }

    [Fact]
    public void Name_bye_shout_times_says_goodbye_shouting_three_times()
    {
        var lines = Lines(GreeterArgs.Run(["--name", "Ada", "--bye", "--shout", "--times", "3"]));
        Assert.Equal(["GOODBYE, ADA!", "GOODBYE, ADA!", "GOODBYE, ADA!"], lines);
    }

    [Fact]
    public void Times_shout_name_bye_says_goodbye_shouting_three_times()
    {
        var lines = Lines(GreeterArgs.Run(["--times", "3", "--shout", "--name", "Ada", "--bye"]));
        Assert.Equal(["GOODBYE, ADA!", "GOODBYE, ADA!", "GOODBYE, ADA!"], lines);
    }

    [Fact]
    public void Name_takes_bye_as_its_value() =>
        Assert.Equal("Hello, --bye!", GreeterArgs.Run(["--name", "--bye"]));

    [Fact]
    public void Times_followed_by_bye_does_not_swallow_bye()
    {
        var lines = Lines(GreeterArgs.Run(["--times", "--bye"]));
        Assert.Equal(["Goodbye, world!"], lines);
    }

    [Theory]
    [InlineData("fr", "Bonjour, monde!")]
    [InlineData("es", "Hola, mundo!")]
    public void Lang_greets_the_world_once_in_that_language(string code, string expected) =>
        Assert.Equal(expected, GreeterArgs.Run(["--lang", code]));

    [Theory]
    [InlineData("fr", "Au revoir, monde!")]
    [InlineData("es", "Adiós, mundo!")]
    public void Lang_with_bye_says_goodbye_in_that_language(string code, string expected)
    {
        Assert.Equal(expected, GreeterArgs.Run(["--lang", code, "--bye"]));
        Assert.Equal(expected, GreeterArgs.Run(["--bye", "--lang", code]));
    }

    [Fact]
    public void Lang_en_greets_in_English()
    {
        Assert.Equal("Hello, world!", GreeterArgs.Run(["--lang", "en"]));
        // "en" is taken as a value, so it also replaces an earlier language.
        Assert.Equal("Hello, world!", GreeterArgs.Run(["--lang", "fr", "--lang", "en"]));
    }

    [Theory]
    [InlineData("FR", "Bonjour, monde!")]
    [InlineData("Es", "Hola, mundo!")]
    public void Lang_code_works_in_any_case(string code, string expected) =>
        Assert.Equal(expected, GreeterArgs.Run(["--lang", code]));

    [Theory]
    [InlineData("de")]
    [InlineData("fr-FR")]
    [InlineData("es-MX")]
    [InlineData("")]
    public void Lang_unsupported_code_greets_in_English(string code) =>
        Assert.Equal("Hello, world!", GreeterArgs.Run(["--lang", code]));

    [Fact]
    public void Lang_without_code_greets_in_English() =>
        Assert.Equal("Hello, world!", GreeterArgs.Run(["--lang"]));

    [Fact]
    public void Lang_followed_by_shout_does_not_swallow_shout() =>
        Assert.Equal("HELLO, WORLD!", GreeterArgs.Run(["--lang", "--shout"]));

    [Fact]
    public void Lang_given_twice_uses_the_last_one() =>
        Assert.Equal("Hola, mundo!", GreeterArgs.Run(["--lang", "fr", "--lang", "es"]));

    [Fact]
    public void Lang_given_again_without_code_keeps_the_earlier_one() =>
        Assert.Equal("Bonjour, monde!", GreeterArgs.Run(["--lang", "fr", "--lang"]));

    [Fact]
    public void Lang_es_bye_shout_shouts_the_accented_farewell() =>
        Assert.Equal("ADIÓS, MUNDO!", GreeterArgs.Run(["--lang", "es", "--bye", "--shout"]));

    [Fact]
    public void Lang_with_name_and_times_greets_that_name_three_times()
    {
        var lines = Lines(GreeterArgs.Run(["--lang", "fr", "--name", "Ada", "--times", "3"]));
        Assert.Equal(["Bonjour, Ada!", "Bonjour, Ada!", "Bonjour, Ada!"], lines);
    }

    [Fact]
    public void Name_takes_lang_as_its_value() =>
        Assert.Equal("Hello, --lang!", GreeterArgs.Run(["--name", "--lang"]));
}
