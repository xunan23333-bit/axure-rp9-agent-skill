# Axure RP9 Agent Skill

Design or reuse HTML, rebuild it as editable Axure RP 9 widgets, and verify the exported prototype. Native builds require Windows and **Axure RP 9.0.0.3665**. PowerShell 7 can check project structure on other hosts. The package contains source, documentation and test fixtures only.

新项目先用HTML确定布局和交互，再用RP9原生元件临摹。已有HTML定稿可以直接采集，也可以继续从原生JSON构建。支持静态组合、动态面板、表单、条件、定时轮播、拖动、弹窗及中继器。导出时默认关闭自动打开浏览器的行为。

采集只提供布局初稿。需要单独配置状态、触发区域和业务规则。复杂图形可能保留为局部图片，CSS动画需要选择对应的原生动作。母版、自适应视图和排序等功能可在编辑器补齐。只采集可信页面，使用示例数据，并避免在真实业务页面执行提交动作。

## Install / 安装

从[发布页](https://github.com/xunan23333-bit/axure-rp9-agent-skill/releases)下载技能ZIP，或直接使用仓库内的 `axure-rp-wireframe` 文件夹。将该目录放在Agent的技能目录下，例如用户目录下的 `.agents/skills/axure-rp-wireframe/SKILL.md`。也可在项目中显式引用这个文件。无需RP模板。构建和导出读取本机安装的Axure及x86 .NET Framework，不改写已有RP。

## Quick start / 首次运行

从仓库根目录或解压后的上一级目录运行。自定义安装位置可传 `-AxureDir` 或设置环境变量 `AXURE_RP9_DIR`。默认自动发现。查看 `Ready` 和 `Issues` 后再生成。

```powershell
$skill = "./axure-rp-wireframe"
& "$skill/scripts/doctor.ps1" -Json
& "$skill/scripts/selftest.ps1" -CheckOnly
& "$skill/scripts/build_axure_rp.ps1" -SpecPath "$skill/tests/edit.json" -OutRp ./out/list.rp -PreviewDir ./out/html
```

有Node、Playwright及浏览器时，可运行 `& "$skill/scripts/selftest.ps1" -OutDir ./out/full -Browser` 测试基础原生样例。每次指定新输出目录。仓库CI只运行无Axure的结构检查。

## HTML workflow / HTML临摹与验收

使用Python 3.10+、Node.js和Playwright Chromium。截图比较另需Pillow。用环境变量 `RP_PLAYWRIGHT` 指定Playwright模块路径、`RP_BROWSER` 指定浏览器程序。基础自测的环境变量见安装排查文档。

```powershell
& "$skill/scripts/motion_test.ps1" -OutDir ./out/motion
python -B "$skill/tests/html_smoke.py" ./out/capture
python -B "$skill/tests/structure_smoke.py"
```

1. [采集与局部查询](axure-rp-wireframe/references/html.md)说明如何固定视口、按页采集、查询依赖和比较截图。
2. [状态绑定与动效](axure-rp-wireframe/references/motion.md)提供面板切换、弹跳和逐帧检查样例。
3. [原生结构](axure-rp-wireframe/references/structure.md)说明何时使用组合、共享静态层和独立按钮。[中继器提取](axure-rp-wireframe/references/rows.md)只适用于同构数据行。
4. 检查导出行为，另用 `-ProbeRp` 在临时副本上验证文字和适用的数据格能否保存重开。编辑器手工操作和实体设备需要单独验证。

- [Agent入口](axure-rp-wireframe/SKILL.md) · [安装排查和测试范围](axure-rp-wireframe/references/portability.md)
- [JSON规格](axure-rp-wireframe/references/spec.md) · [变量与表达式](axure-rp-wireframe/references/expressions.md) · [已有zee-rp规格](axure-rp-wireframe/references/zee-rp.md)
- [能力边界](axure-rp-wireframe/references/capabilities.md) · [交互验收](axure-rp-wireframe/references/verification.md)
