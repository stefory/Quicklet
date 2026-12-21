<div align="center">

中文 | [English](README_EN.md)

# ⚡ Quicklet

**比浏览器书签更快、比全能启动器更轻的 Windows 纯网页 / URL 极速路由器**

*不做插件市场，不做全家桶 — 只把「一键直达与带参搜索」做到极致*

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11-blue?logo=windows)](https://github.com/stefory/Quicklet)
[![Framework](https://img.shields.io/badge/Framework-.NET%208%20WPF-purple?logo=dotnet)](https://github.com/stefory/Quicklet)
[![Size](https://img.shields.io/badge/Exe%20Size-~200%20KB-success)](https://github.com/stefory/Quicklet)
[![License](https://img.shields.io/badge/License-MIT-green)](LICENSE)

</div>

---

<div align="center">

| 深色模式 (Dark Theme) | 浅色模式 (Light Theme) |
| :---: | :---: |
| <img src="docs/preview-dark.png" width="380" alt="Quicklet 深色模式" /> | <img src="docs/preview-light.png" width="380" alt="Quicklet 浅色模式" /> |

</div>

---

## 📥 下载 (Download)

前往 [Releases](https://github.com/stefory/Quicklet/releases) 页面下载最新双版本发布包：

| 版本 | 文件名 | 大小与依赖 | 适用场景 |
| :--- | :--- | :--- | :--- |
| **Lite 轻量版** | `Quicklet-v*-lite.zip` | **~200 KB**，需安装 [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) | 本机已安装 .NET 8 运行环境，追求极致小体积 |
| **Standalone 独立版** | `Quicklet-v*-standalone.zip` | 体积较大，**零依赖**、解压即用 | 便携使用，不想额外安装任何运行时 |

> **说明**：当前基于 `.NET 8.0` LTS（`net8.0-windows`）构建，未来计划平滑升级至 `.NET 10` LTS。

---

## 📖 为什么选择 Quicklet？ (Why Quicklet?)

在日常开发与办公中，我们每天需要几十次在浏览器中搜索或打开特定的网站（如 GitHub 仓库、Google 翻译、哔哩哔哩、YouTube 或公司内部系统）。

传统的习惯是：**切到浏览器 -> 新建标签页 -> 找到书签或手动输入网址 -> 输入搜索词 -> 回车**。这个过程不仅步骤繁琐，而且极易打断当前的专注工作流。

**Quicklet 的解决之道**：
去除一切繁杂干扰，让搜索回归极简与极速——**按下全局热键 `Alt + Q`，敲入关键字加搜索词，回车即刻直达！**

> **设计克制（Non-Goals）**：Quicklet 无意成为全能桌面启动器，**不会加入插件市场、剪贴板历史、计算器或本地文件全文索引**。如果你需要一站式全家桶，推荐使用 PowerToys Command Palette 或 Flow Launcher；如果你只想要一个 ~200 KB、零打扰的纯网页 / URL 极速入口，Quicklet 就是为此而生。

---

## 🚀 核心特点 (Key Features)

### 1. 📦 极致轻量 (Ultra-Lightweight)
* **超小体积**：Lite 轻量版单文件可执行程序仅 **~200 KB**（另提供零依赖 Standalone 独立版），无任何庞大的 Electron 或 WebView2 内存负担。
* **极低资源**：开机后台驻留几乎无感，纯净无广告、无多余后台服务。

### 2. ⚡ 秒级唤起与响应 (Instant & Keyboard-First)
* **随叫随到**：默认全局热键 `Alt + Q`（支持任意自定义组合键），在任何应用中按下瞬间唤起搜索框，按 `Esc` 0毫秒隐去。
* **键盘优先**：全流程无需鼠标，支持 `Tab` 键快速补全触发词，按方向键选择项目，回车直接执行，按 `Ctrl + ,` 直达设置窗口。
* **零延迟输入**：同步更新建议列表，快打 + 立即回车始终命中最新输入。

### 3. 🎯 效率翻倍：多模式智能匹配 (Smart Search Routing)
* **逗号多别名**：单条规则支持配置多个逗号分隔别名（如 `gh, github`、`tr, translate`、`bl, bilibili`），短码直达更顺手。
* **模糊子序列匹配**：按优先级智能排序——别名精确匹配 → 别名前缀 → 别名/名称包含 → 不区分大小写子序列匹配（如 `gg` 命中 `Google`、`bl` 命中 `bilibili`）。
* **网页直达 & 带参搜索**：输入 `gh` 按 Enter 直达 GitHub 首页；输入 `gh wpf` 直接在 GitHub 搜索 `wpf`；输入网址（`http://`、`https://`、`localhost:port` 或 `file:///`）可直接打开目标链接或本地文件。
* **默认搜索兜底**：未命中关键字时，自动使用配置的默认搜索引擎（支持 Google、Bilibili、GitHub、百度、必应等）。

### 4. ⚙️ 开箱即用 & 灵活配置 (Zero-Cost Configuration)
* **跟随系统主题 (Auto)**：内置浅色、深色与跟随系统（`Auto`）三种模式，自动适配 Windows 10/11 主题切换。
* **可视化配置管理**：内置轻量设置中心（`Ctrl + ,` 打开），直观修改热键、主题、开机自启动及搜索规则，保存后实时生效（无需重启软件）。

---

## 💡 常用高效使用场景 (Usage Examples)

只需按下全局热键 `Alt + Q` 唤起 Quicklet，即可通过简洁的触发词实现秒级检索与直达：

| 适用场景 | 输入示例 | 动作与效果 |
| :--- | :--- | :--- |
| **网站直达** | `gh` 或 `bl` | 仅输入别名或关键字按回车，瞬间在浏览器中打开站点首页 |
| **即时翻译** | `tr 效率` | 一秒唤起 Google 翻译查询 `效率` 对应译词 |
| **视频学习** | `bl 教程` | 直接在 B 站检索 `教程` 相关视频内容 |
| **电商采购** | `1688 供应商` | 直接打开 1688 检索 `供应商` 货源信息 |
| **代码搜索** | `gh wpf` | 直接打开 GitHub 搜索 `wpf` 相关开源项目 |
| **直达链接 / 本地文件** | `https://example.com` / `localhost:3000` / `file:///D:/tools/index.html` | 顶部显示“直达链接”，回车直接打开网页或本地 HTML 工具 |

> **⌨️ 快捷操作秘籍**：
> * `Alt + Q` ：全局随时唤起 / 隐藏搜索框
> * `Tab` ：一键快速补全当前匹配到的规则别名（自动跳过“默认搜索”和“直达链接”）
> * `↑` / `↓` ：在建议匹配列表中自由上下切换项
> * `Enter` ：执行打开选中的网页或搜索结果
> * `Ctrl + ,` ：隐藏主窗口并快速打开设置中心
> * `Esc` ：0 毫秒快速收起隐藏窗口

---

## 📦 配置文件说明 (`config.json`)

Quicklet 的配置文件存放在程序同级目录下的 `config.json` 中，格式简单直观：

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

> 开机自启动状态通过 Windows 注册表管理，无需在 `config.json` 中手动配置。

---

## 🚀 编译与构建 (Build & Publish)

### 开发环境要求
* Windows 10 / 11
* .NET 8.0 SDK

### 编译、测试与发布

```bash
# 克隆项目
git clone https://github.com/stefory/Quicklet.git
cd Quicklet

# 编译项目与运行单元测试
dotnet build -c Release Quicklet.csproj
dotnet test Quicklet.Tests/Quicklet.Tests.csproj -c Release

# 发布 Lite 轻量版（需 .NET 8 Desktop Runtime）
dotnet publish Quicklet.csproj -c Release -r win-x64 --self-contained false -o publish-lite /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true /p:PublishReadyToRun=true

# 发布 Standalone 独立版（零依赖）
dotnet publish Quicklet.csproj -c Release -r win-x64 --self-contained true -o publish-standalone /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true /p:PublishReadyToRun=true
```

---

## 📄 开源许可证 (License)

本项目基于 [MIT License](LICENSE) 开源，欢迎自由下载、使用或提交 PR！
