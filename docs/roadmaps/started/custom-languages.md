# Custom Languages (Ukrainian first)

**Status:** Phases 1-6 code complete (LokrCharacterLoader 1.1.28, LokrLab
0.12.209), 469/469 xUnit passing. **Phases 1-5 confirmed in-game
2026-08-22**: Ukrainian ("Українська") appears in the Options language
list, selecting it reloads correctly (including across a full process
restart, and switching back to another language afterward), and
`BUTTON_YES`/`BUTTON_NO` render as real Cyrillic glyphs ("Так"/"Ні") --
confirms the disk-discovery registration, the picker/persistence path
needing zero patches, and the `FontBorrow: RU` font-cache fallback all
work end to end. The Character Lab's Name field locale chip offered `uk`
and a translation authored there rendered in-game after switching
languages, confirming Phase 5. Phase 6 (device-culture default) is
deferred -- not practically testable without changing the host OS/Steam
locale.
**Raised:** 2026-08-22, after a user reported wanting to add a Ukrainian
translation to the game.
**Owner:** LokrCharacterLoader (registry + patches), LokrLab (locale chips)

## Scope decision: engine only

The base game's `LocalizationManager.LanguageCode` is a closed, hardcoded
16-value enum (`EN`, `EN_GB`, `ES`, `DE`, `RU`, `FR`, `FR_CA`, `IT`, `TR`,
`ZH_HANS`, `ZH_HANT`, `AR`, `PT`, `JA`, `NL`, `KO`). Adding a language the
base game does not ship therefore needs real engine work, not just KV
files. Locked scope for this track:

- **This repo builds and ships the platform only** -- the registry, the
  Options picker/persistence fix-ups, the font fallback, and the Lab locale
  chip extension. It does not host, version, or release an actual Ukrainian
  (or any other) translation pack.
- **The translator ships their own `Mods/` folder** -- a `Languages/*.json`
  registration file plus `Localization/*_<suffix>.txt` content, using the
  exact same conventions any other mod author already uses. See
  [mods-folder-structure.md](../../mods-folder-structure.md)'s "Languages/
  folder" section and "Translator authoring guide" below.
- Ukrainian is the concrete test language throughout this doc and was used
  to validate every phase, via a small **dev-only smoke stub** (a
  `Languages/uk.json` + two translated strings) dropped straight into a
  local `Mods/` folder for testing -- not shipped in this repo, not part
  of any plugin's own package.

## Why `LanguageCode` is closed, and why that's still workable

Read against the decompiled source
(`Ironhide.Localization.LocalizationManager`, `UILocalizationLanguages`,
`LocalizationFontAsset`, `UserSettings`):

- `availableLanguages` (`List<LanguageCode>`) and `fileNamesMapping`
  (`Dictionary<LanguageCode, string>`) are `readonly` **fields**, but the
  `List`/`Dictionary` objects themselves are mutable -- nothing stops a
  patch from calling `.Add`/indexer-set on them after construction.
- A 17th language cannot be a new named enum member (`UK`) in a
  precompiled DLL -- it has to be an **unused underlying int**,
  `(LanguageCode)1000` for example. `LanguageRegistry` assigns one of
  these automatically the first time a language's `Id` is registered.
- The one genuinely surprising fact this design leans on: **`Enum.ToString()`
  and `Enum.TryParse` already round-trip an undefined enum value's raw int
  transparently** -- `((LanguageCode)1000).ToString()` is `"1000"`, and
  `Enum.TryParse<LanguageCode>("1000", out var code)` succeeds and produces
  `(LanguageCode)1000` back, even though `1000` is not a named member. This
  is documented .NET behavior, not a LoKR-specific quirk. It means the
  Options picker's confirm callback (`onClickLangButton(lang.ToString())`)
  and `UserSettings.Language`'s get/set (`Enum.TryParse`/`.ToString()`)
  **already work correctly for a registered language with zero patches**.
  No interception of the picker's confirm flow or of `UserSettings` was
  needed, despite that being the initial assumption going into this track.
