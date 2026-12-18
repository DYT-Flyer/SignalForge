using System.Xml.Linq;

namespace SignalForge.IntegrationTests;

/// <summary>
/// Enforces the layer dependency rules by inspecting the project files themselves.
/// </summary>
/// <remarks>
/// Checking project files (rather than compiled assembly references) catches a forbidden
/// reference even before any type from it is used: the C# compiler omits unused references
/// from assembly metadata, so a reflection-based check would miss them.
/// </remarks>
public sealed class ArchitectureTests
{
    public static TheoryData<string, string[]> AllowedReferences => new()
    {
        { "SignalForge.Core", [] },
        { "SignalForge.DSP", ["SignalForge.Core"] },
        { "SignalForge.Application", ["SignalForge.Core", "SignalForge.DSP"] },
        { "SignalForge.Infrastructure", ["SignalForge.Core", "SignalForge.DSP", "SignalForge.Application"] },
        { "SignalForge.Desktop", ["SignalForge.Core", "SignalForge.DSP", "SignalForge.Application", "SignalForge.Infrastructure"] },
    };

    public static TheoryData<string> PlatformIndependentProjects =>
        ["SignalForge.Core", "SignalForge.DSP", "SignalForge.Application", "SignalForge.Infrastructure"];

    [Theory]
    [MemberData(nameof(AllowedReferences))]
    public void Project_ReferencesOnlyPermittedLayers(string project, string[] allowed)
    {
        XDocument document = LoadProject(project);

        // MSBuild files use '\' separators on every OS, but on Linux Path only splits on '/',
        // so normalize before extracting the project name.
        string[] actual = document.Descendants("ProjectReference")
            .Select(element => Path.GetFileNameWithoutExtension(element.Attribute("Include")!.Value.Replace('\\', '/')))
            .ToArray();

        string[] forbidden = actual.Except(allowed, StringComparer.Ordinal).ToArray();
        Assert.True(
            forbidden.Length == 0,
            $"{project} has forbidden project references: {string.Join(", ", forbidden)}");
    }

    [Theory]
    [MemberData(nameof(PlatformIndependentProjects))]
    public void Library_IsPlatformIndependent(string project)
    {
        XDocument document = LoadProject(project);

        Assert.DoesNotContain(document.Descendants("UseWPF"), element => element.Value == "true");
        Assert.DoesNotContain(document.Descendants("UseWindowsForms"), element => element.Value == "true");
        Assert.DoesNotContain(document.Descendants("TargetFramework"), element => element.Value.Contains("-windows", StringComparison.Ordinal));
    }

    [Theory]
    [MemberData(nameof(PlatformIndependentProjects))]
    public void Library_DoesNotReferenceUiPackages(string project)
    {
        string[] forbiddenPrefixes = ["ScottPlot", "CommunityToolkit.Mvvm"];

        string[] packages = PackageReferences(LoadProject(project));

        Assert.DoesNotContain(packages, package => forbiddenPrefixes.Any(prefix => package.StartsWith(prefix, StringComparison.Ordinal)));
    }

    [Fact]
    public void Dsp_DoesNotReferenceHostingPersistenceOrUiPackages()
    {
        // The DSP library must stay reusable in any host: numerical packages are fine,
        // application-framework packages are not.
        string[] forbiddenPrefixes = ["Microsoft.Extensions.", "Microsoft.EntityFrameworkCore", "ScottPlot", "CommunityToolkit"];

        string[] packages = PackageReferences(LoadProject("SignalForge.DSP"));

        Assert.DoesNotContain(packages, package => forbiddenPrefixes.Any(prefix => package.StartsWith(prefix, StringComparison.Ordinal)));
    }

    private static string[] PackageReferences(XDocument document) =>
        document.Descendants("PackageReference").Select(element => element.Attribute("Include")!.Value).ToArray();

    private static XDocument LoadProject(string project)
    {
        string path = Path.Combine(FindRepositoryRoot(), "src", project, project + ".csproj");
        return XDocument.Load(path);
    }

    private static string FindRepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "SignalForge.sln")))
            {
                return directory.FullName;
            }
        }

        throw new InvalidOperationException("Could not locate SignalForge.sln above the test output directory.");
    }
}
