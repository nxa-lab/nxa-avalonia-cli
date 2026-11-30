
using System.CommandLine;
using Spectre.Console;

var root = new RootCommand("Nxa Avalonia CLI");

var generateCommand = new Command("generate", "Generate project files");

generateCommand.Add(CreateGeneratorCommand("component"));
// generateCommand.Add(CreateGeneratorCommand("route"));
generateCommand.Add(CreateGeneratorCommand("bloc"));

root.Add(generateCommand);

return await root.Parse(args).InvokeAsync();

static Command CreateGeneratorCommand(string type)
{
    var command = new Command(type, $"Generate a {type}");

    var name = new Argument<string>("name")
    {
        Description = $"Name of the {type}"
    };

    var outputOption = new Option<string>("--output")
    {
        Description = "Output directory",
        DefaultValueFactory = _ => "."
    };

    command.Add(name);
    command.Add(outputOption);

    command.SetAction(async parseResult =>
    {
        var itemName = parseResult.GetValue(name)!;
        var output = parseResult.GetValue(outputOption)!;

        AnsiConsole.MarkupLine(
            $"[green]Generating {type}:[/] {itemName}");

        var currentDirectory = Directory.GetCurrentDirectory();

        var templatePath = $"{Capitalize(type)}/{Capitalize(type)}.cs.scriban";
        var outputDirectory = $"{Capitalize(type)}s";

        var destination = Path.Combine(
            currentDirectory,
            output,
            $"{itemName}.cs");

        await TemplateRenderer.RenderAsync(
            templatePath,
            destination,
            new
            {
                name = itemName,
                @namespace = $"MyApp.{outputDirectory}"
            });

        AnsiConsole.MarkupLine(
            $"[green]Generated:[/] {destination}");
    });

    return command;
}

static string Capitalize(string value) =>
    char.ToUpperInvariant(value[0]) + value[1..];
