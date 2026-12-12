# MSIX 签名与侧载指南

MSIX 包已生成（`Leaf-app-unsigned.msix`，1.24MB），**未签名**——签名需要系统级信任变更，由用户本人操作。

## 为什么必须签名

Windows 要求所有 MSIX 包在安装前验证数字签名。未签名的包双击会报"包签名无效"，无法侧载。

## 签名步骤（你本机操作）

### 1. 生成自签名证书

PowerShell（管理员或普通用户均可）：

```powershell
$cert = New-SelfSignedCertificate -Type Custom `
  -Subject "CN=5903" `
  -KeyUsage DigitalSignature `
  -FriendlyName "Leaf-app MSIX Signing" `
  -CertStoreLocation "Cert:\CurrentUser\My" `
  -TextExtension @("2.5.29.37={text}1.3.6.1.5.5.7.3.3", "2.5.29.19={text}")

# 导出 PFX（密码自己定，记住它）
$pwd = Read-Host "输入证书密码" -AsSecureString
Export-PfxCertificate -Cert $cert -FilePath "Leaf-app-cert.pfx" -Password $pwd
```

⚠️ **Subject 必须是 `CN=5903`**，跟 `AppxManifest.xml` 里的 `Publisher="CN=5903"` 完全一致，否则签名后安装报Publisher不匹配。

### 2. 签名 MSIX

用 NuGet 包里的 signtool（`D:\leaf-apk-build\msix-tools\signtool.exe`）：

```powershell
signtool sign /fd SHA256 /a /f "Leaf-app-cert.pfx" /p "你的密码" "Leaf-app-unsigned.msix"
```

### 3. 把证书装进"受信任的根证书颁发机构"

1. 双击导出的 `.pfx` → 证书导入向导
2. 存储位置选 **"本地计算机"**（需管理员）或"当前用户"
3. 证书存储选 **"受信任的根证书颁发机构"**（手动选路径，别用自动）
4. 完成导入

### 4. 安装 MSIX

双击签名后的 `.msix` → "安装"。开始菜单出现 `Leaf.` 即成功。

## 备选：不装证书，直接跑 exe

`desktop-output/LeafDesktop.exe` 是可独立运行的（2.8MB 目录），不需要 MSIX、不需要签名、不需要管理员权限。双击即开，数据放 `LocalAppData\Leaf-app`。

## 备注

- 自签名证书只在**本机**受信任；发给别人装需要对方也装你的证书
- 要把应用分发给别人，正规做法是买代码签名证书（约 ¥1000+/年）——佛系开发先别花这个钱
- 想上架 Microsoft Store 则需要 EV 证书 + 开发者账号，更折腾，暂不考虑