- What genuinely does need a patch: `LocalizationHelper.LanguageName(lang)`
  (`"LANGUAGE_" + lang + "_NAME"`) would otherwise produce the
  translator-hostile `"LANGUAGE_1000_NAME"` instead of `"LANGUAGE_UK_NAME"`;
  `LocalizationFontAsset.GetConfig(LanguageCode)` throws
  `KeyNotFoundException` for any code outside `Enum.GetValues(LanguageCode)`
  (its cache is built from that fixed set); and `cultureInfoMapping` has no
  entries for a language nobody shipped.

## Architecture

```mermaid
flowchart LR
  disk["Mods/*/Languages/*.json"] --> registry[LanguageRegistry]
  api["CharacterAPI.RegisterLanguage"] --> registry
  registry --> sync["LocalizationManagerPatches.Prefix\n(SyncInto every Load call)"]
  sync --> avail["availableLanguages + fileNamesMapping"]
  registry --> font["LocalizationFontAssetGetConfigPatch\n(borrow or English)"]
  registry --> culture["LocalizationManagerDefaultLanguagePatch\n(cultureInfoMapping)"]
  registry --> name["LocalizationHelperLanguageNamePatch\n(LANGUAGE_id_NAME key)"]
  registry --> chips["LabLocFiles.AllSuffixes\n(Lab locale chips)"]
  kv["Mods/*/Localization/*_uk.txt"] --> sync
  labkv["project/localizations/uk.txt"] --> sync
```

### `LanguageRegistry` / `LanguageDefinition` ([LokrCharacterLoader/LanguageRegistry.cs](../../../LokrCharacterLoader/LanguageRegistry.cs))

`CharacterAPI.RegisterLanguage(LanguageDefinition)` is the public entry
point. `LanguageDefinition` has one required field (`Id`, e.g. `"UK"`) and
four optional ones: `Suffix` (file suffix, defaults to a lowercased `Id`),
`DisplayName` (native name shown on the picker), `Cultures` (OS/UI culture
names for device-default matching), and `FontBorrow` (a real vanilla
language code, e.g. `"RU"`, whose font this language reuses). A later
`RegisterLanguage` call with the same `Id` replaces the definition but
keeps the same assigned `LanguageCode` -- last-wins, the same convention
every other content type in this solution already uses.

### Disk discovery ([LokrCharacterLoader/CustomRigs/LanguageFileLoader.cs](../../../LokrCharacterLoader/CustomRigs/LanguageFileLoader.cs))

Scans `Mods/*/Languages/*.json` once at plugin startup (same pass as every
other file-convention content source) and calls `RegisterLanguage` for
each well-formed file. A translator needs zero C# -- see the authoring
guide below.

### `LocalizationManagerPatches` ([LokrCharacterLoader/Patches/LocalizationManagerPatches.cs](../../../LokrCharacterLoader/Patches/LocalizationManagerPatches.cs))

Two additions to the existing full-method replacement of `Load`:

1. `LanguageRegistryPatches.SyncInto(__instance)` runs first on every
   `Load()` call, adding every registered language into that instance's
   own `availableLanguages`/`fileNamesMapping` (idempotent -- safe to call
   every time).
2. `ResolveEffectiveLanguage` falls back to English if the requested code
   is neither vanilla nor currently registered (e.g. a saved selection
   from a since-uninstalled language mod) -- avoids a `KeyNotFoundException`
   on the `fileNamesMapping` indexer used throughout the rest of `Load`.
3. `LanguageMapping` (the switch that resolves `Mods/*/Localization/*_<suffix>.txt`'s
   suffix) falls through to `LanguageRegistry.TryGetSuffix` once its
   16-case switch misses.

### `LocaleFileSuffixes.TryGetSuffix` ([LokrCharacterLoader/CustomRigs/LocaleFileSuffixes.cs](../../../LokrCharacterLoader/CustomRigs/LocaleFileSuffixes.cs))

The four Lab content loaders (`CharacterLabContentLoader`,
`AbilityLabContentLoader`, `EncounterLabContentLoader`,
`AdventureLabContentLoader`) each resolved a language's file suffix via
`LocaleFileSuffixes.Map.TryGetValue` -- a fixed 16-entry dictionary that
would silently skip a registered custom language's own
`localizations/uk.txt` entirely. All four now call the new
`LocaleFileSuffixes.TryGetSuffix`, which checks the vanilla map first, then
`LanguageRegistry` as fallback.

