# Windows 桌面端可行性调研

> Leaf. 是纯前端单文件 index.html（212KB）+ IndexedDB + PWA。要做的是**真·本地可执行程序**，不是 PWA 快捷方式。
> 只做 Windows，Mac / Linux 不弄、不测、不装虚拟机。

## 候选路径对比

| 方案 | 包体 | 工具链 | 离线 | 优点 | 短板 |
|---|---|---|---|---|---|
| **WebView2 薄壳 + MSIX** | ~5MB（不含运行时） | .NET SDK / VS Build Tools | ✅ | 系统自带 Edge 内核、包体极小、MSIX 现代安装体验 | 依赖系统 WebView2 Runtime（Win10 2004+ 预装） |
| **UWP (WebView / WebView2)** | ~10MB | VS + Windows SDK | ✅ | 沙盒安全、Store 分发友好 | API 受限、UWP WebView 是 Edge Legacy 内核（已淘汰），WebView2 在 UWP 有坑 |
| **Tauri v2** | ~10MB | Rust + WebView2 | ✅ | 体积小、原生能力强、社区活跃 | 需 Rust 工具链，学习/构建成本高 |
| **Electron** | ~80MB+ | Node + electron-builder | ✅ | 最成熟、跨平台省心 | 太重，违背"轻量化" |
| **MSIX 打包 PWA** | 小 | PWABuilder | ⚠️ | 现成方案 | 用户明确说**不是 PWA**，排除 |

## 初步结论

**首选：WebView2 薄壳 + MSIX 打包**

理由：

1. **轻量化**：包体只有薄壳（几 MB），渲染引擎复用系统 WebView2（Edge 内核，Win10/11 基本都有）
2. **真本地**：`.exe` 可执行，离线加载本地 `index.html`，不是浏览器快捷方式
3. **MSIX 现代体验**：干净安装/卸载、自动更新友好、可侧载（自签名证书即可，无需 Store）
4. **工具链可得**：.NET SDK 或 msbuild + Windows SDK，比 UWP 的 VS 全家桶轻

**UWP 作为备选**：如果 WebView2 薄壳遇到问题（比如打包签名太麻烦），再退到 UWP + WebView2。

**Tauri 备选**：如果 .NET 路线走不通，Tauri v2 是体积与原生能力的最佳平衡，但要装 Rust。

**Electron 兜底**：只在所有轻量方案都失败时考虑，太重。

## 本机工具链实测（2026-12-12）

- [x] **.NET SDK 10.0.404** ✅ 已装（`C:\Program Files\dotnet\sdk`）—— C# 薄壳可直接编译
- [x] **WebView2 Runtime 158.0.4370.61** ✅ 已装（`C:\Program Files (x86)\Microsoft\EdgeWebView\Application`）—— 内核现成
- [x] **Visual Studio 全家桶** ❌ 没装 —— 但不一定要（可用 `dotnet` CLI + 手动 csproj）
- [ ] **MSIX 打包工具**（`makeappx.exe` / `signtool.exe`）❌ 标准路径没找到 —— 可能要补装 Windows SDK，或用 NuGet 里的 MSIX 打包库
- [ ] 自签名证书能否用于侧载安装 —— 待验证

**结论更新**：WebView2 薄壳 + .NET 路线确认可行（SDK 和运行时都在）。MSIX 打包工具是唯一缺口，落地时优先尝试便携方案（`dotnet publish` + MSIX Packaging Tool 或 NuGet MSIX 库），装 Windows SDK 是兜底。

## 佛系备注

调研归调研，落地时想到啥加啥。哪条路先跑通就先发哪条，不纠结最优解。
