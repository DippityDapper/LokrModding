# Vanilla Encounter Edit

**Status:** Started — Phase 1 (import spike) fully confirmed in-game 2026-08-17, including a 20×24 room and a loss-list review ("the different sizes work and everything seems to be imported"). Phase 3 (host strategy) also resolved 2026-08-17: keep vanilla template art, double-spawn on a populated host already closed by `EncounterHostSpawnSuppressPatch`, confirmed against two populated hosts. Phase 5 (guarded campaign load hook) implemented 2026-08-17 (LokrLab 0.12.117) — first in-game test against a real campaign save found and fixed several load-hang/crash bugs same day: null `SpawnUnitData.config` (0.12.118); an opening-cinematic crash from an untagged `cinematicId` — first mitigated by disabling `runCinematics` for locked rooms (0.12.119), confirmed in-game to trade the crash for an infinite loading screen instead, fixed properly with a targeted `CinematicHelper.OverrideAnimationI` null-guard in LokrPatch (LokrLab 0.12.124 + LokrPatch 1.0.12); and a missing `InitiativeBar` portrait registration for campaign-override-spawned enemies — first attempt reused `SandboxFightControls.EnsureFightHud` (0.12.122) but that helper is gated on `SkillsBar` (player-controlled units only) so it never fired for genuine AI enemies, fixed properly with a new `SandboxFightControls.EnsureInitiativePortraits` (0.12.123). A same-day attempt to auto-filter `CheckCanSpawn`-gated import entries (0.12.120) was tried and reverted (0.12.121) after it zeroed out a room's enemies entirely. Re-confirm pending. Phase 1 took four rounds of same-day fixes: second in-game test found host units double-spawning, fixed by suppressing the host room's own baked spawn/prop init — which incidentally unmasked a separate, pre-existing prop-loading bug (the host had been the only thing actually rendering props all along; the Lab's own prop-loading path, keyed off an editor-only `prefabName` string vanilla's runtime never reads, had likely never worked). Third test found props gone entirely; fixed by loading props via `prefabReference.name` instead. That same test also surfaced a real gap the host-spawn-suppress fix exposed: vanilla's ambient non-combat units (farmers, villagers) had no Lab equivalent at all — added a new "Decorative Units" concept (schema v14) alongside Combatants and Props. Fourth in-game test confirmed the fix (`combat_goblinraid` farmers now import, spawn, stay out of initiative, and are editable) — user confirmed "This worked" with no further issues reported. Three of five open questions resolved; several of this doc's original technical assumptions corrected against decompiled source. Audited 2026-08-18 against current code (LokrLab 0.12.143): Phase 5's "Two-stage patch" section was stale — enemy/decoration spawning moved from a deferred `Stage.StartFight` patch into a single-stage spawn inside `InitializeEncounter` back on 2026-08-17 ([encounter-creator.md](encounter-creator.md) Phase 18, already documented there but not here); `EncounterRoster.SpawnCampaignEnemiesAndDecorations` (referenced below) no longer exists. Fidelity table corrected: `TemplateObjectDataChild` sub-decorations are in fact imported (Phase 21, not the "no name field" gap originally recorded); heroes/enemies rows now note the Phase 18/20 `LevelPieceConfig` key capture; the `CheckCanSpawn` row reflects Phase 25's 2026-08-18 in-game confirmation (the general mechanism, not yet the real-campaign quest-gated case — see the still-unresolved [`campaign-override-quest-gated-enemies-missing.md`](../../issues/unresolved/campaign-override-quest-gated-enemies-missing.md)). Added a new fidelity-table row same day: fight music should be importable so a locked room's music can be edited — unresearched, see the row itself and [encounter-creator.md](encounter-creator.md) Phase 26.  
**Raised:** 2026-08-17  
**Last updated:** 2026-08-18  
**Owner:** LokrLab Encounter

Old-system authors often tweak **shipped combat rooms**. Encounter Lab
v1 authors **new** `encounter.json` on empty hosts. This track covers
**reconstructing** a vanilla `templates` prefab into a Lab project,
playing it in Sandbox, and — if we lock it — **substituting that JSON
when the campaign asks for the same room name**.

**Load paths are ours to change.** We cannot write a prefab back into
the `templates` bundle. We **can** hook
`LevelManager.CreateLevelFromFile`, `EncounterDefinition.InitializeEncounter`,
and `EncounterManager.LoadEncounterLogic` so a Lab override for
`combat_banditambush` wins. Encounter Creator Phase 1c forbade a
**global** campaign rewrite while the Lab was unfinished; a **guarded**
hook (only when a Lab project claims that template name) is in scope
here. [Custom Adventures](extensions.md) is still quest chains / maps,
not “one room override.”

Sibling tracks: [vanilla-character-edit.md](../completed/vanilla-character-edit.md),
[vanilla-ability-edit.md](../completed/vanilla-ability-edit.md). Builds on
[encounter-creator.md](../started/encounter-creator.md) Phases 1–17
(confirmed in-game 2026-08-17).

---

## Why research first

Vanilla rooms are **Unity prefabs** in the `templates` asset bundle.
They are not JSON. `AssetBundleManager.LoadAsset<T>` is read-only.
There is no API to write a modified prefab back into the bundle.

610 container names:
[`templates/catalog/template-names.txt`](../../character-reference/_extracted/base-game/templates/catalog/template-names.txt).
`spawnPos` is **world space**; Lab stores OffsetCoord `col` / `row`.
Props on the prefab are **PPtrs** (with a serialized `prefabName`
string alongside — see Phase 1 corrections below); Lab props are
**scenario names**.

So “edit `combat_wip` and save the prefab back” is impossible. The
feasible products are **import → remix → Sandbox** and **import →
override at load** (campaign still names `combat_banditambush`; the
hook feeds Lab JSON + host instead of the shipped `EncounterDefinition`).

**Corrected prefab structure** (the original chain above was wrong —
verified against decompiled source 2026-08-17, see Phase 1):
`EncounterTemplate` (root) holds a **list** of `EncounterDefinition`
variants (`encounterDefinitions`) *and, separately*, a list of
`EncounterBkgDefinition` variants (`encounterBkgDefinitions`) — the
board (`boardMetadata`) lives on the **bkg** definition, not the
encounter definition. Both lists are randomly indexed at runtime by
`InitializeEncounterTemplate`, which never runs during a cold,
read-only prefab inspect — so there is no `selectedEncounterDef` to
read on a freshly loaded asset; import must pick an index itself
(index 0) and log when a list has more than one entry.

---

## What works today

| Action | Result |
|---|---|
| New Encounter | Lab JSON on `fighttesterempty` or `combat_bridge`. |
| Template field | Host art / Tilemap. Combatants come from JSON, not `EncounterDefinition`. |
| Place vanilla units | `source="unit"` ids. Read-only refs. |
| Import Terrains | Scan another `templates` prefab for hex art (precedent for read-only prefab inspect). |
| Place scenario props | `scenario` deco catalog (~1030 names). |
| Campaign fight | Untouched. Encounter Harmony gates on `EmbeddedFightHost.IsActive`. |