### `LanguageRegistryPatches` ([LokrCharacterLoader/Patches/LanguageRegistryPatches.cs](../../../LokrCharacterLoader/Patches/LanguageRegistryPatches.cs))

Three small Harmony patches, one per closed vanilla surface:

- `LocalizationHelperLanguageNamePatch` -- Postfixes `LocalizationHelper.LanguageName`
  so a registered language's picker key is `LANGUAGE_<Id>_NAME` instead of
  the raw assigned int.
- `LocalizationFontAssetGetConfigPatch` -- Prefixes `GetConfig(LanguageCode)`,
  remapping a registered code onto its `FontBorrow` vanilla code (or
  English) before the original method's cache lookup runs.
- `LocalizationManagerDefaultLanguagePatch` -- Prefixes
  `GetDefaultLanguageForDevice`, merging every registered language's
  `Cultures` into `cultureInfoMapping` first.

Plus the non-Harmony `LanguageRegistryPatches` helper class itself:
`RegisterDefaults` subscribes a `ContributingLocalization` handler that
contributes every registered language's `LANGUAGE_<Id>_NAME` = `DisplayName`
on every single `Load()` call, regardless of which language is currently
active -- matching vanilla's own `LanguageNames` resource, which lists
every shipped language's name independent of the active locale. A real
translation file defining the same key overrides this default, the same
as any other contributed string.

### Lab locale chips ([LokrLab/LabLocFiles.cs](../../../LokrLab/LabLocFiles.cs))

`AllSuffixes` (the option list every `UiTextField.WithVariants` chip
offers) is now `VanillaSuffixes` (the original fixed 16, unchanged) plus a
mutable `extraSuffixes` list, appended via `RegisterExtraSuffix`.
`LabLocFiles` itself stays Unity-free (it is exercised by Unity-free xUnit
tests) -- `LokrLabPlugin.Awake` bridges the two, reading
`CharacterAPI.GetRegisteredLanguages()` once at startup and registering
each one's suffix.

**Chips default to the current in-game language, not always English.**
Every `WithVariants` call site (Character Name/Description, Ability
envelope fields + Modifier Title/Description, Encounter cinematic
comments, Adventure Brief Title/Description) passed a hardcoded
`LabLocFiles.English` as its `initial` argument until 2026-08-22, when a
user pointed out this meant a translator working entirely in, say,
Ukrainian would still have every chip open on English first. Fixed via
`LabLocFiles.CurrentDefault`: a computed property that calls an injected
`Func<string>` resolver (`LokrLabPlugin.ResolveCurrentGameLanguageSuffix`,
wired once in `Awake`) to read `LocalizationManager.instance.currLanguageCode`,
converts it to a suffix via the new public
`CharacterAPI.TryGetLanguageSuffix` (a thin wrapper around the same
`LocaleFileSuffixes.TryGetSuffix` the runtime content loaders already use),
and falls back to English if the resolver returns nothing or a suffix
`AllSuffixes` doesn't actually offer (e.g. a since-uninstalled custom
language). The injected-delegate indirection exists for the same reason
`RegisterExtraSuffix` needed `LokrLabPlugin.Awake` as a bridge:
`LabLocFiles` has no `Ironhide`/Unity dependency of its own, to stay
exercisable by Unity-free xUnit tests. This only changes each field's
*initial* chip selection when a project is freshly opened (or, for
Character, when a genuinely different profile is loaded) -- it does not
touch the existing "preserve whichever locale the user already has
selected across an unrelated field's own commit" logic fixed earlier in
this feature's own bugfix rounds. **Confirmed in-game 2026-08-22.**

## Phases and what's left

| Phase | What | Status |
|---|---|---|
| 1 | Registry + `Load` sync/fallback | Code complete |
| 2 | Disk discovery (`Languages/*.json`) | Code complete |
| 3 | Options picker + persistence | Code complete -- turned out to need zero patches (see "why closed is still workable" above); only the `LANGUAGE_<Id>_NAME` contribution and `SyncInto` (both Phase 1) were actually required |
| 4 | Fonts (`FontBorrow` fallback) | Code complete |
| 5 | Lab locale chips | Code complete |
| 6 | Device-default cultures | Code complete |
| 7 | Translator handoff | This doc's own "Translator authoring guide" below |

