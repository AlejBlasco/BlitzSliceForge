using BlitzSliceForge.Cli.Generators;
using BlitzSliceForge.Cli.Models;
using BlitzSliceForge.Cli.Services;

namespace BlitzSliceForge.Cli.Tests.Generators;

/// <summary>
/// Unit tests for <see cref="SolutionGenerator"/>.
/// Renders the real common templates and mocks <see cref="IDotNetCliService"/>.
/// </summary>
public class SolutionGeneratorTests : IDisposable
{
    private readonly string tempDir = Path.Combine(Path.GetTempPath(), $"bsf-sln-tests-{Guid.NewGuid()}");

    public void Dispose()
    {
        if (Directory.Exists(tempDir))
            Directory.Delete(tempDir, recursive: true);
    }

    /// <summary>
    /// The generated <c>global.json</c> should pin the SDK of the selected framework,
    /// and should already exist when the first dotnet command runs.
    /// </summary>
    [Theory]
    [InlineData("net8.0", "8.0.100")]
    [InlineData("net9.0", "9.0.100")]
    public async Task GenerateAsync_WritesGlobalJsonForFramework_BeforeCreatingSolution(string framework, string sdkVersion)
    {
        // Arrange
        var globalJsonPath = Path.Combine(tempDir, "global.json");
        string? globalJsonAtSolutionCreation = null;

        var mock = new Mock<IDotNetCliService>();
        mock.Setup(m => m.RunAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Callback<string, string, CancellationToken>((arguments, _, _) =>
            {
                if (arguments.StartsWith("new sln") && File.Exists(globalJsonPath))
                    globalJsonAtSolutionCreation = File.ReadAllText(globalJsonPath);
            })
            .Returns(Task.CompletedTask);

        var sut = new SolutionGenerator(mock.Object, new TemplateRendererService());

        // Act
        await sut.GenerateAsync(new GenerationOptions
        {
            SolutionName = "TestApp",
            OutputDirectory = tempDir,
            Framework = framework
        });

        // Assert
        globalJsonAtSolutionCreation.Should().Contain($"\"version\": \"{sdkVersion}\"");
    }
}
