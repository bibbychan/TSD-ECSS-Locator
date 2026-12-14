# Node.js Locator rewrite — implementation plan

Scope locked in [rewrite-scope.md](rewrite-scope.md): replace `_GenerateLocator_V02.php` only.

Required constants and sources: [v02-required-constants.md](v02-required-constants.md).  
Env template: [`.env.example`](../.env.example).

Fixtures ready under [`fixtures/`](../fixtures/README.md). Do **not** import from `Legacy/`; read examples for comparison only.

---

## Target stack

- Node.js 20+ (LTS)
- Native `http` or **Fastify** (preferred: schema validation for request body)
- No PHP; Windows-friendly path/`fs` for UNC shares
- Test: **Node test runner** (`node:test`) + golden-file asserts

## Proposed layout

```text
src/
  server.js              # HTTP listen, POST /_GenerateLocator_V02 (or /generate)
  config.js              # env: ECSS_API_HOSTS, PORT, FPS=25
  ecssClient.js          # POST JSON + host failover
  timecode.js            # TCToFrame, FrameToTC, addOneFrame
  generateLocator.js     # orchestration (mirror V02 control flow)
  writers/
    premiere.js          # UTF-16 CSV
    avid.js              # tab TXT
    davinci.js           # EDL
    sobey.js             # MARKPOINTS XML
  status.js              # JobID + *Status "0"|"1"
test/
  timecode.test.js
  writers.golden.test.js # compare to Legacy/LocatorOutputFileExample (read-only)
  generate.fixture.test.js # mock ECSS with fixtures/ecss/*
fixtures/                # already present
```

Route path should stay compatible with ASP `CREATE_LOCATOR_API` (either keep filename-style path or update ASP once).

---

## Module contracts

### `config.js`

| Env | Default | Notes |
|-----|---------|-------|
| `PORT` | `3000` | |
| `ECSS_API_HOSTS` | `http://172.30.208.243:50009/CTFAPI,http://172.30.208.244:50009/CTFAPI` | comma-separated, failover order |
| `FPS` | `25` | match V02 / PAL |

### `ecssClient.js`

- `ecssApiCall(apiName, data)` → parsed JSON or `null`/`false` on total failure
- Try hosts in order until non-empty body (same as PHP `ECSSAPICALL2.php`)
- POST `Content-Type: application/json;charset=utf-8`

### `generateLocator.js`

1. Parse body; treat missing/empty path as skip that writer
2. Ensure `{path}{SYSTEM}/` and `Creating/`
3. Call `GetDigitalFileInformation` then `GetMaterialCueSheet`
4. On ECSS failure → emit all enabled statuses `"1"` and stop
5. Build markers in order: E035 from `StartTimeCode` → per CuePoint In → SegmentEvents → Out
6. Write under `Creating\`, then `rename` to parent; status `"0"`/`"1"` per rename

### Writers (behaviour parity)

| Writer | Encoding / EOL | Labels |
|--------|----------------|--------|
| Premiere | UTF-16 (match PHP `iconv` UTF-8→UTF-16), `\n` | `E035`, `{Part}-I`/`-O`, raw `EventCode` |
| Avid | UTF-8/`\n`, color yellow=IO green=secondary | `e035`, `{part}-i`/`-o`, `eventCode` lower |
| DaVinci | `\r\n`, EDL + Resolve comment line | lower labels; out = in+1 frame |
| Sobey | pretty XML | MARKTYPE 16/32/64; `KEYFRAME=TCToFrame(tc,25)` |

Filename: `{DFN}_{yyyyMMddHHmmss}.{ext}` (injectable clock in tests).

---

## Golden-file strategy

1. **Unit:** `timecode` — known pairs (`00:04:50:00` → `7250` at 25fps); `addOneFrame` rollover (`00:05:39:24` → `00:05:40:00`).
2. **Writers:** feed reconstructed marker list from `fixtures/ecss/*_3000655617*` → compare **semantic** content to:
   - `Legacy/LocatorOutputFileExample/AVID/3000655617_20261209120428.txt`
   - same DFN under DAVINCI / PREMIERE / SOBEY  
   Ignore filename timestamp; normalize Premiere BOM if needed.
3. **Integration:** mock `ecssClient` with fixture JSON; write to temp dir; assert status JSON and file presence.

Note: Example files embed a fixed timestamp in DaVinci `TITLE` line — tests should pass expected suffix or strip TITLE before compare.

---

## Implementation order

1. `timecode.js` + tests  
2. Four writers + golden tests (mocked marker arrays)  
3. `ecssClient.js` (optional live smoke behind env flag)  
4. `generateLocator.js` + fixture integration test  
5. `server.js` + README run instructions  
6. Manual check: POST `fixtures/locator-request/GenerateLocator_V02.sample.json` against a local UNC/temp folder  

---

## Compatibility checklist

- [ ] Request field names unchanged  
- [ ] Response keys: `JobID`, `SobeyStatus`, `AvidStatus`, `DaVinciStatus`, `PremiereStatus` as strings `"0"`/`"1"`  
- [ ] Skip writer when path falsy  
- [ ] Failover host order  
- [ ] Marker order matches V02 (including SegmentEvents before Out even if TC is later)  
- [ ] No `require`/`import` from `Legacy/`  

---

## Deploy note

Point ASP `CREATE_LOCATOR_API` at the Node URL when ready. Keep path constants as today; Node only consumes them from the POST body.
