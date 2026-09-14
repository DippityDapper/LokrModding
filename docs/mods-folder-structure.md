# Mods Folder Structure

All mod content lives under `<GameDir>/Mods/`. Each immediate subfolder of
`Mods/` is one mod package (load order is enumeration order — first match wins
for `ModAPI.Files.TryFindFile`).

## Shared conventions (any mod folder)

| Category | Path pattern | Used for |
|---|---|---|
| `RLHeroes/` | `Mods/<Mod>/RLHeroes/*.txt` | Hero/companion unit-definition fragments |
| `EnemiesDefinitions/` | `Mods/<Mod>/EnemiesDefinitions/*.txt` | Enemy/summon definition fragments |
| `HeroRoster/` | `Mods/<Mod>/HeroRoster/*.txt` | Roster JSON splicing (`legends` / `companions`) |
| `NewAbilities/` | `Mods/<Mod>/NewAbilities/*.txt` | Ability KV-text files |
| `Portraits/` | `Mods/<Mod>/Portraits/<heroId>/<file>.png` | Legacy flat portrait layout |
| `AbilityIcons/` | `Mods/<Mod>/AbilityIcons/<name>.png` | Ability icon overrides |
| `FXMega/` | `Mods/<Mod>/FXMega/<name>/sprite.png` + `fx.json` | Custom sprite FXMega (flat, hand-authored) |
| `Projectiles/` | `Mods/<Mod>/Projectiles/<name>/sprite.png` + `projectile.json` | Custom projectile models (flat) |
| `Exoskeletons/` | `Mods/<Mod>/Exoskeletons/<textureName>.png` | Body-texture re-skin (existing rig only) |
| `Sounds/` | `Mods/<Mod>/Sounds/<unitId>/<unitId>_<event>.wav` | Legacy flat sound layout |
| `Localization/` | `Mods/<Mod>/Localization/*_<locale>.txt` | Per-language KV strings |
| `Languages/` | `Mods/<Mod>/Languages/<id>.json` | Registers a language beyond the base game's 16 (see below) |
| `LabLocalization/` | `Mods/<Mod>/LabLocalization/lab_ui_<suffix>.txt` | Translates the Lab editor's own chrome, not player-facing content (see below) |
| `Lua/` | `Mods/<Mod>/Lua/<scriptName>.lua` | Script overrides |
| `Characters/<RigId>/` | `rig.json` + one PNG per part | Custom rigs (`CustomRigLoader`) |

Portrait and sound resolvers also check per-character nested paths under
`LokrCharacterLab/<id>/portraits/` and `LokrCharacterLab/<id>/sounds/` first
(Character Lab layout), then leftover `Characters/<id>/…`, before falling back
to the flat `Portraits/` / `Sounds/` tables above.

## `Languages/` folder (custom languages)

`LocalizationManager.LanguageCode` is a closed 16-value enum -- adding a
language the base game doesn't ship (e.g. Ukrainian) needs one JSON file per
language, no C# required:

```
Mods/<Mod>/Languages/<id>.json
```

```json
{
  "id": "UK",
  "suffix": "uk",
  "displayName": "Українська",
  "cultures": ["uk", "uk-ua"],
  "fontBorrow": "RU"
}
```

Only `id` is required (used for the picker's `LANGUAGE_<id>_NAME` key and
as the file-suffix default). Once registered, the language works exactly
like one of the 16 base-game locales:

- Shows up as a button in Options (Українська, in this example), reload and
  persistence work with zero extra steps.
- Content loads from the same conventions as every other language --
  `Mods/*/Localization/*_uk.txt` and, for a Lab-authored project, its own
  `localizations/uk.txt` (see the "Lab project `localizations/` folder"
  section below; the locale chip automatically lists a registered custom
  language alongside the base 16).
