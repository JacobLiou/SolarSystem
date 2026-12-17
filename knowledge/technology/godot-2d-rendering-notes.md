# Godot 2D 渲染管线笔记(HDR / shader / 截图)

> 文档状态:active
> 适用边界:Godot 4.8 + Forward+ + hdr_2d 的实测经验;视觉任务通用
> 可执行结论:①canvas_item fragment 用 `SCREEN_UV / SCREEN_PIXEL_SIZE` 取像素坐标;②hdr_2d 下 viewport 截图是线性数据,存证前必须转 sRGB;③开 ImplicitUsings 后 `FileAccess` 须限定 `Godot.FileAccess`
> 下次复查:2027-03-17
> 关联任务:TASK-003

## 实测坑(TASK-003,全部踩过)

| 坑 | 现象 | 解 |
|---|---|---|
| `SCREEN_PIXELS` 不存在 | canvas_item fragment 中 `SHADER ERROR: Unknown identifier` | 用 `SCREEN_UV / SCREEN_PIXEL_SIZE`(SCREEN_PIXELS 只在 vertex 可用) |
| hdr_2d 截图偏暗 | viewport GetImage 的 PNG 比屏幕暗一个 gamma | 保存前逐像素 linear→sRGB(见 Main.ConvertLinearToSrgb);**屏幕呈现是正确的**,只有裸存 PNG 暗 |
| source_color hint | uniform 带 `source_color` 会做 sRGB→linear 转换(线性管线) | 期望的颜色语义用 `source_color`;期望原始数值语义不要用 |
| ImplicitUsings 歧义 | 开启后 `FileAccess` 在 Godot 与 System.IO 间二义 | 显式 `Godot.FileAccess`;或封装 res:// 读取 |
| headless 也能查 shader | headless 运行会做 shader 编译检查 | shader 错误在 `--headless --path . --quit` 阶段即可暴露,无需开窗口 |
| 屏幕级抓图不可靠 | CopyFromScreen 会被其他窗口遮挡 | 视觉证据用引擎内截图(ORRERY_SCREENSHOT),别用系统抓屏 |
| **OS.GetEnvironment 空串陷阱** | 未设置的 env var 返回 `""` 而非 `null`,`is not null` 拦不住 → TASK-003 曾致窗口运行 2 秒后误自灭(截图机制误触发) | **一律用 `string.IsNullOrEmpty` 判空** |
| **headless 会掩盖窗口级 bug** | `frame_post_draw` 信号在 headless 永不触发 → await 挂起 → headless 验证通过但窗口运行崩溃 | 涉及渲染信号/环境变量的改动,**必须实际窗口运行验证**(无头通过≠窗口通过) |

## 泛光(glow)配置

- 前提:`viewport/hdr_2d=true` + Forward+ 渲染器
- WorldEnvironment:`glow_enabled` + `glow_intensity≈0.55`、`glow_hdr_threshold≈1.05`(只有 >1 的 HDR 像素开花,克制)
- 2D 想触发 glow:shader 里输出 >1.0 的颜色值

## 已知引擎噪音(不阻断)

- import 收尾:`Object was deleted while awaiting a callback`
- import 收尾:`Parameter "_p" is null. (dictionary.cpp:_unref)`(4.8 引擎内部,exit 0)

## 修订记录

| 日期 | 变更 |
|---|---|
| 2026-12-17 | 初版(TASK-003 踩坑沉淀) |
| 2026-12-17 | 走查修复补录:OS.GetEnvironment 空串陷阱、headless 掩盖窗口级 bug(用户走查发现) |
