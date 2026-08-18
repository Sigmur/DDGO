# Tracking / External Connection Audit

**Date:** 2026-08-18
**Scope:** `DungeonDefendersGearOptimizer/` (Blazor WASM app), `DungeonDefendersOfflinePreprocessor/`, `ItemAttributeMiner/`, `docs/` (deployed output), all `wwwroot` JavaScript, and project dependencies.
**Audited at commit:** `96fdf70` (plus uncommitted working-tree changes)

---

## Verdict

**Clean.** No tracking, no telemetry, no analytics, no backdoor, and no undisclosed data exfiltration.

The app is offline-first as documented. The only data that ever leaves the browser is sent by an explicit, clearly-labeled user action.

---

## Every outbound connection in the app

| Destination | Trigger | What is sent |
|---|---|---|
| Same origin (`DunDefTemplates.dbz`) | Automatic, on load | Nothing — plain GET of a static asset |
| `fonts.googleapis.com` / `fonts.gstatic.com` | Automatic, on load | Standard Google Fonts request (Belanosima) |
| `dundefplanner.com/importHeroes.php` | **Button click only** | Hero name + 4 tower stats per hero |

That is the complete list. There is no other network egress from the web app.

### 1. Item database fetch (same-origin only)

The single `HttpClient` is registered in `Program.cs:17-20` with:

```csharp
BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
```

It is pinned to the app's own origin and therefore cannot structurally reach a third-party host. Its only two call sites both download the local item database:

- `Pages/Index.razor:5366` — `await TemplateDB.Load(Http, "DunDefTemplates.dbz");`
- `Pages/DbSearch.razor:179` — `await _db.Load(Http, "DunDefTemplates.dbz");`

`TemplateDatabase.Load` (`TemplateDatabase.cs:11-20`) does a `GetStreamAsync` on that relative path, gunzips it, and parses it. Nothing is uploaded.

### 2. Google Fonts

`wwwroot/index.html:25-27` — two `preconnect` hints and one stylesheet link for the Belanosima font. This is a normal font request. It is the only third-party resource loaded automatically, and it carries no application data.

### 3. DunDefPlanner hero export (explicit user action)

`wwwroot/index.html:227-243` defines `window.dundefPlanner.importHeroes`, which builds a hidden form, POSTs a single `payload` field to `https://dundefplanner.com/importHeroes.php`, and targets `_blank` so the optimizer stays loaded.

It fires from exactly one place: the export button at `Pages/Index.razor:1390`, wired to `ExportHeroesToDunDefPlanner` (`Pages/Index.razor:5889`).

The payload built at `Pages/Index.razor:5933-5940` contains only:

- `class_id`
- `name` (truncated to 80 chars)
- `tower_hp`, `tower_damage`, `tower_range`, `tower_rate`

No items, no save-file bytes, no account identifiers, no machine or browser identifiers. It does not run on load, on file drop, or on any timer.

---

## What was checked and ruled out

**Analytics and telemetry — none present.**
Searched the app source, all JavaScript, and both HTML entry points for: `gtag`, `google-analytics`, `googletagmanager`, `analytics`, `plausible`, `matomo`, `segment.io`, `sentry`, `posthog`, `mixpanel`, `clarity.ms`, `hotjar`, `telemetry`, `beacon`, `navigator.sendBeacon`. Zero hits.

**Network primitives in JavaScript — none.**
No `fetch(`, `XMLHttpRequest`, `WebSocket`, `axios`, or `$.ajax` anywhere in `wwwroot/*.js`. The only network-adjacent JS is `new Image()` at `wwwroot/atlasIconsCached.js:22-23`, which loads the local sprite-atlas PNG.

**Dynamic code execution — none.**
No `eval(`, `new Function(`, `document.write`, dynamic `import()`, or programmatically injected `<script>` elements.

**Service worker — none.** No `serviceWorker` registration in either `wwwroot/index.html` or `docs/index.html`, and no service-worker file in the deployed output.

**Cookies — none.** No `document.cookie` access anywhere.

**Dependencies — clean.**
`DDUP.csproj` references only two Microsoft first-party packages:

- `Microsoft.AspNetCore.Components.WebAssembly` 8.0.16
- `Microsoft.AspNetCore.Components.WebAssembly.DevServer` 8.0.16 (`PrivateAssets="all"`)

`NuGet.config` clears all sources and adds only `https://api.nuget.org/v3/index.json`. No custom or private feed.

**Deployed output matches source.**
Diffed `docs/` against `DungeonDefendersGearOptimizer/wwwroot/`:

- `index.html` — differs only in `<base href>` (`/` vs `/DDGO/`), which is the GitHub Pages subpath.
- `atlasIconsCached.js`, `ddgoData.js`, `download.js`, `splitter.js` — byte-identical.
- `dropzone.js`, `gridVirtualizer.js` — differ only because the working tree holds newer uncommitted versions; the deltas are the pending-file-commit fix and the zoom-aware virtualizer rewrite. No injected code.

**Risky .NET APIs — all benign.**

- `Marshal.*` in `ExportedTemplateDatabase.cs` is binary struct deserialization for the item table. Not a code-execution path.
- `Process.Start` appears only in the offline tools — `DungeonDefendersOfflinePreprocessor/MainWindow.xaml.cs:179` and `:239`, and `ItemAttributeMiner/Program.cs:477` (launching a local `decompress.exe` on a hardcoded path). Neither tool is part of the web app or reachable by users of the site.
- No `Assembly.Load`, `Activator.CreateInstance`, `BinaryFormatter`, or `DllImport` in the web app.
- No `WebClient`, `WebRequest`, `Socket`, `TcpClient`, `UdpClient`, or `SmtpClient` in either desktop tool.

---

## Local data handling

`wwwroot/ddgoData.js` (the portable data bundle feature) reads every `ddgo.*` localStorage key plus the cached `DunDefHeroes.dun` bytes from IndexedDB and packages them into one JSON object.

This bundle is **written to a local file only**. `ddgoData.js:82-100` serializes it, wraps it in a `Blob`, creates an object URL, clicks a synthetic `<a download>`, and revokes the URL. There is no upload path — no `fetch`, no form POST, no beacon. `wwwroot/download.js` follows the same local-download pattern for CSV/text exports.

The inline script at the top of `wwwroot/index.html:4-16` reads `ddgo.uiState.v1` from localStorage to apply the saved theme before first paint. Read-only, local, no transmission.

---

## Note: inert commented-out code

`Ratings.cs:284` declares an unused field:

```csharp
private static readonly HttpClient _http = new HttpClient();
```

It is followed by roughly 80 lines of commented-out `AsyncShiroPriceAPICall`, which would have serialized `ValuableItemList` and sent it to `https://est.overflow.fun/estimate?mass=...` to fetch community price estimates.

**Status: dead code.** The field has no live callers, and every line of the method is commented out. This is inherited from upstream (the original price-estimate API integration), not something added by this fork. It transmits nothing in its current state.

Recorded here for transparency, since it is the only code in the repository that would send item data anywhere if it were ever uncommented. Left in place intentionally.