No encounter loader yet. Adding one (Lab JSON keyed by template name,
applied only when an override project exists) is the intended way to
make campaign rooms use the remix. Play-without-Lab for *new* rooms
stays [encounter-creator.md](../started/encounter-creator.md) “Later.”

---

## Product decision (gate)

**Import / reconstruct.** Pick `combat_banditambush` → mint
`encounter.json` → edit in Setup → play in Sandbox. Always required.

**Runtime override (this track, after import works).** Lab folder is a
minted `slug_token`. The project claims the vanilla template name
(`combat_banditambush`) in `encounter.json` / `project.json`. That name
replaces the shipped room when the campaign (or any `CreateLevelFromFile`)
loads it. Guard: only fire when a Lab project claims that template; never
rewrite every fight. Host art can stay the vanilla prefab; combatants /
tiles / props come from JSON (same as embed). Same split as Character:
folder name is unique per author; template name last-wins.

**Host-only (already shipped).** Set `template` to a vanilla name to
borrow art. Not a full room import.

**Not this track:** new quests, maps, or `MapQuestStatus` graphs —
[Custom Adventures](extensions.md).

Fidelity ceiling (import) — corrected 2026-08-17 against decompiled
source (see Phase 1's "Corrections to this doc's original assumptions"):

| Vanilla | Lab | Reconstruct? |
|---|---|---|
| `spawnDataHeroes` (list membership, not a flag) | `source="spawn"`, GoodSide only | High (world → hex, exact). `LevelPieceConfig` keys (`forcedStates`, `initiativeModifierCircumstance`, `isLegendSpawn`, `cinematicId(s)`) also captured — Phase 20 (schema v17) / Phase 18 (schema v16) |
| `spawnDataEnemies` (`unitGroup` config key decides side) | `source="unit"` | High. Same `LevelPieceConfig` key capture as heroes above |
| `spawnDataCinematicUnits` | — | No — no Lab equivalent, drop |
| `boardMetadata` (on `EncounterBkgDefinition`, a separately-randomized sibling) | `overrides[]` | High — sparse impassable-list semantics match Lab's `walkableDefault:true` exactly |
| `TemplateObjectData` (`encounterObjs`) — has both a PPtr **and** a serialized `prefabName` string | `props[]` names | High for the parent prop (use `prefabReference.name` — vanilla's own runtime never reads `prefabName`, it's editor-only and often blank). Nested `TemplateObjectDataChild` sub-decorations are also imported (Phase 21, schema v18) as their own flattened prop rows via `child.prefabReference.name` (parent-relative position, `rotX`/`rotY`/`rotZ`); an unresolved child reference is skipped and counted, not silently dropped |
| Tilemap | `tiles[]` / `terrains[]` | `terrains[]` free via existing `EncounterTerrainCatalog` scan; per-cell `tiles[]` likely skippable when `template` is kept (host already paints the floor) |
| `encounterLimits` | `camera` | Low as a direct read — it's all zeros on a cold prefab (assigned at runtime from a runtime-created `BoxCollider2D`); must be recomputed from `EncounterBkgDefinition`'s mesh/`TileTestController`, or skipped in favor of deriving `camera` from the imported board extent |
| `CheckCanSpawn` (quest / `variant-chance` / darkness / quest-context gates) | Phase 25 runtime variant rules (schema v20, LokrLab 0.12.133), confirmed in-game 2026-08-18. Phase 22 same-hex grouping was the collision stand-in. | Import maps distinct CheckCanSpawn key-sets onto named Variants. Setup filters the board; Sandbox rolls chance; campaign uses live quest/darkness. See [encounter-creator.md](encounter-creator.md) Phase 25. Applying this to a real quest-gated campaign fight (e.g. locked Woods Crossroads) is still unconfirmed — [`campaign-override-quest-gated-enemies-missing.md`](../../issues/unresolved/campaign-override-quest-gated-enemies-missing.md). |
| Fight music (`MasterAudio` "Music" playlist content, plus any per-room `EncounterLogic` Lua `NextMusicInPlayList`/`StopPlayListMusic` cues) | — | Unresearched for *import*. Lab-authored music is a separate path (Encounter Creator Phase 26): WAV files under `music/`, played through `ModAPI.Audio`, not MasterAudio playlists. Vanilla rooms still have no per-room music field to import; Lua cues stay untouched. |
| `EncounterLogic` Lua / waves | — | No |
| `EncounterDefinition` variant randomization | — | No — empirically moot: Phase 23 dumped all 610 `EncounterTemplate`s; every room has exactly one `EncounterDefinition` and exactly one `EncounterBkgDefinition`. Index 0 is the whole room. |

---

## Research phases

### Phase 1 — Import spike (one room)

**Status:** Confirmed in-game 2026-08-17, after four rounds of same-day
testing that each found real bugs, all root-caused against decompiled
source and fixed the same day — see "First in-game test: four bugs
found and fixed", "Confirmed and fixed (second in-game test)", the
props follow-up inside bug 4, and "New (third in-game test):
decorative (non-combat) units", below. Both open questions resolved
against decompiled source (below). Fourth test confirmed the
decorations fix with no further issues; user's exact words were "This
worked."

**Implementation.** [`VanillaEncounterImporter`](../../../LokrLab/Encounter/VanillaEncounterImporter.cs)
reads `EncounterTemplate.encounterDefinitions[0]` /
`.encounterBkgDefinitions[0]` off a `templates`-bundle prefab (reusing
`EncounterTerrainCatalog.LoadPrefab`, promoted to `internal` — never
instantiates the prefab, never starts a fight embed), converts
`spawnPos`/`boardMetadata` room-local cube coords to live board
`OffsetCoord` via a freshly-constructed `Layout` (the same hex-size
constant `LevelManager.CreateLevelFromFile` hardcodes — no live
`Stage`/`HexBoard` needed, since none exists during a cold read-only
inspect) plus the confirmed `col+=4, row+=2` pad shortcut, and writes a
brand-new `EncounterFileModel` project: `spawnDataHeroes` →
`source="spawn"`/GoodSide, `spawnDataEnemies` → `source="unit"` with
side from the `unitGroup` config key, `boardMetadata`'s impassable
cells → `overrides[]`, terrains merged for free via the existing
`EncounterTerrainCatalog.EnsureHostTerrains`. Cinematic spawns dropped
(no Lab equivalent); `CheckCanSpawn`-gated entries (`notInQuest`,
`variant-chance`, `variant-quest-context`) are imported anyway and
counted, not filtered (filtering is impossible at import time — see
Phase 1's research notes below). Out-of-bounds conversions are dropped
and counted, never silently clamped.

Also fixed a real pre-existing bug found during research:
`EncounterPlacementRules.AuthoredSize` was hardcoded to 16×20 for every
template except one special case — wrong for the ~182 shipped rooms
(30%) actually sized 20×24. Added `RegisterAuthoredSize`, called by the
importer with the real `hexWidth`/`hexHeight` it just read, so
`AuthoredSize`'s existing callers (board sizing, placement clamping,
warnings) get the correct live size for any template that's been
imported at least once, without needing to change.

**Triggered via File → Import Vanilla Encounter...**
([`VanillaEncounterImportModal`](../../../LokrLab/Encounter/VanillaEncounterImportModal.cs))
— a name picker (reusing `EncounterTerrainCatalog.ListStages()`), no
separate detail/preview step before committing (unlike the Ability
track's browser) since importing always creates a brand-new project
rather than touching anything existing, so there's no override
blast-radius concern to show first. Registered with no `isVisible`
guard, reachable from the Project Browser. Full loss-list counts
(cinematic dropped, gated, out of bounds, variant-count warnings)
logged; a summary shown in the modal's status label.

**First in-game test: four bugs found and fixed (2026-08-17).** The
user ran the picker against `combat_banditambush` immediately after
Phase 1 shipped and reported floor tiles missing, no camera bounds, no
walkable-hex overrides, and props visible in-game but absent from the
Lab's editor. All four were real, all four are now fixed in
[`VanillaEncounterImporter`](../../../LokrLab/Encounter/VanillaEncounterImporter.cs):

1. **Floor and walkability were blanked, not imported.**
   `EncounterFileModel.CreateEmpty()` defaults `WalkableDefault` and
   `TilesDefault` to `false` (the "blank floor" behavior documented
   under `encounter.create.Blank` — correct for a brand-new Lab
   project, wrong for an import). With both false, `ApplyAuthoredTiles`
   strips the host Tilemap and `ApplyWalkability`/`StampAllBlocked`
   blocks the entire board before any override runs, so the imported
   `overrides[]` (which only records *impassable* cells, matching
   `boardMetadata`) had nothing to unblock against. Fixed by setting
   both to `true` right after `CreateEmpty()`.
2. **Spawn hex conversion used the wrong `Layout` origin.** The
   `boardMetadata`/`spawnPos` distinction actually matters here in a
   way Phase 1's implementation notes didn't separate cleanly: the
   `boardMetadata` path converts room-local **cube coords** via
   `OffsetCoord.RoffsetFromCube` + the confirmed `col+=4, row+=2` pad
   shortcut, and that path was already correct. But `spawnPos` is a
   **world position**, not a room-local cube coord, and needs
   `Layout.PixelToHex` with the Layout's `origin` already at the live
   board's real origin — the shipped code instead used a zero origin
   and bolted the same `+4/+2` pad on afterward, landing every spawn
   one hex off. Fixed with a second `Layout` (`LiveLayout`, origin
   `(-3.85, 0.6655)` — the real value `LevelManager.CreateLevelFromFile`
   builds) used only for `spawnPos`, with no post-hoc pad addition (the
   pad is already baked into that origin). The `boardMetadata` cube
   path was untouched.
3. **Camera bounds were never computed.** Originally deferred as
   "skippable in v1" (see below) — the user asked for it, so Phase 1
   now computes it: primary path reads `TileTestController`/`Grid` off
   the cold `EncounterBkgDefinition` prefab and replicates
   `EncounterBkgDefinition.Initialize`'s own `BoxCollider2D` size/offset
   math (this is a best-effort re-derivation on an uninstantiated
   prefab, not a guaranteed-identical result — flagged as a verify item
   below); fallback path (no `TileTestController` found) estimates
   bounds from the live board's four hex corners padded by one hex's
   half-extent, and logs a warning noting the estimate. Either way,
   `EncounterCameraRules.FromCorners` builds the final `EncounterCameraModel`.
   Note for the re-test: `EncounterCamera.ShouldClamp` only clamps
   while `EncounterSandbox.IsArmed` — Setup's free-fly camera is
   expected to stay unclamped even with `camera` correctly set; check
   Sandbox, not Setup.
4. **Props render in-game but had no Lab representation at all** —
   confirmed as a real gap, not a display bug: the importer never read
   `EncounterData.encounterObjs` (`List<TemplateObjectData>`), a list
   that sits alongside `spawnDataHeroes`/`spawnDataEnemies` on the same
   `EncounterDefinition.encounterData` and is instantiated by a
   completely separate code path (`EncounterDefinition.InitializeObjects`
   → `EncounterEntitiesGenerator.InstantiateObject`, not the spawn-team
   instantiation). Now imported as unsnapped, free-placed
   `EncounterPropModel` rows (`X`/`Y` = the struct's raw `xPos`/`yPos`,
   `Flipped` = `flipX`) — these are already in the same room-local frame
   `spawnPos` uses, so no hex conversion or pad math applies to them,
   matching the precedent set for spawns. Nested
   `TemplateObjectDataChild` sub-decorations (a prop's own attached
   extras) are **not** imported — they carry only a `GameObject`
   reference, no prefab-name string, so there's nothing to write into
   `PrefabName`; entries that have children are counted and flagged in
   the warning list instead of silently losing detail.

   **Follow-up bug, same day: imported props stopped rendering
   entirely** once bug 4 shipped alongside the host-spawn-suppress fix
   below — the editor listed them (that part worked), but nothing
   appeared on the board. Root cause: `PrefabName` was read from
   `TemplateObjectData.prefabName`, and grepping vanilla's own runtime
   confirmed that string is **never read anywhere** — only
   `EncounterEntitiesGenerator.InstantiateObject`'s use of
   `prefabReference` (a direct object reference, not a name lookup)
   actually spawns a prop in real gameplay. The string field is
   editor-only and evidently often blank or stale, so `EncounterPropCatalog.Load`
   (which looks a name up in the `scenario` bundle) had nothing
   reliable to search for. Fixed by preferring
   `prefabReference.name` — the actual asset name the game itself
   instantiates — over the string field, and by loading the `scenario`
   bundle before reading `encounterObjs` so a cross-bundle reference has
   a chance to resolve rather than reading null off a `templates`-only
   load. Also widened `EncounterPropCatalog.Load` to fall back to the
   `templates` bundle when a name isn't in the curated `scenario` deco
   catalog, since some room-specific dressing is embedded directly in
   `templates` rather than the shared deco set — and added a
   `LogWarning` (previously only a transient status label) naming the
   prefab whenever a prop still can't be loaded, so a future miss is
   diagnosable from the log instead of another round of guessing.
   Editing an imported prop needed no separate fix — the Node Tree/
   inspector (`EncounterNodes.ContributeProps`/`DrawProp`) is already
   fully data-driven off `EncounterFileModel.Props`, the same path
   manually-added props use, so once a prop is in that list it's
   editable for free.

Also fixed two smaller bugs found during the same investigation:
`CinematicDropped` was being **overwritten** by a final assignment
after `ImportSpawns` had already incremented it per-entry (undercounting
whenever a hero-list cinematic existed), now accumulated with `+=`; and
`file.Width`/`file.Height` are now set to the live board size in
addition to the pre-existing `EncounterPlacementRules.RegisterAuthoredSize`
call, since that registration is in-memory only and doesn't survive a
reload — `EncounterGrowRules.Normalize`/`ExpandAuthoredSizeIntoOverrides`
is the file format's own durable mechanism for this.

**Confirmed and fixed (second in-game test, 2026-08-17): the host's own
baked-in units were double-spawning.** The risk flagged above turned
out real: loading an imported project's `template` room through vanilla
`LevelManager` still ran that same room's own
`EncounterDefinition.InitializeEncounter` (enemies, cinematic units,
hero placement) and `InitializeObjects` (props) — on top of
`EncounterRoster.Spawn` placing the Lab's own imported copy of the same
data, landing both sets on the same hexes. Fixed in
[`EncounterHostSpawnSuppressPatch`](../../../LokrLab/Encounter/Patches/EncounterHostSpawnSuppressPatch.cs)
(two Harmony prefixes, one per vanilla method, both gated on
`EmbeddedFightHost.EncounterOwnsEmbed` — true only for Encounter
Setup/Sandbox, never a campaign fight) that skip the vanilla call
entirely so only the Lab's own roster spawns. This also protects any
hand-authored (non-imported) project that happens to point `template`
at a room with baked spawn data, not just imported ones. Confirmed
in-game (third test, 2026-08-17): no more duplicates. This is the same
underlying mechanism Phase 3's "Host strategy" open question already
tracks for the eventual campaign-load hook (see the note at the top of
this doc distinguishing the two: this patch only affects the Lab's own
embed, not `LevelManager.CreateLevelFromFile` for a real campaign load, which
Phase 5 still needs to hook separately).

**New (third in-game test, 2026-08-17): decorative (non-combat) units —
`combat_goblinraid`'s farmers.** After the host-spawn-suppress fix
above, the user reported the room's ambient farmers had stopped
appearing at all, correctly guessing they were units (exoskeleton rig)
rather than static props, and that the Lab had nowhere to put them.
Confirmed: vanilla's `EncounterData.spawnDataCinematicUnits` (a fourth
spawn list, sibling to `spawnDataHeroes`/`spawnDataEnemies`) is exactly
this — real `Unit` rigs with idle animation that `EncounterDefinition.CreateUnit`
flags `NON_TARGETABLE` / `NOT_IN_INITIATIVE_BAR` / `IS_CINEMATIC` /
`UnitGroup.CinematicSide` so they stand on the board but never join
initiative. The same per-entry `isCinematic` config flag can *also*
appear on individual `spawnDataHeroes`/`spawnDataEnemies` entries, not
just the dedicated list — Phase 1's original `ImportSpawns` already
detected this flag but only used it to drop the entry, undercounting
`CinematicDropped`; both paths now route to the same place instead.

Added `EncounterDecorationModel` (schema v14), `EncounterDecorationRules`,
and `EncounterDecorations` (mirrors `EncounterPropModel`/`Rules`/`Props`,
but spawns a real `Unit` via `SandboxRoster.SpawnAt` — the same rig-spawn
path a combatant uses — rather than a static mesh, then applies the same
four cinematic flags vanilla's own `CreateUnit` sets). Distinct from both
`Props` (no rig, can't animate) and `Combatants` (joins initiative,
counted for win/loss `CountSide`) — a new Node Tree "Decorations" folder,
`File → Add Decorative Unit` (no catalogue; mints a blank row, edited via
a unit-id combo field the same suggestions as a combatant's unit id
use). The `ImportResult.CinematicDropped` counter is retired —
everything that was being silently dropped is now imported as a
decoration and counted in the new `CinematicImported` field instead.
Confirmed in-game (fourth test, 2026-08-17): "This worked."

**Originally deferred, now covered above:** `props[]`, `tiles[]`, and
`camera` were explicitly deferred to Phase 2/3 in the initial cut — the
imported project kept `template` set to the vanilla name so host art
(the floor) would render without a tile import, and `camera` seemed
skippable since vanilla's own `encounterLimits` is unusable anyway (see
the corrections below). The user's first test showed the floor
deferral doesn't hold in practice (bug 1 above — the *default*, not the
deferral, was the actual break) and asked for camera now instead of
later (bug 3). `tiles[]` (custom terrain painting beyond the host's own
floor) is still deferred to Phase 2 as originally planned.

