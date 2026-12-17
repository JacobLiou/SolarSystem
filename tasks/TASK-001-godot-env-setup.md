# TASK-001: Godot 引擎安装与项目骨架初始化

> 状态:done
> 目标:仓库具备可构建、可运行的 Godot 4 C# 空项目骨架
> 关联 ADR:[ADR-001](../decisions/ADR-001-godot-csharp-tech-stack.md)、[ADR-003](../decisions/ADR-003-ship-nav-console-style.md)

## 背景

设计已冻结,实现未开始。本机已有 .NET 10 SDK 与 VS2022,无 Godot 引擎。
本任务是全部实现工作的前置条件。

## 验收标准(全部勾选才算 done)

- [x] 安装 Godot 4.x .NET 版 → **4.8-stable mono**,记录见 [knowledge/technology/engine-install.md](../knowledge/technology/engine-install.md)
- [x] 仓库根存在 `project.godot` 与 `SolarSystem.csproj`;目标框架 **net10.0**(4.8 的 SDK 原生支持,预估的 net8.0 重定向不需要)
- [x] `dotnet build` 0 error 0 warning
- [x] 主场景可运行:`--headless --path . --quit` 输出 `Solar Orrery online — runtime: .NET 10.0.15`
- [x] 按实际结果更新 AGENTS.md 第 5 节命令表与 README「快速开始」
- [x] 裁决 Intension §六未决问题 #1(科幻细分流派)→ **飞船导航台**,ADR-003

## 实现笔记

- 骨架:`project.godot`(Forward+ 渲染器)+ `scenes/main/main.tscn` + `scripts/Main.cs`(_Ready 打印运行时自证)+ `icon.svg`(太阳+轨道主题)+ `SolarSystem.csproj`(Godot.NET.Sdk/4.8.0,net10.0)
- 引擎与仓库分离:引擎在 `WorkSpace\Tools\`(97MB 免安装解压),仓库不含引擎二进制——轻量原则
- 证据链:程序集输出 `.godot/mono/temp/bin/Debug/SolarSystem.dll`;headless 运行输出 `.NET 10.0.15`;完整记录见 [engine-install.md](../knowledge/technology/engine-install.md)
- 过程经验(含 bash `nul` 陷阱、zip 解压方案)已沉淀到 knowledge/technology/

## 修订记录

| 日期 | 变更 |
|---|---|
| 2026-12-17 | 建卡 |
| 2026-12-17 | 完成:全部验收标准达成,证据见实现笔记 |
| 2026-12-17 | 修订:结构重组——Godot 项目整体迁入 src/、新增 tests/(用户裁决根目录清洁化);当时验收基于仓库根结构,现状以 src/ 为准 |
