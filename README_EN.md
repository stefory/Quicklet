<div align="center">

[中文](README.md) | English

# ⚡ Quicklet

**A ~200 KB keyboard-first web bangs & URL router for Windows**

*Faster than browser bookmarks, 100x lighter than all-in-one launchers — zero plugins, zero bloat.*

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11-blue?logo=windows)](https://github.com/stefory/Quicklet)
[![Framework](https://img.shields.io/badge/Framework-.NET%208%20WPF-purple?logo=dotnet)](https://github.com/stefory/Quicklet)
[![Size](https://img.shields.io/badge/Exe%20Size-~200%20KB-success)](https://github.com/stefory/Quicklet)
[![License](https://img.shields.io/badge/License-MIT-green)](LICENSE)

</div>

---

<div align="center">

| Dark Theme | Light Theme |
| :---: | :---: |
| <img src="docs/preview-dark.png" width="380" alt="Quicklet Dark Theme" /> | <img src="docs/preview-light.png" width="380" alt="Quicklet Light Theme" /> |

</div>

---

## 📥 Download

Grab the latest release package from the [Releases](https://github.com/stefory/Quicklet/releases) page:

| Package | File | Size & Requirements | Best For |
| :--- | :--- | :--- | :--- |
| **Lite** | `Quicklet-v*-lite.zip` | **~200 KB**, requires [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) | Machines that already have .NET 8 installed |
| **Standalone** | `Quicklet-v*-standalone.zip` | Larger, **zero dependencies** | Portable use without installing any runtime |

> **Note**: Quicklet currently targets `.NET 8.0` LTS (`net8.0-windows`), with a planned upgrade to `.NET 10` LTS in a future release.

---

## 📖 Why Quicklet?

Every day we switch to the browser, open a new tab, dig through bookmarks, type a URL, and enter a query dozens of times — breaking focus each time.

**Quicklet simplifies it to a single flow**: press **`Alt + Q`**, type an alias plus your query, and press **Enter**.

> **By Design (Non-Goals)**: Quicklet is intentionally **not** an all-in-one launcher — no plugin marketplace, no clipboard manager, no calculator, no local file indexing. If you want a Swiss-army launcher, use PowerToys or Flow Launcher. If you just want a ~200 KB, zero-bloat web bangs & URL router, Quicklet is built for you.

---

## 🚀 Key Features

### 1. 📦 Ultra-Lightweight
* **Tiny footprint**: The Lite single-file executable is **~200 KB** (a zero-dependency Standalone build is also provided), with no Electron or WebView2 overhead.
* **Minimal resource usage**: Quietly stays in the system tray with no ads or extra background services.

### 2. ⚡ Instant & Keyboard-First
* **Always ready**: Global hotkey `Alt + Q` (customizable) summons the launcher from anywhere; `Esc` hides it instantly.
* **Keyboard-first workflow**: Autocomplete aliases with `Tab`, navigate with arrow keys, launch with `Enter`, and open Settings with `Ctrl + ,`.
* **No debounce race**: Suggestions update synchronously on every keystroke so fast typing followed by immediate `Enter` always runs the latest match.

### 3. 🎯 Smart Search Routing
* **Comma-separated aliases**: Assign multiple aliases per rule (e.g., `gh, github`, `tr, translate`, `bl, bilibili`).
* **Fuzzy subsequence matching**: Results are ranked by exact alias → alias prefix → alias/name substring → case-insensitive subsequence (e.g., `gg` matches `Google`, `bl` matches `bilibili`).
* **Direct Jump, Parametric Search & URLs**: Type `gh` to open GitHub, `gh wpf` to search GitHub for `wpf`, or paste any `http://`, `https://`, `localhost:port`, or `file:///` link to open it directly.
* **Default search fallback**: Any non-keyword input falls back to your configured default search engine.

### 4. ⚙️ Flexible Configuration
* **Auto theme**: Supports `Auto` (follows Windows 10/11 system theme), `Light`, and `Dark` modes.
* **Built-in Settings UI**: Press `Ctrl + ,` to manage hotkeys, theme, startup registration, and search rules with live reload — no restart required.

---

## 💡 Usage Examples

| Use Case | Input Example | Action |
| :--- | :--- | :--- |
| **Direct jump** | `gh` or `bl` | Opens the site's homepage immediately |
| **Quick translate** | `tr efficiency` | Opens Google Translate for `efficiency` |
| **Video search** | `bl tutorial` | Searches Bilibili for `tutorial` |
| **Product search** | `1688 supplier` | Searches 1688 for `supplier` |
| **Code search** | `gh wpf` | Searches GitHub for `wpf` |
| **Direct URL / local file** | `https://example.com` / `localhost:3000` / `file:///D:/tools/index.html` | Opens the URL or local file directly |

> **⌨️ Shortcuts**:
> * `Alt + Q`: Toggle Quicklet from anywhere
> * `Tab`: Autocomplete the selected rule alias (skips default search and direct links)
> * `↑` / `↓`: Move through suggestions
> * `Enter`: Open the selected link or search result
> * `Ctrl + ,`: Hide launcher and open Settings
> * `Esc`: Hide launcher immediately

---

## 📦 Configuration (`config.json`)

Quicklet reads `config.json` from the same folder as the executable:

```json
{
  "DefaultSearchUrl": "https://www.google.com/search?q={query}",
  "Hotkey": "Alt+Q",
  "Theme": "Auto",
  "Keywords": [
    {
      "Keyword": "google",
      "Name": "Google",
      "Url": "https://www.google.com",
      "SearchUrl": "https://www.google.com/search?q={query}"
    },
    {
      "Keyword": "tr, translate",
      "Name": "Google 翻译",
      "Url": "https://translate.google.com",
      "SearchUrl": "https://translate.google.com/?sl=auto&tl=zh-CN&text={query}"
    },
    {
      "Keyword": "gh, github",
      "Name": "GitHub",
      "Url": "https://github.com",
      "SearchUrl": "https://github.com/search?q={query}"
    },
    {
      "Keyword": "bl, bilibili",
      "Name": "哔哩哔哩",
      "Url": "https://www.bilibili.com",
      "SearchUrl": "https://search.bilibili.com/all?keyword={query}"
    }
  ]
}
```

> Launch-at-startup is stored in the Windows registry rather than in `config.json`.

---

## 🚀 Build & Publish

### Prerequisites
* Windows 10 / 11
* .NET 8.0 SDK

### Build, Test & Publish

```bash
# Clone the repository
git clone https://github.com/stefory/Quicklet.git
cd Quicklet

# Build and run unit tests
dotnet build -c Release Quicklet.csproj
dotnet test Quicklet.Tests/Quicklet.Tests.csproj -c Release

# Publish Lite (requires .NET 8 Desktop Runtime)
dotnet publish Quicklet.csproj -c Release -r win-x64 --self-contained false -o publish-lite /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true /p:PublishReadyToRun=true

# Publish Standalone (zero dependencies)
dotnet publish Quicklet.csproj -c Release -r win-x64 --self-contained true -o publish-standalone /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true /p:PublishReadyToRun=true
```

---

## 📄 License

Licensed under the [MIT License](LICENSE). Contributions and PRs are welcome!
