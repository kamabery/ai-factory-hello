# ai-factory-hello

The smallest target for the [AI factory](https://github.com/kamabery/ai-factory): a .NET 10 console app that prints a
greeting, and its xUnit tests. A first job on a new factory install builds a feature here.

```
dotnet build Hello.slnx
dotnet test Hello.slnx
dotnet run --project src/Hello
```

## Usage

```
dotnet run --project src/Hello                 # Hello, world! on 3 lines
dotnet run --project src/Hello -- --name Ada   # Hello, Ada!
dotnet run --project src/Hello -- --times 3    # Hello, world! on 3 lines
dotnet run --project src/Hello -- --name Ada --shout --times 3   # HELLO, ADA! on 3 lines
dotnet run --project src/Hello -- --bye --name Ada   # Goodbye, Ada!
dotnet run --project src/Hello -- --lang fr    # Bonjour, monde!
dotnet run --project src/Hello -- --lang es --bye   # Adiós, mundo!
dotnet run --project src/Hello -- --name Ada --json   # {"greeting": "Hello, Ada!"}
dotnet run --project src/Hello -- --name Ada --out greeting.txt   # Saved to greeting.txt
```

`--name <name>` says who to greet; with no name (or a blank one) the app greets the world.

A run with no arguments at all prints `Hello, world!` 3 times, one per line.

`--times <n>` prints the greeting n times, one per line. When other arguments are given without `--times`,
the default of 1 applies (a run with no arguments prints 3). A value of 0, a negative number, a
non-number or a missing value falls back to 1; there is no upper limit. It combines with `--name` and
`--shout` in any order.

`--bye` says `Goodbye` instead of `Hello` (`Goodbye, world!` with no name) and combines with `--name`,
`--shout` and `--times` in any order.

`--lang <code>` picks the language, in any case of the code:

| Code | Greeting | With `--bye` |
|---|---|---|
| `en` (the default) | `Hello, world!` | `Goodbye, world!` |
| `fr` | `Bonjour, monde!` | `Au revoir, monde!` |
| `es` | `Hola, mundo!` | `Adiós, mundo!` |
| `it` | `Ciao, mondo!` | `Arrivederci, mondo!` |

An unsupported code (`de`, and regional ones such as `fr-FR`) or a missing one falls back to English, with no
message. When `--lang` is given more than once, the last code wins. It combines with the other flags in any
order. The app always writes UTF-8.

`--json` prints each greeting as a JSON object instead of plain text, for scripts to parse. With `--times` it
prints one object per line, with no array around them. It combines with the other flags in any order: the key is
always `greeting`, also with `--bye`, and `--shout` upper-cases only the greeting text. Accented letters appear as
they are.

`--out <file>` writes what the app would have printed to that file, in UTF-8 without a byte order mark, and prints
`Saved to <file>` instead. It never replaces a file that already exists, and does not create folders: in both cases,
and whenever the file cannot be written, the app prints `Could not write <file>` to standard error and exits with
code 1. With no value, or followed by another flag, `--out` is ignored and the greeting is printed. When it is given
more than once, the last file wins. It combines with the other flags in any order; on its own it writes one greeting,
not 3, because it is an argument.
