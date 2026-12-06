# Extraction checkpoint

The six library and test projects were staged from Codecs revision [cec66a46181ef54fa6c9e84c465fa9a6f3474ef3](https://github.com/Broiler-Platform/Broiler.Documents.Codecs/tree/cec66a46181ef54fa6c9e84c465fa9a6f3474ef3). The source manifest records copied paths and their original SHA-256 values.

The PDF-owned guard assertions are in the standalone suite. Codecs still owns the original integration checks, including the CLI and host composition assertions and shared-package boundary checks. Reassign or verify those checks in the consumer cutover before removing any original assertions.

## Windows rehearsal

- **Standalone build and tests:** The six projects restored with the pinned packages (`Broiler.Documents` / `Broiler.Documents.Model` `0.1.0-preview.39`, `Broiler.Graphics` / `Broiler.Media.Image.Managed` `0.1.0-preview.20`), built in Release, and passed all 1,200 tests (`932` PDF, `41` Fonts, `227` Images) with zero failures or skips via `./eng/run-tests.ps1 -Configuration Release`. All 14 release-script unit tests (`node --test eng/resolve-preview-version.test.mjs eng/select-restore-feed.test.mjs`) and relative markdown link checks across 21 markdown files also passed.
- **Candidate packaging and feed verification:** `./eng/pack.ps1 -NoRestore` produced the three library packages and three symbol archives at `0.1.0-preview.1`, and `./eng/verify-feed.ps1` (all three together and each `-Only` package) verified clean isolated consumer restore against `https://api.nuget.org/v3/index.json`:
  - `Broiler.Documents.Pdf.0.1.0-preview.1.nupkg` (`DA9C4245127AFB31E6D69DC87C26CF465329FE847265D638CDB289C7A5264A76`)
  - `Broiler.Documents.Pdf.0.1.0-preview.1.snupkg` (`5930714162F42A2F0EBD99A245706FA67E9BE0F91EDD289B3A81AA947B617271`)
  - `Broiler.Documents.Pdf.Fonts.0.1.0-preview.1.nupkg` (`9D4142268B27F031E6D70CD56D3CD226A30CF40FAA1ACED1081ACBC568A434DCE`)
  - `Broiler.Documents.Pdf.Fonts.0.1.0-preview.1.snupkg` (`579FE2B2442B5A37393B94C328B591CD564B84CABD04BA1D40F5867A1511F524`)
  - `Broiler.Documents.Pdf.Images.0.1.0-preview.1.nupkg` (`2507A7FB92C867DA420FC697868DBE1535DDF4DD0E8DAC29D8CE20D8279121A1`)
  - `Broiler.Documents.Pdf.Images.0.1.0-preview.1.snupkg` (`3D65128260A84E30567B8A0320DC1CC14C588E547229E5C1ED8A6F563944E190`)
- **Independent consumer smoke (Windows `win-x64`):** A standalone consumer restoring `Broiler.Documents.Pdf`, `Broiler.Documents.Pdf.Fonts`, and `Broiler.Documents.Pdf.Images` `0.1.0-preview.1` passed write, read, invalid-input failure handling, and optional Fonts/Images service composition under normal managed execution, `PublishTrimmed=true`, and `PublishAot=true` (published and executed).
- **Workflows:** `.github/workflows/ci.yml` (with `workflow_call` and `package-version` support) and `.github/workflows/publish.yml` (manual `workflow_dispatch`, `nuget` environment gate, manifest/hash verification, and NuGet.org push) are staged alongside `.github/workflows/nightly-fuzz.yml`.
- **Codecs CLI seam and candidate rehearsal:** The compile link from `Broiler.Documents.Cli.Tests` to `Broiler.Documents.Pdf.Tests/PdfTestEncryption.cs` was replaced with a local `CliPdfTestEncryption` helper and deterministic fixture digest assertion (`B9EA5944505B5A9C81C0C5196F188DE0`). Restoring `Broiler.Documents.Cli` against the packed `0.1.0-preview.1` `Broiler.Documents.Pdf` (`lib/net10.0/Broiler.Documents.Pdf.dll` SHA-256 `5FC8414AA92ACB003E542C6895462D5D75CEB397582F305DE9C3819870E112B6`) and `Broiler.Documents.Pdf.Images` (`lib/net10.0/Broiler.Documents.Pdf.Images.dll` SHA-256 `59564EA83DE2530F76994CEE4AC04DDB3D18F60DEF76AB9186ADC288B8ED6A46`) candidates passed `440/440` non-project-reference `Broiler.Documents.Cli.Tests` cases and `4858/4858` `Broiler.Documents.Corpus` checks (`189` skipped, `0` failed), with matching resolved DLL hashes in the CLI output.

## Pending for Stage D/E cutover

- Commit and push `Broiler-Platform/Broiler.Documents.Codecs.Pdf`, then run hosted GitHub Actions CI (`ubuntu-24.04` and `windows-latest`) and Linux validation.
- Configure NuGet.org publisher ownership and `NUGET_TOKEN` / `nuget` environment approval, then publish the first approved preview set via `.github/workflows/publish.yml`.
- Validate downstream host repositories (`Writer`, `Launcher`, `Plate`, `Browser`, `Cells`) against the published packages.
- Switch `Broiler.Documents.Codecs` (`Broiler.Documents.Cli.csproj`, `CliArchitectureTests.cs`, `Broiler.Documents.Codecs.slnx`, `eng/pack.ps1`, and CI/publish workflows) to the published PDF packages and remove the migrated PDF paths from Codecs.