**Confirmed in-game (2026-08-17), across `combat_banditambush` and
`combat_goblinraid`:** floor renders and unblocked hexes are walkable
in Setup (bug 1); hero/enemy spawns land on plausible hexes (bug 2);
Sandbox camera clamps once armed (bug 3); props show up as rows in the
Lab's Props list, are individually selectable/editable, and render on
the board (bug 4 and its same-day follow-up); each combatant/prop
appears exactly once, not doubled (host-spawn-suppress fix);
`combat_goblinraid`'s farmers show up under the new Decorations folder,
spawn on the board, stay out of initiative, and are editable
(decorative units). User's own words each round: "This worked."

**Confirmed (2026-08-17):** a 20×24 room imported correctly — the
`AuthoredSize` fix produces a correctly-sized live board rather than
clipping at the old hardcoded 16×20. User confirmed both this and the
`LogOutput.log` loss-list counts against the imported rooms: "the
different sizes work and everything seems to be imported." Phase 1 is
now fully closed, with no outstanding re-test items.

**Known Sandbox issues (not Phase 1 import):** fight-camera autofocus
was landing in the wrong place and is held off (confirmed 2026-08-17).
Tracked in
[`sandbox-encounter-camera-autofocus-wrong.md`](../../issues/resolved/sandbox-encounter-camera-autofocus-wrong.md).
Facing snap-back after actions is
[`sandbox-encounter-units-snap-to-authored-facing.md`](../../issues/resolved/sandbox-encounter-units-snap-to-authored-facing.md)
(confirmed 2026-08-17).

