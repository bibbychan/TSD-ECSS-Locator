# Upstream ASP POST provenance

## Status

**No live ASP capture** is available in this repo (the Classic ASP caller that POSTs to `CREATE_LOCATOR_API` is not checked in).

## What we have instead

| File | Provenance |
|------|------------|
| `GenerateLocator_V02.sample.json` | Synthetic shape for tests (`\\server\share\locator\`) |
| `GenerateLocator_V02.partial-avid-only.json` | Synthetic; empty paths skip writers |
| `GenerateLocator_V02.from-config-asp.reconstructed.json` | **Reconstructed** wire payload |

### Reconstruction rules (`.from-config-asp.reconstructed.json`)

1. **Field names** — taken from `_GenerateLocator_V02.php` (`$data->DFN`, `SobeyLocatorPath`, …).
2. **Path constants** — named after `config.asp` `CREATE_*_LOCATOR_PATH` (values masked there as `********`).
3. **UNC string used** — from V02 **commented** example: `\\172.16.4.244\prod_share\test\Locator\` (dev/test hint, not proven production).
4. **JSON escaping** — file stores doubled backslashes as in a JSON document; runtime string is `\\172.16.4.244\prod_share\test\Locator\`.
5. **`JobID`** — placeholder; real ASP generation logic unknown.
6. **`CREATE_LOCATOR_API`** — not part of the body; it is the HTTP URL ASP posts to (`http://********/LOCATORAPI/_GenerateLocator_V02.php` in masked config).

## How to replace with a real capture

1. Trigger locator creation once from ECSS ASP (UAT or prod with approval).
2. Capture the request body (IIS Failed Request Tracing, reverse proxy log, or temporary ASP `FileAppend` of the payload).
3. Save as `GenerateLocator_V02.live.<env>.json` and update this note with date/source.
4. Prefer redacting hostnames if the fixture will be public; keep a private env file for real UNC.
