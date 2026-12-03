using BlitzSliceForge.Cli.Models;
using BlitzSliceForge.Cli.Services;
using BlitzSliceForge.Cli.Templates.Project;

namespace BlitzSliceForge.Cli.Generators;

/// <summary>
/// Orchestrates full solution scaffolding: folder structure, templates, projects and references.
/// </summary>
public class SolutionGenerator
{
    private readonly IDotNetCliService cliService;
    private readonly ITemplateRendererService templateRenderer;
    private readonly ProjectGenerator projectGenerator;

    /// <summary>
    /// Initialises a new <see cref="SolutionGenerator"/>.
    /// </summary>
    /// <param name="cliService">CLI service used to run dotnet commands.</param>
    /// <param name="templateRenderer">Renderer used to produce files from Scriban templates.</param>
    /// <exception cref="ArgumentNullException">Thrown when any dependency is null.</exception>
    public SolutionGenerator(IDotNetCliService cliService, ITemplateRendererService templateRenderer)
    {
        this.cliService = cliService
            ?? throw new ArgumentNullException(nameof(cliService));

        this.templateRenderer = templateRenderer
            ?? throw new ArgumentNullException(nameof(templateRenderer));

        this.projectGenerator = new ProjectGenerator(cliService);
    }

    /// <summary>
    /// Generates the complete solution structure for the given <paramref name="options"/>.
    /// </summary>
    public async Task GenerateAsync(GenerationOptions options, CancellationToken ct = default)
    {
        Console.WriteLine($"Generating solution: {options.SolutionName} in {options.OutputDirectory} ...");

        if (!Directory.Exists(options.OutputDirectory!))
            Directory.CreateDirectory(options.OutputDirectory!);

        // global.json must exist before the first dotnet command, so that every one of them
        // (including "new sln") runs on the SDK that matches the selected framework
        await GenerateGlobalJson(options, ct);

        // Generate the solution file
        await cliService.RunAsync($"new sln -n {options.SolutionName}", options.OutputDirectory!);

        // Generate principal folders
        GeneratePrincipalFolders(options.OutputDirectory!);

        // Common templates rendering (e.g. .editorconfig, .gitignore, README.md, etc.)
        await GenerateCommonTemplates(options, ct);

        // Generate projects
        await GenerateProjetcs(options, ct);
    }

    private void GeneratePrincipalFolders(string targetDir)
    {
        Console.WriteLine("Generating principal folders ...");

        var folders = new[] { "src", "tests", "docs/adr", ".github/workflows", "docker" };
        foreach (var folder in folders)
        {
            var folderPath = Path.Combine(targetDir, folder);
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);
        }
    }

    private async Task GenerateGlobalJson(GenerationOptions options, CancellationToken ct = default)
    {
        // "net8.0" → "8.0.100"
        var sdkVersion = $"{options.Framework.Replace("net", "")}.100";

        await templateRenderer.RenderAndSaveAsync(Path.Combine(AppContext.BaseDirectory, "Templates", "Common", "global.json"),
            Path.Combine(options.OutputDirectory!, "global.json"),
            new Dictionary<string, object>
            {
                { "SdkVersion", sdkVersion }
            },
            ct);
    }

    private async Task GenerateCommonTemplates(GenerationOptions options, CancellationToken ct = default)
    {
        var commonTemplatesPath = Path.Combine(AppContext.BaseDirectory, "Templates", "Common");

        await templateRenderer.RenderAndSaveAsync(Path.Combine(commonTemplatesPath, "Directory.Build.props"),
            Path.Combine(options.OutputDirectory!, "Directory.Build.props"), null, ct);

        await templateRenderer.RenderAndSaveAsync(Path.Combine(commonTemplatesPath, ".gitignore"),
            Path.Combine(options.OutputDirectory!, ".gitignore"), null, ct);

        await templateRenderer.RenderAndSaveAsync(Path.Combine(commonTemplatesPath, "README-Template.md"),
            Path.Combine(options.OutputDirectory!, "README.md"),
            new Dictionary<string, object>
            {
                { "SolutionName", options.SolutionName },
                { "SdkVersion", options.Framework.Replace("net", "") } // "net8.0" → "8.0"
            },
            ct);
    }

    private async Task GenerateProjetcs(GenerationOptions options, CancellationToken ct = default)
    {
        // Minimum projects
        var projects = ProjectTemplate.GetAvailableProjects(options);
        foreach (var project in projects)
        {
            await projectGenerator.CreateProjectAsync(project, ct);
        }

        // Linking projects to others
        var applicationProject = projects.FirstOrDefault(p => p.Suffix == "Application");
        var domainProject = projects.FirstOrDefault(p => p.Suffix == "Domain");
        var infrastructureProject = projects.FirstOrDefault(p => p.Suffix == "Infrastructure");

        if (applicationProject != null && domainProject != null)
            await projectGenerator.AddProjectReferenceAsync(options.OutputDirectory!, applicationProject.FullProjectPath, domainProject.FullProjectPath, ct);
        if (applicationProject != null && infrastructureProject != null)
            await projectGenerator.AddProjectReferenceAsync(options.OutputDirectory!, applicationProject.FullProjectPath, infrastructureProject.FullProjectPath, ct);

        if (infrastructureProject != null && domainProject != null)
            await projectGenerator.AddProjectReferenceAsync(options.OutputDirectory!, infrastructureProject.FullProjectPath, domainProject.FullProjectPath, ct);
    }
}
