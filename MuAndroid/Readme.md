# MuAndroid

MuOnline 客户端的 Android 平台项目。

## 环境要求

- .NET 10 SDK
- 已安装 API-36 平台的 Android SDK
- 已配置 Android SDK 路径（Windows 上通常为 `C:\Users\<username>\AppData\Local\Android\Sdk`）

## 构建

### 安装 Android 依赖

首次配置需要安装 Android SDK API-36 平台：

```bash
dotnet build -t:InstallAndroidDependencies -f net10.0-android "-p:AndroidSdkDirectory=C:\Users\<username>\AppData\Local\Android\Sdk"
```

### 构建 Release 版本

```bash
dotnet build MuAndroid.csproj -c Release -f net10.0-android "-p:AndroidSdkDirectory=C:\Users\<username>\AppData\Local\Android\Sdk" -p:AcceptAndroidSdkLicenses=true
```

### 发布 APK

```bash
dotnet publish MuAndroid.csproj -c Release -f net10.0-android "-p:AndroidSdkDirectory=C:\Users\<username>\AppData\Local\Android\Sdk" -p:AcceptAndroidSdkLicenses=true
```

## 配置

- **目标框架**：`net10.0-android`
- **TargetPlatformVersion**：`36.0`（编译期 SDK 级别）
- **targetSdkVersion**：`35`（`AndroidManifest.xml` 中的运行时目标）
- **SupportedOSPlatformVersion**：`23`（最低 Android 6.0）

## CI/CD

项目会在 GitHub Actions 中自动安装 Android SDK API-36 平台并构建。

完整 CI 配置见 `.github/workflows/build.yml`。
