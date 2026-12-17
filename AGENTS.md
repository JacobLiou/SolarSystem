# AGENTS.md — Agent 工作契约与上下文路由

> 文档状态:active
> 适用边界:面向在本仓库工作的一切 AI 编码智能体(Devin / Claude Code / Cursor / Codex 等);本文件是契约与路由,不含业务专题正文
> 可执行结论:①动手前先读第 1-2 节;②任何改动走第 7 节执行循环,禁止 Prompt→Code→Done;③改完必跑第 6 节验证
> 下次复查:2027-03-17
> 关联任务:无

---

## 0. 本文件是什么

本仓库 Agent 的**第一入口**,角色 = **Operating Contract + Context Router**。

它不告诉你所有知识,它告诉你:**如何工作、去哪里找知识、哪些来源可信、如何验证结果、什么值得形成长期记忆。**

与 [README.md](README.md) 分工:README 管人类导航,本文件管 Agent 怎么干活。

上游规范:《AI Native Repository最佳实践》(个人知识库,OneDrive)。核心五句:

> Repo stores engineering truth.
> MCP retrieves external truth.
> Memory preserves experience.
> AGENTS.md defines how Agents work.
> Verification proves the result.

## 1. 项目定位(30 秒)

- **Windows 桌面 2D 太阳系仪**:暗色科幻风、俯视视角、壁纸级视觉艺术
- 技术栈:**Godot 4(.NET 版)+ C#**(ADR-001、ADR-002)
- 优先级裁判:**视觉艺术 > 技术学习**
- V2 愿景:用户自造星系的创意工具 → **数据驱动架构是伏笔**
- 当前阶段:视觉 L1 已交付(TASK-003,窗口走查待确认),下一步 [TASK-004 行星与轨道光效](tasks/TASK-004-orbit-visual-effects.md);V1 分解见 [docs/prd/V1-PRD.md](docs/prd/V1-PRD.md)
- 意图权威源:[docs/intention/Intension.md](docs/intention/Intension.md)

## 2. 硬规则(红线,违反 = 返工)

1. **权威源路由,禁止静默猜测**:意图(intention)→ 需求(prd)→ 契约(spec)→ 结构(architecture)→ 实现,各归其位;冲突按第 4 节权威级处理并**显式报告**
2. **ADR 不得被静默推翻**:已定决策(技术栈、2D 形式、数据驱动、距离压缩)要变更,必须先写新 ADR
3. **行星数据必须数据驱动**:轨道、周期、颜色等一律走数据文件/资源,禁止写死在代码(V2 铺垫)
4. **验证先行**:改动未经第 6 节对应验证,不得声称完成
5. **`.agent/` 只存临时运行态**(已 gitignore):计划、会话、工具输出;不得作为正式知识源
6. **文档三件套**:新增/移动文档必须同步导航索引;每篇带元数据头;修订留痕
7. **Git 边界**:不主动 push、不重写历史、不做未经确认的批量重构/格式化
8. **禁止 Prompt → Code → Done**:必须走第 7 节循环

## 3. 目录地图与路由

