# Axure RP9 Agent Skill

Generate editable Axure RP 9 files from JSON and verify the exported interactions. Native builds require Windows and **Axure RP 9.0.0.3665**. PowerShell 7 can check project structure on other hosts. The package contains source and test fixtures only.

让Agent把需求或草图整理成JSON，生成可编辑的RP9文件，重新读取并检查页面、元件、面板状态和中继器数据。可另行导出HTML验证交互。支持原生表单、条件、定时轮播、纵向滚动、双轴拖动、弹窗及中继器筛选、分页、增删改。母版、自适应视图和排序等功能可在编辑器补齐。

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

有Node、Playwright及浏览器时，可运行 `& "$skill/scripts/selftest.ps1" -OutDir ./out/full -Browser` 测试全部样例。每次指定新输出目录。仓库CI只运行无Axure的结构检查。浏览器和RP生成需要在具备相应依赖的机器上验证。

- [Agent入口](axure-rp-wireframe/SKILL.md) · [安装排查和测试范围](axure-rp-wireframe/references/portability.md)
- [JSON规格](axure-rp-wireframe/references/spec.md) · [变量与表达式](axure-rp-wireframe/references/expressions.md) · [已有zee-rp规格](axure-rp-wireframe/references/zee-rp.md)
- [能力边界](axure-rp-wireframe/references/capabilities.md) · [交互验收](axure-rp-wireframe/references/verification.md)