**First fully successful in-game confirm (2026-08-17):** with all four
fixes deployed (0.12.118 config fix, 0.12.124 + LokrPatch 1.0.12
cinematic null-guard, 0.12.123 InitiativeBar portrait fix, plus the
earlier hex-collision resolution), the user reloaded the same
`combat_woodscrossroads` real campaign save and reported: "The combat
now loads and starts... the combat overall works." One cosmetic gap
noted: enemies weren't visible during the opening cinematic, appearing
only once it finished. Heroes (positioned via vanilla's own
`InitializeMetaGameUnit`) were visible throughout. Read as the same
cinematic-id gap already tracked (items #1/#2 in
[encounter-fidelity-gaps.md](../not-started/encounter-fidelity-gaps.md))
— the room's cinematic most likely has a scripted "reveal the ambush"
step keyed to enemy `cinematicId`s the import doesn't preserve, which
the null-guard patch now silently skips rather than crashing on; the
enemies are spawned and present the whole time, just not given
whatever visual treatment the cinematic would have applied. Not
pursued further for now — full cinematic-id fidelity is a separate,
larger effort already scoped in that roadmap.

In-game, read-only: load `combat_banditambush` the way
`EncounterTerrainCatalog.LoadPrefab` already does. Read the encounter
and board data (see corrections below — not simply
`EncounterDefinition.encounterData` off the root). Convert `spawnPos` →
live OffsetCoord. Map hero slots to `source="spawn"`. Copy
`boardMetadata` impassables (account for the `+8`/`+4` pad). Write a
draft `encounter.json` and play it in Sandbox. Document the loss list.

