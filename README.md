# ClipMaster

Windows 剪贴板管理器 — 记录历史，一键回贴。

## 特性

- **自动记录** — 复制文本/图片时自动保存历史
- **快速唤出** — `Ctrl + `` ` 弹出浮窗，点击即粘贴
- **搜索筛选** — 实时搜索历史记录，按类型过滤
- **收藏固定** — 常用内容收藏，不受清理影响
- **托盘常驻** — 后台运行，低资源占用（空闲 0% CPU）
- **多格式支持** — 文本、图片复制历史
- **Win7 兼容** — 支持 Windows 7 / 8 / 10 / 11

## 下载

从 [Releases](https://github.com/1029CY/ClipMaster/releases) 页面下载最新版本：

| 文件 | 说明 |
|------|------|
| `ClipMaster.zip` | 便携版，解压即用 |
| `ClipMaster-Setup.exe` | 安装版（需自行构建，见下方） |

## 使用

1. 下载 `ClipMaster.zip`，解压到任意目录
2. 双击 `ClipMaster.exe` 启动（托盘出现图标）
3. 正常复制内容 → 自动记录
4. 按 `Ctrl + `` ` 唤出历史浮窗
5. 点击条目 → 内容写入剪贴板 → `Ctrl+V` 粘贴

## 系统要求

- Windows 7 / 8 / 10 / 11
- .NET Framework 4.8（Win10+ 自带，Win7/8 需安装）

## 构建

```powershell
# 安装 .NET SDK 8.0
winget install Microsoft.DotNet.SDK.8

# 克隆
git clone https://github.com/1029CY/ClipMaster.git
cd ClipMaster

# 编译
dotnet build ClipMaster.sln -c Release

# 运行测试
dotnet test ClipMaster.Tests/ClipMaster.Tests.csproj
```

### 构建安装包

需安装 [Inno Setup](https://jrsoftware.org/isinfo.php)，然后：

```powershell
cd ClipMaster
& "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" installer.iss
```

## 技术栈

C# / WPF / .NET Framework 4.8 / SQLite / MVVM

## 许可

MIT License
