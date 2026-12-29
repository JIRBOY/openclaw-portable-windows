# OpenClaw Portable for Windows x64

[下载便携版 ZIP](https://github.com/JIRBOY/openclaw-portable-windows/releases/latest/download/OpenClaw-Win64.zip) · [版本与校验文件](https://github.com/JIRBOY/openclaw-portable-windows/releases/latest)

基于 [OpenClaw](https://github.com/openclaw/openclaw) 的非官方 Windows 便携封装。内含 OpenClaw 2026.12.23 和 Node.js 26.15.1。自制启动器未签名。请从 Releases 下载，GitHub 自动生成的 Source code 不含运行环境。

## 快速开始

完整解压到可写短路径，用普通用户权限运行。需要 Windows x64、.NET Framework 4.x 和浏览器。

1. 双击 **1-Setup.cmd** 配置本地网关、模型及凭据。跳过系统服务安装。
2. 双击 **2-Gateway.cmd** 启动本机回环网关，保持窗口打开。首次启动可能需数分钟，按 Ctrl+C 停止。
3. 双击 **3-Dashboard.cmd** 打开控制台。请勿分享带令牌的网址。

运行 **4-Check.cmd** 查看配置路径。退出后可复制整个目录。迁移时核对工作区绝对路径。data 可能含令牌、会话和个人文件，切勿公开。便携模式不提供沙箱，插件与浏览器仍可能使用本机资源。在线模型需自行配置账号，依赖外部工具的技能可能受限。

## 验证范围

构建机已验证命令行版本、包内配置路径、本机网关 healthz 和 readyz、控制台首页 HTTP 200 及 ZIP 完整性。未验证全新系统、跨机凭据迁移、真实模型对话及所有插件。

## 从源码构建

使用 Windows PowerShell、npm 和 .NET Framework C# 编译器。在仓库根目录执行以下命令，使用随仓库提供的依赖锁文件。Node.js 二进制来自官方发行目录。

~~~powershell
$ErrorActionPreference = 'Stop'
$base = 'https://nodejs.org/dist/v26.15.1'
Invoke-WebRequest "$base/win-x64/node.exe" -OutFile runtime/node.exe -UseBasicParsing
if ((Get-FileHash runtime/node.exe).Hash -ne 'B1ACE379282A421FDD144E7B4B6870BEC23DABA268F8919E3405B307D7C5500E') { throw 'Node hash mismatch' }
Invoke-WebRequest https://raw.githubusercontent.com/nodejs/node/v26.15.1/LICENSE -OutFile runtime/Node-LICENSE.txt -UseBasicParsing
Push-Location runtime
try {
  npm.cmd ci --ignore-scripts --no-audit --no-fund
  if ($LASTEXITCODE) { throw 'Dependency install failed' }
  Set-Location node_modules/openclaw
  ..\..\node.exe scripts/postinstall-bundled-plugins.mjs
  if ($LASTEXITCODE) { throw 'OpenClaw postinstall failed' }
} finally { Pop-Location }
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /platform:x64 /out:OpenClaw.exe Portable.cs
if ($LASTEXITCODE) { throw 'Compile failed' }
.\OpenClaw.exe --version
.\OpenClaw.exe config file
~~~

初版使用 npm install 生成锁文件。以上 npm ci 重建流程尚未在独立环境复测。打包仅选取 runtime、OpenClaw.exe、四个 cmd 和使用说明。第三方许可见运行包内各依赖目录和 runtime/Node-LICENSE.txt。
