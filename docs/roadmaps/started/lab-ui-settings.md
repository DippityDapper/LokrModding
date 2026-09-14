# Lab UI settings (font size and other editor preferences)

**Status:** Started — font-size preset (live-updating) and a Lab UI
language override are code complete (`SimpleUI` 1.2.15, `LokrLab`
0.12.275), 617/617 xUnit passing. Not yet confirmed in-game.
**Raised:** 2026-09-14, a player-suggested idea relayed by the user
(font size called out as the concrete example).
**Owner:** LokrLab (`LabSettings`, `LabSettingsPanel`, `LabFontScaleApplier`),
SimpleUI (`UiTheme`'s global font scale).

Before this pass, the Lab had no settings surface at all. Every widget's
font size came from fixed constants on `UiTheme` (`TitleFontSize = 15`,
`BodyFontSize = 12`), applied uniformly with no override and nothing
persisted. This adds a real Settings dialog, reachable from a new
**Settings** menu on the shell bar, with adjustable font size as the
concrete first case a player asked for.

## What shipped

- **`UiTheme.GlobalFontScale`** ([SimpleUI/UiTheme.cs](../../../SimpleUI/UiTheme.cs)) —
  a static multiplier every `UiTheme` instance's `TitleFontSize`/
  `BodyFontSize` now derives from (`base * GlobalFontScale`, rounded,
  floored at 1). `TitleFontSize`/`BodyFontSize` moved from public
  mutable fields to computed read-only properties — safe, since nothing
  in the solution ever assigned them (confirmed by a full-repo grep
  before changing the shape). `InitializeFontScale` sets the value at
  boot with no event (nothing is built yet to react); `SetGlobalFontScale`
  is the live-change path and raises `GlobalFontScaleChanged(oldScale,
  newScale)`.
- **`LabFontScaleApplier`** ([LokrLab/LabFontScaleApplier.cs](../../../LokrLab/LabFontScaleApplier.cs)) —
  answers this doc's own original open question ("font size needs to
  propagate to already-built widget instances") with a one-shot,
  ratio-based sweep instead of per-widget registration plumbing: on
  `GlobalFontScaleChanged`, every `Text` component under the Lab's own
  canvas root (`CharacterLabScene.Canvas`) gets its current `fontSize`
  multiplied by `newScale / oldScale`. This is mathematically exact
  for any widget whose size came from `UiTheme` (base * whatever scale
  was active when it was built) and, as a side effect, scales an
  explicit caller-supplied font size proportionally too — which is the
  expected "everything a bit bigger" behavior for a font-size
  preference, not a bug. No `SimpleUI` widget file needed to change to
  get this; the sweep only touches `UnityEngine.UI.Text` components
  directly.
- **`LabSettings`** ([LokrLab/LabSettings.cs](../../../LokrLab/LabSettings.cs)) —
  answers the "where do settings live" question: plain BepInEx
  `ConfigFile` entries (`LokrLabPlugin`'s own `Config`, the same
  convention `LokrModAPI.ModConfig` already uses, just scoped to this
  plugin instead of a cross-plugin one), bound once in
  `LokrLabPlugin.Awake`. Two settings so far: `FontSizePreset` (`Small`
  / `Default` / `Large` / `ExtraLarge`, mapped to 0.85/1/1.2/1.4) and
  `LanguageOverride` (a suffix string, empty = follow game language —
  feeds `LabUiStrings`, see
  [lab-ui-localization.md](lab-ui-localization.md)).
- **`LabSettingsPanel`** ([LokrLab/LabSettingsPanel.cs](../../../LokrLab/LabSettingsPanel.cs)) —
  the actual dialog: two dropdowns (font-size preset, Lab UI language)
  plus a Close button, opened from the shell's new **Settings → Lab
  Settings...** menu item (`CharacterLabScene.RegisterShellMenus`).
  Every string on it routes through `LabUiStrings.T(...)`, and the
  language dropdown's own option list comes from
  `LabUiStrings.DiscoverAvailableSuffixes()` — so this pass's two
  tracks share one real panel exactly as this doc originally predicted
  they should.

## Decisions this pass actually made (the doc's own open questions)

1. **Presets, not a continuous scale** — this doc's own concern about
   `FixedHeight`-based layouts breaking under a continuous scale (citing
   `UiTextField.WithVariants`'s single-line-height lesson) was reason
   enough to go with four bounded presets (0.85–1.4×) rather than a
   slider.
2. **Font size is the only "live-updating" setting.** The language
   override is deliberately *not* live-relabeled in an already-open
   session (see [lab-ui-localization.md](lab-ui-localization.md)'s "out
   of scope") — only font size gets the `LabFontScaleApplier` sweep,
   since it's a cheap, purely numeric, order-independent operation on
   live `Text` components; relabeling would need to know which string
   key produced which Text, which nothing here tracks.
3. **Scope stayed to font size + the language picker.** The sibling
   settings this doc floated (theme/color scheme, tooltip delay,
   autosave interval, folding `AutoReloadOnLabClose` in) were not
   added — no player asked for those, and this pass's job was the two
   concrete asks (font size, plus the language override
   `lab-ui-localization.md` needed a home for).

## Not yet confirmed in-game

Build and the full xUnit suite pass (617/617); the plugin DLLs deployed
fresh. No in-game pass has been done yet — next step is opening the Lab,
confirming **Settings → Lab Settings...** opens, that switching the font
preset visibly rescales already-open menus/panels/dialogs immediately
(not just newly-opened ones), and that the values persist across a Lab
close/reopen and a full game restart.

## Out of scope

- Per-widget font overrides (e.g. one panel bigger than another) — this
  is a single global scale applied Lab-wide.
- Changing in-game (non-Lab) font size or UI scale — strictly the
  editor's own chrome.
- The sibling settings listed above (theme, tooltip delay, autosave
  interval, folding in `AutoReloadOnLabClose`) — not ruled out for a
  later pass, just not part of this one.

## Cross-references

- [lab-ui-localization.md](lab-ui-localization.md) — shares this pass's
  Lab Settings dialog and its language-override dropdown
- [SimpleUI/docs/architecture.md](../../../SimpleUI/docs/architecture.md) —
  `UiTheme`'s service-facade pattern, now with one static live-update hook
- [live-reload.md](live-reload.md) — pre-existing precedent for a
  Lab-side runtime toggle (`AutoReloadOnLabClose`)
