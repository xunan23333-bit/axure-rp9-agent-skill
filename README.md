# Axure RP9 Agent Skill

让能执行 PowerShell 的 Agent 根据 JSON 生成可编辑的 Axure RP 9 项目。支持页面层级、原生形状与图片、表单、动态面板、页面跳转、显隐、计时、滑动、水平拖动、全局变量、条件分支和原生中继器。可从已保存的 RP 导出 HTML 进行复测。

## 安装

将 `axure-rp-wireframe` 文件夹复制到 Codex 的 `%USERPROFILE%\.agents\skills`，或当前 Agent 所用的技能目录。启用技能后，按 `SKILL.md` 使用。

## 依赖与使用

原生生成和导出使用 Windows、本机 Axure RP **9.0.0.3665** 和 x86 .NET Framework C# 编译器。项目内提供源码，依赖从本机 Axure 安装读取。其他版本可按技能文档在匹配的编辑器中操作。生成一个新文件不需要准备 RP 模板。

```powershell
& .\axure-rp-wireframe\scripts\build_axure_rp.ps1 -AxureDir "<Axure安装目录>" -SpecPath ".\spec.json" -OutRp ".\prototype.rp" -PreviewDir ".\preview"
```

- [技能入口](axure-rp-wireframe/SKILL.md)
- [JSON 规格](axure-rp-wireframe/references/spec.md)
- [已有 zee-rp 规格的兼容路线](axure-rp-wireframe/references/zee-rp.md)
- [基础能力与实现路径](axure-rp-wireframe/references/capabilities.md)
- [验收与排查](axure-rp-wireframe/references/verification.md)

中继器支持数据列、模板绑定、筛选和分页。母版、自适应视图和高级中继器操作可按对应指南在编辑器中补齐。生成器不修改已有 RP。它会在发布新文件前复开并检查页面、元件和面板状态。

## 本地冒烟测试

`tests/smoke.spec.json` 是独立的控件测试规格。运行生成器将它输出到新文件和新 HTML 目录。在可加载 Playwright 的 Node.js 环境中运行 `node tests/smoke.cjs <HTML目录>`。可设置 `AXURE_TEST_BROWSER` 指定已安装的 Chromium 或 Edge。测试检查原生表单、页面跳转、计时、滑动、显隐、拖动和回位。

中继器示例使用 `axure-rp-wireframe/tests/repeater.json` 生成，再运行 `node axure-rp-wireframe/tests/repeater.cjs <HTML目录>` 检查模板绑定、筛选、清除条件和分页。