- `fontBorrow` (optional) names a real base-game language (`RU`, `JA`, ...)
  whose font this language reuses, since it has no `LocalizationFontAsset`
  config of its own -- pick one whose script covers your language (Ukrainian
  borrows Russian's Cyrillic font). Omit it to use the default font.
- `cultures` (optional) are lowercase OS/UI culture names (`uk`, `uk-ua`)
  that should default straight into this language on a matching system.

`CharacterAPI.RegisterLanguage(LanguageDefinition)` is the equivalent C#
call for a plugin that wants to register a language programmatically
instead of (or in addition to) shipping a `Languages/*.json` file -- both
paths feed the same registry, and a later registration of the same `id`
replaces the earlier one (last-wins, matching every other content
convention in this solution). See
[roadmaps/not-started/custom-languages.md](roadmaps/not-started/custom-languages.md)
for the full design and translator authoring guide.

## `LabLocalization/` folder (Lab editor UI, not player-facing content)

```
Mods/<Mod>/LabLocalization/lab_ui_<suffix>.txt
```

Translates the **Lab editor's own chrome** — menu names, dialog titles, buttons
— not any player-facing game content (that's `Localization/` above, or a Lab
project's own `localizations/` folder below). Same `"KEY" = "VALUE"` line
format as every other convention in this solution. Purely file-based by
design: there is no in-Lab authoring UI for these strings (unlike a Lab
project's own loc-aware fields) — a translator hand-edits this file the same
way any other mod-content convention here is authored on disk.

English needs no file at all — every string has its own English fallback
built into the code, used whenever no override is configured, the active
language is English, or a key is simply missing from the active file. `suffix`
follows the same convention as `Localization/*_<suffix>.txt` (a base-game
locale like `de`/`ja`, or a suffix registered via `Languages/*.json`).

Set the active language from **LoKR Lab → Settings → Lab Settings...** — by
default the Lab UI follows whatever language the game itself is set to
(falling back to English for the many not-yet-translated strings); the
Language dropdown there can pin it to a specific suffix instead, independent
of the in-game language. The dropdown only lists a suffix once at least one
`lab_ui_<suffix>.txt` file exists in some `Mods/*/LabLocalization/` folder.

**Currently translatable keys** (2026-09-14 — a first, intentionally bounded
pass; most of the Lab's own UI is still hardcoded English, see
[roadmaps/started/lab-ui-localization.md](roadmaps/started/lab-ui-localization.md)
for what's in scope for a later pass and why):

| Key | English |
|---|---|
| `LAB_MENU_FILE` | File |
| `LAB_MENU_VIEW` | View |
| `LAB_MENU_SETTINGS` | Settings |
| `LAB_MENU_HELP` | Help |
| `LAB_MENUITEM_SETTINGS` | Lab Settings... |
| `LAB_MENUITEM_ABOUT` | About LoKR Lab |
| `LAB_ABOUT_TITLE` | About LoKR Lab |
| `LAB_ABOUT_BODY` | In-game editor shell. Character Lab and Ability Lab register as project types. See each plugin's docs/ for authoring details. |
| `LAB_SETTINGS_TITLE` | Lab Settings |
| `LAB_SETTINGS_FONT_SIZE_LABEL` | Font Size |
| `LAB_SETTINGS_FONT_SMALL` | Small |
| `LAB_SETTINGS_FONT_DEFAULT` | Default |
| `LAB_SETTINGS_FONT_LARGE` | Large |
| `LAB_SETTINGS_FONT_EXTRA_LARGE` | Extra Large |
| `LAB_SETTINGS_LANGUAGE_LABEL` | Lab UI Language |
| `LAB_SETTINGS_LANGUAGE_FOLLOW_GAME` | Follow Game Language |
| `LAB_SETTINGS_LANGUAGE_NOTE` | Reopen the Lab for a language change to relabel already-open menus/dialogs. |
| `LAB_SETTINGS_CLOSE` | Close |

Example `Mods/MyTranslation/LabLocalization/lab_ui_uk.txt`:

```
"LAB_MENU_SETTINGS" = "Налаштування"
"LAB_SETTINGS_TITLE" = "Налаштування лабораторії"
"LAB_SETTINGS_FONT_SIZE_LABEL" = "Розмір шрифту"
```

A file may translate any subset of the table above — an omitted key just
keeps showing its English fallback, the same "untranslated stays English"
rule every other localization convention here follows.

## Lab project `localizations/` folder

Every Lab-authored project (Character, Ability, and — see each Lab's own
layout below — Encounter/Adventure/Atlas) keeps its own translations in one
`<project>/localizations/<suffix>.txt` folder, one file per locale suffix
actually authored (see the "Locale suffixes" table in
[`docs/api/character-reference/localization.html`](api/character-reference/localization.html)
for the full 16-suffix list). This is separate from, and does not replace,
the package-level `Localization/*_<locale>.txt` convention above — that one
is for hand-authored/legacy mods dropping loose files into their own mod
folder; a Lab project's own `localizations/` folder is per-project, written
by the Lab itself as the author types into a field's own locale chip
(SimpleUI `UiTextField.WithVariants`). Each project's own loader falls back
to a leftover pre-`localizations/`-folder root `localization_<suffix>.txt`
when the new-folder file is missing, so a project last saved before this
convention existed still loads correctly; the next Lab save for that
project moves its content into the new folder and deletes the stale root
file.

## Character Lab export layout

Character Lab writes new characters under
`Mods/LokrLab/LokrCharacterLab/<characterId>/`. A boot migration
moves leftover `Mods/LokrCharacterLab/LokrCharacterLab/` and `Characters/`
trees into that folder. Loader scans use the category name `LokrCharacterLab`
so they do not collide with a generic `Characters/` folder from another mod.
Leftover `Characters/<id>/` folders that still have `character.json` or
`project.json` also load.

```
Mods/LokrLab/
├── LokrCharacterLab/
│   └── <characterId>/
│       ├── project.json                (universal marker: projectType + schemaVersion)
│       ├── character.json              (profile metadata)
│       ├── aliases.json                (short name → unique id; loaders expand $alias)
│       ├── definition/
│       │   └── rlheroes.txt            (unit stats / MetaExo / skills)
│       ├── roster.json                 (hero-room entry; omitted for EnemySummon)
│       ├── localizations/
│       │   └── <locale>.txt            (one file per locale actually authored, e.g. en_US.txt, es.txt)
│       ├── rig/
│       │   ├── rig.json
│       │   └── *.png                   (one per part name in rig.json)
│       ├── portraits/                  (MINI, BIG, BANNER, …)
│       └── sounds/                     (combat / select / promote WAVs)
└── EditorData/                         (recent files, editor-only)
```

`<characterId>` is the folder name and doubles as `UniqueId` / `MetaExo` /
the KV block key. New Lab creates use `slug` plus a 6-character token
(`necromancer_ad8174`). Leftover 18-digit folders still load. Display name
stays on `character.json` / localization. Authored files may write
`$necromancer`; `aliases.json` in that same folder expands `$alias` before
the game sees the text. Abilities `SpawnUnit` the unique id
(`UnitName "$necromancer"` in the ability folder, expanded to
`#necromancer_ad8174`). Two folders with the same
`character.json` id (for example a copy named `onagro` next to the
id-named folder) are a content layout mistake, not a loader bug: the
first folder wins and later copies are skipped with a warning.
`CharacterLabContentLoader`
(in `LokrCharacterLoader`, not `LokrCharacterLab`) reads the sidecar files
above into `CharacterAPI` events; `CustomRigLoader` reads `rig/rig.json` +
PNGs when present and skips folders with no custom rig. Because both live
in `LokrCharacterLoader`, a character folder loads for a player with only
`LokrCharacterLoader` installed, under any mod folder name — not just
`Mods/LokrCharacterLab/` — since `ModAPI.Files`' category scanning is
folder-name-agnostic (see the "Ability Lab export layout" section below
for the equivalent fix that was still needed for abilities as of
2026-08-12).

## Ability Lab export layout

```
Mods/LokrLab/
└── LokrAbilityLab/
    └── <libraryId>/
        ├── project.json                (projectType + displayName)
        └── <abilityId>/
            ├── aliases.json            (short name → unique id for this ability only)
            ├── ability.txt             (KV ability definition)
            ├── icons/                  (PNGs keyed by the ability's Icon field)
            ├── fx/<name>/              (sprite.png + fx.json — custom FXMega)
            ├── projectiles/<name>/     (sprite.png + projectile.json)
            └── localizations/
                └── <locale>.txt        (one file per locale actually authored)
```

`<libraryId>` is a generated folder id; the Project Browser shows `displayName`.
`<abilityId>` is the KV block key characters reference in `skillProgression` /
`defaultSkill`. New abilities use `slug_token`; leftover `new_ability` folders
still load. That ability folder's `aliases.json` expands `$alias` in
`ability.txt` (a summon lists `"zombie": "zombie_def456"` here, not on the
character). A boot migration wraps the old singleton `Abilities/<id>/` tree
into one library. `AbilityLabContentLoader` reads every library (and leftover
flat `Abilities/<id>/` folders) via `CharacterAPI.BuildingAbilities`. Nested
icons are resolved before the flat `Mods/*/AbilityIcons/` fallback.
`CustomFxLoader` (in `LokrCharacterLoader`) builds sprite FXMega /
projectile prefabs from `fx/<name>/` and `projectiles/<name>/` on each
ability folder, on the library folder itself (`<libraryId>/fx/`), leftover
`Abilities/<id>/` trees, and the flat `Mods/*/FXMega/<name>/` /
`Mods/*/Projectiles/<name>/` conventions. Ability Lab authors the
per-ability folders; combat inject lives in the Loader so a player
without Ability Lab still sees the FX.

Ability Lab copies its plugin `Placeholders/` folder into
`Mods/LokrLab/LokrAbilityLab/placeholders/` on boot (folder id is
fixed, not random; existing `ability.txt` files are left alone). New
heroes reference:

| Ability id | Used as |
|---|---|
| `placeholder_attack` | `defaultSkill` (basic attack) |
| `placeholder_skill` | `skillProgression` ranks 1, 2, and 3 (2 / 3 / 3 slots) |
| `placeholder_passive` / `_2` / `_3` | `skills` (PASSIVE traits) |

Those files are created only when missing, so edits in Ability Lab stick.
A new character also gets a one-part stub rig (`Stand`, `Portrait`,
`StandStatic`, plus HumanArcher combat clips) and solid-color portraits
so the hero room / map views have something to display.

## Encounter Lab export layout

`Mods/LokrLab/LokrEncounterLab/<slug_token>/` — `project.json` +
`encounter.json` (+ optional `aliases.json`, `music/*.wav` for Lab fight
music, and `localizations/<locale>.txt` for cinematic `comment` step
translations, keyed off each step's own `commentId`). See
[roadmaps/started/encounter-creator.md](roadmaps/started/encounter-creator.md)
(Phase 3: type + save; Phase 26: trigger-driven WAV music; Phase 27: cinematics).
`EncounterLabContentLoader` (in `LokrCharacterLoader`) merges `localizations/`
into the runtime loc table so a translated comment shows for a player who
only has `LokrCharacterLoader` installed; `encounter.json` itself still has
no other runtime loader -- Play is Lab-only (Phase 6).

## Adventure Lab export layout

`Mods/LokrLab/LokrAdventureLab/<slug_token>/` — `project.json` +
`adventure.json` (+ optional `aliases.json`, `background.png` for a custom
map backdrop, and `localizations/<locale>.txt` for the atlas polaroid brief,
`ADVENTURE_BRIEF_<id>_TITLE`/`_DESCRIPTION`). See
[roadmaps/started/adventure-creator.md](roadmaps/started/adventure-creator.md).
`AdventureLabContentLoader` (in `LokrCharacterLoader`) merges `localizations/`
into the runtime loc table the same way `EncounterLabContentLoader` does;
`adventure.json` itself still has no other runtime loader -- Play is
Lab-only.

## Atlas Lab export layout

`Mods/LokrLab/LokrAtlasLab/<slug_token>/` — `project.json` + `atlas.json`
(+ optional background / node PNGs, and `localizations/<locale>.txt` for
each Adventure Node's polaroid brief title and description,
`ADVENTURE_BRIEF_<adventureId>_TITLE` / `_DESCRIPTION`). English is stored
on the node in `atlas.json` and written into `localizations/en_US.txt` on
Save so `UIAdventureBrief.Show` can read it. An empty title or description
writes no loc line, so a linked adventure's own brief (or vanilla) stays.
`AtlasLabContentLoader` (in `LokrCharacterLoader`) merges `localizations/`
after `AdventureLabContentLoader`, so a non-empty atlas-authored brief
overrides the adventure project's text.

## Legacy global config

`Mods/Resources/properties.txt` — optional one-time import source for
`debug_mode`, `skip_splash_screen`, and `take_over_ai` when migrating from the
pre-BepInEx mod. BepInEx `.cfg` files are authoritative after first run.

## Debugging tips

- If content is missing, confirm the category folder name matches the table above
  (case-sensitive on Linux).
- Duplicate ids across mod folders: first mod folder in enumeration wins unless
  the patch explicitly merges/overrides (abilities, unit defs).
- After editing Lab content in-game, use **Reload in Game** or close the lab with
  `AutoReloadOnLabClose` enabled — see [`roadmaps/started/live-reload.md`](roadmaps/started/live-reload.md).
