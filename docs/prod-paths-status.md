# Production / UAT path fill status

## Available without ops (committed)

| Item | Value / location |
|------|------------------|
| ECSS primary | `http://172.30.208.243:50009/CTFAPI` — `ECSSAPICALL2.php` / `.env.example` / `appsettings.Example.json` |
| ECSS failover | `http://172.30.208.244:50009/CTFAPI` — same |
| Dev/test UNC hint | `\\172.16.4.244\prod_share\test\Locator\` — commented in `_GenerateLocator_V02.php` |
| Masked `CREATE_*` shape | `Legacy/CONFIG/config.asp` (`********`) |
| Config slots to fill | `.env.example` / `appsettings.Example.json` → `CREATE_*`, `PathMaps` |

## UNC → Linux mount (PathMaps)

Service runs on **Linux**. ASP may still POST Windows UNC. Configure longest-prefix maps:

| Example `UncPrefix` | Example `MountPath` | Notes |
|---------------------|---------------------|--------|
| `\\fileserver\locator\` | `/mnt/locator/` | Production-shaped example (placeholder host) |
| `\\172.16.4.244\prod_share\test\Locator\` | `/mnt/locator-test/` | From V02 comment (dev/test) |

Rules:

1. If request path starts with a configured UNC prefix → replace with `MountPath` (normalize separators).
2. If path already starts with `/` → use as-is.
3. OS must already mount CIFS/NFS at `MountPath`; the app does **not** speak SMB.
4. Subfolders remain `SOBEY` / `AVID` / `DAVINCI` / `PREMIERE` / `Creating`.

See `PathMaps` in [`appsettings.Example.json`](../appsettings.Example.json) and [dotnet-locator-rewrite-plan.md](dotnet-locator-rewrite-plan.md).

## Still need from ops / unredacted config

| Variable | Purpose |
|----------|---------|
| `CREATE_LOCATOR_API` | Full URL ASP posts to (host + path; later .NET URL) |
| `CREATE_AVID_LOCATOR_PATH` | Wire UNC for Avid root |
| `CREATE_SOBEY_LOCATOR_PATH` | Wire UNC for Sobey root |
| `CREATE_PREMIERE_LOCATOR_PATH` | Wire UNC for Premiere root |
| `CREATE_DAVINCI_LOCATOR_PATH` | Wire UNC for DaVinci root |
| `PathMaps` entries | Real UNC prefixes ↔ real Linux mount points |

Do **not** commit real production hostnames if policy forbids; keep them in private config only.

When values arrive: paste into local `appsettings.Development.json` / `.env`, optionally add a redacted note here with date/source.
