# .NET Locator 重寫 — 實作計畫

範圍已鎖定於 [rewrite-scope.md](rewrite-scope.md)：只取代 `_GenerateLocator_V02.php`。

必需常數與來源：[v02-required-constants.md](v02-required-constants.md)。  
設定範本：[`.env.example`](../.env.example)、[`appsettings.Example.json`](../appsettings.Example.json)。

測試資料已備於 [`fixtures/`](../fixtures/README.md)。**禁止**從 `Legacy/` 引用程式碼；僅可唯讀比對範例。

本契約工作分支：`feat/postman-openapi-contract`。

> 原 `docs/nodejs-locator-rewrite-plan.md` 已改為本檔（技術棧改為 .NET 10 LTS／Linux）。

---

## 目標技術棧

- **.NET 10（LTS）**，部署於 **Linux**
- **ASP.NET Core Minimal APIs**（OpenAPI／schema 與 Postman 契約對齊）
- 不使用 PHP；寫檔使用 POSIX 路徑（見下方路徑對應）
- 單元／golden 測試：**xUnit**
- API 契約／手動測試：**Postman**，布局對齊 TSD-ECSS-Clapper（`postman/specs` + `collections` + `environments`）

---

## 路徑策略（Linux）

ASP 今日傳 Windows UNC（例如 `\\server\share\locator\`）。服務在 Linux 上：

1. 透過設定做 **UNC 前綴 → 本機掛載點** 對照（`PathMaps`／env），例如 `\\fileserver\locator\` → `/mnt/locator/`。
2. 若路徑已是 `/...`，直接使用。
3. 服務內正規化分隔符；子目錄仍為 `SOBEY`／`AVID`／`DAVINCI`／`PREMIERE`／`Creating`（對齊 V02）。
4. 部署需事先 **CIFS／NFS mount**；服務**不**內嵌 SMB 協定實作。

詳見 [prod-paths-status.md](prod-paths-status.md) 與 `appsettings.Example.json`。

---

## API 契約（Postman）

對齊同層 repo `TSD-ECSS-Clapper/postman` — **不要**複製 Clapper 的 `postman/skills/`。

| 路徑 | 用途 |
|------|------|
| [`postman/specs/locator/openapi.yaml`](../postman/specs/locator/openapi.yaml) | OpenAPI 3.1 — HTTP 契約單一真相 |
| [`postman/collections/Locator API/`](../postman/collections/Locator%20API/) | Collection + request + examples + afterResponse 斷言 |
| [`postman/environments/Local.environment.yaml`](../postman/environments/Local.environment.yaml) | `baseUrl`、樣本 `DFN`、`locatorPath` |
| [`postman/globals/workspace.globals.yaml`](../postman/globals/workspace.globals.yaml) | Workspace globals |

- Path：`POST /_GenerateLocator_V02`（相容 ASP `CREATE_LOCATOR_API`）
- Request：`DFN`、`JobID`、四個 `*LocatorPath` 欄位
- Response：`JobID` + 可選的 `SobeyStatus`／`AvidStatus`／`DaVinciStatus`／`PremiereStatus`，值為 `"0"`／`"1"`
- Minimal API 的 request／response 模型必須與此 OpenAPI 對齊；不要另維護一份分叉契約
- Local `baseUrl`：`http://localhost:8080`

---

## 建議目錄結構

```text
postman/
  specs/locator/openapi.yaml
  collections/Locator API/
  environments/Local.environment.yaml
  globals/workspace.globals.yaml

src/
  Tsd.Ecss.Locator/              # Web API
    Program.cs
    Endpoints/
    Services/                    # EcssClient, GenerateLocator, Timecode
    Writers/                     # Premiere, Avid, DaVinci, Sobey
    PathMapping/                 # UNC → Linux mount
  Tsd.Ecss.Locator.Tests/        # xUnit + golden fixtures

fixtures/                        # 已存在 — Postman 與測試共用
appsettings.Example.json
.env.example                     # 對照用；正式以 appsettings／環境變數為主
```

（舊計畫中的根目錄 `test/README.md` 改為指向 xUnit 測試專案。）

---

## 模組契約

### 設定（`appsettings`／環境變數）

| 鍵 | 預設／範例 | 說明 |
|----|------------|------|
| `ASPNETCORE_URLS` | `http://0.0.0.0:8080` | 對齊 Postman Local `baseUrl` |
| `EcssApiHosts` | `http://172.30.208.243:50009/CTFAPI,http://172.30.208.244:50009/CTFAPI` | 逗號分隔，failover 順序 |
| `Fps` | `25` | 對齊 V02／PAL |
| `PathMaps` | 見 `appsettings.Example.json` | UNC 前綴 → Linux 掛載點 |

