# Fixtures

Captured / reconstructed inputs for Node.js rewrite and golden-file tests.

## `ecss/`

Live captures from CTFAPI on **2026-12-14** (hosts verified in `ecss/HOSTS.md`).

| File | Source |
|------|--------|
| `GetDigitalFileInformation_<DFN>.request.json` | Exact POST body used by `_GenerateLocator_V02.php` |
| `GetDigitalFileInformation_<DFN>.response.json` | Live HTTP 200 body (UTF-8 raw) |
| `GetMaterialCueSheet_<DFN>.request.json` | Exact POST body |
| `GetMaterialCueSheet_<DFN>.response.json` | Live HTTP 200 body (UTF-8 raw) |

DFNs:

- `3000655617` — multi-segment cue sheet (matches `Legacy/LocatorOutputFileExample/*` dense marker set)
- `3000641809` — single empty-ish cue point (`SegmentEvents: []`, SOM/EOS `00:00:00:00`)

### Fields used by Locator (subset)

**GetDigitalFileInformation** → `StartTimeCode` (E035 marker). Response also includes `Status` / `MsgDescription` (`"0"` / `Success` on OK).

**GetMaterialCueSheet** → `CuePoints[]` with `PartNumber` (**number** in live JSON), `TimeCodeSOM`, `TimeCodeEOS`, `SegmentEvents[]` (`EventCode`, `TimeCodeEvent`). Top-level `Status` / `MsgDescription` present.

Other response fields are unused by V02 but kept for contract fidelity.

## `locator-request/`

Upstream POST body shape expected by `_GenerateLocator_V02.php`.

Path strings follow Classic ASP `config.asp` style (`CREATE_*_LOCATOR_PATH` with UNC). Production hostnames are redacted there; samples use placeholders.

Empty string path → that NLE writer is skipped (see `GenerateLocator_V02.partial-avid-only.json`).

## Not captured

- Exact Classic ASP caller source that builds the POST (not in this repo).
- Production UNC share names (masked as `********` in `Legacy/CONFIG/config.asp`).
