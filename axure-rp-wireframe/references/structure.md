# Author for editing

Treat the frozen HTML as the visual and behavioral reference. Do not transfer its DOM tree literally. Before generating the final spec, sketch the native component list for each page, including what changes, what remains shared and which controls own their events. Use the simplest structure that survives changes in the editor.

- A normal labeled button is one shape with editable text and events. Keep a separate hit target only for an icon, composite control or genuinely larger touch target. Do not cover an input with a hit rectangle.
- Use one named native group for a static unit people move together. On a single diagram, assign the same nonempty groupName to two or more consecutive widgets. Keep normal diagram coordinates; no extra panel or local origin. Groups cannot span states, nest or be used in repeater rows by this builder. Events and variables target the widgets. Check names after grouping. Portable validation rejects ambiguous order and names.
- Use a dynamic panel for changing content, scrolling or a real overlay. Keep static headers, frames and shared controls outside state copies where layering allows. Keep input state independent unless the task calls for synchronization. Prefer repeaters for identical data-driven rows and groups for small heterogeneous samples. Do not replace a meaningful list by a bitmap.
- Use language-appropriate object names by role and purpose. Keep stable technical IDs in source. Name states in the binding recipe. Check that group names do not collide with member names. Update browser test selectors when renaming. Preserve a reversible source and change report.

## Audit and candidate generation

Run these commands beside the project. Write the candidate beside its source so image paths remain valid.

```powershell
python -B "$r/structure.py" bound.json --report audit.json
python -B "$r/structure.py" bound.json --rules rules.json --out candidate.json --report edits.json
& "$r/check_spec.ps1" -SpecPath candidate.json -Portable
```

Example rules keyed by page ID:

```json
{"home":{"clean":true,"buttons":true,"names":true,"factor":["summary"],"labels":{"title":"Card heading"},"groups":[{"name":"Item card","ids":["frame","title","price"]}]}}
```

All switches are optional. Use the group IDs surviving prior passes. Inspect the short counts first. The detailed JSON contains changed IDs and a limited set of examples. Audit is conservative, not proof of correct layering. For very large jobs run on a slice first.

- clean removes fully obscured solid rectangular fills without actions or known references. buttons combines matching centered captions and simple fills, then folds adjacent equal-size click areas into a shape if safe. These options are for captured static layouts. Do not apply blindly when custom scripts, dynamic visibility of ancestors, pointer semantics, text sizing or hover appearance matter.
- factor names specific stationary panels. It extracts unique, identical, event-free lower layers across states only when moving them behind the panel preserves overlap order. It leaves fields, dynamic data, rotated content and interactive layers alone. Only use on fixed visible panels with transparent states and a stable parent. The shared part will no longer animate. Recheck clips, pointer interception, transitions, panel scrolling and layouts below the fold. Never use the copy count as an acceptance criterion.
- names strips generated ID suffixes, with local uniqueness. labels replaces names by ID. groups applies the explicit contiguous member lists last. Existing grouped widgets are not candidates for clean or button merging. Use the pre-optimization spec when changing recipes.

## Acceptance

Compare exports before and after, including alternate states. Probe an edited label, check actual group boundaries, navigate by keyboard, and click again after scrolling. Reject a simplification that changes interaction ownership or content. For example, a browser check step can include `{"scroll":[150,420,350],"shifted":{"selector":"[data-label='Heading']","min":300,"max":400},"hit":{"selector":"[data-label='Continue']","x":260,"y":730}}`. shifted measures how far upward the chosen element moved. hit uses the actual topmost element at the viewport point or its matching ancestor. It does not replace a click and result assertion.

Both native export commands suppress the generator's automatic browser launch in that process only. Browser verification uses a temporary headless browser. The preview checker serves the export on loopback, avoiding local-file player redirects. Do not install extensions, change the default browser or close existing tabs as part of generation.

Run `python -B tests/structure_smoke.py` for fast structural regression. Run the browser and persistence checks separately.