| 我需要… | 去哪 |
|---|---|
| 搞清楚为什么做、优先级、边界 | [docs/intention/Intension.md](docs/intention/Intension.md) |
| 产品需求(WHAT) | [docs/prd/](docs/prd/README.md) |
| 精确行为契约(可验证) | [docs/spec/](docs/spec/README.md) |
| 系统结构与模块边界 | [docs/architecture/](docs/architecture/README.md) |
| 实现设计(HOW) | [docs/design/](docs/design/README.md) |
| 背景与外部事实 | [docs/context/](docs/context/README.md) |
| 验证策略与证据 | [docs/verification/](docs/verification/README.md) |
| 决策历史与理由 | [decisions/](decisions/_TEMPLATE.md)(ADR 索引见各 ADR 头部) |
| 当前任务与验收标准 | [tasks/](tasks/) |
| 领域知识(轨道数据、美学参考) | [knowledge/domain/](knowledge/domain/README.md) |
| 技术笔记(Godot / C# 踩坑) | [knowledge/technology/](knowledge/technology/README.md) |
| 外部资料链接(NASA 贴图等) | [knowledge/references/](knowledge/references/README.md) |
| 临时计划/工作状态(不入库) | `.agent/`(本地目录,gitignored) |

实现代码(标准 src + tests 结构,2026-12-17 重组):

```text
src/                        # Godot 项目根(引擎项目整体)
├── project.godot           # Godot 项目根 = src/
├── SolarSystem.sln         # 解决方案(含 src 与 tests 两个项目,经典 .sln 格式)
├── SolarSystem.csproj
└── scenes/ scripts/ shaders/ assets/ data/   # Godot 标准目录;data/ 由 TASK-002 创建
tests/                      # xunit 单元测试(逻辑层:数据加载 / SimClock / 轨道计算)
```

按需创建、禁止空壳:`skills/`(可复用 Agent 能力)、`evals/`(质量评估)——出现第一个真实需求前不建。

## 4. 上下文权威级(冲突时)

```text
当前人类指令
    ↓
已批准 spec(docs/spec/)
    ↓
architecture / ADR
    ↓
当前 Task(tasks/)
    ↓
代码 + 可执行测试
    ↓
外部系统(个人知识库 / 官方文档)
    ↓
knowledge/
    ↓
.agent 记忆
    ↓
历史会话
```

记忆**永远不能**静默覆盖 spec / ADR;发现冲突,先报告,人拍板。

## 5. 技术事实与常用命令

| 事实 | 值 |
|---|---|
| 引擎 | Godot **4.8-stable mono**(已安装):`C:\Users\menghl2\WorkSpace\Tools\Godot_v4.8-stable_mono_win64\`,事实见 [knowledge/technology/engine-install.md](knowledge/technology/engine-install.md) |
| 语言 | C#(唯一脚本语言,ADR-001) |
| SDK | .NET 10(10.0.404);目标框架 **net10.0**,Godot.NET.Sdk/4.8.0 原生支持 |
| IDE | Visual Studio 2022 |
| 平台 | Windows;路径含空格时命令必须加引号;**命令行捕获输出必须用 `_console.exe` 变体** |

```bash
# 引擎命令行(统一用 console 变体)
GODOT="C:/Users/menghl2/WorkSpace/Tools/Godot_v4.8-stable_mono_win64/Godot_v4.8-stable_mono_win64_console.exe"

dotnet build src/SolarSystem.sln        # C# 编译验证(src 输出到 src/.godot/mono/temp/bin/Debug/)
dotnet test src/SolarSystem.sln         # 单元测试(tests/)
"$GODOT" --headless --import --path src # 资源导入验证(生成/刷新 src/.godot/)
"$GODOT" --headless --path src --quit   # 无头运行主场景验证
"$GODOT" --path src                     # 带窗口运行
```

人类便捷入口(封装上述命令):仓库根 `run.cmd`(构建 + 窗口运行)、`test.cmd`(单元测试)。

## 6. 验证(改完必跑)

| 改动类型 | 必须证明 |
|---|---|
| C# 代码 | `dotnet build src/SolarSystem.sln` 0 error |
| 逻辑层代码/数据 | `dotnet test src/SolarSystem.sln` 全绿 |
| 场景/资源 | `godot --headless --import --path src` 成功 |
| shader | headless 运行无 SHADER ERROR;带窗口运行无报错 |
| 视觉效果 | 窗口走查 + 证据截图:`ORRERY_SCREENSHOT=<path>` 运行 → 提交 PNG 到 docs/verification/ |
| 文档 | 相对链接全部可解析;导航索引已同步 |
| 任务声称完成 | 任务卡验收标准逐条勾选,并留证据(命令输出/截图引用) |

## 7. Agent 执行循环

**Understand → Retrieve → Plan → Execute → Verify → Learn**

1. **Understand**:明确意图,定位所属 Task;无对应 Task 则先建任务卡
2. **Retrieve**:按第 3 节路由取上下文(Intension / 相关 ADR / spec)
3. **Plan**:方案先落 `.agent/plans/`;结构性改动先征得用户同意
4. **Execute**:小步提交,提交讲「为什么」
5. **Verify**:第 6 节
6. **Learn**:有长期价值的经验 → 提升 `knowledge/` 或新 ADR;一次性信息不保留

## 8. 知识放置规则(核心判断题)

> 这条信息是否应该随 Git Commit 一起回到历史状态?

- **是** → 入库:spec / design / ADR / 代码 / 测试 / 领域知识
- **否,外部系统才是权威** → 不入库,只留链接(如 NASA 数据源)
- **只是当前任务需要** → `.agent/`(不入库)
- **未来任务仍需要** → `knowledge/` 或 ADR

## 9. 常见误判(Anti-patterns)

| 误判 | 正解 |
|---|---|
| Prompt → Code → Done | 第 7 节循环 |
| 拿 .agent 记忆/历史会话当真理覆盖 spec | 报告冲突,人拍板 |
| 行星参数写死在代码 | 数据驱动(红线 3) |
| 未经确认的大重构/批量格式化 | 先出方案征得同意 |
| 新增文档不更新导航、不留痕 | 三件套:元数据头 + 索引同步 + 修订记录 |
| 生成一堆空目录/占位文档 | 出现真实需求再建 |

## 修订记录

| 日期 | 变更 |
|---|---|
| 2026-12-17 | 初版:依《AI Native Repository最佳实践》定契约与路由 |
| 2026-12-17 | TASK-001 完成:更新第 1 节阶段、第 5 节引擎事实与命令 |
| 2026-12-17 | V1 分解落地:第 1 节阶段指向 TASK-002 与 V1-PRD |
| 2026-12-17 | 结构重组:第 3/5/6 节更新为 src + tests 布局(用户裁决根目录清洁化) |
| 2026-12-17 | 第 5 节补人类便捷入口(run.cmd / test.cmd) |
| 2026-12-17 | TASK-003:第 1 节阶段、第 6 节验证表补 shader 与视觉证据行 |
