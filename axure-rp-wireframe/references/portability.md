# Portability / 跨机使用

| Stage | Needs | Evidence |
|---|---|---|
| Classify and check | PowerShell 7 or Windows PowerShell 5.1 | Format, IDs, local assets, selected action targets and data widths |
| Build, reopen, export | Windows, Axure RP 9.0.0.3665, x86 .NET Framework compiler and a local temp directory supporting junctions | Editable RP reloaded through the local installation, exported HTML |
| Browser assertions | Node.js, Playwright with visible locator filters, Chromium or Edge | Actual behavior of the tested fixtures |

从技能目录运行。路径含空格时用引号。生成脚本使用本机安装的组件，不下载编辑器或改变系统设置。

```powershell
./scripts/doctor.ps1 -Json
./scripts/selftest.ps1 -CheckOnly
./scripts/selftest.ps1 -OutDir ./run-01 -Browser
```

- `doctor` returns data even for missing dependencies. Read `Ready`, `Issues` and `Notes`. A ready result checks files and version only. The full self-test also compiles, creates a temporary Fonts junction, builds and exports. Use a new output folder on every run.
- Installation priority is `-AxureDir`, process variable `AXURE_RP9_DIR`, machine uninstall registry, then standard Program Files paths. An invalid explicit override stops discovery. Set the folder containing AxureRP9.exe, not the executable path. Choose a trusted installation. Write permission to the skill directory is unnecessary when output goes elsewhere.
- 浏览器测试可省略。启用时，Node默认从测试脚本所在目录向上查找 `playwright`。若使用独立工具目录，设置 `$env:AXURE_TEST_PLAYWRIGHT` 为该模块的完整目录，`$env:AXURE_TEST_BROWSER` 为浏览器可执行文件路径。省略后者使用Playwright默认浏览器。使用现有依赖即可。
- 迁移时复制整个技能目录。将规格和图片放在同一个项目目录树内，使用相对路径、正斜杠及一致的文件名大小写。单独运行 `./scripts/check_spec.ps1 -SpecPath ./spec.json -Portable` 检查路径。它按路径文本判断范围，不能保证链接目标、字库、字体度量或编辑器行为一致。大型项目在目标机重新导出并复测。
- 类型、条件表达式和面板状态仍由原生生成器最终校验。点击、触摸和视觉效果还需在实际预览中验收。静态测试不会加载Axure或验证RP文件。其他RP9构建需匹配的编辑器或独立验证，不能跳过构建号检查。

## Fixtures

- [smoke](../tests/smoke.json) — relative image, Unicode names, two pages, form controls, timed panels, swipe and horizontal snap.
- [repeater](../tests/repeater.json) — dataset persistence, filters, pagination and empty data.
- [edit](../tests/edit.json) — item rendering, add/update/delete within one session, selection, modal, vertical scroll and bounded XY drag. The [browser test](../tests/edit.cjs) checks the unaffected row after every edit.

Native builds, data probes and exports share a session-local mutex in native_session.ps1. This prevents parallel skill processes from competing for the RP9 font log. Wait time is limited to ten minutes. Keep the whole scripts directory together. External RP9 applications and older scripts do not use this lock. Use a different destination for each invocation.
