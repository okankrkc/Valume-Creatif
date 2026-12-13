# Valume Creatif

![Katharsis Cleaner logo](dashboard/assets/katharsis-cleaner.svg)

**Katharsis Cleaner** (a name inspired by the Greek word *katharsis*, meaning cleansing) is a local-first Windows disk space review and conservative cleanup app published under **Valume Creatif** by **okankrkc**.

- [LinkedIn](https://www.linkedin.com/in/okankarakoc/)
- [Live usage and download dashboard](https://okankrkc.github.io/Valume-Creatif/)

## Pricing

Free for personal, individual use. Paid commercial license required for use by companies and other organizations. Contact the author through [LinkedIn](https://www.linkedin.com/in/okankarakoc/) for terms and a quote. The public repository is source-available; see [LICENSE](LICENSE). Payment processing and license enforcement are not part of this MVP.

## Usage metrics and privacy

The dashboard reports public GitHub repository figures and release asset download counts. Downloads are not the same as unique people, successful installations, or active devices. The app currently sends no telemetry and does not count installations. GitHub's owner-only traffic view can show visitors and clones over its available reporting window; it still does not measure installed copies. See the [dashboard notes](dashboard/README.md).

## What it does

- Desktop interface available in Turkish, English, Spanish, French, German, Simplified Chinese, and Japanese. Choose a folder/drive, scan, sort by file size, and filter by category.
- Scans names, paths, sizes, timestamps and attributes only; it does not open file contents or send data anywhere.
- Does not follow directory junctions or symbolic links. Inaccessible paths are skipped and counted.
- Marks only files under the current user's Temp folders and NVIDIA DXCache/GLCache as cleanup candidates, and only when older than seven days.
- Candidates start unchecked. The user reviews a summary and confirms before selected files are moved to the Windows Recycle Bin.
- Windows and Program Files locations are protected; other files are for manual review.

## Build

Windows with .NET Framework 4.x compiler and Windows Forms:

```powershell
./build.ps1
```

The Windows Actions build produces `Katharsis-Cleaner-Windows.zip` with the app, license, and a plain-language `README.txt`. The executable has a branded icon and Windows product metadata. It is currently unsigned, so Windows or Chrome may show an unknown-publisher warning; the project does not bypass those checks. A trusted code-signing certificate is needed for publisher verification and stronger download reputation.

## Download

Download the latest **Katharsis-Cleaner-Windows** artifact from [GitHub Actions](https://github.com/okankrkc/Valume-Creatif/actions/workflows/build.yml). Extract the ZIP, read `README.txt`, then open `KatharsisCleaner.exe` if you trust the source. The source code is available in this repository for review.

## MVP scope

This version inventories files and offers conservative cleanup of a small set of temporary/cache paths. It does not uninstall applications, delete game saves, modify the registry, or remove Windows files. A path and age heuristic cannot guarantee a cache file is unused; close apps first. The 5,000-row view cap affects display only, not scanning. Review the source before running.

## GitHub-inspired UX and attribution

See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md). We reviewed the projects' user flows and design ideas. This repository contains original code and original narrow cleanup checks; no third-party code or cleanup databases are bundled.

