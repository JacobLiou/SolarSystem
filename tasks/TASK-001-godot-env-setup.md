# TASK-001: Godot 引擎安装与项目骨架初始化

> 状态:open
> 目标:仓库具备可构建、可运行的 Godot 4 C# 空项目骨架
> 关联 ADR:[ADR-001](../decisions/ADR-001-godot-csharp-tech-stack.md)

## 背景

设计已冻结,实现未开始。本机已有 .NET 10 SDK 与 VS2022,无 Godot 引擎。
本任务是全部实现工作的前置条件。

## 验收标准(全部勾选才算 done)

- [ ] 安装 Godot 4.x .NET 版(版本号与安装方式记录到 [knowledge/technology/](../knowledge/technology/README.md))
- [ ] 仓库根存在 `project.godot` 与 `.csproj`,目标框架与本机 .NET 10 匹配(必要时将 net8.0 重定向为 net10.0)
- [ ] `dotnet build` 0 error(AGENTS.md 第 6 节验证)
- [ ] 空主场景可运行(`godot --path .`)
- [ ] 按实际结果更新 AGENTS.md 第 5 节命令表与 README「快速开始」
- [ ] 顺带裁决 Intension §六未决问题 #1(科幻细分流派),必要时走 ADR

## 实现笔记

(空)

## 修订记录

| 日期 | 变更 |
|---|---|
| 2026-12-17 | 建卡 |
