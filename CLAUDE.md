# ~/dev/lokr-modding/bepinex — LokrModding BepinEx Plugin Solution

**ARCHIVED 2026-09-14.** This was the prototype: it proved every content
type players wanted was moddable, but was built iterating fast without
much upfront design. The user is now planning a ground-up, more polished
rewrite (which will live directly under `~/dev/lokr-modding/`, not here).
Everything below still describes how this prototype actually worked and
remains the best reference for that — nothing was rewritten for the
archive — but this project itself is no longer under active development.

## Overview

**Status**: Production-ready, fully documented (as of archiving; see the note above)

This is the **active modding platform** for Legends of Kingdom Rush, built as a modular BepInEx plugin architecture. Instead of recompiling the game DLL (like the original mod), this uses Harmony to patch the original unmodified game at runtime.

**Platform**: Developed and run on Linux. The game itself is Windows-only and runs
through Steam Proton; BepInEx (via Doorstop) hooks into it the same way it would on
Windows, and the install directory is a normal native filesystem path (no `compatdata`/
wine-prefix path juggling needed — see "Linux/Proton notes" below).

**Consists of**:
- 8 BepInEx plugins (including SimpleUI and LokrLabApi) + the LokrLab suite + complete documentation
- Complete documentation (architecture, design decisions, extension points)
- Ready for community mod development

## Key Projects

### Main Plugins

| Plugin | Responsibility | Status |
|--------|---|---|
| **LokrModAPI** | Shared foundation (assets, config, audio, file system) | Stable |
| **LokrCharacterLoader** | Runtime character/content system + CharacterAPI | Stable (1.1.30) |
| **LokrLabApi** | Editor contracts (project types, session, Host, menus) | Stable (1.5.5) |
| **LokrLab** | Editor suite: host + Character + Ability + Encounter + Adventure (scene, Project Browser, docks) | 0.12.276 |
| **LokrEncyclopedia** | Encyclopedia button unlock | Stable |
| **LokrModMenu** | Global mod menu popup (BackQuote `` ` `` primary; optional F2) | Stable |
| **LokrPatch** | Base-game bug fixes (duplicate skills, missing modifiers, metagame ctor, save/ability guards, progression-help clamp, party slot stow, map darkness HUD + per-node tick) | Stable (1.0.19) |
| **SimpleUI** | Reusable UI widget library + docking primitives | Stable (1.2.11) |

### Solution File

- `LokrModding.sln` — Open this in JetBrains Rider (or VS Code with the C# Dev Kit) to work on plugins; build with the `dotnet` CLI (see "Building Plugins" below)

## How to Navigate

### First Time Here?
1. **Read**: `docs/README.md` — Documentation index
2. **Read**: `docs/ARCHITECTURE.md` — System design, dependency graph, patterns
3. **Pick a plugin** and read its `docs/overview.md`
4. **Dive into code** as needed

### Working on a Specific Plugin?
1. Open `LokrModding.sln`
2. Read `<PluginName>/docs/overview.md` and `architecture.md`
3. Check `<PluginName>/docs/cross-references.md` for base-game dependencies
4. Code against the public API (documented in `classes.md`)

### Adding Character Content?
1. Read `LokrCharacterLoader/docs/overview.md` and `character-api.md`
2. Create a new BepInEx plugin in `../bepinex/` (or outside this folder)
3. Declare `[BepInDependency(LokrCharacterLoaderPlugin.Guid)]`
4. Register your content via `CharacterAPI` (don't re-patch the same methods)

### Building UI in a Plugin?
1. Reference `SimpleUI.dll`
2. Read `SimpleUI/docs/overview.md` and `classes.md`
3. Use `UiPanel`, `UiStack`, `UiButton`, etc. for responsive layouts
4. See `LokrLab/docs/architecture.md` for an example of combining SimpleUI + hand-built panels

## Documentation Structure

Every plugin folder has a `docs/` directory with consistent sections:

- **`overview.md`** — What is this plugin, what does it do, why does it exist?
- **`architecture.md`** — Major design decisions, patterns, state machine, initialization order
- **`layout.md`** — File/folder structure and namespace organization
- **`classes.md`** or **`supporting-classes.md`** — Every public class, method, and property
- **`conventions.md`** — Naming patterns, coding style, design patterns used
- **`cross-references.md`** — Base-game classes/methods this plugin depends on, neighboring plugin dependencies

**Top-level docs** (in `docs/` folder):
- **`README.md`** — Navigation hub, quick-start guide
- **`ARCHITECTURE.md`** — System-wide design
- **`modapi-plan.md`** — Original architecture proposal
- **`roadmaps/`** — Planning docs grouped by status (`completed/`, `started/`, `not-started/`)
- **`capabilities-and-gaps.md`** — What works, what doesn't
- **`mods-folder-structure.md`** — On-disk layout
- **`git-and-releases.md`** — Repo layout (hub + submodules), fresh-clone setup, `scripts/release-plugin.sh`
- **`issues/`** — Project issues (`unresolved/`, `unresolved-tested/`,
 `resolved/`); process in `docs/issues/README.md`. Do not move an issue
 to `resolved/` until the fix is confirmed in the running game. A
 passing unit test moves the file to `unresolved-tested/` only
 ([`docs/roadmaps/completed/test-suite.md`](docs/roadmaps/completed/test-suite.md)).

**Documentation style:** Do not use emojis in docs or code. Use plain text for status
labels (`done`, `partial`, `todo`, `deferred`) and markdown checkboxes (`[ ]`) where
needed.

## Key Architectural Patterns

All documented in `docs/ARCHITECTURE.md`. Quick reference:

### 1. Resolver Chains
```csharp
// Higher priority tried first; first non-null result wins
CharacterAPI.RegisterPortraitResolver((heroId, slot) => LoadPortrait(...), priority: 100);
```
**Used by**: Portraits (6 slots), sounds, rigs, sprite FXMega / projectiles  
**Why**: "Where do I load the portrait from?" — you want one canonical source

### 2. Events
```csharp
// Fired at hook points; all subscribers' results merged
CharacterAPI.BuildingHeroRoster += roster => roster.AddLegend(...);
```
**Used by**: Roster, unit definitions, abilities, localization, scripts  
**Why**: "What should go in the hero roster?" — you want all mods' content combined

### 3. Service Facades
```csharp
// Static, initialized once, read-only thereafter
ModAPI.Files.TryFindFile("Portraits", path, out fullPath);
ModAPI.Assets.LoadSprite(fullPath);
```
**Used by**: LokrModAPI (ModAPI), UI theming  
**Why**: Single global instance, predictable initialization

### 4. Full-Method-Replacement Patches
```csharp
[HarmonyPrefix]
private static bool Prefix(/* original params */) { /* full reimplementation */ return false; }
```
**Used by**: LokrCharacterLoader (most patches)  
**Why**: Base-game methods are too tightly coupled to patch with Prefix/Postfix alone

## Important Files

### Build & Solution
- `LokrModding.sln` — Open this in JetBrains Rider or VS Code
- `Directory.Build.props` — Shared build configuration for all projects, including `GameDir` (the Steam install path each project's game-DLL `HintPath`s and the post-build deploy step resolve against)
- `Directory.Build.targets` — Shared build targets

### Documentation
- `docs/README.md` — Start here
- `docs/ARCHITECTURE.md` — System design
- `docs/ARCHITECTURE.md` → "Plugin extension points" for third-party mods
- `<PluginName>/docs/` — Per-plugin documentation

### Plugins (alphabetical)
- `LokrCharacterLoader/` — Character/content system
  - Public API: `CharacterAPI.cs`
  - Patches: `Patches/` folder
  - Docs: See `docs/character-api.md` for extension points
  
- `LokrLabApi/` — Editor contracts (project types, session, menus)
  - Public facade: `LokrLabApi.cs`
  - Docs: See `docs/overview.md`

- `LokrLab/` — Editor suite (host + Character + Ability + Encounter)
 - Entry: title-screen Mods button + `LokrModMenu` (BackQuote default)
 - Core: `CharacterLabScene.cs` (scene transition + Host) + Project Browser / dockable shell
 - Modules: `Character/` (Properties / Animator / Sandbox), `Ability/` (library + overlay fallback), `Encounter/` (Setup + Play; combatants + placement)
 - Writes `Mods/LokrLab/LokrCharacterLab/<id>/`, `Mods/LokrLab/LokrAbilityLab/<libraryId>/`, and `Mods/LokrLab/LokrEncounterLab/<id>/`
 - Docs: See `docs/architecture.md`; Character/Ability/Encounter chapters under `docs/character/`, `docs/ability/`, and `docs/encounter/`
  
- `LokrModMenu/` — Global mod menu
  - Entry: `LokrModMenuPlugin.cs`, `ModMenuAPI.cs`
  - Hotkey: BackQuote (`` ` ``) primary; optional bare F2
  
- `LokrEncyclopedia/` — Encyclopedia unlock
  - One patch: `Patches/UIMainMenuPatches.cs`
  - Smallest plugin (demonstrates modularity)

- `LokrPatch/` — Base-game bug fixes
  - No plugin dependencies; patches vanilla crash/error paths
  - Docs: [`docs/overview.md`](LokrPatch/docs/overview.md) — scope and when to add fixes here
  
- `LokrModAPI/` — Foundation
  - Public facade: `ModAPI.cs`
  - Sub-services: `Files/`, `Assets/`, `Audio/`, `Config/`, `ExtensionData/`
  - Patch: `Patches/SplashVideoControllerPatches.cs`
  
- `SimpleUI/` — UI library
  - Public classes: `Ui*.cs` (UiPanel, UiButton, UiStack, etc.)
  - Theme: `UiTheme.cs`
  - No Harmony patches (pure library)

## Development Workflows

### Building Plugins
```bash
# Build all
dotnet build LokrModding.sln

# Build specific project
dotnet build LokrCharacterLoader/LokrCharacterLoader.csproj

# Clean before rebuild
dotnet clean LokrModding.sln

# Unit tests (Unity-free helpers; not an in-game confirm)
dotnet test LokrModding.sln
```

### Cutting a release

```bash
scripts/release-plugin.sh <PluginName>
```

Builds that plugin in Release config, packages the deploy layout into
`dist/<PluginName>-v<version>.zip`, and publishes a GitHub Release on that
plugin's own repo. See [`docs/git-and-releases.md`](docs/git-and-releases.md)
for the repo layout (this solution is 10 private repos — a hub with 9
submodules, one per plugin plus `docs/api`) and full release-script details.

### Running/Testing
1. `dotnet build` already deploys each plugin's DLL/PDB straight into
   `$(GameDir)/BepInEx/plugins/<AssemblyName>/` (the `DeployToBepInEx` target in
   `Directory.Build.targets`) — no manual copy step needed.
2. Launch the game through Steam.
3. Check `$(GameDir)/BepInEx/LogOutput.log` for load order + any errors.
4. Test with the installed community pack (use reference implementation if available).

### Linux/Proton notes
- `GameDir` in `Directory.Build.props` points at the native Steam library path, e.g.
  `~/.local/share/Steam/steamapps/common/Legends of Kingdom Rush/`. BepInEx/Doorstop
  hooks the game the same way it does on Windows; nothing here needs a wine-prefix
  (`compatdata`) path — the game's own install directory is a plain Linux path.
- `LogOutput.log` lands directly under `$(GameDir)/BepInEx/`, same as on Windows.
- MSBuild on Linux normalizes the backslash-separated `HintPath`/deploy paths in
  `Directory.Build.props`/`.targets` fine — they don't need to be rewritten to forward
  slashes.

### Updating Documentation
1. Every code change that affects architecture should update relevant `docs/` files
2. Use consistent section names across plugins (overview → architecture → classes → conventions → cross-references)
3. Include examples and cross-links
4. When you change one plugin's API, update references in other plugins' `cross-references.md`
5. When you change or add a `/// <summary>`/`<remarks>` doc comment, rebake the generated API docs: `cd docs/api && python3 generate_docs.py --sync-descriptions` (see [`docs/code-documentation-standards.md`](docs/code-documentation-standards.md)). Adding a brand-new class also needs a `docs/api/classes.json` entry before a plain `generate_docs.py` run will create its page.

### Adding a New Feature
1. **Decide where it belongs**: Is it infrastructure (`LokrModAPI`), character content (`LokrCharacterLoader`), editor contracts (`LokrLabApi`), editor shell (`LokrLab`), or UI (`SimpleUI`)?
2. **Declare its API**: How will other plugins use this feature? (resolver chain, event, static method?)
3. **Implement**: Write code + Harmony patches (if needed)
4. **Document**: Add/update `docs/` files in that plugin
5. **Test**: Verify with existing mods if possible

### Extending from Outside
Third-party plugins should:
1. Reference the `.dll` files they need (e.g., `LokrCharacterLoader.dll` for `CharacterAPI`)
2. Declare `[BepInDependency(PluginGuid)]` for load ordering
3. Use published APIs only (documented in plugin docs)
4. **NOT** patch the same base-game methods (use extension points instead)

See `docs/ARCHITECTURE.md` → "Extension points for third-party plugins" for a code example.

## Known Limitations & Future Work

Actionable bugs live in `docs/issues/`. Platform limits and future work
are in `docs/capabilities-and-gaps.md`:

**What works:**
- Character re-skinning (texture/portrait replacement)
- Hero roster injection (new playable heroes/companions)
- Custom rigs and animations (`CustomRigLoader` + Character Lab)
- Ability injection (new spells/abilities with full scripting)
- Live reload (`CharacterAPI.ReloadLabContent`) from Character Lab
- Sound replacement, localization, Lua script override

