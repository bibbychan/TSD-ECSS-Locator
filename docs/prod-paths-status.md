# Production / UAT path fill status

## Available without ops (committed)

| Item | Value / location |
|------|------------------|
| ECSS primary | `http://172.30.208.243:50009/CTFAPI` — `ECSSAPICALL2.php` / `.env.example` |
| ECSS failover | `http://172.30.208.244:50009/CTFAPI` — same |
| Dev/test UNC hint | `\\172.16.4.244\prod_share\test\Locator\` — commented in `_GenerateLocator_V02.php` |
| Masked `CREATE_*` shape | `Legacy/CONFIG/config.asp` (`********`) |
| Env slots to fill | `.env.example` → `CREATE_LOCATOR_API`, `CREATE_*_LOCATOR_PATH` |

## Still need from ops / unredacted config

| Variable | Purpose |
|----------|---------|
| `CREATE_LOCATOR_API` | Full URL ASP posts to (host + `/LOCATORAPI/_GenerateLocator_V02.php`) |
| `CREATE_AVID_LOCATOR_PATH` | Wire UNC for Avid root |
| `CREATE_SOBEY_LOCATOR_PATH` | Wire UNC for Sobey root |
| `CREATE_PREMIERE_LOCATOR_PATH` | Wire UNC for Premiere root |
| `CREATE_DAVINCI_LOCATOR_PATH` | Wire UNC for DaVinci root |

Do **not** commit real production hostnames if policy forbids; keep them in a private `.env` only.

When values arrive: paste into local `.env`, optionally add a redacted note here with date/source.
