# Broiler.Documents.Codecs.Pdf

Standalone extraction candidate for the Broiler.Documents PDF libraries.

| Package | Role |
|---|---|
| `Broiler.Documents.Pdf` | PDF import, export, and service contracts |
| `Broiler.Documents.Pdf.Fonts` | Optional font-program adapter |
| `Broiler.Documents.Pdf.Images` | Optional image filters and ICC color conversion |

Hosts opt into the providers through the existing PDF service contracts. CLI composition, cross-format corpus tests, and Office conformance belong to Codecs.

## Build and test

```powershell
dotnet restore Broiler.Documents.Codecs.Pdf.slnx --configfile NuGet.config
dotnet build Broiler.Documents.Codecs.Pdf.slnx -c Release --no-restore
./eng/run-tests.ps1
```

See the [PDF notes](docs/notes/pdf/README.md), [roadmap](docs/roadmap.md), [PDF rights register](docs/ip/pdf.md), and [migration checkpoint](docs/extraction-status.md).
