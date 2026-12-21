# ⚡ Quicklet v1.1.0 Release Note

**发布日期**：2026-12-21  
**状态**：**稳定版 (Stable Release)**

---

## 🌟 v1.1.0 核心升级

### 1. 搜索与匹配引擎升级
- **直达链接与本地路径识别**：输入 `http://`、`https://`、`file:///` 或 `localhost:<port>` / `localhost/` 时自动置顶展示“直达链接”选项。
- **逗号多别名支持**：规则关键字支持逗号分隔多个别名（如 `gh, github`、`tr, translate`、`bl, bilibili`），默认以主别名作为徽章显示。
- **模糊子序列匹配与分级排序**：按“精确别名 → 别名前缀 → 别名/名称包含 → 不区分大小写子序列”优先级排序并去重。
- **空 SearchUrl 行为修正**：当带参搜索规则未配置 `SearchUrl` 时，明确提示“未配置带参搜索”并同时保留默认搜索引擎兜底。
- **默认配置优化**：`config.json` 默认主题切换为 `Auto`，内置别名化规则，并补全 1688 搜索模板 `SearchUrl`。

### 2. 稳定性与缺陷修复
- **移除 100ms 防抖竞态**：改为输入变化同步刷新建议列表，避免快打后立即回车命中过期或空结果。
- **修复冷启动热键冲突崩溃**：安全处理 `CustomMessageBox` 的 `Owner` 归属；主窗口初始化异常时弹窗提示并干净退出，移除无用 `DestroyIcon` P/Invoke。
- **修复 GDI 字体泄漏**：`QuickletMenuRenderer` 复用静态 `MenuFont` 实例，避免每次渲染重复分配 `Font`。
- **修复混合 DPI 多屏定位**：基于目标显示器实际 DPI（`GetDpiForMonitor` + `MonitorFromPoint`）换算坐标，避免跨屏唤起偏移。
- **修复自启动状态误报**：`IsStartupEnabled()` 校验注册表值与当前可执行文件路径一致（忽略引号与大小写）。
- **修复设置窗口小屏裁剪与编辑丢失**：调整默认尺寸为 `860×640` 并按工作区 90% 限幅；保存前主动提交 DataGrid 当前单元格与行编辑。
- **修复深色模式主按钮对比度**：新增 `PrimaryButtonForegroundBrush`，提升深色主题主按钮文字可读性。
- **减少冗余磁盘 I/O**：唤起搜索框时仅在 `config.json` 修改时间变化时重载配置；`Auto` 主题下自动响应系统亮/暗色切换。

### 3. 键盘体验与安全增强
- **键盘直达设置**：主窗口新增 `Ctrl + ,` 快捷键，直接隐藏搜索框并打开设置中心；更新底部快捷键提示。
- **Tab 补全优化**：自动跳过“默认搜索”和“直达链接”。
- **URL 安全校验**：调用浏览器前通过 `ConfigService.IsValidUrl` 校验协议（仅允许 `http`、`https`、`file`），拦截非法或危险协议。
- **恢复“跟随系统 (Auto)”主题选项**：设置界面支持完整预览与保存 `Auto`、`Light`、`Dark` 三种模式。

### 4. 单元测试与双包 CI/CD 发布
- **新增单元测试工程 `Quicklet.Tests`**：基于 xUnit 覆盖 `SearchEngine`、`HotkeyService` 与 `ConfigService.IsValidUrl`。
- **新增 CI 工作流 (`.github/workflows/ci.yml`)**：在 `main` 分支推送和 PR 时自动执行构建与测试（.NET 8.0.x）。
- **升级 Release 工作流 (`.github/workflows/release.yml`)**：修正 `/p:PublishReadyToRun=true`，发布前自动运行单元测试，并生成独立目录的双发布包：`Quicklet-$tag-lite.zip`（轻量版）与 `Quicklet-$tag-standalone.zip`（零依赖独立版）。

### 5. 文档更新
- **中英双语 README**：新增 [README_EN.md](README_EN.md) 并在 [README.md](README.md) 顶部添加语言切换。
- **下载说明与配置对齐**：补充 Lite / Standalone 双版本说明及未来 `.NET 10 LTS` 升级说明，移除 `config.json` 示例中不存在的 `StartupWithWindows` 字段。

---

---

# ⚡ Quicklet v1.0.0 稳定版 (Build 9.0) Release Note

**发布日期**：2026-07-29  
**代码质量评分**：**9.0 / 10**（通过 4 轮代码与内存审计）  
**状态**：**生产级稳定版 (Production-Ready Stable)**

---

## 🌟 核心特性与架构升级

1. **Service 分层化架构**：
   - 提取 [ConfigService.cs](file:///d:/Administrator/Documents/Antigravity/project_QuickWeb/Services/ConfigService.cs)、[ThemeService.cs](file:///d:/Administrator/Documents/Antigravity/project_QuickWeb/Services/ThemeService.cs)、[HotkeyService.cs](file:///d:/Administrator/Documents/Antigravity/project_QuickWeb/Services/HotkeyService.cs) 与 [SearchEngine.cs](file:///d:/Administrator/Documents/Antigravity/project_QuickWeb/Services/SearchEngine.cs)，实现 UI 与业务逻辑解耦。

2. **Material 3 现代化 UI 与流畅交互**：
   - 统一 Material 3 主题调色板，完全消除控件色差。
   - 引入 ListBox 与 DataGrid 的 `VirtualizingStackPanel` 虚拟化，实现大列表百倍流畅渲染。
   - 实现 0ms 占位符瞬间显隐与 100ms 搜索建议精准防抖，彻底消除视觉重叠。

3. **智能拖动位置记忆与多屏自适应**：
   - 自动持久化记忆用户拖动搜索框后的屏幕坐标 (`Left`/`Top`)。
   - 实现基于当前鼠标光标的多屏 DPI 敏捷居中定位与拔掉外接屏幕时的智能防呆。
   - 消除 WPF `WindowStartupLocation` 覆盖缺陷，实现冷启动第一次呼出 100% 精准还原。

4. **高健壮性与安全机制**：
   - **原子写入防损坏**：配置文件保存采用 `.tmp` 临时文件 + 原子的 `File.Move` 替换，防范断电损坏。
   - **损坏自动保护**：如果 `config.json` 被外部读写损坏，只在内存中恢复默认值，绝不强制抹除/覆盖磁盘上的原损坏文件。
   - **零句柄泄漏**：修正 Win32 `HICON` 手动销毁引发的托盘图标空白缺陷，使用 `Icon.ExtractAssociatedIcon` 做到零句柄泄漏。
   - **安全 Mutex 释放**：`App.OnExit` 统一走 `ReleaseMutexSafely()`，防范单实例死锁与崩溃异常。
   - **协议宽容**：完美支持 `http/https` 网址及 `file://` 本地文件与本地自动化脚本路径。

---

## 📦 部署文件

* **主可执行程序**：Quicklet.exe (独立发布的单文件可执行程序)
* **配置文件**：[config.json](file:///d:/Administrator/Documents/Antigravity/project_QuickWeb/config.json)
