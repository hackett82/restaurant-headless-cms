using Xunit;
using FluentAssertions;

namespace PFChangs.Tests.Infrastructure;

public class AzurePipelineTests
{
    private readonly string _pipelinePath;
    private readonly string _content;

    public AzurePipelineTests()
    {
        _pipelinePath = Path.GetFullPath(Path.Combine(
            Directory.GetCurrentDirectory(),
            "..", "..", "..", "..", "..",
            "azure-pipelines.yml"));

        _content = File.Exists(_pipelinePath)
            ? File.ReadAllText(_pipelinePath)
            : string.Empty;
    }

    [Fact]
    public void AzurePipelines_FileExists()
    {
        File.Exists(_pipelinePath).Should().BeTrue(
            because: "azure-pipelines.yml must exist at the repo root");
    }

    [Fact]
    public void AzurePipelines_HasBuildAndTestStage()
    {
        _content.Should().Contain("BuildAndTest",
            because: "Pipeline must have a BuildAndTest stage");
    }

    [Fact]
    public void AzurePipelines_HasDeployStage()
    {
        _content.Should().Contain("Deploy",
            because: "Pipeline must have a Deploy stage");
    }

    [Fact]
    public void AzurePipelines_DeployOnlyOnMain()
    {
        _content.Should().Contain("refs/heads/main",
            because: "Deployment must only run on pushes to main");
    }

    [Fact]
    public void AzurePipelines_EnforcesCoverageThreshold()
    {
        _content.Should().Contain("coverageThreshold",
            because: "Pipeline must enforce a minimum code coverage threshold");
    }

    [Fact]
    public void AzurePipelines_HasTreatWarningsAsErrors()
    {
        _content.Should().Contain("TreatWarningsAsErrors=true",
            because: "Build must fail on any compiler warning");
    }

    [Fact]
    public void AzurePipelines_ExcludesMarkdownFromTrigger()
    {
        _content.Should().Contain("*.md",
            because: "Pipeline must not trigger on markdown-only changes");
    }
}
