using System.Xml.Linq;

namespace Broiler.Documents.Pdf.Tests;

public sealed class PdfDeliveryGuardTests
{
    private static string PdfProjectPath => Path.Combine(
        PdfGuardRoots.Component, "src", "Broiler.Documents.Pdf", "Broiler.Documents.Pdf.csproj");

    [Theory]
    [InlineData("Broiler.Documents.Pdf")]
    [InlineData("Broiler.Documents.Pdf.Fonts")]
    [InlineData("Broiler.Documents.Pdf.Images")]
    public void The_Pdf_Libraries_Are_Packable(string packageId)
    {
        string project = File.ReadAllText(Path.Combine(
            PdfGuardRoots.Component, "src", packageId, packageId + ".csproj"));

        Assert.Contains("<IsPackable>true</IsPackable>", project);
        Assert.Contains($"<PackageId>{packageId}</PackageId>", project);
    }

    [Fact]
    public void The_Pdf_Codec_References_No_Third_Party_Runtime_Dependency()
    {
        XDocument project = XDocument.Load(PdfProjectPath);

        // The base build is deliberately dependency-free beyond Documents Core:
        // everything it decodes, maps, or measures is implemented in this repository
        // or in the runtime.
        string[] packages = [.. project.Descendants("PackageReference")
            .Select(reference => (string?)reference.Attribute("Include") ?? string.Empty)
            .OrderBy(name => name, StringComparer.Ordinal)];
        Assert.Equal(["Broiler.Documents", "Broiler.Documents.Model"], packages);
        Assert.Empty(project.Descendants("ProjectReference"));
    }

    [Fact]
    public void No_Pdf_Fixture_Is_Committed_Outside_The_Rights_Aware_Corpus()
    {
        string root = PdfGuardRoots.Component;

        // Every PDF the tests use is generated in code. A committed .pdf would need
        // an entry in the corpus manifest with its provenance and rights first.
        string[] committed = [.. new[] { "src", "docs" }
            .Select(directory => Path.Combine(root, directory))
            .SelectMany(directory => Directory.EnumerateFiles(directory, "*.pdf", SearchOption.AllDirectories))
            .Where(path => !PdfGuardRoots.IsBuildOutput(path))
            .Select(path => Path.GetRelativePath(root, path))];

        Assert.Empty(committed);
    }
}
