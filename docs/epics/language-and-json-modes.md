# Epic: Language and JSON modes

Two new modes for the hello CLI, each to ship, be tested and judged on its own, in this order.

## Features

### Greet in another language
`--lang <code>` greets in French (`fr`) or Spanish (`es`) as well as English (`en`, the default): `Bonjour, monde!`, `Hola, mundo!`, and with `--bye` `Au revoir, monde!`, `Adiós, mundo!`. Any case of the code works; an unsupported or missing code falls back to English silently. README.md's Usage section documents it. Out of it: more languages, and JSON output.

### Print greetings as JSON
`--json` prints each greeting as a JSON object instead of plain text, holding just the line: `{"greeting": "Hello, Ada!"}`. With `--times 3` it prints one object per line; with `--shout` only the greeting text is upper-cased. README.md's Usage section documents it. Out of it: more languages.

