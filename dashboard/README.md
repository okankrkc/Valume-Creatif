# Valume Creatif Insights

Static, token-free dashboard. It fetches public repository metadata and release assets from GitHub's public REST API in the visitor's browser. The page supports Turkish, English, Spanish, French, German, Simplified Chinese, and Japanese. No backend, cookies, analytics scripts, or per-device identifiers are used.

The dashboard and app use the Katharsis Cleaner brand mark at `assets/katharsis-cleaner.svg`.

## What the numbers mean

- **Release downloads** sums GitHub's asset download counters. This is a distribution signal, not unique people, installed copies, or active users.
- **Stars, forks, open issues, and releases** are public repository counters.
- GitHub's owner-only Insights → Traffic page can display recent unique repository visitors and full clones. Those are repository activity measures, not installs or product users, and are not exposed to this public dashboard.
- Katharsis Cleaner currently has telemetry disabled by design and does not report from user devices. A future opt-in installation counter would need a disclosed, consent-based collection flow and a hosted aggregation service.

## Run locally

Open `index.html` in a browser, or host the folder with GitHub Pages. A network connection is required for live figures.

