# 測試說明

單元／golden-file 測試由 **xUnit** 專案承載：

```bash
dotnet test TSD-ECSS-Locator.slnx -c Release
```

專案路徑：`src/Tsd.Ecss.Locator.Tests/`

- `TimecodeTests` / `PathMapperTests` / `WriterGoldenTests` / `GenerateLocatorTests`
- 預期輸出：`TestData/expected/`（committed；**不**依賴 `Legacy/`）
- ECSS fixtures：repo `fixtures/ecss/`（測試專案會複製到輸出目錄）

API 契約／smoke：`postman/`（Clapper 式布局）。
