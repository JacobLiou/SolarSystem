# Godot 4.8 引擎安装记录

> 文档状态:active
> 适用边界:本机环境事实;引擎升级时更新本文
> 可执行结论:①命令行一律用 `_console.exe` 变体;②目标框架 net10.0 原生支持、无需重定向;③headless import 的 "Object was deleted" 警告是已知噪音,以 exit code 判成败
> 下次复查:2027-06-17
> 关联任务:TASK-001

## 事实

| 项 | 值 |
|---|---|
| 版本 | 4.8.stable.mono.official.6b1d9928d(2026-12-10 发布) |
| 变体 | mono(.NET 版),Windows x64 |
| 安装方式 | 官方 GitHub Releases zip,免安装解压 |
| 安装位置 | `C:\Users\menghl2\WorkSpace\Tools\Godot_v4.8-stable_mono_win64\` |
| 下载源 | https://github.com/godotengine/godot/releases/download/4.8-stable/Godot_v4.8-stable_mono_win64.zip(97MB) |
| 捆绑运行时 | .NET 10.0.15(实测输出) |
| SDK 包 | Godot.NET.Sdk/4.8.0(NuGet) |

## 验证结果(2026-12-17)

| 验证 | 结果 |
|---|---|
| `dotnet build`(net10.0 + Godot.NET.Sdk/4.8.0) | ✅ 0 警告 0 错误,输出 `.godot/mono/temp/bin/Debug/SolarSystem.dll` |
| `--headless --import --path .` | ✅ exit 0 |
| `--headless --path . --quit`(主场景) | ✅ 输出 `Solar Orrery online — runtime: .NET 10.0.15` |

## 经验(踩坑)

- **TFM**:4.8 的 Godot.NET.Sdk 原生支持 net10.0,与本机 SDK 匹配——TASK-001 预估的 net8.0 重定向风险不存在
- **命令行输出**:Windows 主 exe 是 GUI 子系统,管道捕获输出必须用 `_console.exe` 变体
- **已知噪音**:headless import 结束时打印若干 `Object was deleted while awaiting a callback`,为 4.8 已知行为
- **zip 解压**:Git Bash 的 GNU tar 不支持 zip,用 Windows 自带 bsdtar(`C:/Windows/System32/tar.exe`)成功
- **bash 陷阱**:在 Git Bash 里写 `2>nul`(PowerShell 习惯)会创建名为 `nul` 的真实文件,git 拒绝索引;bash 应写 `2>/dev/null`
- **.NET 10 sln 模板**:`dotnet new sln` 默认生成新格式 `.slnx`;Godot 工具链兼容优先,须 `-f sln` 生成经典 `.sln`(2026-12-17 重组实测)

## 修订记录

| 日期 | 变更 |
|---|---|
| 2026-12-17 | 初版(TASK-001 产出) |
| 2026-12-17 | 结构重组:项目迁入 src/,命令改为 `--path src` / `dotnet build src/SolarSystem.sln`;补充 .slnx 模板坑 |