### `EcssClient`

- `EcssApiCall(apiName, data)` → 解析後的 JSON；全部失敗則回傳失敗結果
- 依序嘗試 hosts，直到拿到非空 body（同 PHP `ECSSAPICALL2.php`）
- `HttpClient` POST，`Content-Type: application/json;charset=utf-8`

### `PathMapping`

- 輸入 ASP 傳入的路徑字串 → 輸出本機可寫 POSIX 路徑
- 最長前綴匹配；無對應且非絕對 Linux 路徑則視為錯誤／該 writer 失敗

### `GenerateLocator`

1. 解析 body；路徑缺漏或空字串則跳過該 writer
2. 經 PathMapping 後確保 `{path}{SYSTEM}/` 與 `Creating/` 存在
3. 呼叫 `GetDigitalFileInformation`，再呼叫 `GetMaterialCueSheet`
4. ECSS 失敗 → 已啟用系統的 status 一律 `"1"` 並結束
5. 依序組 marker：E035（`StartTimeCode`）→ 各 CuePoint In → SegmentEvents → Out
6. 先寫入 `Creating/`，再搬到上層；各系統 status `"0"`／`"1"` 依搬移結果

### Writers（行為對齊）

| Writer | 編碼／換行 | Labels |
|--------|------------|--------|
| Premiere | UTF-16（對齊 PHP `iconv` UTF-8→UTF-16），`\n` | `E035`、`{Part}-I`／`-O`、原始 `EventCode` |
| Avid | UTF-8／`\n`，IO=yellow、secondary=green | `e035`、`{part}-i`／`-o`、`eventCode` 小寫 |
| DaVinci | `\r\n`，EDL + Resolve 註解行 | labels 小寫；out = in+1 frame |
| Sobey | pretty XML | MARKTYPE 16／32／64；`KEYFRAME=TCToFrame(tc,25)` |

檔名：`{DFN}_{yyyyMMddHHmmss}.{ext}`（測試可注入時鐘）。

---

## Golden-file 策略

1. **單元：** Timecode — 已知對照（`00:04:50:00` → `7250`＠25fps）；`AddOneFrame` 進位（`00:05:39:24` → `00:05:40:00`）。
2. **Writers：** 用 `fixtures/ecss/*_3000655617*` 重建 marker 列表 → **語意**比對：
   - `Legacy/LocatorOutputFileExample/AVID/3000655617_20261209120428.txt`
   - 同 DFN 的 DAVINCI／PREMIERE／SOBEY  
   忽略檔名時間戳；必要時正規化 Premiere BOM。
3. **整合：** mock `EcssClient`；寫入暫存目錄；斷言 status JSON 與檔案存在。
4. **Postman：** 對運行中的服務（`baseUrl`）做契約／smoke；**不能**取代 golden-file 內容檢查。

注意：範例檔 DaVinci 的 `TITLE` 行含固定時間戳 — 測試應傳入預期 suffix，或比對前剝除 TITLE。

---

## 實作順序

1. [x] Postman OpenAPI + collection 骨架  
2. [x] `dotnet new web`（.NET 10）Minimal API；`POST /_GenerateLocator_V02`  
3. [x] Timecode + xUnit  
4. [x] 四個 Writers + golden 測試（`TestData/expected/`）  
5. [x] `EcssClient`（`HttpClient` failover）  
6. [x] `PathMapping` + `GenerateLocator` + 整合測試  
7. [x] CI：self-hosted Docker runner（`self-hosted, linux, x64, clean`）  
8. [ ] Linux 掛載實機驗證 + Postman Local smoke（部署環境）  

---

## 相容性檢查清單

- [x] Request 欄位名不變  
- [x] Response 鍵：`JobID`、`SobeyStatus`、`AvidStatus`、`DaVinciStatus`、`PremiereStatus` 為字串 `"0"`／`"1"`  
- [x] 路徑 falsy 時跳過對應 writer  
- [x] Failover host 順序正確  
- [x] Marker 順序對齊 V02（含 SegmentEvents 在 Out 之前，即使 TC 較晚）  
- [x] 不從 `Legacy/` 引用實作  
- [x] OpenAPI（Postman）↔ Minimal API 模型對齊  
- [ ] UNC→mount 對照在 Linux 部署環境驗證通過  

---

## 部署備註

就緒後將 ASP `CREATE_LOCATOR_API` 指到 .NET Locator URL。路徑常數仍可由 ASP 傳入 UNC；服務以 `PathMaps` 轉成 Linux 掛載點後寫檔。
