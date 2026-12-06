using Broiler.Documents.TestSupport;

namespace Broiler.Documents.Pdf.Tests;

internal static class PdfGuardRoots
{
    internal static string Component => RepositoryFiles.Root;

    internal static bool IsBuildOutput(string path) => RepositoryFiles.IsBuildOutput(path);
}
