# .NET Locator rewrite scope

**Decision (2026-12-14, updated 2026-12-15):** rewrite **only** the Locator HTTP service that replaces `Legacy/EcssLocatorApi/_GenerateLocator_V02.php`.

Stack: **.NET 10 LTS** + ASP.NET Core Minimal APIs, running on **Linux**. See [dotnet-locator-rewrite-plan.md](dotnet-locator-rewrite-plan.md).

**CI:** GitHub Actions on self-hosted Docker runner (`runs-on: [self-hosted, linux, x64, clean]`) — build + test. See [`.github/workflows/ci.yml`](../.github/workflows/ci.yml).

## In scope

- HTTP endpoint accepting the same JSON body (`DFN`, four locator paths, `JobID`)
- ECSS CTFAPI client with primary + failover hosts
- Timecode helpers (25 fps, `AddOneFrame`, `TCToFrame`)
- Writers: SOBEY XML / AVID TXT / DAVINCI EDL / PREMIERE UTF-16 CSV
- `Creating/` → move/rename flow and per-system status JSON response
- Config via environment / `appsettings` (API hosts, FPS, **PathMaps** UNC→Linux mount)
- Golden-file tests against `Legacy/LocatorOutputFileExample/` (read-only) and `fixtures/`

## Out of scope

- Classic ASP ECSS web app and `Legacy/CONFIG/config.asp` (caller stays ASP; only the URL it posts to changes)
- Sobey SOAP / clapper / DB / reports / other `config.asp` concerns
- Importing or editing anything under `Legacy/`
- Auth (legacy has none; add later only if product requires it)
- Embedding SMB client protocol (use OS CIFS/NFS mounts + PathMaps)

## Integration assumption

ASP continues to POST to `CREATE_LOCATOR_API`. After deploy, that constant points at the **.NET Locator** service URL instead of `_GenerateLocator_V02.php`. Request/response contract stays compatible. Paths may remain Windows UNC on the wire; the service maps them to Linux mount points.
