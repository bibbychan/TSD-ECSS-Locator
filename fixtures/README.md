# Fixtures

Captured / reconstructed inputs for the .NET Locator rewrite and golden-file tests.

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

| File | Notes |
|------|--------|
| `GenerateLocator_V02.sample.json` | Placeholder UNC `\\server\share\locator\` |
| `GenerateLocator_V02.partial-avid-only.json` | Empty paths skip writers |
| `GenerateLocator_V02.from-config-asp.reconstructed.json` | Reconstructed from V02 field names + V02 comment UNC (`\\172.16.4.244\prod_share\test\Locator\`) |
| `ASP_POST_PROVENANCE.md` | Why there is no live ASP capture yet; how to replace |

Empty string path → that NLE writer is skipped.

Constant / path mapping: [`docs/v02-required-constants.md`](../docs/v02-required-constants.md).  
Env template (known ECSS hosts + masked `CREATE_*` slots): [`.env.example`](../.env.example).  
OpenAPI / Postman contract: [`postman/specs/locator/openapi.yaml`](../postman/specs/locator/openapi.yaml).  
Rewrite plan: [`docs/dotnet-locator-rewrite-plan.md`](../docs/dotnet-locator-rewrite-plan.md).  
Path maps (UNC→Linux): [`appsettings.Example.json`](../appsettings.Example.json).

## Not captured (live)

- Classic ASP caller source that builds the POST (not in this repo).
- Production UNC / `CREATE_LOCATOR_API` hostnames (still `********` in `Legacy/CONFIG/config.asp`).