**What doesn't (or is partial):**
- Ability VFX overrides (asset-bundle ceiling)
- Roster card art overrides (same ceiling)
- MAP/MAPMINI/CHALLENGE portraits (flat-image workaround)

**Unverified:**
- Encyclopedia button click — [`docs/issues/resolved/encyclopedia-button-unverified-click.md`](docs/issues/resolved/encyclopedia-button-unverified-click.md) (vanilla Coming Soon)
- Save-game compatibility when mods are uninstalled — run is no longer discarded (Sanitize/party stow). Party slot holes confirmed in-game: [`docs/issues/resolved/party-stow-shifts-remaining-into-wrong-slots.md`](docs/issues/resolved/party-stow-shifts-remaining-into-wrong-slots.md). See also [`docs/issues/unresolved-tested/save-sanitize-drops-unknown-ids.md`](docs/issues/unresolved-tested/save-sanitize-drops-unknown-ids.md) and [`docs/issues/unresolved-tested/save-party-reset-to-vanilla-trio.md`](docs/issues/unresolved-tested/save-party-reset-to-vanilla-trio.md)
- Achievement system integration (same)

**Recommended priority**: See `docs/capabilities-and-gaps.md` § 3.

## Conventions

### Plugin Naming
- GUID: `com.lokrmodding.<name>` (all lowercase, no underscores)
- Class: `<Name>Plugin` (e.g., `LokrCharacterLoaderPlugin`)
- Namespace: `LokrCharacterLoader` (matches folder)

### Code Organization
- `<PluginName>.csproj` — Project file
- `<PluginName>Plugin.cs` — BepInEx entry point
- `Patches/` — Harmony patch classes
- `docs/` — Always maintain documentation

### Patch Naming
- Class: `<TargetClassName>Patches` or `<TargetClassName>_<MethodName>_Patch`
- Files: One patch class per file (or group related patches in one file if small)
- Documentation: Always document WHY the patch exists, not just WHAT it does — as a `<remarks>` on the patch class/method, per "Code Documentation Standards" below, never a plain `//` comment

### Code Documentation Standards

**Full standard**: [`docs/code-documentation-standards.md`](docs/code-documentation-standards.md) — read this before writing or reviewing any C# in this solution.

The short version: every `public`/`internal` member gets a `/// <summary>`;
nothing gets a plain `//` comment; use `<remarks>` for the non-obvious
*why* instead. Keep both short — one sentence for `<summary>`, only as much
as the problem actually needs for `<remarks>`. Generated class pages split
members into a **Public API** section and an **Internal** section (this
codebase's real, deliberate surface is overwhelmingly `internal`, not
`public`, so both are documented — not just `public`). Whenever a doc
comment changes, rebake the generated HTML docs:
```bash
cd docs/api && python3 generate_docs.py --sync-descriptions
```
See the standards doc for why `docs/api/classes.json` being a *curated*
manifest (not auto-discovered) means new classes need a manifest entry
too. Coverage is complete as of the 2026-08-11 backfill; new members
need a comment on the same commit, not a later pass.

### Documentation
- Write for the reader 2 months from now (yourself included)
- Include code examples, not just descriptions
- Document trade-offs and "why this instead of that"
- Link liberally between related docs

## Debugging Tips

### Plugin not loading?
1. Check `BepInEx/LogOutput.log` for load errors
2. Verify `[BepInPlugin]` attributes are correct
3. Verify `[BepInDependency]` for all dependencies
4. Ensure DLL is in `BepInEx/plugins/`

### Patch not firing?
1. Verify target class/method name (use decompiled source as reference)
2. Check method signature matches (parameters, return type)
3. Look for `OnSceneLoaded` guards (some methods only exist in certain scenes)
4. Verify Harmony prefix/postfix/transpiler syntax

### Content not loading?
1. Check mod folder structure (should match `docs/mods-folder-structure.md`)
2. Verify `ModAPI.Files.TryFindFile()` finds the file (add debug logging)
3. Check file extension and format (`.txt` for KV files, `.png` for images, `.wav` for audio)
4. Look for load-order issues (does dependency exist before trying to use it?)

## Quick Links

| | |
|---|---|
| **Start here** | `docs/README.md` |
| **System architecture** | `docs/ARCHITECTURE.md` |
| **Extending with new content** | `LokrCharacterLoader/docs/character-api.md` |
| **Building UI** | `SimpleUI/docs/overview.md` |
| **Base-game reference** | Any plugin's `docs/cross-references.md` |
| **Capabilities & gaps** | `docs/capabilities-and-gaps.md` |
| **Code documentation standards** | `docs/code-documentation-standards.md` |
| **Git repo layout & releases** | `docs/git-and-releases.md` |
| **Original mod analysis** | `../lokr-modding/docs/README.md` (historical reference) |

## Project Status & Stability

