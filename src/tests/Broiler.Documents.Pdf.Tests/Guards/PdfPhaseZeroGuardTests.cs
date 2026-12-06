using System.Text.Json;

namespace Broiler.Documents.Pdf.Tests;

public sealed class PdfPhaseZeroGuardTests
{
    private static readonly string[] RequiredDocuments =
    [
        "docs/roadmap.md",
        "docs/notes/pdf/README.md",
        "docs/notes/pdf/feature-matrix.md",
        "docs/ip/pdf.md",
        "docs/ip/pdf-approved-sources.md",
        "docs/ip/pdf-corpus-manifest.schema.json",
        "docs/ip/pdf-corpus-manifest.json",
        "docs/notes/pdf/extension-points.md",
        "docs/notes/pdf/construct-inventory.md",
        "docs/adr/0007-pdf-component-scope-and-delivery.md",
        "docs/adr/0008-pdf-codec-requests-results-and-commit.md",
        "docs/adr/0009-pdf-security-resources-and-privacy.md",
        "docs/adr/0010-pdf-pagination-units-fonts-and-platforms.md",
        "docs/adr/0011-pdf-standards-ip-provenance-and-claims.md",
        "docs/adr/0012-pdf-base-implementation-and-composed-extensions.md",
    ];

    /// <summary>
    /// Shared source trees inside this repository. Core assemblies (Broiler.Documents
    /// and Broiler.Documents.Model) live in the Core repository and are checked through
    /// their public assemblies below.
    /// </summary>
    [Fact]
    public void Phase_Zero_Decisions_And_Registers_Are_Versioned()
    {
        string root = PdfGuardRoots.Component;
        Assert.All(RequiredDocuments, path => Assert.True(File.Exists(Path.Combine(root, path)), path));
    }

    [Fact]
    public void Corpus_Starts_Empty_Instead_Of_Importing_Legacy_Fixtures()
    {
        using JsonDocument manifest = JsonDocument.Parse(File.ReadAllText(
            Path.Combine(PdfGuardRoots.Component, "docs/ip/pdf-corpus-manifest.json")));

        Assert.Equal(1, manifest.RootElement.GetProperty("schemaVersion").GetInt32());
        Assert.Empty(manifest.RootElement.GetProperty("samples").EnumerateArray());
    }

}
