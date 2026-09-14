# Lab UI localization (editor chrome, not mod content)

**Status:** Started — infrastructure + a first bounded set of strings code
complete (`LokrLabApi` 1.5.5, `LokrLab` 0.12.275, `SimpleUI` 1.2.15),
617/617 xUnit passing. Not yet confirmed in-game.
**Raised:** 2026-09-14, a player-suggested idea relayed by the user.
**Owner:** LokrLab (editor shell), LokrLabApi (menu identity/display split),
SimpleUI (no change needed here after all — see below).

This is a different surface than
[custom-languages.md](custom-languages.md) and the Lab locale-chip work
it shipped. That track lets a translator author in-game player-facing
strings (character names, ability text, cinematic comments, adventure
briefs) in any language, including languages the base game doesn't
ship. This track is the **Lab's own UI** — menu names, dialog titles,
buttons — which was hardcoded English with no localization layer of
its own before this pass.

**Explicit user constraint that shaped this design**: authoring a Lab
UI translation is purely file-based — there is deliberately no in-Lab
authoring UI for it (unlike a Lab project's own loc-aware fields and
their locale chip). A translator hand-edits a plain text file, the same
way any other mod-content convention in this solution is authored on
disk.

## What shipped

- **`LabUiStrings`** ([LokrLab/LabUiStrings.cs](../../../LokrLab/LabUiStrings.cs)) —
  file-based key lookup. `T(key, fallbackEnglish)` resolves against the
  active language's `Mods/*/LabLocalization/lab_ui_<suffix>.txt` (merged
  across every mod folder, same `EnumerateCategoryFiles` convention the
  player-facing `Localization/` loader already uses), falling back to
  the caller's own English text when unresolved. English needs no file
  at all — the fallback is always inline in code, so this track adds
  zero risk of a blank label. Active language is whichever suffix
  `LabSettings.LanguageOverride` names, or (when empty) whatever the
  in-game language currently is, via the same `LabLocFiles.CurrentDefault`
  resolver `custom-languages.md`'s own Lab locale chips already use.
- **`LokrLabApi.RegisterMenu`** gained an optional `displayName`
  parameter, and `MenuRegistration` now separates `Name` (stable
  identity every `RegisterMenuItem` call matches against) from
  `DisplayName` (what's actually drawn on the bar). This was the one
  real architectural finding of this pass: menu names like `"File"` are
  used as an *identity key* by every project type's own
  `RegisterMenu("File", ...)` call (Character/Ability/Encounter/
  Adventure all add items into the same menu by that literal string) —
  translating the identity itself would have broken that matching.
  Decoupling display from identity was the correct, minimal fix rather
  than a wider menu-registration rewrite. `RegisterMenu` is idempotent
  by name (first registration wins), so only the shell's own bootstrap
  registration in `CharacterLabScene.RegisterShellMenus` needed to pass
  a `displayName` — every later same-name call from a project type is
  already a no-op.
- **Localized so far** (`LabMenuBar`/`CharacterLabScene`): the shell's
  global `File`/`View`/`Settings`/`Help` menu labels, the `Help → About
  LoKR Lab` and new `Settings → Lab Settings...` menu items, and every
  string on the new Lab Settings dialog itself (see
  [lab-ui-settings.md](lab-ui-settings.md)). See
  [mods-folder-structure.md](../../mods-folder-structure.md)'s
  `LabLocalization/` section for the exact key table and an example
  translation file.
- **No `SimpleUI` widget-level plumbing was needed.** The original
  research question ("does this live at the factory level, mirroring
  `UiTextField.WithVariants`'s chip/lookup pattern?") turned out to be
  moot: every touched call site is plain, one-shot C# that already
  builds its own string before handing it to `UiLabel.Create`/
  `UiButton.Create`/etc. — `LabUiStrings.T(...)` just replaces the
  literal at that call site, same as reading from any other source of
  truth. No widget needs to know a key exists.

## Scope of this pass (deliberately bounded)

Per this doc's own original "out of scope" note, this did **not**
retrofit every hardcoded Lab string. Only the strings above are
translatable today; the rest of the Lab (Character/Ability/Encounter/
Adventure/Atlas panels' own labels, tooltips, hover-info strips) stays
hardcoded English. Extending coverage should follow the standing
port-on-touch precedent from
[custom-scripting-survey.md](../not-started/custom-scripting-survey.md#long-term-direction-port-vanilla-lua-to-c-on-touch-not-upfront) —
localize a panel's strings when it's next touched for another reason,
not as a single big-bang rewrite.

## Out of scope

- Right-to-left layout support for Lab panels — no RTL language is a
  current target (matches custom-languages.md's own RTL note for the
  player-facing side).
- A live re-label of already-open menus/dialogs when the language
  override is changed mid-session — changing it invalidates the cached
  parsed file and takes effect for anything built *after* that point
  (a reopened Settings dialog, a freshly-opened Lab session); it does
  not walk the live scene relabeling existing Text components the way
  [lab-ui-settings.md](lab-ui-settings.md)'s font-scale live-update
  does. The Settings dialog says so directly (`LAB_SETTINGS_LANGUAGE_NOTE`).

## Not yet confirmed in-game

Build and the full xUnit suite pass (617/617); the plugin DLLs deployed
fresh. No in-game pass has been done yet — next step is opening the Lab,
confirming the Settings menu/dialog render and function, then dropping a
`Mods/<Test>/LabLocalization/lab_ui_<suffix>.txt` file (see
[mods-folder-structure.md](../../mods-folder-structure.md)'s example) and
confirming an override actually relabels those strings.

## Cross-references

- [custom-languages.md](custom-languages.md) — player-facing
  localization platform this track is explicitly not duplicating
- [lab-ui-settings.md](lab-ui-settings.md) — shares this pass's Lab
  Settings dialog, including its own language-override dropdown
- [mods-folder-structure.md](../../mods-folder-structure.md) —
  `LabLocalization/` convention, full key table, example file