| Component | Status | Notes |
|-----------|--------|-------|
| LokrModAPI | Stable (1.0.2) | Foundation; looping `PlayMusic` / `StopMusic` for Lab WAV cues; Ctrl+Shift+F9 scene dump always registered |
| LokrCharacterLoader | Stable (1.1.30) | Core system; CharacterAPI is frozen public API; unit-def / roster last-wins (vanilla override); Lab scan dedupes by folder name; `CharacterLabContentLoader`/`AbilityLabContentLoader`/`EncounterLabContentLoader`/`AdventureLabContentLoader`/`AtlasLabContentLoader` all merge each project's own `localizations/<suffix>.txt`; `CharacterAPI.RegisterLanguage`/`LanguageRegistry` register a language beyond the base game's 16 (`Mods/*/Languages/*.json`, no C# required); `CharacterAPI.TryGetLanguageSuffix` resolves any `LanguageCode` (vanilla or registered) to its file suffix |
| LokrLabApi | Stable (1.5.5) | Editor contracts; Host + StartEmbeddedScene / StartEmbeddedFight; `EncounterTypeId`, `AdventureTypeId`; persistent `Scrollable`; `RegisterMenu` takes an optional `displayName` separate from its identity `name` ([lab-ui-localization.md](docs/roadmaps/started/lab-ui-localization.md)) |
| **LokrLab** | Evolving (0.12.276) | Editor suite: host + Character + Ability + Encounter + Adventure + Atlas project types. **[Encounter Creator](docs/roadmaps/started/encounter-creator.md)**: Phases 1–25 confirmed in-game (visual catalogues, Decorative Units, vanilla-fidelity import, quest-variant groups, weighted spawn rules); Phase 26 (trigger-driven WAV + vanilla MasterAudio music, schema v23) confirmed in-game 2026-08-21 (0.12.196) — Setup, Sandbox, Adventure Play, locked campaign fights; Phase 27 (Lab-native cinematics — direction updated 2026-08-19 to a snapshot-based C# system, not Lua; trigger-activated cinematics required 2026-08-21; self-relative-hex moves and full research lock, incl. Krum's ability-queued mid-fight pattern, done 2026-08-21) v1 code complete 2026-08-21 (schema v24, actor resolution, a compiler onto vanilla's own Cinematic tree, OnStart gating, three-caller wiring, Setup authoring UI, 433/433 xUnit); first in-game Sandbox pass same day found 5 bugs (curtain lowered on the wrong gated `Stage.StartFight` call letting the player pan/click through the whole intro, a mid-fight trigger cinematic soft-locking the fight by racing a still-resolving player move, `CanvasHUDBars` inactive silently breaking the `bars` step, `comment` balloons fully invisible rather than just unanchored, and the authored `camera` step's follow not visibly panning), 4 fixed same day (433/433 xUnit after each), 1 filed unresolved (`docs/issues/unresolved/cinematic-camera-follow-not-visible.md`) — not yet re-confirmed in-game after the fixes; **re-tested same day, all four symptoms recurred completely unchanged** ("Nothing seems to have changed. All the same problem"), which is itself evidence against four independent misdiagnoses and for one shared root cause (or a stale build) -- rather than guess a fifth fix, added targeted `[CinematicDebug]` logging (0.12.197) at every decision point instead, including a watchdog on `CinematicManagerComponent.isCinematicRunning` (a coroutine stuck before `EndCinematicHud` would explain the hidden ability bar, unresponsive end-turn, and stuck post-death screen as one root cause) and a reflection dump of `gameplayCamera`/`cinematicCamera` for the camera-follow bug; 433/433 xUnit passing, deployed DLL's version string confirmed as 0.12.197 post-build. **Fourth in-game pass (0.12.198 log, 2026-08-21)**: ability-bar restoration fix confirmed working across three runs (item 2 resolved). Camera pan/zoom and follow both root-caused for real this time — the Lab's own `EmbeddedFightCameraPatches` (a full Harmony replacement of vanilla's mouse-pan `LateUpdate` for the Stage hole) never checked `isCinematicRunning` at all, so no camera-flag toggle was ever going to stop player drag/zoom; and `CompileCamera`'s follow relied on vanilla's `CameraFollowGroup`/`KeepTargetsOnCamera`, which a pre-existing patch (`EmbeddedFightKeepTargetsOnCameraPatch`) already disables for every Sandbox run because that math is fullscreen-viewport-based and wrong inside the embed hole (`docs/issues/resolved/sandbox-encounter-camera-autofocus-wrong.md`). Fixed 0.12.199: `EmbeddedFightCameraPatches` now blocks drag/zoom outright during a running cinematic, and camera follow is now a small Lab-native, hole-aware ticker (`EncounterCinematic.TickCameraFollow`) that averages the followed group's live world positions and drives the camera directly instead of reusing vanilla's known-wrong math. Comment balloon still unresolved — every resolution step logs success with no exception, so added `LogCommentContainerState` to check the same "inactive ancestor swallows Lab-embedded UI" pattern already confirmed for `canvasHUDBars`, rather than guess again. Death-stuck got a much narrower repro: fine every time when the fight starts via the authored trigger; stuck on a loss when it starts purely via `EncounterExploration` aggro range instead — and that repro's log has zero `[CinematicDebug]` lines at all, ruling out Phase 27's own code and pointing at a pre-existing exploration/AI interaction, filed separately as `docs/issues/unresolved/exploration-aggro-loss-soft-lock.md` rather than keep investigating it under this phase. 433/433 xUnit passing; deployed DLL confirmed fresh post-build. Awaiting the user's next `LogOutput.log` for the balloon, plus a from-scratch repro for the newly filed exploration issue. **[Vanilla Encounter Edit](docs/roadmaps/started/vanilla-encounter-edit.md)**: Phases 1–5 confirmed in-game (guarded campaign-load hook overriding a locked vanilla room end-to-end). **[Adventure Creator](docs/roadmaps/started/adventure-creator.md)**: Phases 1–6c confirmed in-game — `adventure` project type, from-scratch map editor (Phase 5), embedded Play on a dedicated save slot (Phase 4, real slot never touched), and a tavern/recruit-hero system ported fully to C# with no Lua involved (Phase 6c). Road-curve editor confirmed in-game 2026-08-19. **Phase 7b (Lab-authored encounters for Lab-authored quests) code complete**, ten same-day in-game bug fixes confirmed (encounter picker, spawn-overflow, FadeScreen dismiss, board/terrain/props timing, HexGridItem resync after a board resize, TilemapHack, Paralax foreground, `EmbeddedSceneHost` EventSystem ownership, a shared cinematic-curtain fix that also fixed a parallel Sandbox HUD-click bug, and units not blocking their own hex for pathing) — tilemap, camera, clicks, and pathing all confirmed working in-game. Two more fixes (exploration/trigger pockets never starting, then a false instant-win once they did — both the same underlying "Sandbox-only gate" pattern applied to Adventure Play) shipped same day, not yet confirmed. All eleven filed as individual issues in `docs/issues/` (ten `resolved/`, one `unresolved/` covering both exploration gaps) per the user's request; diagnostic logging added along the way has been trimmed back to the real fixes. **Phase 7a-i's reward-tier checkpoint confirmed in-game 2026-08-22** (0.12.212), as Stage 0 of a "Finish Adventure Creator" plan — winning the reward-tier test fight first crashed (`ScriptRuntimeException` converting a `bool` to `int` resolving the vanilla `rewards.itemChance.mid` config key, which aborted the reward cinematic and soft-locked the map with no rewards granted), root-caused to `AdventureQuestBuilder.ResolveIntConfig` requesting the wrong delegate type against a Lua closure that returns a real bool; fixed with a new `ResolveBoolConfig`, plus a dev-only SRDebugger `RewardTier` cheat (`AdventureCheats` category) to force the simple/complex branch without needing real hero levels. Re-tested with the cheat: user confirmed the complex tier paid more XP and gold than simple, no crash or soft-lock either time (`docs/issues/resolved/adventure-quest-item-chance-config-bool-int-crash.md`). 7a-ii (replacing `WolfRoad`'s own Lua entry with this C# port) is next. See [`encounter-fidelity-gaps.md`](docs/roadmaps/not-started/encounter-fidelity-gaps.md), [`custom-scripting-survey.md`](docs/roadmaps/not-started/custom-scripting-survey.md) (also records the standing "port a vanilla Lua system to C# on-touch" principle Phase 6c established), and [`shared-encounter-runtime-api.md`](docs/roadmaps/not-started/shared-encounter-runtime-api.md) (full research + 5-phase plan for what should be one shared API across Sandbox/Adventure Play/vanilla, raised 2026-08-19 after the fix chain above; Phases 1-3 done — Phase 1's gate-widen fixes confirmed in-game, Phase 2's `EncounterEnvironment.Apply` consolidation not yet confirmed in-game, Phase 3 a doc-only cross-reference pass. **Phase 4 (deferring Adventure-quest hero-spawn to `Stage.StartFight`) attempted then reverted same day** (LokrLab 0.12.187 → 0.12.188) after a confirmed in-game infinite-loading regression — spawning a unit in the same frame `Stage.StartFight` raises `FightStartedEvent` leaves it without a ready portrait, and `InitiativeBar.HighlightActiveUnit`'s unguarded null deref on that portrait aborts `stage.unitController`'s assignment (no per-listener try/catch in `Events.Raise`), crashing vanilla's own `Stage.Update()` every frame after; reverted to immediate spawn inside `InitializeEncounter`, unaffecting Phase 2's terrain/props/resync/exploration deferral; **revert confirmed in-game 2026-08-21** ("The fight works now.") — Phase 5 points at Encounter Creator's Phase 27 cinematics as the real long-term unifier) for open research. The vanilla-room-name-claim regression this chain put at risk is confirmed still working in-game. Full phase-by-phase history lives in each roadmap doc, not here. |
| SimpleUI | Stable (1.2.15) | UI library + docking + UiFileBrowser + UiCatalogue (scroll batches + drag-out drop + cursor ghost) + `UiTextField.WithVariants` (locale/variant chip, self-loads its initial option's text, only carves vertical space for a multiline field) + `UiTheme.GlobalFontScale` (static, live-update event, backs Lab Settings' font-size preset) |
| LokrEncyclopedia | Stable | One patch; no active changes |
| LokrModMenu | Stable (1.1.4) | BackQuote (`` ` ``) always opens mod menu even if cfg primary is an F-key |
| LokrPatch | Stable (1.0.20) | Base-game bug fixes; `[BepInDependency(LokrModAPI)]` for GameInputPoll only; party slot stow; progression-help clamp; EventSystem LateUpdate / achievement NRE guards; CinematicHelper null-unit guards (`OverrideAnimationI` / `PlayInstantAnimation`) plus Instant-Lua throw swallow so skip-fade cannot stick; runtime map DarknessBar HUD; assigns commented-out darkness global quests; null-safe SRDebugger MapCheats (per-instance registration, survives SRDebugger's own boot-time NRE — [`srdebugger-mapcheats-lost-after-boot-crash.md`](docs/issues/resolved/srdebugger-mapcheats-lost-after-boot-crash.md), confirmed in-game) + Ctrl+Shift+F8 debug panel + Ctrl+Shift+F3 Options via GameInputPoll |
| Documentation | Comprehensive | Update when architecture changes |

Breaking changes to public APIs (`CharacterAPI`, `ModAPI`, plugin GUIDs) will be documented in release notes. Patch changes are internal and don't break compatibility.

---

**Last updated**: 2026-09-14 — the user is planning a ground-up rewrite of
this whole plugin solution (the current codebase proved every content type
players wanted was moddable, but was built as a prototype); before that,
asked for finishing touches on small open items so the prototype has a
working reference for each. Audited every `docs/issues/unresolved/` entry
against current source rather than assume the doc's own "Proposed
solution"/"Intended fix" sections were still unapplied: `achievements-nre-on-atlas-load.md`,
`animator-pose-leaks-across-frames.md`, `campaign-override-quest-gated-enemies-missing.md`,
`cinematic-camera-follow-not-visible.md`, and `sandbox-forfeit-confirm-behind-settings.md`
turned out to already have their proposed fixes shipped in code (just
awaiting in-game confirm, correctly still filed unresolved per this repo's
own policy) — `cinematic-comment-balloon-not-visible.md` stays paused, per
the user's own earlier explicit request to stop investigating it. Two
genuine gaps found and closed: (1) `campaign-lab-encounter-vanilla-paralax-foreground.md` —
`AdventureQuestEncounterOverridePatch` already called `EncounterForeground.Hide()`
at both its own call sites, but `Hide()`'s own guard
(`!EmbeddedFightHost.IsActive && !AdventurePlay.IsActive`) made every one
of those calls a silent no-op for a real polaroid-started campaign fight
(neither flag is ever true there) — widened the guard to also proceed when
`EncounterEnvironment.AuthoredFloorLive` is set, the flag this exact path
already sets, so the existing calls now actually take effect; stays
`unresolved/` (Unity-only, no unit test possible) pending in-game confirm.
(2) [Atlas Creator](docs/roadmaps/started/atlas-creator.md) Phase 5 (atlas
music), previously not started: new `AtlasFileModel.Music` (Owner only,
same cue shape as `EncounterFileModel.Music`) plus a Setup music field
(`AtlasNodes.DrawMusicField`, mirroring `EncounterNodes.DrawMusicField`'s
convention without merging the two, since one is written against
`EncounterSession` and the other `AtlasSession`); reused `EncounterMusic`
rather than a second player — new `EncounterMusic.ArmAtlas` plays an
atlas's own cue and, critically, fixes `OnVanillaPlaylistStarted`'s
atlas-scene branch, which previously *unconditionally* stopped Lab music
whenever vanilla (re)started its own atlas playlist (every atlas load) —
exactly the leak this phase exists to close — to instead re-assert the
armed atlas cue when one is set. `AtlasRuntimePopulator.Populate` arms it
on every populate (load and switch-arrow cycle). Moved
[`atlas-no-custom-music.md`](docs/issues/unresolved-tested/atlas-no-custom-music.md)
to `unresolved-tested/` (new `AtlasFileModelTests` coverage for the schema
round-trip; the runtime path has no Unity-free test, same as the rest of
`EncounterMusic`). LokrLab 0.12.276, 617/617 xUnit; none of this pass
confirmed in-game yet.

**Prior update**, 2026-09-14 — [Lab UI localization](docs/roadmaps/started/lab-ui-localization.md) and [Lab UI settings](docs/roadmaps/started/lab-ui-settings.md), both raised same day from a player suggestion relayed by the user (localize the Lab's own editor chrome; a Lab-side settings panel with adjustable font size). Code complete for a first bounded pass, 617/617 xUnit passing, not yet confirmed in-game. `LokrLabApi.RegisterMenu` gained an optional `displayName` separate from its identity `name` (menu identity had to stay `"File"`/`"Edit"`/etc. since every project type's own `RegisterMenu` call matches against it) — only the shell's own bootstrap registration passes one, since `RegisterMenu` is idempotent by name and that registration always runs first. New `LabUiStrings` resolves Lab-chrome strings against `Mods/*/LabLocalization/lab_ui_<suffix>.txt` (purely file-based, no in-Lab authoring UI, per the user's explicit note), falling back to each call site's own English text; localized so far: the shell's File/View/Settings/Help menu labels, About, and the new Settings dialog itself. New `UiTheme.GlobalFontScale` (SimpleUI) drives `TitleFontSize`/`BodyFontSize` (now computed, previously fixed public fields — confirmed unused as settable fields repo-wide before the change); a new `LabFontScaleApplier` rescales every already-built `Text` under the Lab's canvas by the exact old-scale/new-scale ratio on change, so a live session updates immediately rather than only affecting newly-built widgets. Both settings persist via a plain BepInEx `ConfigFile` bind (`LabSettings`), reachable from a new **Settings** menu → **Lab Settings...** dialog (`LabSettingsPanel`).

**Prior update**: 2026-08-28 — Mid-unlock atlas switch no longer hides or destroys that polaroid (LokrLab 0.12.274). Parks stay live; unlock camera only runs on the atlas you are still viewing. Not yet confirmed — [`atlas-switch-loops-unlocking-padlock.md`](docs/issues/unresolved/atlas-switch-loops-unlocking-padlock.md).

**Prior update**, 2026-08-28 — Ctrl+Shift+F9 scene dump is always registered (LokrModAPI 1.0.2); auto-dump after scene load stays opt-in. Writes timestamped files so two atlas states can be compared.

**Prior update**, 2026-08-28 — Atlas switch also drops vanilla decorations (wasteland portal) after cycling away and back; deferred — [`atlas-switch-hides-vanilla-decorations.md`](docs/issues/unresolved/atlas-switch-hides-vanilla-decorations.md). Padlock loop on mid-unlock swap is the same class of switch leftover — [`atlas-switch-loops-unlocking-padlock.md`](docs/issues/unresolved/atlas-switch-loops-unlocking-padlock.md).

**Prior update**, 2026-08-26 — Save load opens vanilla; padlock FX stays off the vanilla atlas root and alive across switches; Owner camera restores after unlock (LokrLab 0.12.267). Keep-alive still looped the padlock on swap-back. Campaign Lab Paralax foreground filed, not fixed — [`campaign-lab-encounter-vanilla-paralax-foreground.md`](docs/issues/unresolved/campaign-lab-encounter-vanilla-paralax-foreground.md).

**Prior update**, 2026-08-26 — Owner atlas resting zoom matches vanilla unlock mid-range; unlock padlock canvases stay unstamped and in front; atlas arrows lock during Unlocking (LokrLab 0.12.266). Padlock still invisible in-game; zoom stuck after unlock; save load restored Owner — [`atlas-polaroid-unlock-art-and-save-slot.md`](docs/issues/unresolved-tested/atlas-polaroid-unlock-art-and-save-slot.md).

**Prior update**, 2026-08-26 — Beating a Lab polaroid restores that Owner atlas (unlock cinematic can fire) and the gold arrow's `Content` parent stays active (LokrLab 0.12.265). Confirmed return + unlock card in-game; padlock art, zoom, and mid-unlock swap still open — [`atlas-polaroid-unlock-art-and-save-slot.md`](docs/issues/unresolved-tested/atlas-polaroid-unlock-art-and-save-slot.md).

**Prior update**, 2026-08-26 — Atlas progress is bound to `SaveGame.saveGuid` so a new save in the same slot does not inherit beaten/unlock art; Adventure Node PNGs live in `nodes/<nodeId>/` (LokrLab 0.12.264). Confirmed new-save progress is isolated in-game; folder layout not separately confirmed — [`atlas-progress-leaks-across-saves.md`](docs/issues/unresolved-tested/atlas-progress-leaks-across-saves.md).

**Prior update**, 2026-08-26 — Atlas Owner switch no longer NREs in `CenterCameraOnAdventureJustUnlocked` and drops the Lab polaroid (LokrLab 0.12.263). Not yet confirmed in-game — [`atlas-polaroid-unlock-art-and-save-slot.md`](docs/issues/unresolved-tested/atlas-polaroid-unlock-art-and-save-slot.md).

**Prior update**, 2026-08-26 — Atlas polaroid unlock cinematic, locked/unlocked/beaten map sprites, save-slot thumbnail, and gold arrow (LokrLab 0.12.262). Not yet confirmed in-game — [`atlas-polaroid-unlock-art-and-save-slot.md`](docs/issues/unresolved-tested/atlas-polaroid-unlock-art-and-save-slot.md).

**Prior update**, 2026-08-26 — Encounter Creator Phase 29 confirmed in-game (LokrLab 0.12.261): already-there cinematic moves stay put; `nontrigger:1-3` plus `trigger` in a parallel block no longer double-books the starter. Moved [`encounter-cinematic-absolute-move-and-trigger-actor.md`](docs/issues/resolved/encounter-cinematic-absolute-move-and-trigger-actor.md).

**Prior update**, 2026-08-26 — Encounter Creator Phase 29 code complete (LokrLab 0.12.260, schema v26): optional absolute cinematic moves, `trigger` actor (pocket wake), Setup path preview. Confirmed in-game with the 0.12.261 follow-up — [`encounter-cinematic-absolute-move-and-trigger-actor.md`](docs/issues/resolved/encounter-cinematic-absolute-move-and-trigger-actor.md).

**Prior update**, 2026-08-26 — Hit-wake pocket cinematic freeze confirmed gone in-game (LokrLab 0.12.259). Moved [`hit-wake-cinematic-freezes-attack-animation.md`](docs/issues/resolved/hit-wake-cinematic-freezes-attack-animation.md). Phase 28 pocket nodes: cues on the pocket only; hit-wake waits until the attacker is idle.

**Prior update**, 2026-08-26 — Phase 28 pocket cues confirmed on hit-wake (LokrLab 0.12.258). 0.12.259: music/cinematic authoring is pocket-only; hit-wake cinematic waits until the attacker is idle ([`hit-wake-cinematic-freezes-attack-animation.md`](docs/issues/resolved/hit-wake-cinematic-freezes-attack-animation.md)). Moved [`encounter-pocket-aggro-skips-trigger-music.md`](docs/issues/resolved/encounter-pocket-aggro-skips-trigger-music.md).

**Prior update**, 2026-08-26 — Encounter Creator Phase 28 pocket nodes (LokrLab 0.12.258, schema v25). Aggro, trigger hex, and hitting a parked enemy share one wake path (music + cinematic). Setup has a Pockets folder; combatants and triggers pick a pocket from a dropdown. Not yet confirmed in-game — [`encounter-pocket-aggro-skips-trigger-music.md`](docs/issues/resolved/encounter-pocket-aggro-skips-trigger-music.md). Exploration aggro loss soft-lock confirmed gone; moved [`exploration-aggro-loss-soft-lock.md`](docs/issues/resolved/exploration-aggro-loss-soft-lock.md).

**Prior update**, 2026-08-26 — Campaign Lab in-fight victory/defeat banners confirmed in-game (LokrLab 0.12.257). Moved [`campaign-lab-encounter-skips-victory-defeat-screen.md`](docs/issues/resolved/campaign-lab-encounter-skips-victory-defeat-screen.md).

**Prior update**, 2026-08-25 — Campaign Lab in-fight victory/defeat banners (LokrLab 0.12.257). 0.12.256 stamped missing `OnLose` but left host `OnEnd` and, after Lab OnStart, `EnsureFightHud` cleared `runCinematics` so `ShowVictoryCoroutine` never played the banner (no fight-end `RunCinematic - PRE`). Campaign fights keep that flag; empty-arena hosts replace tester `OnEnd`/`OnLose`. Not yet confirmed in-game.

**Prior update**, 2026-08-25 — Campaign Lab authored floor at CreateBoard confirmed in-game (LokrLab 0.12.255). Moved [`campaign-lab-encounter-tiles-load-late.md`](docs/issues/resolved/campaign-lab-encounter-tiles-load-late.md). Settings confirm fill and alias dirty/save were already confirmed (0.12.254).

**Prior update**, 2026-08-25 — Campaign Lab floor stamps at CreateBoard (LokrLab 0.12.255). Vanilla `StartEncounterFight` plays OnStart before `StartFight`, so tiles applied at StartFight were 2–3s late; 0.12.254's sprite-patch widen did not fix it. Not yet confirmed in-game.

**Prior update**, 2026-08-25 — Campaign Lab floors, atlas Settings confirm fill, and alias dirty/save (LokrLab 0.12.254). Sprite/crop patches now run whenever `EncounterEnvironment.Apply` has set `AuthoredFloorLive`. `SweepNamedTableArt` skips `Background (1)` under HUD/`UISimpleModalDialog`. Aliases go through `LabAliasesDraft` until File → Save. Atlas File → Save nodes and Setup variant-click filter confirmed in-game (moved to `resolved/`). Settings confirm and aliases confirmed same day; tiles still late.

**Prior update**, 2026-08-22 — [Adventure Creator](docs/roadmaps/started/adventure-creator.md), Stage 0 of the "Finish Adventure Creator" plan: play-testing Phase 7a-i's reward tiers (winning a Lab-substituted `combat_wolfRoad` fight) crashed instead of paying out, with the adventure map soft-locked afterward (could not move to other nodes). `LogOutput.log` showed `ScriptRuntimeException: cannot convert a boolean to a clr type System.Int32` thrown from `AdventureQuestResultProvider.AddItemReward`, aborting vanilla's `RunCinematicCoroutine` mid-`ShowRewards` before rewards were granted or the quest/node was marked complete. Root cause: vanilla's `rewards.itemChance.mid` config key is a Lua closure that returns a real `bool` (confirmed against the dumped `sample-WolfRoad.lua.txt`'s own `and 1 or 0` conversion, which happens at the *call site*, not inside the closure) — `AdventureQuestBuilder.ResolveIntConfig` requested `Func<int>` against it, and MoonSharp's `ToObject<T>()` throws converting `bool` to `int` rather than implicitly converting the way Lua would. Fixed with a new `AdventureQuestBuilder.ResolveBoolConfig`, switching the item-chance gate to it. Also added a dev-only `RewardTier` SRDebugger cheat (`AdventureCheats` category, Ctrl+Shift+F3) so both the simple and complex reward branches can be exercised without leveling a real party past `starLimit.normal` (`PartyStars` is real save progression, not safe to fake by mutating hero data mid-test). 469/469 xUnit passing; LokrLab bumped to 0.12.212; deployed DLL confirmed fresh post-build. **Confirmed in-game same day**: the user re-won the same node using the new cheat and reported the complex tier paid more XP and gold than the simple tier, with no crash or soft-lock either time. Filed and resolved as [`docs/issues/resolved/adventure-quest-item-chance-config-bool-int-crash.md`](docs/issues/resolved/adventure-quest-item-chance-config-bool-int-crash.md). Stage 0 of the Finish Adventure Creator plan is complete; Stage 1 (the WolfRoad C# port, replacing vanilla's own `LoadData` entry) is next, pending the user's go-ahead.

**Prior update**, 2026-08-22 — [Adventure Creator](docs/roadmaps/started/adventure-creator.md) Phase 7a-ii (Stage 1 of "Finish Adventure Creator") code complete, LokrLab 0.12.213: a new `VanillaQuestPorts.WolfRoad()` (Unity-free) is a hand-verified field-for-field C# port of `sample-WolfRoad.lua.txt`, built through the exact same `AdventureQuestBuilder`/`AdventureQuestModel` pipeline Stage 0 already proved in-game -- a real vanilla quest gets no separate code path from a Lab-authored one. Checked two of the Lua's own fields rather than assume: `visual = "MidWolf"` (the map node's own graphic) is carried over via a new `AdventureQuestModel.Visual` -> `MapQuestDefinition.visual`; the `onReach` cinematic's `context.SetObject("variant", ...)` write is deliberately not, since a scan of every extracted Lua catalog file found no reader of a `variant` context key for a single-room quest (only `VillagePeril`'s own four-room picker consumes it). New `WolfRoadPortPatch` postfixes the same `LuaMapQuestDefinitionLoader.LoadData` `AdventureQuestInjectPatch` already hooks, but overwrites the `WolfRoad` dictionary entry outright rather than skip-on-collision -- the opposite of that patch's additive-only rule, deliberately, for this one already-verified real vanilla id. 2 new xUnit tests, 471/471 passing; deployed DLL confirmed fresh post-build. Not yet confirmed in-game -- next step is walking a node whose Forced quest is the literal vanilla id `WolfRoad` (not a Lab-authored id, and with no `LabEncounterId` so the real `combat_wolfRoad` room loads) in embedded Play with both party strengths.

**Prior update**, 2026-08-25 — Encounter Setup Settings gear gone in-game (LokrLab 0.12.253). Moved [`encounter-setup-settings-button-in-viewport.md`](docs/issues/resolved/encounter-setup-settings-button-in-viewport.md).

**Prior update**, 2026-08-25 — Encounter Setup `FightStartedEventHandler` skip confirmed (LokrLab 0.12.252). ArgumentOutOfRange / startFight callback gone. Moved [`encounter-setup-shows-fight-hud.md`](docs/issues/resolved/encounter-setup-shows-fight-hud.md). Settings gear still in the hole: [`encounter-setup-settings-button-in-viewport.md`](docs/issues/unresolved/encounter-setup-settings-button-in-viewport.md).

**Prior update**, 2026-08-25 — Encounter Setup HUD hide no longer `SetActive(false)` (LokrLab 0.12.250). 0.12.249 hid Settings / portraits / End Turn correctly but deactivated those GameObjects, so vanilla `UIFightNavController.GetState`, `CanvasHUDBars` cinematic tweens, and `InitiativeBar` fought every frame. Canvases are skipped from hole-fit and disabled instead. Confirmed in-game same day except the leftover `CreateInitiativePositions` OOR (0.12.251).

**Prior update**, 2026-08-25 — Low-risk issue pass (LokrLab 0.12.249): polaroid `preserveAspect`, Encounter Setup HUD hide, encounter-music reset on forfeit/atlas load. Portrait self-parent and MAP `portraitData` were already in Character Loader 1.1.30. Polaroid / music / HUD-hide visually confirmed in-game; Setup HUD hide then produced Lab editor NREs (fixed 0.12.250).

**Prior update**, 2026-08-24 — Atlas Lab Adventure Node inspector now has a loc-backed Brief Title next to Brief Description (LokrLab 0.12.248). English lives on the node in `atlas.json` (`briefTitle`); other locales go in the atlas project's `localizations/<suffix>.txt` via the same locale chip. File → Save writes English into `en_US.txt` so `UIAdventureBrief.Show` can read `ADVENTURE_BRIEF_<adventureId>_TITLE`. Empty leaves the linked adventure's (or vanilla's) title alone. Not yet confirmed in-game.

**Prior update**, 2026-08-24 — Polaroid-started Lab encounter clicks confirmed working (LokrLab 0.12.247). Same `ScreenHUD/Curtain` swallow as [`lab-embed-cinematic-curtain-blocks-all-clicks.md`](docs/issues/resolved/lab-embed-cinematic-curtain-blocks-all-clicks.md); `CinematicCurtainStartFightPatch` had still required Sandbox or Adventure Play. Moved [`atlas-campaign-curtain-blocks-clicks.md`](docs/issues/resolved/atlas-campaign-curtain-blocks-clicks.md). The same session's 0.12.246 exploration instant-win fence is also confirmed (the fight stayed up after the start cinematic); moved [`atlas-campaign-exploration-instant-win.md`](docs/issues/resolved/atlas-campaign-exploration-instant-win.md).

**Prior update**, 2026-08-24 — A polaroid-started Lab adventure whose boss used a Lab Encounter with exploration + an OnStart cinematic instantly won when the cinematic ended (LokrLab 0.12.246). Log showed the pocket parked (`1 pocket / 2 units`) then `krlegendsmap_roguelike` → rewards → victory. Same false instant-win as Adventure Play's 0.12.184 fence, but that fence still required `AdventurePlay.IsActive` / Sandbox embed -- a real campaign fight has neither. Fight-end now keys only off parked exploration members; the Stage.Update tick runs for any non-Sandbox live fight. Filed [`atlas-campaign-exploration-instant-win.md`](docs/issues/unresolved/atlas-campaign-exploration-instant-win.md). Not yet confirmed in-game.

**Prior update**, 2026-08-24 — Atlas Lab Adventure Node inspector now has a loc-backed Brief Description (LokrLab 0.12.245, LokrCharacterLoader 1.1.30). English lives on the node in `atlas.json`; other locales go in the atlas project's `localizations/<suffix>.txt` via the same locale chip as Adventure Lab. File → Save writes English into `en_US.txt` so `UIAdventureBrief.Show` can read `ADVENTURE_BRIEF_<adventureId>_DESCRIPTION`. Empty leaves the linked adventure's (or vanilla's) text alone. `AtlasLabContentLoader` merges atlas loc files after the adventure loader, so a non-empty atlas brief overrides. Not yet confirmed in-game.

**Prior update**, 2026-08-24 — [Atlas Creator](docs/roadmaps/started/atlas-creator.md) Owner atlas visuals confirmed in-game (LokrLab 0.12.243): custom ocean, Lab Map sprite without Forest camp, no leftover landscape, HUD and brief clicks intact. Polaroids stay under `CanvasTable` (World Space); baked ones hide with `SetActive`; Lab clones hide Forest `Content`/`AdventureUnlocked` and stamp the authored PNG. `Background (1)` / windmills / loose unlock canvases move under `__lokrVanillaAtlasRoot`. 0.12.244 removes `[AtlasDebug]` dumps and `AtlasBriefDebugPatches`. Issues moved to [`atlas-owner-background-not-visible.md`](docs/issues/resolved/atlas-owner-background-not-visible.md) and [`atlas-node-sprite-shows-forest.md`](docs/issues/resolved/atlas-node-sprite-shows-forest.md).

**Prior update**, 2026-08-24 — [Atlas Creator](docs/roadmaps/started/atlas-creator.md) CanvasTable keep. In-game 0.12.238 looked right until a Lab polaroid tap: `UIMainMenu.CloseWindow` NREs because vanilla `GameObject.Find("CanvasTable")` cannot see the canvas after it was reparented under the inactive vanilla root; brief cancel then spam-NREs `OpenWindow` so the popup is unclickable. Scene dump named the moved objects (`CanvasTable`, `Background (2)`, `CanvasWorldBlock`, …). 0.12.239 leaves CanvasTable active and only reparents polaroid descendants. Not yet re-confirmed in-game.

**Prior update**, 2026-08-24 — [Atlas Creator](docs/roadmaps/started/atlas-creator.md) one-active-atlas-root, HUD keep without swallowing table art. In-game 0.12.237 restored SELECT PARTY / ENCYCLOPEDIA but `moved 0` objects: a parent `GraphicRaycaster` was treated as HUD, so vanilla Forest and table stayed on the Owner atlas. 0.12.238 walks past raycasters, keeps `IUIWindow`/Overlay as whole subtrees, and deactivates baked polaroids on Owner atlases even when they were not reparented. Not yet re-confirmed in-game.

**Prior update**, 2026-08-24 — [Atlas Creator](docs/roadmaps/started/atlas-creator.md) one-active-atlas-root, HUD keep. In-game 0.12.236 showed the custom ocean and Chad polaroid, but reparenting swallowed `UIMainMenu` (SELECT PARTY / ENCYCLOPEDIA) because it is a Screen Space Camera `IUIWindow` with Images, not Overlay. Polaroid tap reached `SelectAdventure` then NREd in `UIMainMenu.CloseWindow` while opening the brief. 0.12.237 keeps `IUIWindow` / `UIManager` / HUD `GraphicRaycaster` up; polaroids still move as a unit. Not yet re-confirmed in-game.

**Prior update**, 2026-08-24 — [Atlas Creator](docs/roadmaps/started/atlas-creator.md) one-active-atlas-root rewrite. The prior per-`LateUpdate` `Renderer`/`Image` enabled-flag sweep (below) regressed further in-game: dimmed HUD buttons, a vanilla icon on top of ENCYCLOPEDIA, and an unclickable polaroid (`hidden=647`, the keep-list had grown to swallow something clicks depended on). Root-caused as the wrong layer entirely -- fighting vanilla's own animators every frame can never fully win. Replaced with structural reparenting: on first atlas scene load, every vanilla-only world subtree (table, decorations, baked polaroids) is walked once and moved under a synthetic `__lokrVanillaAtlasRoot`, moving a subtree only when nothing inside it must always stay up (no `Camera`/`EventSystem`/`FullMetagameSessionData`/`UIAdventureBrief`/Screen Space Overlay `Canvas` anywhere inside), so HUD/camera/brief are structurally protected instead of depending on a keep-list re-applied every frame. `AtlasRuntimePopulator.Populate` now does exactly one `SetActive` on that root plus one on a reusable `__lokrAtlasRoot_<id>` holding the current Owner's backdrop/clones; `OwnerArtGuard`'s LateUpdate re-hide is gone. Forest-under-Chad is fixed the same way structurally: instead of layering a Lab overlay GameObject on top of Forest (`AtlasPolaroidArt.cs`, deleted), a clone's own largest-area photo graphic has its sprite replaced in place, since a polaroid tap is driven by its own `Collider2D`/`OnPressOnTable`, not by graphic state. LokrLab 0.12.236; not yet confirmed in-game.

**Prior update**, 2026-08-24 — Atlas Owner: Forest polaroid SR on the arrow GO is now hidden; leftover ScreenSpaceCamera decorations (windmill sail) suppressed every LateUpdate. Not yet confirmed in-game. LokrLab 0.12.235.

**Prior update**, 2026-08-24 — Boss-node WolfRoad win from a modded Owner atlas now ends the run (rewards → victory → atlas). Confirmed in-game; moved [`lab-boss-win-returns-to-map.md`](docs/issues/resolved/lab-boss-win-returns-to-map.md). Polaroid start + authored map + intro cinematic were already confirmed the same day. Atlas Phase 1 (beat one polaroid to unlock another) is still untested. LokrLab 0.12.231.

**Prior update**, 2026-08-24 — Winning WolfRoad on a Lab `boss` node paid map rewards and stayed on the map. Vanilla adventure-end is quest-authored (`KrumThrone` → `GoToNextAdventure`); WolfRoad only `ShowRewards`s. Lab maps can put any combat on `boss`. After rewards, `onWinCombat` now `GoToVictoryScreen` when `IsNodeBossI()` (`LastNodeVisited == boss`) — atlas after Done, not the vanilla metagame hub. Cinematic skip-fade confirm moved [`wolfroad-intro-cinematic-black-screen.md`](docs/issues/resolved/wolfroad-intro-cinematic-black-screen.md). Filed [`lab-boss-win-returns-to-map.md`](docs/issues/resolved/lab-boss-win-returns-to-map.md). LokrLab 0.12.231.

**Prior update**, 2026-08-24 — WolfRoad intro cinematic after a polaroid-started Lab adventure: skip-fade stuck on black. Log: vanilla `combat_wolfRoad`, skip DoFade, missing `wulf02`/`wulf04`, NRE in `PlayInstantAnimation` aborting `RunCinematicCoroutine` before `FinishSkip`. Root cause: Phase 7a-ii omitted the Lua `onReach` `variant` context write after a Lua-catalog scan; `CheckCanSpawn` still matches that key on spawn rows. Restored via `AdventureQuestOnReachRules`; LokrPatch 1.0.20 also no-ops null `PlayInstantAnimation` and swallows Instant Lua throws. Polaroid empty-Forest start confirmed in-game (moved [`atlas-polaroid-starts-empty-forest.md`](docs/issues/resolved/atlas-polaroid-starts-empty-forest.md)). Filed [`wolfroad-intro-cinematic-black-screen.md`](docs/issues/resolved/wolfroad-intro-cinematic-black-screen.md). LokrLab 0.12.230.

**Prior update**, 2026-08-24 — [Atlas Creator](docs/roadmaps/started/atlas-creator.md): 0.12.228 polaroid-start rewrite still failed in-game. On-disk Owner atlas `atlas_n1adxk` correctly points at `test_cwykzd` (`authoredMap` start/boss/road). Log: Lab 0.12.228 loaded, `startedAdventure` `test_cwykzd`, then only `Processing Node start` (Forest's start node; Lab `boss` never appeared). The live-map gate used `MonoSingleton<NewMapManagerComponent>.Instance.map`, and the same log already warned that singleton was missing on the atlas scene. Fixed 0.12.229: parent-walk live-map check plus an apply log line. Confirmed in-game same day ([`docs/issues/resolved/atlas-polaroid-starts-empty-forest.md`](docs/issues/resolved/atlas-polaroid-starts-empty-forest.md)).

**Prior update**, 2026-08-24 — [Atlas Creator](docs/roadmaps/started/atlas-creator.md): selecting a Lab adventure from a modded Owner atlas started an empty Forest map. `AdventureMapPreparePatch` only rewrote the host `mapPrefab` when a Lab `AdventureSession` was open (embedded Play); a real polaroid uses vanilla `SelectAdventure` and never opens a session, so Forest's node graph stayed while the Lab assigner injected node ids that do not exist there. Fixed 0.12.228: live map loads (`NewMapManagerComponent.map`) stamp the authored layout from Play's session or `GameManager.CurrentAdventure` on disk. Polaroid clones also set `adventureId` before `SetActive`. 4 new `AdventureMapRulesTests`; filed [`docs/issues/resolved/atlas-polaroid-starts-empty-forest.md`](docs/issues/resolved/atlas-polaroid-starts-empty-forest.md).

**Prior update**, 2026-08-23 — [Atlas Creator](docs/roadmaps/started/atlas-creator.md) Phase 1 unlock is one required node (`RequiredNodeId` dropdown, LokrLab 0.12.227), not a list. Not yet confirmed in-game.

**Prior update**, 2026-08-23 — [Atlas Creator](docs/roadmaps/started/atlas-creator.md) Phase 1 Required nodes inspector is now an add/remove row list (LokrLab 0.12.226), not a comma-separated field. Not yet confirmed in-game.

**Prior update**, 2026-08-23 — [Atlas Creator](docs/roadmaps/started/atlas-creator.md) Phase 1 unlock is now node-to-node (`RequiredNodeIds`, LokrLab 0.12.225): beating one atlas node unlocks another, so hot-swapping an adventure on either node does not retarget the gate. Node ids are editable; the tree folder is named Adventures. Not yet confirmed in-game.

**Prior update**, 2026-08-23 — [Atlas Creator](docs/roadmaps/started/atlas-creator.md) Phase 1 unlock requirements moved from the adventure onto each Atlas Adventure Node (LokrLab 0.12.224), per the user: the atlas already owns placement/sprite/`AdventureId`, and the same adventure should be gateable differently per atlas. `AdventureManager.IsUnlocked` now reads the current atlas node's `RequiredAdventureIds`. Not yet confirmed in-game.

**Prior update**, 2026-08-23 — [Atlas Creator](docs/roadmaps/started/atlas-creator.md) Phase 4 overlay NRE confirmed gone in-game (LokrLab 0.12.223). Phases 2–4 are now in-game confirmed; Phase 1 (adventure unlock progression) is the remaining atlas-roadmap item, code complete but not yet play-tested. Filed overlay as [`docs/issues/resolved/atlas-switch-overlay-label-graphic-nre.md`](docs/issues/resolved/atlas-switch-overlay-label-graphic-nre.md).

**Prior update**, 2026-08-23 — [Atlas Creator](docs/roadmaps/started/atlas-creator.md) first in-game atlas-screen pass: vanilla Extension + Lab-authored Owner polaroids appeared at their Lab-authored positions. `LogOutput.log` showed a `NullReferenceException` in `AtlasSwitchOverlay.BuildLabel` on both atlas-scene loads -- Unity refused `Text` on a GameObject that already had `Image` ("A GameObject can only contain one Graphic component"), so `GetComponent<Text>()` was null and the overlay aborted after the left arrow (population already ran, which is why gameplay was unaffected). Fixed 0.12.223 by putting `Text` on a child, matching `BuildArrowButton` / `ModMenuOverlay`. Filed as [`docs/issues/resolved/atlas-switch-overlay-label-graphic-nre.md`](docs/issues/resolved/atlas-switch-overlay-label-graphic-nre.md). Not yet re-confirmed -- next step is opening the atlas and confirming Left / label / Right appear and cycle both ways with no NRE.

**Prior update**, 2026-08-23 — [Atlas Creator](docs/roadmaps/started/atlas-creator.md) Phase 3 first in-game pass: placing a node, File → Save, and reopening the project left the node gone. On-disk `atlas.json` still had `"nodes": []`. Root cause: `LabSaveUx.TrySaveCurrent` (File → Save / Ctrl+S / the unsaved-changes prompt) had Character / Ability / Encounter / Adventure write branches and then fell through to `ClearDirty()` for everything else, so Atlas never called `AtlasSession.TrySave` -- the same miss Encounter and Adventure each hit on their own first land. Placement itself was fine (in-memory `AtlasFileModel.Nodes` was mutated; `TrySave` already serialized it). Fixed 0.12.222 with an `AtlasSession` branch mirroring Adventure's. Filed as [`docs/issues/resolved/atlas-save-does-not-write-nodes.md`](docs/issues/resolved/atlas-save-does-not-write-nodes.md). Not yet re-confirmed in-game -- next step is placing a node, saving, and reopening the same Atlas project.

**Prior update**, 2026-08-23 — [Atlas Creator](docs/roadmaps/started/atlas-creator.md), a new roadmap split out of [adventure-creator.md](docs/roadmaps/started/adventure-creator.md) Phase 1j/1k, requested by the user to finish the atlas side of Adventure Creator plus real adventure-to-adventure unlock progression. Design discussion first settled a key reversal: the Atlas project owns node placement (position + sprite + `AdventureId`), not the adventure -- an earlier `AdventureFileModel.ShowOnVanillaAtlas`/`VanillaAtlasX`/`VanillaAtlasY` pass (plus a Lab-launch bridge for tapping an injected polaroid) was built, then fully reverted once the user clarified real gameplay must never route through the Lab, and that vanilla's own unmodified `SelectAdventure` already works correctly once `AdventureDefinitionInjectPatch`'s existing always-unlocked registration is in place -- no bridge needed at all. Landed two independent features, both code complete same day, LokrLab 0.12.221, 488/488 xUnit passing (up from 482 at session start): **(1) Adventure unlock progression** -- `AdventureFileModel.RequiredAdventureIds` gates an adventure behind other Lab adventures being beaten first, deliberately without inventing new achievement ids (this codebase has an established "do not invent Steam achievements" policy the Character Lab's hero-unlock dropdown already follows, and vanilla's own adventure-chain unlock is achievement-based with no id for a brand-new modded adventure to reference). Backed by a new `AdventureProgressStore` per-save-slot JSON sidecar (no mod-owned persisted save state existed anywhere in this codebase before this), a `VictoryWindow.Awake` Prefix recording real-campaign wins, an `AdventureManager.IsUnlocked` Postfix enforcing the requirement, and a second win hook in `AdventurePlay.HandleTransition` (since Play's own scene-transition interception means `VictoryWindow.Awake` never runs during embedded Play at all) so an author can test an unlock chain entirely on slot 99, which `AdventureSaveIsolation.TryEnter` now also wipes each Play session. **(2) The Atlas Lab project type** -- `AtlasFileModel` with Owner mode (a real atlas identity: background/bounds/display order plus its own core node list) and Extension mode (no identity of its own, just contributes nodes onto an existing atlas id, including the reserved id `vanilla`); `AtlasCollisionRules` (pure, unit-tested) merges an atlas's own core nodes with every matching Extension's nodes and keeps a deterministic alphabetical-by-`AdventureId` winner when two overlap; `AtlasCampaignRegistry` does the cross-mod disk scan plus a collision-filtered node resolver; a reworked `AtlasPolaroidInjector` populates the real vanilla atlas with real per-node sprite art (a documented best-effort heuristic locates each polaroid's own unnamed photo `Image`, since `AdventurePolaroid`'s three named `Image` fields are lock-state overlays, not the thumbnail); a full Setup board (`AtlasMapBoard`/`AtlasSetupViewport`, forked from `AdventureMapBoard`'s pan/zoom core, Select/Place only -- no roads, since polaroids have no connectivity graph) with a per-node sprite picker, a hot-swappable `AdventureId` dropdown, and a read-only reference layer for Extension mode (including a hardcoded vanilla bounds box, `AtlasMapRules.VanillaMinX`/etc, sourced from the same 2026-08-22 diagnostic dump the earlier reverted pass used); and `AtlasRuntime`/`AtlasRuntimePopulator` for live custom-atlas switching -- `CameraAtlasController.collider2d`/`leanZoom` are both public fields (confirmed against the decompiled source, no reflection needed) so pan bounds and the backdrop swap live, vanilla's own baked polaroids hide, and clones spawn for whichever atlas is active -- plus `AtlasSwitchOverlay`, a screen-anchored Left/Right pair built as plain UGUI directly in the atlas scene (following `ModMenuOverlay`'s own injection convention, not SimpleUI's Lab-shell widgets) that only appears once at least one Owner atlas exists, cycling vanilla + every Owner atlas by `DisplayOrder` with wrap-around. One test Extension project (`test_atlas_ext`, targeting `vanilla`, pointing at the real `test_cwykzd` adventure) is hand-authored on disk for the first in-game checkpoint. **Nothing in this update is confirmed in-game yet** -- next steps are: beating one Lab adventure to confirm a `RequiredAdventureIds`-gated one unlocks; opening the real atlas with `test_atlas_ext` installed and confirming the injected polaroid works end to end with no Lab involvement; authoring a real Atlas project (both modes) through the new Setup UI; and creating a real Owner atlas to confirm the switch-arrow overlay appears and cycles correctly.

**Prior update**, 2026-08-22 — [Adventure Creator](docs/roadmaps/started/adventure-creator.md) Phase 7a-ii confirmed in-game, LokrLab 0.12.215. First in-game pass used the test adventure's existing combat node, but that node's `questGroups` entry actually referenced `lab_quest_1` (a Lab-authored quest injected additively by `AdventureQuestInjectPatch`, reusing the same `combat_wolfRoad` room) rather than the literal vanilla id `WolfRoad` -- the fight and rewards worked fine (same shared `AdventureQuestBuilder` pipeline), but the map node kept showing the generic `Combat` flag instead of `MidWolf` since `lab_quest_1` was never authored with a `visual`. Root-caused with a temporary `WolfRoadVisualDiagnosticPatch` (postfixing `NewMapManagerComponent.InitializeNodes`/`MapNodeDataComponent.RevealNode`) plus the decompiled `MapManager.GetMapQuestDefinition` (a plain, uncloned dictionary lookup by id) -- confirmed `WolfRoadPortPatch` itself fired correctly every time and produced a `MidWolf`-visual object, it just was never bound to any node in this test adventure. Not a code bug: fixed by pointing `questGroups[0].quests` at the literal id `WolfRoad` instead of `lab_quest_1` directly in the test adventure's `adventure.json`. Re-tested: log showed `node.visual=MidWolf(Clone) active=True`, user confirmed the wolf graphic renders. Diagnostic patch removed post-confirmation; 471/471 xUnit passing. Stage 1 of "Finish Adventure Creator" is complete; Stage 2 (Atlas polaroid injection research) is next.

**Prior update**, 2026-08-22 — [Encounter Creator Phase 27](docs/roadmaps/started/encounter-creator.md), first Adventure Play test of a trigger cinematic: start cinematic and exploration both worked, but the trigger cinematic left only the initiative bar visible afterward -- no ability bar, no way to end turn -- the same symptom the "ability-bar restore" fix was supposed to have already closed out, but that fix had only ever been confirmed in Sandbox. `LogOutput.log` showed no exception in either the working or broken run, so read vanilla's own decompiled `CinematicHelper`/`PowerBarsVisibility` source instead of adding more logging, and found the earlier fix was never actually capable of working: `CinematicHelper.SetIngameHudVisibility(bool)` compiles to a single field write, `PowerBarsVisibility.Instance.isActive = value` -- it never calls `ShowHud()`/`ShowPowerBarButtons()` at all, so it could never have unstuck a `hidingHUD` flag left true by an earlier hide whose tween's `OnComplete` never ran (`ShowPowerBarButtons()` itself no-ops while `hidingHUD` is true). The three "confirmed working" Sandbox runs were the race clearing in time on its own, not the fix. `SandboxFightControls.EnsureFightHud(Stage)` already exists, is already `internal` specifically so other contexts can reuse it, and already does this correctly (`hidingHUD = false`, `ShowHud()` -- which only checks `isActive`, bypassing the gate entirely -- then `ShowPowerBarButtons()` for the active unit). Fixed `EncounterCinematic.Play`'s trailing restore to call it directly, applying uniformly to Sandbox, Adventure Play, and a real campaign fight like the rest of that method. 469/469 xUnit passing; `LokrLab` bumped to 0.12.211; deployed DLL confirmed fresh post-build. **Confirmed in-game same day**: the user retested the same Adventure Play combat node and trigger; the ability bar and end-turn came back correctly ("This seems to have worked"). Filed and resolved as [`docs/issues/resolved/adventure-play-trigger-cinematic-ability-bar-stuck-hidden.md`](docs/issues/resolved/adventure-play-trigger-cinematic-ability-bar-stuck-hidden.md).

**Prior update**, same day — [Custom Languages](docs/roadmaps/started/custom-languages.md): the user asked whether the Lab's locale chips default to whatever language is currently selected in-game. They didn't -- every `WithVariants` call site across Character, Ability, Encounter, and Adventure hardcoded `LabLocFiles.English` as the initial chip selection, so a translator working entirely in a non-English language still had to swap every chip away from English by hand. Fixed with a new `LabLocFiles.CurrentDefault` computed property that resolves the game's active `LocalizationManager.currLanguageCode` to a suffix (via a new public `CharacterAPI.TryGetLanguageSuffix`, a thin wrapper around the runtime loaders' own `LocaleFileSuffixes.TryGetSuffix`) and falls back to English if that suffix isn't one `AllSuffixes` actually offers; `LabLocFiles` stays Unity-free by taking this as an injected `Func<string>` resolver, wired once in `LokrLabPlugin.Awake` — the same bridging pattern `RegisterExtraSuffix` already used. Replaced every hardcoded `LabLocFiles.English` initial-chip argument (Character Name/Description, Ability envelope fields + Modifier Title/Description, Encounter cinematic comments, Adventure Brief Title/Description) with `CurrentDefault`, including the "reset when a genuinely different item is opened" paths (`CharacterGeneralPanel.Refresh`, `AbilityEditorForm.RefreshLocalizationFields`) — left every "preserve whichever locale the user already has selected" fix from earlier bugfix rounds untouched, and left the handful of `LabLocFiles.English` comparisons that mean "is this the field's own always-present backing storage" (not "what's the default") unchanged, since those aren't about the chip's starting selection. 469/469 xUnit passing; `LokrCharacterLoader` bumped to 1.1.29, `LokrLab` to 0.12.210; both deployed DLLs confirmed fresh post-build. **Confirmed in-game same day**: opening a Lab project while the game is set to a non-English language now starts every locale chip on that language instead of always on `en_US`.

**Prior update**, same day — a full restart with Ukrainian selected came back up in Ukrainian, and switching back to another language afterward also worked -- confirming `UserSettings.Language` persistence round-trips a custom numeric `LanguageCode` across process restarts, not just within a session. This closed out in-game confirmation for Phases 1-5; only Phase 6 (device-culture default landing on `UK` for a `uk`/`uk-ua` system locale) remains, deferred since it isn't practically testable without changing the host OS/Steam locale.

**Prior update**, same day — Phase 5 confirmed in-game: the Character Lab's Name field locale chip offered `uk` alongside the vanilla 16 for an existing character (Assassin); the user authored a Ukrainian name through the chip, saved, switched the game to Ukrainian, and confirmed the translated name rendered in-game -- validating `LabLocFiles.AllSuffixes`' extension and `CharacterLabContentLoader`'s registry-aware suffix merge end to end, with no further fixes needed.

**Prior update**, same day — launched with the dev-only Ukrainian smoke stub (`Mods/LokrCharacterLoaderDevTest/Languages/uk.json` + `smoke_uk.txt`) installed. User confirmed **Українська** appears in the Options language list and, after selecting it, `BUTTON_YES`/`BUTTON_NO` render as "Так"/"Ні" in real Cyrillic glyphs rather than tofu -- validating disk discovery (`LanguageFileLoader`), the zero-patch Options picker/`UserSettings` persistence path, and the `FontBorrow: RU` font-cache fallback (`LocalizationFontAssetGetConfigPatch`) all at once, with no further fixes needed.

**Prior update**, same day — the previous localization work made every existing base-game language easy to translate, but the user separately asked to add a language the game doesn't ship at all -- Ukrainian, as the test case. `LocalizationManager.LanguageCode` is a closed, hardcoded 16-value enum, so this needed real engine work, not just KV files. Scope locked to **engine only**: this repo ships the platform (registry, picker/persistence fix-ups, font fallback, Lab locale chip extension); a translator ships their own `Mods/` folder with the actual Ukrainian strings, same as any other mod content -- this repo never hosts or releases that translation. New `LokrCharacterLoader.LanguageRegistry`/`CharacterAPI.RegisterLanguage` assign a registered language (e.g. `Id: "UK"`) an unused `LanguageCode` int and keep every closed vanilla surface in sync via three small Harmony patches (`LanguageRegistryPatches.cs`): `LocalizationHelper.LanguageName` (translator-friendly `LANGUAGE_UK_NAME` key instead of a raw int), `LocalizationFontAsset.GetConfig` (borrows a real vanilla language's font, e.g. Ukrainian borrowing Russian's Cyrillic font, instead of throwing `KeyNotFoundException`), and `GetDefaultLanguageForDevice` (merges registered device cultures into `cultureInfoMapping`). A genuine surprise found while implementing, not assumed going in: the Options picker's confirm callback and `UserSettings.Language`'s persistence needed **zero patches**, because `Enum.ToString()`/`Enum.TryParse` already round-trip an undefined enum value's raw underlying int transparently (documented .NET behavior) -- `LocalizationManagerPatches.Prefix` only needed to sync the registry into `availableLanguages`/`fileNamesMapping` on every `Load()` call and fall back to English for a since-uninstalled language's stale saved selection. New `Mods/*/Languages/*.json` disk-discovery convention (`LanguageFileLoader`, no C# required) plus `LocaleFileSuffixes.TryGetSuffix` fixed all four Lab content loaders, which previously would have silently skipped a registered language's own `localizations/uk.txt` entirely. `LabLocFiles.AllSuffixes` (the option list every locale chip offers) now appends registered languages' suffixes via a new `RegisterExtraSuffix`, bridged from `CharacterAPI.GetRegisteredLanguages()` at `LokrLabPlugin.Awake` (kept `LabLocFiles` itself Unity-free for its existing xUnit coverage). A dev-only Ukrainian smoke stub (`Languages/uk.json` + two translated strings, `BUTTON_YES`/`BUTTON_NO`) was dropped into a local `Mods/LokrCharacterLoaderDevTest/` folder to validate disk discovery and give every phase something real to exercise -- not shipped in this repo. 469/469 xUnit passing (4 new `LabLocFiles.RegisterExtraSuffix` tests); `LokrCharacterLoader` bumped to 1.1.28, `LokrLab` to 0.12.209; both deployed DLLs confirmed fresh post-build. Not yet confirmed in-game -- next step is launching the game, confirming Українська appears in Options, selecting it, and confirming the two smoke strings render in Cyrillic.

**Prior update, 2026-08-22** — Easy Lab localization, third bugfix round: after the second round's fixes (below), the user reported the Assassin's Description now loaded correctly, but Name was still blank -- and typing into it produced no visible text or cursor at all. The screenshot showing Description working while Name didn't, with both fields wired identically through `WithVariants`, pointed at something specific to the two fields' actual difference: Name is a single-line field at `FixedHeight(30f)`; Description is `multiline: true` at `FixedHeight(60f)`. Root cause: `WithVariants` reserved a fixed 18px vertical strip at the *bottom* of the text rect for the chip (`offsetMin.y += VariantChipHeight + VariantChipMargin`), unconditionally, on every field -- fine for a 60px multiline box with height to spare, but on a 28-30px single-line field this left as little as ~8px of usable vertical space for the field's own text component, after also accounting for the pre-existing 2px top/bottom padding -- squeezing the one line of text (and the caret) down into a sliver too short to render or notice, which is indistinguishable from "blank" and "can't see myself typing" from the outside even though the `InputField` was loading and accepting input correctly the whole time. This is not Character-specific: every other single-line field using `WithVariants` (Ability envelope Name, Encounter cinematic comment Text, Adventure Brief Title -- all `FixedHeight(28f)`) carried the identical latent bug, just not yet reported. Fixed at the `WithVariants` level: the vertical reservation is now conditional on `InputField.lineType != InputField.LineType.SingleLine`, so only genuinely multiline fields lose bottom height to the chip; single-line fields keep their full height for text (vertically centered as before) and lose only the pre-existing horizontal strip on the right, which was already enough on its own to keep typed text from running underneath the chip. 465/465 xUnit passing (no test coverage possible for this one -- it's pure Unity `RectTransform` layout math with no Unity-free unit under test); SimpleUI bumped to 1.2.14; deployed DLL confirmed fresh post-build. **Confirmed in-game**: Assassin's Name field now loads and accepts typing correctly, and the user separately checked localization fields on the other project types (Ability, Encounter, Adventure) and confirmed those work too -- closing out this feature's bugfix chain.

**Prior update, 2026-08-22** — Easy Lab localization, second bugfix round: after the chip-swap-reset fix below, the user reported the Name field still wasn't loading and asked about "weird lines" in `localizations/en_US.txt`. Both had real, separate root causes. (1) **File corruption**: `LabLocFiles.Escape` never escaped a real newline character, but vanilla's own `LocalizationManager.Load` explicitly unescapes a literal two-character `\n` sequence back into a real newline (`Regex.Replace(text2, "\\\\n", "\n")`, confirmed against the decompiled source) after matching its own per-line regex -- so a raw, un-escaped newline in a value (e.g. from Description, which is `multiline: true` so Enter inserts a line break rather than ending edit) split one KV entry across two physical lines. The head half kept matching the key pattern and got cleanly replaced on the next edit, but the orphaned tail half never matched any key pattern and accumulated as permanent garbage lines forever -- exactly the "weird lines" seen in Assassin's `en_US.txt` (`English Assassin"`, `Assassin"`, `asd"` with no key prefix), traced to an original legacy-imported Description of `"\nAssassin"` (a leading newline) plus later edits. Fixed `Escape`/`Unescape` to normalize CRLF/CR to LF and escape/unescape real newlines as the literal `\n` two-char sequence, matching vanilla's own convention exactly (quote escaping is unchanged, matching `TextEscaping.KvEscape`'s own documented cosmetic-only trade-off since neither format's reader unescapes it back); manually cleaned Assassin's corrupted file (only one affected, confirmed by scanning every Lab project's `localizations/*.txt` for lines not matching the KV pattern). (2) **Name still blank**: traced through the Character Lab's two independent Properties UIs (`PropertiesCategoryHost` for the Node Tree, and the legacy `PropertiesWorkstationScene`/its "Properties" workspace tab, now dead code behind a placeholder) to rule out a dual-build hazard, then found the real bug in `UiTextField.WithVariants` itself: it wires the chip and sets `CurrentVariant`, but never actually calls `load()` to populate the field's starting text -- it silently keeps whatever `defaultText` was passed to `Create` (empty, for every current call site) and relies entirely on a separate, later caller-triggered refresh to fill it in. This "worked" only because every call site happened to be followed by a refresh close enough in the same frame; `PropertiesCategoryHost`'s own post-load refresh path (`HomeWorkstationScene.RefreshCurrentCharacterPanels` → `PropertiesWorkstationScene.RefreshAll` → `PropertiesCategoryHost.RefreshAll`) is a no-op until the host has been built at least once (i.e. until the user has clicked into a Properties category node at least once that session) -- switching characters via Home's recent-characters list before that first click left the eventually-built field showing nothing, with no later event to correct it. Fixed at the root: `WithVariants` now calls `load(initial)` immediately so every field is correct the instant it's built, and `PropertiesCategoryHost.Show` now also refreshes the category being shown from `CharacterSession.Profile` right before making it visible, so display is correct independent of build/load ordering. 3 new regression tests (`LabLocFilesTests`: newline round-trip, orphan-line-free replace, CRLF normalization); 465/465 xUnit passing; SimpleUI bumped to 1.2.13, LokrLab to 0.12.208; both deployed DLLs confirmed fresh post-build. Not yet re-confirmed in-game.

**Prior update, 2026-08-22** — Easy Lab localization bugfix: the first in-game test (an existing character, "Assassin") surfaced two symptoms that turned out to share one root cause — the English name field appearing not to hold its value, and any field with a locale chip snapping back to `en_US` on Enter/commit even while viewing another locale. `CharacterProfileService.SetLocalizedName`/`SetLocalizedDescription` route through the same shared `MarkDirtyAndRefresh()` convention every other Character field setter uses (so unrelated panels like Hero Roster stay in sync), which calls `CharacterGeneralPanel.Refresh()` on every single commit -- and `Refresh()` was unconditionally resetting the Name/Description chips back to English and reloading English's own text each time, regardless of which locale the user was actually viewing/editing. Typing a translation and pressing Enter (or the locale chip's own swap, which commits the outgoing locale before loading the incoming one) triggered exactly this reset mid-edit. Confirmed via the live `character.json`: a real `es` translation (`"sad"`/`"asd"`, clearly test text) was correctly persisted to disk the whole time -- the bug was purely the on-screen chip/field snapping back, not a save-path defect. Fixed by having `Refresh()` track the last-refreshed `CharacterProfile` and only reset the chip to English when the profile identity actually changed (a different character opened); a routine same-profile refresh now re-fetches whichever locale is already selected instead, a no-op unless something external changed that locale's data. Audited the other three loc-chip call sites (Ability envelope/modifier fields, Encounter cinematic comments, Adventure briefs) for the same pattern -- none are affected, since all three were already written to call `LabSaveUx.MarkDirty()` directly instead of a full-refresh/rebuild cycle, precisely to avoid this class of bug (see each one's own `WithVariants` remarks). 462/462 xUnit passing; LokrLab bumped to 0.12.207; deployed DLL confirmed fresh post-build. Not yet re-confirmed in-game.

**Prior update, 2026-08-22** — Easy Lab localization: every player-facing Lab field a translator would need is now loc-backed through one shared primitive instead of a separate Localization panel. SimpleUI 1.2.12 adds `UiTextField.WithVariants` — an opt-in small chip hanging off a field's bottom-right corner (default caption `en_US`); clicking it opens a compact popup of caller-supplied options, and picking one commits the field's current text against the option being left (even mid-edit) before loading and showing whatever the new option's own text is (empty if untranslated). SimpleUI itself has zero knowledge of locales, loc keys, or files — it only provides the chip, the popup, and the load/commit hooks; a new `ResetVariant` lets a host force the field back to a given option/text without running those hooks, for refreshing the whole field from a different backing object (switching which character/ability/etc. is being edited) rather than a user-driven swap. New shared `LokrLab.LabLocFiles` owns the on-disk convention every Lab project type now shares: one `<project>/localizations/<suffix>.txt` per locale (16 suffixes, English first), `"KEY" = "VALUE"` lines matching vanilla's own format, with generic `Upsert`/`Read`/`RemoveKey`/`ReadAll`/`WriteAll`/`LoadAll`/`SaveAll`/`GetLocalizedValue`/`SetLocalizedValue` helpers so Ability/Encounter/Adventure all share one implementation instead of three. A project's own runtime loader (`CharacterLabContentLoader`/`AbilityLabContentLoader`, both already existing) now reads `localizations/<suffix>.txt` first, falling back to a leftover pre-this-feature root `localization_<suffix>.txt` if the new file is missing — no destructive boot-time file move; the next real Lab save for that project naturally supersedes the old file (writes to the new location, deletes the stale root copy) and this fallback read path is what any not-yet-resaved project uses in the meantime. Two brand-new loaders, `EncounterLabContentLoader` and `AdventureLabContentLoader` (both in `LokrCharacterLoader`, no fallback needed since neither convention pre-dates `localizations/`), extend that same merge to Encounter cinematic comments and Adventure atlas briefs, which had no runtime loc loader at all before today. Per-project wiring: **Character** — `CharacterGeneralPanel`'s Name/Description fields get the chip directly; the separate `CharacterLocalizationPanel` Properties category is deleted entirely (all 16 locales are always selectable from the field itself, no "Add locale" step); `CharacterProfileService.SetLocalizedName/SetLocalizedDescription` route English to the existing `SetName`/`SetDescription` and any other locale to a lazily-created/auto-pruned `CharacterProfile.Localizations` entry; `RLHeroesGenerator.SyncLocalizationFile` now writes through `LabLocFiles` instead of its own duplicated KV-upsert code. **Ability** — Envelope tab gains Name/Description/Description Data/Epic/Extra fields (all with the chip, keyed off the ability's own `LocalizationId` stem, re-keying live if that stem changes) and each Modifier card gains Buff Title/Description fields (keyed off that modifier's own `Id`); a new free-form `AbilityFileModel.Localizations` (a whole per-locale KV bag, not fixed fields, so an imported ability's unrelated `SKILL_*`/`COMBAT_MODIFIER_*` lines round-trip untouched) loads on open and saves on real Save via new `AbilityLocalization`. **Encounter** — cinematic `comment` steps gain a new schema field, `EncounterCinematicStep.CommentId` (a random token minted the first time a comment step's Text field is drawn, stable across reorders/nesting unlike a tree-position key), and the step editor's Text field gets the chip, backed by a new runtime-only `EncounterFileModel.Localizations`; `EncounterCinematic.CompileComment` now resolves the balloon's shown text lazily at play time (`TryLocalizeString` on the comment's own key, falling back to the step's English `Text`) so a language switch mid-session picks up next play instead of needing a re-save. **Adventure** — two brand-new schema fields, `AdventureFileModel.BriefTitle`/`BriefDescription` (`ADVENTURE_BRIEF_<id>_TITLE`/`_DESCRIPTION`, the key `UIAdventureBrief.Show` already reads unconditionally per Phase 1j's own research — previously nothing in the Lab authored these at all), get the chip on the Adventure root inspector. One recurring, deliberate design point across Encounter/Adventure: the chip-integrated fields mark the session dirty directly (`LabSaveUx.MarkDirty()`) rather than also calling that editor's usual `RequestRefresh()`-based full-card-rebuild on every edit the way every other field there does — `UiTextField.WithVariants`' own swap runs commit then keeps using the same chip/field instance for `SetLabel`/`SetText` right after, so a commit that destructively rebuilt the card mid-swap would leave those calls touching an already-destroyed GameObject; neither Text field feeds any other displayed label in its own card, so skipping the immediate rebuild costs nothing. 29 new xUnit tests (`LabLocFilesTests`, `AbilityLocalizationTests`, plus additions to `EncounterFileModelTests`/`AdventureFileModelTests`), 462/462 passing; SimpleUI 1.2.12, LokrLab 0.12.206, LokrCharacterLoader 1.1.27; all three deployed DLLs confirmed fresh post-build. Not yet confirmed in-game (no in-game test performed this pass) — next step is authoring a translation through the chip on each of the four project types and confirming it shows in-game after a language switch.

**Prior update, 2026-08-21** — Encounter Creator Phase 27 (cinematics), fifth in-game pass: user confirmed the camera fix works (both symptoms) across a couple of runs, including with an imported base-game character in place of a custom rig — this also rules out a custom-rig gap as the comment balloon's cause. Balloon: `LogCommentContainerState` showed the container fully active with no inactive ancestor (ruling out the "inactive-ancestor swallows Lab UI" pattern that explained the ability bar), so added a Harmony postfix on `CommentViewManager.ShowComment` itself (`CommentViewManagerDebugPatch`) to dump the instantiated balloon's active state, world position, and nearest ancestor `Canvas`/`CanvasGroup` — the same class of check (wrong/stale camera on a Screen-Space-Camera canvas, or alpha stuck at 0) that explained the camera-follow root cause. Death-stuck: a second independent log capture reproduced the identical signature (the `'island'` pocket aggroing a `BanditArcher`/`BanditRaider` pair mid-fight) but this time with **total silence** afterward — not just this phase's own logging going quiet, but zero further Unity console output of any kind, which normally would still appear from unrelated UI events if the main thread were alive. That points at a genuine main-thread hang (most likely vanilla's own AI/pathing for the newly-woken unit) rather than a recoverable exception, which is past what log-line diagnosis can resolve on its own — updated `docs/issues/unresolved/exploration-aggro-loss-soft-lock.md` with what a debugger-attach investigation should check next. LokrLab bumped to 0.12.200 (diagnostic-only this round); 433/433 xUnit passing; deployed DLL confirmed fresh post-build.

**Sixth in-game pass, same day**: the `0.12.200` dump showed the live balloon instance fully active, alpha 1, at a plausible world position — genuinely exists, should render by these numbers. Two candidates found. First, the balloon's own nested `Canvas` (`ScreenSpaceCamera`, independent `sortingOrder=2` from the container's canvas) only matched its `worldCamera` by *name* ("WorldCamera") in the log, not confirmed identity — the same class of stale-duplicate-camera bug `EmbeddedSceneCameraBasePatch` already works around elsewhere — so `CommentViewManagerDebugPatch` now compares instance ids against `EncounterCamera.ResolveHoleCamera()` (the camera drag/zoom/follow already use) and force-reassigns `canvas.worldCamera` onto it when they differ. Second, the user's own hint ("maybe it needs time to hang on") matched the numbers: `cinematic_1`'s measured ~2.4s total runtime is too short for `comment`'s authored `seconds: 2` to have actually blocked the sequence before the parallel move/animate/camera-follow block plus a separate `wait: 0.5` — implying `ShowComment`'s `CinematicItem` completes near-instantly and only the balloon's own destroy-after-`time` coroutine truly waits, so its 2-second lifetime was overlapping with the hero moving, animating, and the camera panning to follow, any of which could draw the eye away from a small, screen-centered balloon. Added `Time.realtimeSinceStartup` to both the `comment` and `move` step logs to directly measure this gap next capture, and bumped the test encounter's two `comment` steps to `seconds: 5` (test-data only) to remove "too quick" as a variable. LokrLab bumped to 0.12.201; 433/433 xUnit passing; deployed DLL confirmed fresh post-build.

**Seventh in-game pass, same day**: the `0.12.201` log directly answered both open questions and ruled out both leading theories. Camera identity never mismatched across four separate comment triggers in two sessions (balloon canvas `worldCamera` id exactly matched `EncounterCamera.ResolveHoleCamera()`'s id every time -- the force-reassign code never even fired). Non-blocking `comment` confirmed for real: the `move` step's actor-resolve fired 0.01s after the `comment` step's own log line every time, regardless of the now-5-second authored duration -- `ShowComment`'s `CinematicItem` reports done near-instantly; only the balloon's own internal destroy-after-time coroutine actually waits. Since the balloon is confirmed correctly parented, active, and on the correct camera, and per its own timer should now persist 5 full seconds independent of the rest of the sequence, yet is still never seen, narrowed to two remaining candidates: the balloon's Unity layer being excluded from the resolved hole camera's `cullingMask` (would explain "renders everywhere else, invisible here" despite every canvas/camera property checking out -- also fits the user's original "under the embedded window" instinct if it belongs to a normal-fullscreen UI camera's layer instead), or something later in the sequence deactivating it early despite its own timer. Added direct logging of the hole camera's `cullingMask`/`rect`/clip planes plus the balloon's own layer and whether it's excluded, and a coroutine that re-checks `activeSelf`/`activeInHierarchy` at +1s/+3s to catch an early deactivation the balloon's own timer wouldn't otherwise reveal. LokrLab bumped to 0.12.202 (diagnostic-only); 433/433 xUnit passing; deployed DLL confirmed fresh post-build.

**Eighth in-game pass, next day**: the `0.12.202` log (one custom-rig session, one imported-base-game-character session) ruled out both remaining candidates too -- `cullingMask` was all-1s every time (layer never excluded) and the `+1s`/`+3s` watch showed `activeSelf`/`activeInHierarchy` staying true the whole time in every normal single-balloon case (one capture incidentally caught a genuinely-broken second, short-lived instance with an exploded `anchoredPos`, likely a vanilla layout hiccup from two overlapping balloons, not the primary bug since the single-balloon case shows the same invisibility). With every Canvas/CanvasGroup/RectTransform property clean across two different character types, went straight to the vanilla `DialogBalloonComponent`/`DialogViewConfigComponent`/`CommentViewManager` docs instead of adding more log points, and found the actual root cause: `DialogBalloonComponent.tracking` is a `DialogViewConfig`, and its own docs say "null means Hide (`LateUpdate` returns)" -- a complete no-op, never positioning the balloon and never logging the rig-socket warning that would otherwise fire from inside that same method. `ShowComment` gets that tracking via an *unchecked* `CinematicIdsManagerComponent.Find(cinematicId).GetComponent<DialogViewConfig>()`, and the only vanilla `DialogViewConfig` implementation, `DialogViewConfigComponent`, is explicitly **not** part of every unit's standard view -- its own docs say to "put this on a unit/prop with cinematic ids... so in-game balloons land correctly," meaning vanilla hand-authors it per speaker in scene/prefab data. Our own tagging only ever added the id (`CinematicIdsComponent`), never this component, so `tracking` was null for every Lab-spawned unit we ever tagged -- explaining every single symptom with no exception anywhere. Fixed: `EncounterCinematic.CompileComment`'s tagging step now also adds a `DialogViewConfigComponent` (`attachName = "Head"`, matching the socket every vanilla rig frame carries) to the same GameObject when missing; `Awake()` auto-fills its attach-point container, and `AddComponent` on an active GameObject runs `Awake()` immediately, so it's ready the same call it's added. LokrLab bumped to 0.12.203 (real fix, not diagnostic-only); 433/433 xUnit passing; deployed DLL confirmed fresh post-build.

**Ninth in-game pass, same day**: the `0.12.203` log confirmed the tracking fix fully worked -- `tracking=DialogViewConfigComponent`, correct sprite (`Asst_SpeechBalloonHeroes01`), full-opacity color, non-empty text, no "Attach point name: Head not found" warning -- every single property of the balloon and its content confirmed correct across both a custom rig and an imported base-game character. The user still saw nothing, and asked directly: "How does the base game do these? Are we doing the same thing as the base game?" -- the right call, since every checkable property from the outside had already come back clean at least once. Read the actual decompiled vanilla source (`CommentViewManager.cs`, `DialogBalloonComponent.cs`) instead of adding more log points, and found a second, genuinely separate bug: `DialogBalloonComponent.Awake` caches `Camera.main` **once** into a private field, and its `LateUpdate` uses only that cached camera, every frame, to convert the speaker's world position into a screen point assigned directly to `transform.position` -- a completely different camera reference from the balloon's own `Canvas.worldCamera` (already confirmed correct). `Camera.main` is a scene-wide "GameObject tagged MainCamera" lookup -- the same class of duplicate-camera bug `EmbeddedSceneCameraBasePatch` already works around elsewhere for other systems -- so in a Lab-embedded fight with more than one `MainCamera`-tagged GameObject, this cache can silently resolve to the wrong camera, landing the balloon's computed screen position somewhere the visible embed hole never shows while every other property stays correct. This explains every symptom across all nine in-game passes with zero exceptions ever logged. Fixed: added `DialogBalloonComponentCameraPatch`, a Harmony postfix on `DialogBalloonComponent.Awake` that force-reassigns the private `mainCamera` field (via reflection) onto `EncounterCamera.ResolveHoleCamera()` whenever a Lab-embedded fight is active. Also extended the balloon watch coroutine to log `transform.position` over time so the next capture directly shows whether it now lands inside the visible viewport. LokrLab bumped to 0.12.204; 433/433 xUnit passing; deployed DLL confirmed fresh post-build. Awaiting the user's next `LogOutput.log`/visual confirmation.

**Tenth pass, next day**: the `Camera.main` fix did not resolve it either -- two more in-game runs (a modded and an imported base-game character), still no visible balloon. Every property checkable from the outside has now been confirmed correct or force-corrected at least once (Canvas, CanvasGroup, RectTransform, Image, TMP text, tracking, sprite, both camera references), with the invisibility persisting regardless. The user asked to pause here rather than keep guessing: "Everything else in cinematics works... I will return to this issue later." Cleaned up per that request -- removed all `[CinematicDebug]` diagnostic logging across `EncounterCinematic.cs` and the cinematic-adjacent patches (all of Phase 27's other bugs are confirmed fixed, so the logging had done its job), deleted the pure-diagnostic `CommentViewManagerDebugPatch`, reverted the test encounter's `comment` steps from `seconds: 5` back to `seconds: 2`, and updated `docs/issues/unresolved/cinematic-comment-balloon-not-visible.md` to record the pause and what's already been ruled out for whoever picks it back up. Kept the two real, confirmed-harmless fixes found along the way (`DialogViewConfigComponent` tagging, the `mainCamera` reassignment) since neither is wrong, just not sufficient alone. LokrLab bumped to 0.12.205 (cleanup only, no behavior change to the working systems); 433/433 xUnit passing; deployed DLL confirmed fresh post-build.

Prior same-day work: fourth in-game pass — user's `0.12.198` log confirmed the ability-bar fix holds across three runs. Root-caused both remaining camera symptoms for real this time (the earlier `CameraAdjust`-on-`CameraBase` fix was correctly deployed and firing, but was never the actual blocker): player pan/zoom stayed live because `EmbeddedFightCameraPatches` — the Lab's own full Harmony replacement of vanilla's mouse-pan for the Stage hole — never checked `isCinematicRunning` at all (fixed: it now blocks drag/zoom outright while a cinematic runs); and the `camera` step's follow never moved because it used vanilla's `CameraFollowGroup`/`KeepTargetsOnCamera`, which a pre-existing, deliberate patch already disables for every Sandbox run since that math is fullscreen-viewport-based and wrong inside the embed hole (`docs/issues/resolved/sandbox-encounter-camera-autofocus-wrong.md`) — fixed with a new Lab-native, hole-aware follow ticker (`EncounterCinematic.TickCameraFollow`) instead of reusing the known-wrong vanilla math. Comment balloon still unresolved (every resolution step logs success, no exception) — added `LogCommentContainerState` to test the same "inactive-ancestor swallows Lab-embedded UI" pattern already confirmed for `canvasHUDBars`, rather than guess blind again. Death-stuck got a much narrower repro from the user (fine via the authored trigger either way; stuck only on a loss after an `EncounterExploration`-aggro start) and that repro's own log has zero `[CinematicDebug]` lines, ruling out this phase's code — filed separately as `docs/issues/unresolved/exploration-aggro-loss-soft-lock.md` instead of continuing to investigate it here. LokrLab bumped to 0.12.199; 433/433 xUnit passing; deployed DLL confirmed fresh post-build. Awaiting the user's next `LogOutput.log` for the balloon, plus a from-scratch repro for the newly filed exploration issue.

Prior same-day work: re-tested the four fixes below and all four symptoms recurred completely unchanged ("Nothing seems to have changed. All the same problem"), pointing at one shared root cause or a stale build rather than four separate misdiagnoses. Rather than guess a fifth fix, added extensive `[CinematicDebug]` logging (LokrLab 0.12.197) instead: entry/compile-time traces for every cinematic step, per-leaf runtime actor-resolution logs (move/face/animate/comment), a `CinematicManagerComponent.isCinematicRunning` watchdog (a coroutine stuck before `EndCinematicHud` would explain the hidden ability bar, unresponsive end-turn, and stuck post-death screen as one root cause), a reflection dump of the private `gameplayCamera`/`cinematicCamera` fields for the unresolved camera-follow bug, and call-by-call tracing of both `Stage.StartFight` Harmony patches to confirm bug #1's fix is actually firing this time. Version bump alone lets the existing boot log line rule out "stale DLL" before re-diagnosing anything. That logging paid off immediately: the user's next `LogOutput.log` (three Sandbox runs) confirmed all four earlier fixes work correctly, and root-caused the two remaining symptoms. Camera: the `gameplayCamera`/`cinematicCamera` reflection dump had targeted the wrong type (`CinematicManagerComponent`) -- base-game docs confirm those fields live on `CameraBase`, which a Lab-embedded scene may hold a stale/duplicate instance of (the same class of bug `EmbeddedSceneCameraBasePatch` already works around for `Camera.main` alone) -- fixed by forcing `CameraAdjust` directly on `MonoSingleton<CameraBase>.Instance` before every cinematic and restoring it after, independent of vanilla's own toggle. Ability bar: an intermittent "worked once, not the next identical run" with identical `isCinematicRunning` timing both times pointed at `PowerBarsVisibility.hidingHUD` -- base-game docs say `ShowHudInGame` only restores the bar "if not hidingHUD", a flag cleared asynchronously by a tween's `OnComplete`, so a restore call landing mid-tween silently no-ops -- hardened by appending `SetIngameHudVisibility(true)`/`SetCinematicBarsVisibility(false)` as the last two items of every compiled sequence for a second, later-timed chance. A third symptom (stuck after GoodSide dies) turned out to correlate with a session where no cinematic was even running at freeze time (vanilla's own `ROOOOOOOOTED` zeroed-walk-budget message during enemy AI, then the log goes fully silent) -- flagged as likely pre-existing/unrelated to Phase 27 pending a repro that never touches a cinematic at all. Also fixed the test encounter's `comment` steps, which never had an `actor` set at all (test-data gap, not a code bug) -- explains "not sure what a balloon should look like" from the first pass. LokrLab bumped to 0.12.198 (real fixes, not just logging); 433/433 xUnit; deployed DLL confirmed to read 0.12.198. Awaiting the user's next `LogOutput.log`. Prior same-day work — first in-game Sandbox pass: root-caused via `LogOutput.log`, not guesswork. Fixed 4 bugs (all confirmed by log evidence, all 433 xUnit passing after each) — `CinematicCurtainStartFightPatch` lowering the curtain on `EncounterCinematicStartFightPatch`'s gated call instead of only the real one (Harmony runs every patch class's Postfix regardless of another class's Prefix returning false), `EncounterCinematic.Tick` firing a trigger cinematic while a unit was still mid-move (soft-locked the fight; now defers via `Unit.IsStuffHappening`), `CanvasHUDBars` inactive breaking the `bars` step in Lab-embedded fights, and `comment` balloons showing nothing at all for non-`cinematic:` actors (now tags the resolved unit via `AddCinematicIds`). Filed the fifth (authored `camera` step's follow not visibly panning) as `docs/issues/unresolved/cinematic-camera-follow-not-visible.md` rather than guess-patching it. Not yet re-confirmed in-game after these fixes. Prior same-day work: Phase 27 v1 code complete — schema v24 (`EncounterCinematicModel`/`EncounterCinematicStep`, `OnStartCinematic`, per-trigger `Cinematic`), a compiler onto vanilla's own `Cinematic`/`CinematicItem` tree instead of a second interpreter, `hero:N`/`cinematic:<id>`/`combatant:<rowId>` actor resolution, `Stage.StartFight` gating for `OnStart` sequences, wiring across Sandbox/campaign/Adventure Play, and a Setup step-tree editor; 433/433 xUnit. Encounter Creator Phase 26 confirmed in-game (LokrLab 0.12.196). User: Adventure Play and normal campaign use the authored music. HUD banks resolve to `krl_music_*` / already-loaded clips; live fights Arm/Tick the same cue as Setup/Sandbox. The Phase 4 revert (LokrLab 0.12.188) confirmed in-game. User: "The fight works now." Issue moved to `docs/issues/resolved/adventure-quest-deferred-spawn-initiativebar-highlight-nre.md`. 2026-08-19 — Adventure Creator Phase 7b (Lab-authored encounters): tilemap, camera, clicks, and pathing all confirmed working in-game after ten same-day fixes; exploration/trigger pockets (two more fixes: never starting, then a false instant-win) shipped same day, not yet confirmed. Regression spot-check confirmed in-game ("The overriding works."). `shared-encounter-runtime-api.md` Phase 1 confirmed in-game ("The tile sprite fix worked."); Phase 4 (deferred Adventure-quest hero-spawn timing) attempted (LokrLab 0.12.187) then reverted same day (LokrLab 0.12.188) after a confirmed in-game infinite-loading regression — same-frame spawn left a unit without a ready InitiativeBar portrait, and the resulting unguarded NRE in vanilla's `HighlightActiveUnit` aborted `stage.unitController`'s assignment, crashing `Stage.Update()` every frame after. Reverted to immediate spawn inside `InitializeEncounter`; 413/413 xUnit both before and after. All eleven bug-chain fixes filed as individual issues in `docs/issues/`. Full detail in [adventure-creator.md](docs/roadmaps/started/adventure-creator.md).
