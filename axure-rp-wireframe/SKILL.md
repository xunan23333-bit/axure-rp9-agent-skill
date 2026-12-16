---
name: axure-rp-wireframe
description: Generate editable Axure RP 9 (.rp) prototypes from requirements, sketches or JSON, export HTML and test interactions. 用于生成、导出和验收Axure RP9原型。
---

# Axure RP 9

Use the user's language for UI, widget names and handoff. Keep IDs stable and separate from display text. Honor the requested build, palette, fidelity and device size.

## Choose a route

- **New project** — use the native JSON [schema](references/spec.md). Start from the smallest relevant fixture in `tests/`. Prefer a short generator for repeated elements.
- **Existing JSON** — run `scripts/inspect_spec.ps1 -SpecPath <file>`. Keep [zee-rp](references/zee-rp.md) separate from native JSON.
- **Existing RP** — preserve edits. Export with `scripts/export_axure_html.ps1 -RpPath <file> -OutDir <fresh-folder>`. Use the matching editor on a copy for direct changes. The builder creates new projects.
- **New host** — run `scripts/doctor.ps1 -Json` and inspect `Ready`. Native generation needs Windows, local Axure **9.0.0.3665**, x86 .NET Framework and a writable temp folder supporting junctions. Supply `-AxureDir` or `AXURE_RP9_DIR` if discovery misses it. Never upgrade Axure to run this skill. With only PowerShell 7 available, check and hand off the portable spec and assets, marking the RP build pending.

## Build and verify

1. Map each key action to the affected record, guard, visible result and return path. Keep secondary data illustrative where allowed. Read [capabilities](references/capabilities.md) for editor-only features and [expressions](references/expressions.md) for variables and conditions.
2. Bundle images beside the UTF-8 spec using relative paths. Use local panel coordinates. For gestures or complex data edits, prove one small interaction before scaling up.
3. Resolve `$skill` to the folder containing this file. Run from the project folder with fresh outputs. Use `-Portable` for transferable projects. Omit it for intentionally external local assets.

```powershell
& "$skill/scripts/check_spec.ps1" -SpecPath ./spec.json -Portable
& "$skill/scripts/build_axure_rp.ps1" -SpecPath ./spec.json -OutRp ./out/design.rp -PreviewDir ./out/html
```

4. Stop on errors. The builder reopens the RP and checks its structure. Exercise the exported pages separately using [verification](references/verification.md). Test two different records in one session, invalid input, back navigation and repeat submission when applicable. Separate observed behavior, seeded states and untested paths in the handoff. Fix the source and regenerate after changes.

For installation diagnostics use `scripts/selftest.ps1 -CheckOnly`, then `scripts/selftest.ps1 -OutDir <new-folder>`. Add `-Browser` for Node and Playwright assertions. See [portable setup](references/portability.md) for dependency overrides and test coverage.