**Open question 1 resolved: `EncounterDefinition` is on neither the
root nor a "random variant child" in the sense feared.** The root
component is `EncounterTemplate`, holding `List<EncounterDefinition>
encounterDefinitions` and, separately, `List<EncounterBkgDefinition>
encounterBkgDefinitions` — the board lives on the **bkg** list, not the
encounter list. `InitializeEncounterTemplate` randomly indexes both
lists at runtime (seeded by the room's generator seed) and assigns the
result to `selectedEncounterDef`/`selectedEncounterBkg` — but that
method requires a live `LevelManager.CurrentRoom` and never runs during
a cold, read-only prefab inspect, so `GetComponent<EncounterDefinition>()`
on the prefab root returns **null** and `selectedEncounterDef` is null.
Read `encounterDefinitions[0]` (and `encounterBkgDefinitions[0]`)
directly, logging the count when it's more than 1.

Empirically this barely matters for `EncounterDefinition`: **609 of 610
shipped rooms have exactly one.** (Source: a prior AssetStudio catalog
pass, `docs/character-reference/_extracted/base-game/templates/catalog/board-sizes.csv`
— not independently re-verified this pass.) The `EncounterBkgDefinition`
count (where the board actually lives) is **not confirmed** by that
catalog and is the real remaining risk — flag it in Phase 1's own
loss-list report per room rather than assuming 1:1.

**Open question 2 resolved: yes, `CheckCanSpawn` filters spawn
composition, on four independent axes** — quest-vs-editor
(`notInQuest` config key), a probabilistic `variant-chance` (re-rolled
every load, not seeded), a map-darkness band, and a
`variant-quest-context` key/value match against live quest state. All
four read live `MetagameManager` state that isn't meaningful during a
cold inspect, so a raw prefab read is a strict **superset** of what any
one playthrough ever sees — including editor-only test units
(`notInQuest=true`) and mutually-exclusive quest-context variants
stacked on the same hexes with no marker distinguishing them in the
geometry. Decision needed before Phase 1 ships a draft: import
everything and flag gated entries in the loss-list report (recommended
— filtering at import time is impossible anyway, since `variant-chance`
is nondeterministic and quest-context requires live state), vs. some
other filter.

**Other corrections to this doc's original assumptions** (found while
resolving the two questions above):

- `EncounterData` has **three** spawn lists, not one `spawns` field:
  `spawnDataHeroes` / `spawnDataEnemies` / `spawnDataCinematicUnits`.
  Cinematic entries have no Lab equivalent — drop them, don't import as
  BadSide combatants.
- `isHeroSpawn` is not a runtime field — hero slots are just
  `spawnDataHeroes` list membership. `isLegendSpawn` is read from the
  per-spawn `LevelPieceConfig` bag (`data.config.GetConfig("isLegendSpawn", ...)`),
  not a `SpawnUnitData` field.
