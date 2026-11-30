
using Scriban;

public static class TemplateRenderer
{
    public static async Task RenderAsync(
        string templateName,
        string outputPath,
        object model)
    {
        var templatePath = Path.Combine(
            AppContext.BaseDirectory,
            "Templates",
            templateName);

        var source = await File.ReadAllTextAsync(templatePath);
        var template = Template.Parse(source);

        if (template.HasErrors)
            throw new InvalidOperationException(
                string.Join(Environment.NewLine, template.Messages));

        var result = template.Render(model);

        var directory = Path.GetDirectoryName(outputPath);

        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        await File.WriteAllTextAsync(outputPath, result);
    }
}
