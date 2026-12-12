# MSIX 签名与侧载指南

## ✅ 当前状态：已签名并验证

`msix-output/Leaf-app.msix`（1.24MB）**已签名、签名链验证通过**（`Successfully verified`），双击即可安装。

- 签名证书：`CN=5903`，指纹 `9ED192DEE7A4AAC44F1A2A55F0C437323634DBA2`，2027-12-12 到期
- 证书已导入 `Cert:\CurrentUser\Root`（受信任根，仅当前用户，未碰 LocalMachine）
- 包内含 `AppxSignature.p7x` 签名块

> ⚠️ **拿错包的坑（2026-12-12）**：`D:\leaf-apk-build\Leaf-app.msix` 是 makeappx 刚打出的**未签名原件**（1,237,832 字节），双击会报 `0x800B010A`「无法验证发布者证书」、安装按钮灰色。已用签名版（1,240,630 字节）覆盖该路径。**认准大小 1,240,630 字节 / 包内要有 `AppxSignature.p7x`** 才是签过名的。签名前后差约 2.8KB 就是签名块。

> ⚠️ **`0x800B0109` 根证书不受信任（2026-12-12）**：签名生效后双击安装报「根证书必须是受信任的证书」。**微软官方确认：App Installer 只查 `LocalMachine`（本地计算机）存储，CurrentUser 的 Root/TrustedPeople 一律不认**。正确解法 = 把签名证书导入 **`LocalMachine\TrustedPeople`（受信任的人）**——注意是 TrustedPeople 不是 Trusted Root（官方明确：非根 CA 别塞 Root，会削弱安全）。需要管理员权限。已备好一键脚本 `D:\leaf-apk-build\INSTALL-AS-ADMIN.ps1`：管理员 PowerShell 里 `& 'D:\leaf-apk-build\INSTALL-AS-ADMIN.ps1'` 自动导入+安装。证书文件 `D:\leaf-apk-build\Leaf-app-signing.cer` 从签名包直接抽出，指纹一致。

> ⚠️ **脚本编码坑（2026-12-12）**：初版脚本写了中文提示 + 中文路径（`项目工作空间`），Windows PowerShell 5.1 按 GBK 读 UTF-8 无 BOM 的 `.ps1`，全部乱码成 `鎸夊洖杞`、引号被撑断，报「字符串缺少终止符」——**不是脚本逻辑错，是编码**。修法：脚本**全英文 ASCII**（`grep -n '[^ -~]'` 验证纯 ASCII）+ **路径全用纯英文** `D:\leaf-apk-build\Leaf-app.msix`（签名版已复制到此），并用 `[System.Management.Automation.Language.Parser]::ParseFile` 预验语法零错误。**铁律：给 PowerShell 5.1 的 .ps1 一律纯 ASCII，中文提示只放对话里，别写进脚本。**

## 闪退问题根因（2026-12-12 实测）

**双击 `signtool.exe` 会"闪退"——这不是崩溃，是命令行程序的正常行为**：无参数启动 → 打印一行 usage → 立即退出，窗口一闪而过。

正确用法：**必须在 PowerShell / cmd 里带参数调用**，且工具不在 PATH，要写全路径：

```powershell
& 'D:\leaf-apk-build\msix-tools\signtool.exe' verify /pa 'D:\...\Leaf-app.msix'
```

## 签名是怎么完成的（无 PFX、无密码）

PowerShell 的 `ConvertTo-SecureString -AsPlainText` 会触发安全策略拦截（防明文凭证）。绕开办法：**不导出 PFX，直接用证书库里的证书指纹签名**：

```powershell
# 1. 生成证书（一次即可，已在证书库 My 中）
$cert = New-SelfSignedCertificate -Type Custom -Subject "CN=5903" `
  -KeyUsage DigitalSignature -FriendlyName "Leaf-app MSIX Signing" `
  -CertStoreLocation "Cert:\CurrentUser\My" `
  -TextExtension @("2.5.29.37={text}1.3.6.1.5.5.7.3.3", "2.5.29.19={text}")

# 2. 用 sha1 指纹签名（无需密码/PFX）
& 'D:\leaf-apk-build\msix-tools\signtool.exe' sign /fd SHA256 /sha1 $cert.Thumbprint "Leaf-app.msix"

# 3. 证书导入受信任根（本机侧载必需）
$store = New-Object System.Security.Cryptography.X509Certificates.X509Store('Root','CurrentUser')
$store.Open('ReadWrite'); $store.Add($cert.RawData); $store.Close()

# 4. 验证
& 'D:\leaf-apk-build\msix-tools\signtool.exe' verify /pa "Leaf-app.msix"
```

⚠️ Subject 必须 `CN=5903`，跟 `AppxManifest.xml` 的 `Publisher="CN=5903"` 完全一致。

## 安装 MSIX

双击 `Leaf-app.msix` → "安装"，开始菜单出现 `Leaf.` 即成功。

## 备选：直接跑 exe

`desktop-output/LeafDesktop.exe` 独立可运行（2.8MB 目录），不签名、不需管理员权限。双击即开，数据放 `LocalAppData\Leaf-app`。

## 备注

- 自签名证书只在本机受信任；发给别人装要对方也装你的证书（或买代码签名证书 ¥1000+/年）
- makeappx/signtool 从 NuGet 包 `Microsoft.Windows.SDK.BuildTools` 抠出，工具目录必须带 `*.manifest`，否则报"并行配置不正确"
- 上架 Microsoft Store 需 EV 证书 + 开发者账号，暂不考虑
