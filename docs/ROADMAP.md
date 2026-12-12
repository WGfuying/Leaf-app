# Leaf-app 路线图

> 佛系开发，想到啥加啥。这份清单是灵感停车场，不是 KPI。

## Phase A · Android APK demo

- [x] 便携 JDK + Android SDK 落地（纯英文路径 `D:\leaf-apk-build`，不污染系统/工作区）
- [x] Capacitor 9.2.0 初始化 Android 壳，注入 Leaf-main 完整资源（index.html / 图标 / manifest / sw / About 图）
- [ ] Gradle 构建 debug APK，验证包结构与离线加载
- [ ] APK 交付到工作区 `apk-output/`

### 踩坑记录（工程留痕）

1. **中文/空格路径**：工作区 `D:\WorkBuddy 项目工作空间\...` 里的 `.bat` 脚本会截断路径 → 工具链挪到纯英文 `D:\leaf-apk-build`
2. **Gradle 分发包下载超时**：`services.gradle.org` 10s 超时 → 腾讯镜像下载 + 手动放进 wrapper 缓存
3. **Java 版本**：Capacitor 9 要 Java 21，JDK 17 报「无效的源发行版：21」→ 换 JDK 21

## Phase B · Windows 桌面端调研

候选路径（按优先级）：

1. **MSIX** —— Windows 现代打包格式，轻量、干净卸载、可侧载
2. **UWP** —— 通用 Windows 平台，沙盒强，但 API 受限
3. **WebView2 宿主 + 薄壳** —— 系统自带 Edge 内核，包体极小，离线加载本地 index.html
4. **Tauri** —— Rust + WebView2，体积小，但需 Rust 工具链
5. **Electron** —— 最重，兜底方案

只做 Windows。Mac / Linux 不弄、不测、不装虚拟机。

## Phase C · Windows demo 落地

- [ ] 选定路径，落地可运行的 Windows demo
- [ ] 轻量化打包（MSIX 优先）
- [ ] 独立 Release 发布

## 铁律继承

来自 Web 主仓，原生线同样遵守：

1. 产品内**不接任何 AI 功能**
2. **零订阅、零内购**（Leaf PRO 一次性 5 元买断口径）
3. **离线可用、零外部服务依赖**