- `encounterLimits` (the doc's source for `camera`) is **all zeros on
  a cold prefab** — it's assigned at runtime from a `BoxCollider2D`
  that `EncounterBkgDefinition.Initialize` creates on the fly. Reading
  it directly gets nothing; either recompute what `Initialize` would
  produce (from the bkg's `TileTestController` or mesh bounds) or skip
  `camera` in the v1 draft and derive it later from the imported board
  extent.
- The `+8`/`+4` live-board pad ( `LevelManager.CreateLevelFromFile`)
  shifts each room's origin by `OffsetCoord(4, 2)`. Because the row
  shift (2) is even, odd-r parity is preserved and the conversion
  collapses to a plain `col += 4; row += 2` on top of the room-local
  cube coords — no full cube-math re-derivation needed. This exact
  shortcut does not generalize to an odd row shift.
- `LokrLab/Encounter/EncounterPlacementRules.AuthoredSize` — an
  **existing** helper this track was going to reuse — hardcodes
  16×20 for every template except one special case. That's correct for
  `combat_banditambush` and roughly 413/610 rooms, but wrong for the
  182 rooms (~30%) actually sized 20×24, plus a handful of other sizes.
  Phase 1 needs to read `hexWidth`/`hexHeight` off the imported
  `boardMetadata` directly rather than relying on this stub as-is —
  worth fixing the stub itself, not just working around it, since other
  callers already depend on it.
- `TemplateObjectData` (`encounterObjs`) carries a serialized
  `prefabName` string field **in addition to** the PPtr — the doc's
  "props are PPtrs, name resolve is research" was pessimistic. Pulled
  forward into Phase 1 itself (not Phase 2 as planned here) once the
  first in-game test showed props had no Lab representation at all —
  see "First in-game test" above, bug 4.
- Coordinate conversion: reuse `LokrLab/Encounter/EncounterEdit.cs`'s
  existing `WorldToOffset` (world → OffsetCoord, currently private —
  promote to `internal`) rather than reimplementing `Layout`/`OffsetCoord`
  math from scratch. It does **not** clamp out-of-bounds results the
  way the vanilla `PointToHexItem` convenience method does — pair it
  with an explicit bounds check, which is what Phase 1 wants anyway
  (a spawn that lands off-board should be a loss-list entry, not a
  silently clamped edge cell).
- `EncounterTerrainCatalog`'s existing `EnsureTemplatesBundle` (the
  `templates`-bundle loader Phase 1 is told to copy) deliberately does
  **not** call the obvious `AssetBundleManager.LoadAsset<T>` API —
  that call hits disk and overwrites the bundle cache with `null` on a
  second load even when Unity refuses the duplicate, breaking
  `LevelRoom`'s own later load. Reuse `EnsureTemplatesBundle` itself
  (promote to `internal`), don't re-implement bundle loading.

### Phase 2 — Props and tiles

Resolve `prefabReference` → name vs `scenario/catalog/deco-names.txt`.
Enumerate Tilemap → `tiles[]` (Phase 12 two-cell mapping). Decide
whether full tile import is worth it when the host template already
paints the floor.

### Phase 3 — Host strategy

**Status:** Resolved 2026-08-17. Decision: **keep template art**
(`template: "combat_banditambush"`) rather than normalizing to
`fighttesterempty` + imported placements. The risk this phase was
meant to weigh — hidden vanilla spawns on a populated host — is already
closed by [`EncounterHostSpawnSuppressPatch`](../../../LokrLab/Encounter/Patches/EncounterHostSpawnSuppressPatch.cs)
(added during Phase 1's second in-game test): its two Harmony prefixes
gate on `EmbeddedFightHost.IsActive && EmbeddedFightHost.EncounterOwnsEmbed`,
both true only inside the Lab's own Setup/Sandbox embed and false for
every real campaign fight, so the shipped room's own baked
`InitializeEncounter`/`InitializeObjects` never runs while the Lab
roster is spawning. Confirmed in-game against two **populated** hosts,
not synthetic empty ones — `combat_banditambush` (third in-game test,
duplicates gone) and `combat_goblinraid` (fourth in-game test,
decorative units). `EmbeddedFightStartFightSpawnPatch` (priority 600,
runs before `Stage.StartFight`) spawns the Lab roster unconditionally
while `EmbeddedFightHost.IsActive`; it does not itself need to guard
against the host's own spawn, since the companion suppress patch
already removes that path.

Normalizing to `fighttesterempty` is no longer needed to avoid
double-spawn and is not planned — keeping the vanilla template
preserves full host art for free, which is strictly better once the
suppress patches make it safe. This mechanism only covers the Lab's
own embed (Setup/Sandbox); Phase 5's guarded campaign-load hook is a
**separate** interception point (`CreateLevelFromFile`/`InitializeEncounter`/
`LoadEncounterLogic`) and still needs its own double-spawn guard when
it's built, following the same `Prefix` pattern as
`EncounterHostSpawnSuppressPatch`.

### Phase 4 — Scope lock

Import + Sandbox is the first ship. Runtime override is the second
ship on **this** track (guarded load hook). Custom Adventures stays
quest / map authoring. Do not grow `encounter.json` into a room array
here.

### Phase 5 — Guarded campaign load hook

**Status:** Phase 5 implemented and confirmed working in-game 2026-08-17
(LokrLab 0.12.124 + LokrPatch 1.0.12) — this is the first part of the
whole track that touches a real campaign fight/save rather than only
Setup/Sandbox test sessions. Getting there took five rounds of same-day
in-game fixes against a real `combat_woodscrossroads` campaign save,
two of which needed a second attempt after the first made things worse
(see below for the full history). The one cosmetic gap this left —
enemies/decorations not visible during a locked room's opening
cinematic — is now closed: [encounter-creator.md](encounter-creator.md)
Phase 18 (cinematic-id tagging), confirmed in-game 2026-08-17
(LokrLab 0.12.127). This track's Phase 5 crash chain also surfaced
[encounter-fidelity-gaps.md](../not-started/encounter-fidelity-gaps.md)
— a full inventory of vanilla mechanics (wall definitions, per-spawn
config, …) the Lab still can't reconstruct, now tracked as
`encounter-creator.md` Phases 19–23.

**First in-game test (2026-08-17): NullReferenceException hangs the
fight on the loading screen.** User locked a raw import of
`combat_woodscrossroads` and walked into that quest in a real campaign
save. `LogOutput.log` (Unity logging enabled) showed the claim engaged
correctly — `LevelManager.CreateLevelFromFile` → `EncounterDefinition.InitializeEncounter`
→ `EncounterCampaignOverridePatch.PlaceHeroes` → vanilla's own
`InitializeMetaGameUnit` → `ConfigureCinematicIds` — but crashed inside
`ConfigureCinematicIds` with a bare NRE. Root cause: the `SpawnUnitData`
built for each hero only set `spawnPos`/`flipped`, leaving `config`
null; `InitializeMetaGameUnit` passes `spawnUnitData.config` straight
into `ConfigureCinematicIds`, which dereferences it with no null check.
Fixed by setting `config = new LevelPieceConfig()` on every
`SpawnUnitData` this patch builds (both the placed and the
overflow/unplaced branch). Also added a positive-path `LogInfo` line
("'<name>' is locked by '<folder>' -- overriding this fight.") since
the patch was previously silent on success, making a claim failure and
a claim-that-crashed indistinguishable from the log alone — this is
what confirmed the claim itself was matching correctly before the NRE
was found.

**Second in-game test (2026-08-17, same session): opening cinematic
NREs and hangs the fight.** With the `config` fix above deployed, the
fight progressed past hero placement (log shows abilities loading,
`UIFightNavController` reaching `CINEMATIC` state) and then crashed:

> `Could not find cinematicEntity with cinematicId: villager01` /
> `Could not find cinematicUnit with cinematicId, couldnt't find go
> villager01` / `NullReferenceException` in
> `CinematicHelper.OverrideAnimationI`, called from vanilla's own
> `Cinematic.run` coroutine.

Root cause: `combat_woodscrossroads`'s opening cinematic is a vanilla
Lua script that looks up a unit by a `cinematicId` string
(`"villager01"`) — a tag vanilla's own `ConfigureCinematicIds` applies
when it spawns `spawnDataCinematicUnits` in the normal (unsuppressed)
path. This track's import never captured that tag (`VanillaEncounterImporter`
drops `TemplateObjectData`/`SpawnUnitData.config` entirely, decorations
included), and the campaign-override spawn path never re-applies it, so
the Lua script's lookup finds nothing and vanilla's own cinematic
runner NREs on the null result — this is exactly the "`EncounterLogic`
Lua / waves — No [Lab equivalent]" gap Phase 1's fidelity table already
flagged, now hit concretely. First fix (0.12.119) disabled
`LevelManager.runCinematics` entirely for a locked room (same
precedent LokrLab Sandbox already uses for the same reason). **This
made things worse, confirmed in-game same session:** the fight stopped
crashing but hung on an infinite loading screen instead — the exact
symptom already tracked in
[`campaign-fight-loading-stuck.md`](../../issues/resolved/campaign-fight-loading-stuck.md).
Disabling cinematics wholesale also skipped whatever normally dismisses
the campaign fight's loading overlay, which is apparently coupled to
cinematic completion, not independent of it. Fixed properly (0.12.124)
with a much narrower patch: `LokrPatch.Patches.CinematicOverrideAnimationNullUnitPatch`
null-guards `CinematicHelper.OverrideAnimationI` directly — the API
docs already flag this exact NRE as a general base-game bug
independent of this track ("Missing cinematic ids usually warn+null
then NullReferenceException on `.GetUnit()`"). The generated
`OverrideAnimation` `CinematicItem` wrapper still marks itself done
after calling the I-method regardless, so skipping just the broken
step lets the rest of the cinematic sequence — and the loading-screen
dismiss — continue normally. `runCinematics` is no longer touched by
this track at all. Full cinematic-id fidelity (so the reference
resolves instead of needing a guard) is still tracked as its own item
in [encounter-fidelity-gaps.md](../not-started/encounter-fidelity-gaps.md).

Before re-testing: the same raw `combat_woodscrossroads` import also
surfaced the Phase 1 open-question-2 risk concretely — all 16 imported
enemies are `CheckCanSpawn`-gated (mutually-exclusive quest-variant
stacks), several sharing hexes, so Setup only manages to place 9 of
them (dropped: `orcarcher_3/7/8`, `orcwarrior_2/3`, `goblin_2/4` —
"no hex" warnings). Locking this project as-is means the campaign
override will show whichever 9 of the 16 happened to win hex placement,
not the vanilla room's normal 4 (2 archers, 1 goblin, 1 orc).

**Tried and reverted same day (0.12.120 → 0.12.121):** made the
importer skip every `CheckCanSpawn`-gated entry by default, on the
assumption that "gated" meant "quest-variant clutter that never shows
in a normal playthrough." Wrong assumption, confirmed in-game: **all
16** of `combat_woodscrossroads`'s enemy entries carry some gating key
(not 4 clean + 12 flagged), so filtering on key presence imported
**zero** enemies. A gating key's presence doesn't mean an entry never
spawns — `CheckCanSpawn` evaluates the key's *value* against live
state, and this room most likely randomizes its composition per fight
via `variant-chance` on every slot, meaning there may be no single
fixed composition to auto-derive at all. Reverted to importing
everything (unchanged Phase 1 behavior); the recommended path is
manual pruning in Setup after import, not an automatic filter. Full
writeup: [encounter-fidelity-gaps.md](../not-started/encounter-fidelity-gaps.md)
item 3.

**Clarified same day: pruning is a choice, not a requirement.** The
user's actual goal is editing a vanilla room to whatever composition
they want, not necessarily reproducing vanilla's usual 4 enemies — so
keeping all 16 alive at once is legitimate. What *is* required
regardless of count: every combatant needs a distinct hex, since
several entries were authored at the same tile as their
mutually-exclusive vanilla alternates. All 7 collisions were resolved
by nudging the losing entry to the nearest free, unblocked neighbor hex
(odd-r BFS) rather than deleting anything — 20/20 combatants (4 heroes
+ 16 enemies) ended up with unique positions.

**Fourth in-game crash (2026-08-17), confirmed independent of the
collision/composition issue.** Retested with all 20 combatants placed
(zero "no hex" warnings this time) — the fight still hit the identical
`InitiativeBar.HighlightActiveUnit()` NRE / per-frame crash loop,
proving it was never about enemy count. Real root cause:
`SandboxRoster.SpawnAt` (what spawns campaign-override enemies) builds
a `Unit` and calls `stage.AddUnit` directly, but never registers an
`InitiativeBar` portrait the way vanilla's own spawn paths
(`CreateUnit`/`InitializeMetaGameUnit`) do — whenever the
initiative-sorted active unit was one of these spawned enemies,
`HighlightActiveUnit` dereferenced a portrait that was never created.
LokrLab already has a fix for exactly this gap in the Setup/Sandbox
embed (`SandboxFightControls.EnsureFightHud`, which walks `stage.units`
and calls `AddPortrait` on anything missing one) — called from
`EncounterCampaignSpawnPatch` right after enemy spawn, before vanilla's
`FightStartedEvent` fires. Shipped as 0.12.122 — **retested, did not
fix it**: identical crash, plus the "no portrait" log line now
appearing 136 times instead of 16 (the retry coroutine hammering the
same gate repeatedly). Real reason: `EnsureFightHud`'s portrait fixup
only fires for a unit already in `SkillsBar.skillPerUnits` (the
player's 5-slot skill bar) — Sandbox populates that for every unit via
`Finish(takeOverAll: true)`, but a real fight leaves AI enemies as AI
(`takeOverAll: false` in Encounter contexts), so they never get a
skill-bar entry and never satisfied that gate. `EnsureFightHud` had
never actually been exercised for a genuine AI enemy in any previously
tested context. Fixed by adding
`SandboxFightControls.EnsureInitiativePortraits` — the same
`AddPortrait` loop with the `SkillsBar` gate removed, added
unconditionally the way vanilla's own enemy spawn path must already do
for any normal fight to have enemy portraits at all. Fixed 2026-08-17
(0.12.123); re-confirm pending.

**Scope decision (asked of the user before writing any of this):**
vanilla's `EncounterDefinition.InitializeEncounter(List<Unit> heroes,
bool isFirstEncounter)` is one method that places the real,
save-backed party `Unit` objects (passed in, never recreated) onto
their spawn hexes *and* spawns enemies *and* spawns cinematic units —
there is no seam to replace only part of it, and a Harmony prefix can
only skip the whole method or none of it. Chose **full override
including heroes** over a narrower enemies-only cut, accepting that
hero placement is genuinely new logic that has never run against a
real save before.

**Claim mechanism.** Deliberately *not* implied by `Template` alone
(that would risk the "global campaign rewrite" Encounter Creator Phase
1c already forbade, and would make an ordinary host-only art-borrow
project accidentally override a real room). `EncounterFileModel` gets
a new explicit field, `Locked` (schema v15, default false) — importing
or hand-editing a room never opts it in by itself. Setup's Encounter
inspector shows a "Lock as campaign override" toggle
(`EncounterNodes.DrawLockedField`) once `Template` names a real vanilla
room (i.e. `!EncounterTemplateRules.IsEmptyEnough(...)` — locking
`fighttesterempty`/`combat_bridge` would target a room with no baked
spawn data of its own).

**Registry.** [`EncounterCampaignOverrideRegistry`](../../../LokrLab/Encounter/EncounterCampaignOverrideRegistry.cs)
scans `EncounterLabPaths.Category` fresh on every lookup rather than
caching — `InitializeEncounter` fires once per room load, not per
frame, so a handful of small JSON reads is not a hot-path concern, and
this sidesteps the exact stale-in-memory-registry bug the Character
track hit on delete (`character-close-lab-crash-after-deleting-open-project.md`)
**without** needing `ProjectTypeRegistration.OnDeleted` wiring —
deleting or unlocking a Lab folder takes effect on the very next fight
load for free, no extra hook required. This is a deliberate deviation
from this phase's original plan (which called for wiring `OnDeleted`
the way [vanilla-character-edit.md](../completed/vanilla-character-edit.md)
Phase 5 does).

**Originally a two-stage patch** (hero placement in `InitializeEncounter`,
enemy/decoration spawn deferred to `Stage.StartFight` because hero
placement is pure world-space math while enemy spawning was assumed to
need a live `stage.board`). **Corrected 2026-08-17** by
[encounter-creator.md](encounter-creator.md) Phase 18: decompiled source
proved that assumption wrong — vanilla's own `EncounterDefinition.CreateUnit`
builds a `Unit` from raw world position (`data.spawnPos + this.gridPos`)
and calls `Stage.instance.AddUnit` directly, no board/hex lookup, and a
locked room's OnStart cinematic (which looks entities up by
`cinematicId`) runs *before* `Stage.StartFight` — so deferring the spawn
that far was landing tagged entities two steps too late for the
cinematic to find them (confirmed in-game via log line ordering: the
cinematic's "Could not find cinematicEntity" warnings preceded this
patch's own tagging by dozens of lines). Now a single-stage spawn, plus
one leftover follow-up patch for something unrelated:

- [`EncounterCampaignOverridePatch`](../../../LokrLab/Encounter/Patches/EncounterCampaignOverridePatch.cs)
  prefixes `EncounterDefinition.InitializeEncounter`. Resolves the
  current room's template name from `__instance.GetComponentInParent<EncounterTemplate>()`'s
  GameObject name (clone suffix stripped), checks the registry, and —
  only when claimed and no Lab embed is active
  (`EmbeddedFightHost.IsActive`) — does everything in one pass:
  - **Heroes** — places each real hero `Unit` onto the claimed file's
    `source="spawn"` slots in list order, via the public
    `EncounterDefinition.InitializeMetaGameUnit(Unit, SpawnUnitData, bool)`
    vanilla itself uses for the same job (never recreates the Unit, only
    positions it; world position comes from `VanillaEncounterImporter.LiveLayout`
    run in reverse — promoted to `internal` for this reuse). Overflow
    heroes (more party members than spawn slots) get
    `InitializeMetaGameUnit(unit, new SpawnUnitData(), setSpawnPos:
    false)` — `AddUnit` still runs so nobody is dropped from the fight,
    matching vanilla's own "Could not find spawn position" fallback for
    the same edge case.
  - **Enemies and decorations** — `SpawnEnemiesAndDecorations` mirrors
    `CreateUnit`'s world-position approach directly (not
    `SandboxRoster.SpawnAt`'s board/hex-based one), evaluated through
    [encounter-creator.md](encounter-creator.md) Phase 25's runtime
    variant rules (`EncounterSpawnContext.Campaign()` +
    `EncounterVariantRules.ResolveCombatantIds`/`ResolveDecorationIds`)
    so quest/chance/darkness-gated rows resolve against live campaign
    state, not just raw-imported and always spawned.
  - Both are tagged via `EncounterCinematicTags.Apply`/`BuildConfig` so
    entities carry the same `cinematicId`/`cinematicIds` vanilla's own
    spawn path would have given them.
  - Stashes the claimed file (`PendingFile`) for the next patch, then
    returns false (skip vanilla's own enemy/cinematic spawn entirely —
    Lab already supplied everything).
- [`EncounterCampaignSpawnPatch`](../../../LokrLab/Encounter/Patches/EncounterCampaignSpawnPatch.cs)
  prefixes `Stage.StartFight` (priority 600, same as the embed's spawn
  patch) but no longer spawns anything — `EncounterRoster.SpawnCampaignEnemiesAndDecorations`
  was deleted as redundant once spawning moved into `InitializeEncounter`.
  All that's left is an unrelated InitiativeBar-portrait fixup
  (`SandboxFightControls.EnsureInitiativePortraits`): `SandboxRoster.SpawnAt`-style
  spawns never register an InitiativeBar portrait the way vanilla's own
  spawn paths do, which crashed `Stage.Update` in a per-frame loop the
  first time this track hit a locked room with more than one enemy.
  Always returns `true` — `StartFight` itself still has to run to begin
  the fight.

**v1 scope is combatants only** — deliberately does **not** call
`EncounterEdit.ApplyAuthoredBoard`, `EncounterTiles.ApplyAuthoredTiles`,
or `EncounterProps.Apply` for the campaign path. The host's own board,
floor, and props stay 100% vanilla (this is exactly what Phase 3's
"keep template art" decision already bought); only hero placement and
enemy/decoration composition are overridable. A future phase could
widen this to props/tiles, but that reopens the same double-spawn
question class Phase 1 already solved once for combatants and hasn't
been solved for props in the campaign (non-embed) context.

**Not yet confirmed — needs an actual in-game pass before anyone
relies on this for a real playthrough:**
- Hero placement against a real save-backed party (never tested
  anywhere in this codebase before this phase)
- Multi-encounter chained quests (`currEncounterIndex` "incremented on
  win-and-continue" — each `InitializeEncounter` call resolves the
  template name independently via the GameObject hierarchy, but this
  has no test coverage)
- Tutorial / scripted rooms, `CheckCanSpawn` variants, mid-run live
  reload, save continue into an overridden room (original Phase 5
  confirm list, still open)
- The raw-import-is-a-superset risk flagged back in Phase 1's open
  question 2 applies with real stakes here: a `Locked` project built
  straight from `VanillaEncounterImporter` without pruning
  `CheckCanSpawn`-gated / quest-variant entries could show units in a
  real playthrough that a raw prefab read can't distinguish from what
  any one save would actually see. Locking an unpruned raw import is
  not recommended.

Questions: one Lab project per room vs later room array? New template
names that have no bundle asset (that is closer to Adventures)?

---

## Open questions

1. Acceptable import fidelity for “looks like bandit ambush”?
2. What fraction of vanilla props are not in the scenario deco catalog?
3. ~~Double-spawn risk on populated hosts?~~ Resolved 2026-08-17 — see Phase 3.
4. Offline AssetStudio batch dump vs on-demand runtime import?
5. Keep calling this “edit vanilla” in the UI, or “Import room / remix”?

---

## Related docs

- [encounter-fidelity-gaps.md](../not-started/encounter-fidelity-gaps.md) — full inventory of vanilla mechanics this track can't reconstruct yet, ranked by how much they break a locked override
- [encounter-creator.md](../started/encounter-creator.md) Phase 1a–1c, 17, Later
- [extensions.md](extensions.md) — Custom Adventures
- [EncounterTemplateRules](../../../LokrLab/Encounter/EncounterTemplateRules.cs)
- [EncounterRoster](../../../LokrLab/Encounter/EncounterRoster.cs)
- [EncounterTerrainCatalog](../../../LokrLab/Encounter/EncounterTerrainCatalog.cs)
- [EmbeddedFightHost](../../../LokrLab/Character/EmbeddedFightHost.cs)
- [sandbox-encounter-units-snap-to-authored-facing.md](../../issues/resolved/sandbox-encounter-units-snap-to-authored-facing.md) — Sandbox units snap to authored facing after each action (confirmed)
- [sandbox-encounter-camera-autofocus-wrong.md](../../issues/resolved/sandbox-encounter-camera-autofocus-wrong.md) — Sandbox fight-camera autofocus lands wrong (held off; confirmed)
- Base-game: [EncounterDefinition](../../api/base-game/EncounterDefinition.html),
  [SpawnUnitData](../../api/base-game/SpawnUnitData.html),
  [MapQuestStatus](../../api/base-game/Ironhide/Legends/Model/Metagame/Map/Quests/MapQuestStatus.html),
  [AssetBundleManager](../../api/base-game/Ironhide/AssetBundles/AssetBundleManager.html)
