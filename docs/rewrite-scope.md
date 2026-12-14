# Node.js rewrite scope

**Decision (2026-12-14):** rewrite **only** the Locator HTTP service that replaces `Legacy/EcssLocatorApi/_GenerateLocator_V02.php`.

## In scope

- HTTP endpoint accepting the same JSON body (`DFN`, four locator paths, `JobID`)
- ECSS CTFAPI client with primary + failover hosts
- Timecode helpers (25 fps, `addOneFrame`, `TCToFrame`)
- Writers: SOBEY XML / AVID TXT / DAVINCI EDL / PREMIERE UTF-16 CSV
- `Creating\` → rename flow and per-system status JSON response
- Config via environment variables (API hosts, fps if needed)
- Golden-file tests against `Legacy/LocatorOutputFileExample/` (read-only) and `fixtures/`

## Out of scope

- Classic ASP ECSS web app and `Legacy/CONFIG/config.asp` (caller stays ASP; only the URL it posts to changes)
- Sobey SOAP / clapper / DB / reports / other `config.asp` concerns
- Importing or editing anything under `Legacy/`
- Auth (legacy has none; add later only if product requires it)

## Integration assumption

ASP continues to POST to `CREATE_LOCATOR_API`. After deploy, that constant points at the Node service URL instead of `_GenerateLocator_V02.php`. Request/response contract stays compatible.