**Confirmed in-game 2026-08-22** (Phases 1-5). The dev-only smoke stub (a
`Languages/uk.json` registering `UK`/`uk`/`Українська`/borrow-`RU`, plus
two translated strings, `BUTTON_YES`/`BUTTON_NO`) was dropped into a local
`Mods/LokrCharacterLoaderDevTest/` folder to validate disk discovery and
give every phase a real language to exercise -- it is not part of any
plugin's own package or this repo. User confirmed: **Українська** appears
in the Options language list, and `BUTTON_YES`/`BUTTON_NO` render as
"Так"/"Ні" in real Cyrillic glyphs (not tofu), validating disk discovery,
the zero-patch picker/persistence path, and the `RU` font borrow all at
once. Separately, the Character Lab's Name field locale chip offered `uk`
alongside the vanilla 16 for an existing character (Assassin); the user
authored a `uk` name through the chip, saved, switched the game to
Ukrainian, and confirmed the translated name showed up in-game --
validating Phase 5 end to end (`LabLocFiles.AllSuffixes` extension,
`CharacterLabContentLoader`'s `LocaleFileSuffixes.TryGetSuffix` merge).
A full restart with Ukrainian selected came back up correctly in
Ukrainian, and switching back to another language afterward also worked
-- confirming `UserSettings.Language`'s persistence round-trips a custom
numeric `LanguageCode` across process restarts, not just within a
session. Phase 6's device-culture default (`uk`/`uk-ua` system locale
landing on `UK` on first launch) is deferred -- not practically testable
without changing the host OS/Steam locale, left for later.

## Translator authoring guide

To add a language the base game does not ship:

1. Create `Mods/<YourModName>/Languages/<id>.json`:

   ```json
   {
     "id": "UK",
     "suffix": "uk",
     "displayName": "Українська",
     "cultures": ["uk", "uk-ua"],
     "fontBorrow": "RU"
   }
   ```

   Only `id` is required. Pick `fontBorrow` from a base-game language whose
   script matches yours (Cyrillic -> `RU`; omit it for Latin-script
   languages, which use the default font).

2. Translate vanilla strings by copying `Mods/General/Localization/general_en_US.txt`
   (or any English reference file) to `Mods/<YourModName>/Localization/general_uk.txt`
   and translating the values -- keep every line's `"KEY"` unchanged, only
   translate the `"VALUE"`. Missing keys are not an error: `Load` always
   merges English first, so an untranslated string just stays in English.
   A raw newline in a value must be written as the two-character escape
   `\n` (matching vanilla's own convention exactly, confirmed against
   `LocalizationManager.Load`'s decompiled source).

3. For each Lab-authored project (a custom hero, ability, encounter, or
   adventure) you want translated, open it in LokrLab and use that
   field's own locale chip (bottom-right of Name/Description-style
   fields) -- pick `uk` from the dropdown and type the translation. This
   writes straight to that project's own `localizations/uk.txt`; no
   manual KV editing needed.

4. Restart the game after adding or changing a `Languages/*.json` file
   (language registration is scanned once at boot, matching
   `LocalizationManager.Load`'s own "restart after file changes" rule for
   everything else under `Localization/`). A `Localization/*_uk.txt`
   content change alone only needs a language reselect (Options -> pick
   Ukrainian again), not a full restart, since `Load` re-runs on every
   selection.

## Out of scope

- A first-party Ukrainian (or any other) translation pack shipped in this
  repo, now or later.
- Lab UI for translating vanilla (non-Lab-authored) strings -- vanilla's
  ~2,600 `en_US.txt` keys plus `QUEST_*` still need a hand-authored
  `Localization/*_<suffix>.txt`, same as any other mod's localization.
- New TMP font assets or RTL support -- not needed for Ukrainian
  (Cyrillic, borrows Russian's existing font). A language needing a
  genuinely new script (Thai, Hebrew, Hindi, ...) is a separate,
  larger track.
- Hijacking an existing locale (e.g. overwriting `nl`'s files with a
  different language) -- considered and rejected; it costs a real locale
  and shows the wrong name on the picker.
