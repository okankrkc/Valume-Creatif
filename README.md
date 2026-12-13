# Valume Creatif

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
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /codepage:65001 /target:winexe /out:ValumeCreatif.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:Microsoft.VisualBasic.dll Program.cs
```

## MVP scope

This version inventories files and offers conservative cleanup of a small set of temporary/cache paths. It does not uninstall applications, delete game saves, modify the registry, or remove Windows files. A path and age heuristic cannot guarantee a cache file is unused; close apps first. The 5,000-row view cap affects display only, not scanning. Review the source before running.

## GitHub-inspired UX and attribution

See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md). We reviewed the projects' user flows and design ideas. This repository contains original code and original narrow cleanup checks; no third-party code or cleanup databases are bundled.

