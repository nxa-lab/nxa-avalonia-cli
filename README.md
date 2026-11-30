# Nxa Avalonia CLI

A command-line tool for generating components and BLoC classes in Avalonia applications using the Nxa Avalonia libraries.

## Installation

Install globally using the .NET CLI:

```bash
dotnet tool install --global Nxa.Avalonia.Cli
```

The executable command is `nac`.

## Usage

```bash
nac --help
```

### Generate a component

```bash
nac generate component Counter
```

Generates a component using the built-in Scriban template.

### Generate a BLoC

```bash
nac generate bloc Counter
```

Generates a BLoC class, including its state and event definitions.

### Specify an output directory

Use `--output` to choose where generated files are placed:

```bash
nac generate component Counter --output Components
nac generate bloc Counter --output Blocs
```

Directories are created automatically when necessary.

## Requirements

- .NET 10 SDK / Runtime
- An Avalonia project
- The appropriate Nxa Avalonia packages referenced by your project

For BLoC generation, your project needs:

```bash
dotnet add package Nxa.Avalonia.Provider
```

## Current commands

| Command | Description |
|---|---|
| `nac generate component <name>` | Generate a component |
| `nac generate bloc <name>` | Generate a BLoC |

## Development

The CLI uses:

- [System.CommandLine](https://www.nuget.org/packages/System.CommandLine)
- [Spectre.Console](https://www.nuget.org/packages/Spectre.Console)
- [Scriban](https://www.nuget.org/packages/Scriban)

## License

MIT