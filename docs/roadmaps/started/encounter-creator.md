# Encounter Creator

**Status:** Started — Phase 17 (hero spawn points + Sandbox; schema v13) confirmed in-game 2026-08-17 (LokrLab 0.12.104). Phase 16a (exploration pockets, per-unit aggro radius, fight-end fence; schema v10) and Phase 16b (painted trigger regions with a catalog + pocket targeting + overlapping per-trigger hex sets; schema v12) both confirmed in-game 2026-08-16 (LokrLab 0.12.90 / 0.12.96). Phase 15 (Play camera bounds, schema v8) and Phase 14 (scenario props) both confirmed in-game 2026-08-16 (LokrLab 0.12.77 / 0.12.71). Combatants/Props visual catalogues in 0.12.75 (enemy kind-prefab exo; spritesheet-bundle prop thumbs). Phase 13 terrain catalog confirmed in-game 2026-08-16. Phase 12 floor-tile paint confirmed in-game 2026-08-16. Phase 11 grow-board confirmed in-game 2026-08-16. Phases 18–23 added 2026-08-17 — vanilla-fidelity capabilities (cinematic-id tagging, wall definitions, per-spawn config, sub-decorations, quest-variant tooling, variant/camera measurement) surfaced by [vanilla-encounter-edit.md](vanilla-encounter-edit.md) Phase 5's real-campaign crash chain, cataloged in [encounter-fidelity-gaps.md](../not-started/encounter-fidelity-gaps.md). Phase 18 (cinematic-id tagging) confirmed in-game 2026-08-17 (0.12.127) — enemies/decorations now spawn at InitializeEncounter time (matching vanilla's own CreateUnit) instead of too late at Stage.StartFight, and are correctly tagged and visible throughout a locked room's opening cinematic. Phase 19 closed (dead wall-definition feature). Phases 20–21 done in 0.12.128–0.12.129 (not yet in-game confirmed). Phase 22 core mechanism done in 0.12.130 (same-hex `VariantGroup` + `ActiveId`; its originally planned Setup UI is superseded by Phase 25). Phase 23 done in 0.12.131 (610/610 rooms have one EncounterDefinition and one EncounterBkgDefinition; camera MeshFilter fallback). Phase 24 done in 0.12.131 (Setup inspector for cinematic ids / forcedStates / initiative / isLegendSpawn / prop rotation; not yet in-game confirmed). Phase 25 done in 0.12.133 (runtime variant rules, schema v20), confirmed in-game 2026-08-18. Phase 26 (trigger-driven WAV + vanilla MasterAudio music, schema v23) confirmed in-game 2026-08-21 (LokrLab 0.12.196) — Setup, Sandbox, Adventure Play, and locked campaign fights. Phase 27 (custom encounter scripting — `OnStart`/`OnEnd`/`OnLose`/`OnEndTurn`/dialogs on Lab-authored encounters) also raised 2026-08-18 — research only, no code; does not touch a locked vanilla room's own untouched Lua. **Direction updated 2026-08-19**: a snapshot-based, C#-native cinematic system, not raw Lua text — also a planned step toward [shared-encounter-runtime-api.md](../not-started/shared-encounter-runtime-api.md)'s unification goal (Sandbox as first caller, a reusable player/runtime for a later Adventure Play caller). **Trigger-activated cinematics required 2026-08-21**: the cinematic player/runtime must also hook Phase 16b's existing trigger fire moment, so triggers activate cinematics (same site Phase 26 uses for music — not a second detection path).  
**Raised:** 2026-08-16  
**Last updated:** 2026-08-26 — Phase 29 confirmed in-game (LokrLab 0.12.261): already-there cinematic moves stay put; `nontrigger:N` plus `trigger` in a parallel block no longer double-books the starter.  
**Owner:** LokrLab (suite). LokrLabApi stays contracts-only.

A **separate project type** (`encounter`) in the LokrLab suite. The
intended product is a **full visual map editor** (draw the hex grid,
drag enemies and props, paint floor tiles) plus Play in the in-lab fight
hole. v1 is the project-type scaffold on a stock template, not that
editor yet. It is **not** a Sandbox feature, **not** Custom Adventures,
and **not** a Unity prefab editor. Character Sandbox stays the live
iterate tool and may **load** an Encounter project to play it. This is
[phasing.md](../phasing.md) item 7 and editor-redesign Phase 10.

See also [sandbox-workstation.md](../completed/sandbox-workstation.md),
[editor-redesign.md](editor-redesign.md) §2.5 / §6.3 / Phase 10,
[lab-suite-merge.md](../completed/lab-suite-merge.md),
[extensions.md](../not-started/extensions.md) (Custom scripting + Custom Adventures stay
there).

---

## Why a separate roadmap

[editor-redesign.md](editor-redesign.md) Phase 10 is one
paragraph: "Encounter as the second many-projects type." That is the
*shell* reason this exists (cross-project refs, not a singleton). It is
not enough to build from.

[extensions.md](../not-started/extensions.md) still lists Encounter next to a later Lua
plugin and Custom Adventures. Those are different tracks. This file owns
Encounter only.

Ability Lab overhaul taught the same split: a research/design gate, then
implementation phases, with Custom Adventures and campaign injection
explicitly out.

---

## Why this is not a Unity prefab editor

Vanilla combat rooms are **prefabs** in the `templates` asset bundle, not
KV/JSON the Lab can write:

| Base-game type | What it actually is |
|---|---|
| `EncounterTemplate` | Prefab wrapper: board, walls, background, a list of `EncounterDefinition` variants |
| `EncounterDefinition` | `MonoBehaviour` on that prefab: instantiates props, enemies, cinematic units, hero spawn slots |
| `EncounterData` | Runtime lists: `spawnDataHeroes` / `spawnDataEnemies` / `spawnDataCinematicUnits` / `encounterObjs` |
| `SpawnUnitData` | `unitId`, `spawnPos`, `flipped`, `hasInitiative`, `isLegendSpawn`, `cinematicId` |

Sandbox already bypasses all of that. It loads `fighttesterempty` (an
empty 16x20 walkable board) and calls `Stage.AddUnit` for a hero plus
one enemy. Encounter Creator v1 **authors Lab JSON and feeds that same
spawn path**. Do not try to emit new `EncounterDefinition` prefabs.

Win/lose in the engine is `Stage.CheckFightEnd`: living `GoodSide == 0`
is a loss; else living `BadSide == 0` (and `OwnSide == 0`) is a win.
Mutual wipe is a loss. Custom objectives (survive N turns, kill a named
unit) are not v1.

Vanilla "waves" are sequential **rooms** on `MapQuestStatus.encounters`
(a list of template names). That is Custom Adventures, not this editor.

---

## Already decided

Recorded here so Phase 2 does not re-litigate them.

| Decision | Source |
|---|---|
| Lives in the LokrLab **suite** (`LokrLab/Encounter/`), not a new plugin, not on `LokrLabApi` | [lab-suite-merge.md](../completed/lab-suite-merge.md) |
| Many-projects type (`encounter`), not Ability Library's singleton | [editor-redesign.md](editor-redesign.md) §2.5.1 |
| Per-type folder root under `Mods/LokrLab/` | editor-redesign §2.3; suite merge nested categories |
| Combatants are **read-only `ProjectReference`s** (plus vanilla unit ids); jump **switches** session, no split-view | editor-redesign §2.5 |
| Play uses the existing additive embed (`StartEmbeddedFight` / `fighttesterempty` hole). Lab stays open. | [sandbox-workstation.md](../completed/sandbox-workstation.md) |
| Encounter Lab is its **own project type**. Do not build it into Character Sandbox (no Sandbox workspace, no Sandbox node-tree branch). | this doc (2026-08-16) |
| Target UX is a **full visual editor** (draw grid, drag units/props, paint tiles). v1 does not ship that editor. Phase 1b/1c: **high with Harmony** for grow-and-paint + visual editor + exploration; not infinite streaming. | this doc (2026-08-16) |
| Encounter Harmony patches live in **LokrLab** (extend the existing embed host). Not `LokrPatch`, not `LokrCharacterLoader`. Guard so campaign fights stay vanilla. | Phase 1c (2026-08-16) |
| v1 workspaces are **Setup** (default, summary) and **Play** (embed). Setup becomes the map editor after Phase 8. | Phase 2 (2026-08-16) |
| Authored placement is **OffsetCoord** (`col` / `row`). Convert with `HexBoard.HexToCenter` at spawn. Do not store vanilla world `spawnPos`. | Phase 1a (2026-08-16) |
| v1 default template is `fighttesterempty`. Optional second empty board: `combat_wip`. `combat_blank` is not empty. | Phase 1a (2026-08-16) |
| Character Sandbox stays the live iterate tool (debug panel, one hero). It may **load** an Encounter project to play-test. Authoring stays on Encounter. | this doc |
| File → Save / Ctrl+S / dirty `*` / close prompt already exist; Encounter must set `ProjectSession.IsDirty` | [lab-save-ux.md](../completed/lab-save-ux.md) |
| Hover strip already exists; Encounter binds a new sidecar when the UI exists | [lab-hover-coverage.md](../completed/lab-hover-coverage.md) |
| No Ability card registry (or Encounter-specific widgets) on `LokrLabApi` | prior track constraint |
| Custom Adventures waits on this | [extensions.md](../not-started/extensions.md) |

Recommended on-disk root (confirm in Phase 2, match suite categories):

```
Mods/LokrLab/LokrEncounterLab/<encounterId>/
  project.json
  encounter.json
  aliases.json          (optional; same slug/$alias rules as Character)
```

`ScanCategory` = `LokrEncounterLab`. There is **no** runtime loader in
`LokrCharacterLoader` for v1 — play-only users cannot run an authored
encounter in campaign until Custom Adventures (or a later loader) exists.
That matches editor-redesign §2.7: FolderRoot stays with the authoring
plugin until a runtime consumer exists.

---

## Target editor (the product)

The Encounter Lab workspace should become a **WYSIWYG map editor**, not a
form that happens to spawn a fight. Animator is the precedent: a live
viewport you draw into, with the inspector as details.

| Tool | What the author does |
|---|---|
| Grid | Draw / erase hexes; set exact shape and size; grow the board |
| Units | Drag Character refs and vanilla enemies onto hexes (facing, side, rank on drop or in the inspector) |
| Props | Drag obstacles / scenery onto hexes from a palette |
| Floor | Paint floor tiles (grass, stone, …) onto hexes |
| Triggers | (Phase 1b) paint proximity / trigger regions for exploration-combat |

v1 is still Node Tree + inspector + Play on `fighttesterempty`. That is
the scaffold so Save / Play / combatants exist. The visual editor is the
goal Phase 1b is researching, then later phases after 8. Do not ship a
second "good enough" inspector-only Encounter Lab and call the track
done.

---

## What v1 is

A Lab project you can create, save, reopen, and Play:

- One arena template (default `fighttesterempty`; other empty-enough
  templates if Phase 1 finds them).
- A list of combatants: Character project refs and/or vanilla unit ids,
  each with side (`GoodSide` / `BadSide`), optional hero rank, hex
  placement, facing.
- At least one `GoodSide` unit (otherwise `CheckFightEnd` auto-defeats
  on the first tick — same load-bearing rule as Sandbox).
- Play / Stop in the **Play** workspace hole, same embed as Stage /
  Sandbox. **Setup** is the default tab (summary in v1).
- Node Tree + inspector + File Tree; create sheet (Name / Slug / Alias).
- Hover copy for Encounter controls.

## What v1 is not

- Custom Adventures (map, quest chain, multiple rooms, rewards).
- Drawn / expandable boards, drag-in units/props, painted floor tiles,
  exploration-before-combat — **the target editor**; research in
  Phase 1b; not v1 even if the answer is yes.
- Mid-fight waves. `encounterHelper` Lua stays out of v1 but has a
  research-first phase now — see [Phase 27](#phase-27--custom-encounter-scripting-lua).
- Custom win/lose beyond vanilla wipe.
- Authoring obstacles / walls / backgrounds on a stock template (those
  are baked into the prefab). A later drawn-board phase may own
  walkability paint if Phase 1b allows it.
- Building Encounter into Character Sandbox or Ability Lab Stage.
- Injecting encounters into campaign / arena / tavern.
- A runtime `CharacterAPI` encounter event (no play-without-Lab path).
- A new BepInEx plugin.
- Expanding `EmbeddedFightRequest` into a general roster API unless Phase
  2 proves Stage's 1v1 cannot stay a separate call. Prefer a
  suite-internal spawn list next to `SandboxRoster`.

---

```
Phase 1a vanilla rooms     --+
Phase 1b authored board      +-->  Phase 2 editor design (gate)
Phase 1c Harmony surfaces  --+         |
                                       v
                             Phase 3 project type + save
                                       |
                                       v
                             Phase 4 combatants
                                       |
                                       v
                             Phase 5 placement
                                       |
                                       v
                             Phase 6 Play in embed
                                       |
                                       v
                             Phase 7 arena template picker
                                       |
                                       v
                             Phase 8 hover copy
                                       |
                                       v
                             Phase 9 Setup board + click-to-place
                                       |
                                       v
                             Phase 10 walkability paint
                                       |
                                       v
                             Phase 11 grow-board
                                       |
                                       v
                             Phase 12 floor-tile paint
                                       |
                                       v
                             Phase 13 terrain catalog
                                       |
                                       v
                             Phase 14 scenario props
                                       |
                                       v
                             Phase 15 Play camera bounds
                                       |
                                       v
                             Phase 16a exploration pockets
                                       |
                                       v
                             Phase 16b painted triggers
                                       |
                                       v
                             Phase 17 hero spawn points + Sandbox load
```

**Gate:** Phases 7–17 are all confirmed in-game.

Phase 1b/1c do **not** gate v1. Phase 2 records the answer (**high with
Harmony** for the three product goals; not infinite streaming) so later
phases can be added without pretending v1 already has a drawn map.
Phase 6 does not wait on Phase 7: Play can hardcode `fighttesterempty`
the way Sandbox does today. Phase 8 can overlap Phase 6/7. Sandbox
"load this Encounter" is a later consumer, after Encounter Play works.

---

## Phase 1a — Research vanilla rooms

**Status:** done 2026-08-16 (decompile + `templates` bundle dump). No
Encounter code. Catalog:
[templates/catalog/](../../character-reference/_extracted/base-game/templates/catalog/).

Goal was a short catalog of what a Lab encounter can *reuse*, not a
second Base Game HTML pass.

### Findings

Vanilla rooms are **prefabs**, loaded by name:
`AssetBundleManager.LoadAsset<GameObject>("templates", encounterName)`.
The bundle has **610** containers (611 `EncounterTemplate` assets; one
leftover). Almost every room has a Unity `Tilemap` (609 Tilemaps).

**Board size** from 610 `EncounterBkgDefinition.boardMetadata`:

| Size | Cells | Count | Notes |
|---|---|---|---|
| 16 x 20 | 320 | 413 | Dominant skirmish / quest room |
| 20 x 24 | 480 | 182 | Arena layouts |
| 15 x 30 | 450 | 4 | `combat_wastelandbf*` |
| 23 x 28 | 644 | 2 | `combat_stormcloudmbf`, `_tony` — vanilla max |
| 20 x 22 | 440 | 2 | `combat_krumthrone`, `combat_krumcoliseum_thony` |
| 13 x 20 | 260 | 2 | dungeon-spider rooms |
| 12 x 12 | 144 | 2 | tutorial dungeon intros |
| 13 x 12 / 10 x 20 | 156 / 200 | 1 each | tutorial / spider |
| 0 x 0 | 0 | 1 | `encounter3` — mesh leftover, not a board |

There is **no** vanilla huge or infinite map. `LevelManager` then pads a
single room: `width += 8`, `height += 4`, then `Stage.CreateBoard` +
stamps `boardState` + `HexBoardViewComponent.SetBoard`. Live
`fighttesterempty` is therefore **24 x 24**. Largest live board is about
**31 x 32**. Hex size constant is `(0.55, -0.33275)`.

**Empty boards** (EncounterDefinition byte size 104, all spawn lists
size 0):

| Template | Board | `boardState` | Use |
|---|---|---|---|
| `fighttesterempty` | 16 x 20 | 101 impassable cells (border / shape) | **v1 default** |
| `combat_wip` | 16 x 20 | 136 impassable | optional second empty |

`combat_blank` is 1128 bytes — not empty. `combat_blank 1` is a named
variant, also not empty. Do not treat small-but-populated test rooms
(`combat_joacotest`, `skilltestscene`) as empty hosts.

**`spawnPos` is world `Vector2`**, not hex OffsetCoord.
`EncounterDefinition.CreateUnit` does
`new Unit(data.spawnPos + gridPos, …)`. Hex snap is later:
`LevelManager.SetUnitsObstacleStatus` → `PointToHexItem(position)`.
`combat_banditambush` hero slots are world points such as
`(6.60, -5.82)` with `config` keys `isHeroSpawn` / `isLegendSpawn`;
enemies carry `unitId` (e.g. `HumanMaleVillagerA`) plus
`unitGroup=BadSide`, `isAI=True`. Lab must store **col / row** and
convert with `HexBoard.HexToCenter`. `GetHexItem` **clamps** off-board
coords to the edge; always `IsCoordInBounds` first (Sandbox already
does).

**`boardMetadata`** is `LevelBoardSave`: `hexWidth`, `hexHeight`, sparse
`boardState` of `{HexCoord q,r,s, walkable}`.
`TheLevel.IsDefaultState` = walkable; the list is mostly **impassable**
cells. Cells not listed default `isPassable = true`
(`GameHexGridItemData` ctor). Reuse this format for authored
walkability; do not invent a second board file.

**Win/lose** (unchanged): `Stage.CheckFightEnd` only if `isFighting`.
`GoodSide == 0` → loss; else `BadSide == 0` and `OwnSide == 0` → win.
Mutual wipe is a loss. `LevelManager.AddTurnMarker()` always adds a
`TURNMARKER` (`UnitGroup.TurnMaker`); that group is neither Good nor
Bad, so it does not affect the wipe check.

Deliverable: locked. Coordinate space = OffsetCoord. Default template =
`fighttesterempty`. Picker second entry = `combat_bridge` (same live
24×24, bridge corridor + props, no enemy spawns). `combat_wip` is the
other empty field; it looks like the default, so it is not in the picker.

---

## Phase 1b — Research authored boards and exploration combat

**Status:** done 2026-08-16 (decompile + dump). **Research only** — no
implementation scheduled from this section. v1 still plays on
`fighttesterempty`.

**Verdict (vanilla only): partial.** Grow-and-paint and a visual editor
are engine-possible with hard limits. Exploration-then-combat has no
stock mode. True infinite streaming is not this type.

**Verdict (with Harmony, Phase 1c): high** for all three product goals
on a large finite board. See Phase 1c. The dummy-unit workaround is a
fallback only.

### The idea

Make encounters more unique than a borrowed arena, authored in a **full
UI editor** (not a property list):

1. **Drawn hex grid.** Paint hexes on and off, set exact shape and size,
   grow the board. Goal: explorable maps for large strategic play, not
   a 16x20 skirmish rectangle.
2. **Drag-in contents.** Enemies, heroes, and props come from palettes
   onto hexes (same gesture as placing parts in spirit, not typing
   col/row).
3. **Painted floor tiles.** Different ground art per hex, not one
   template background for the whole room.
4. **Exploration, then combat.** Entering an encounter does not have to
   mean the fight has started. The player takes their characters' turns
   on the board until a **proximity** (near enemies) or an authored
   **trigger** starts combat — Baldur's Gate 3-style.

### Verdict table

| Goal | Vanilla | With Harmony (1c) | Limiting fact |
|---|---|---|---|
| Drawn / expandable board | **partial** | **high** | Fixed rectangle. Grow width/height + paint `isPassable`. Not infinite. Pathfinding `BinaryHeap` throws above 2^18 nodes (~512x512). Vanilla max authored is 23x28; Lab can go larger. |
| Visual editor | **partial** | **high** | Units: `AddUnit` + existing hex-tap patch. Floor: `Tilemap.SetTile` / clone `HexaTile`. Props: `LoadAsset("scenario", name)` or Prefix `InstantiateObject`. Drag is Lab UI. |
| Exploration-then-combat | **partial / hostile** | **high** | No stock mode. Keep `isFighting`, Prefix `CheckFightEnd` while exploring. Park enemies `NOT_IN_INITIATIVE_BAR` until aggro. Dummy `PREVENT_END_FIGHT` is fallback only. |
| `CreateBoard` after fight load | **feasible** | **high** | Call CreateBoard + SetBoard from Lab. Postfix pool shrink. Camera limits must be grown (`fighttesterempty` AABB is 0). |
| Unity level editor leftovers | **dead as UI** | n/a | Steal `LevelBoardSave` only. |

### Board and view

- **CreateBoard + SetBoard after load:** yes in principle. Vanilla
  `LevelManager.CreateLevelFromFile` does exactly that from
  `boardMetadata` plus padding. Camera max ortho comes from
  `encounterLimits` (background collider). Walls / floor art stay on
  the loaded prefab unless Lab also replaces the Tilemap / props.
- **Hard cap:** none in pathfinding or initiative. Practical cap is
  vanilla's 23x28 metadata / ~31x32 live. `EnsureGridItemsExist` grows
  the hex pool and never shrinks. Huge maps are unproven (pathfinding +
  pool + camera cost). Do not promise infinite or city-scale boards.
- **Arbitrary shape:** paint `isPassable = false` (and hide inactive
  cells). `HexGridItemComponent.SetStatus(false)` hides the **walk
  overlay**, not the floor. Floor shape is the Tilemap, not the hex
  sprites (`HexGridItemComponentAsset` is walk/target states).
- **Grow after save:** yes — bump width/height, keep existing
  `boardState`, CreateBoard + SetBoard. **Shrink:** model yes; view
  leaves leftover pooled hexes unless Lab destroys or hides them.

`ModifyHexPassable` is an ability action that flips one cell's
`isPassable` at runtime. Useful as a paint primitive, not a map editor.

### Floor tiles and props

- Floor art is a **separate layer** from the hex overlay. Almost every
  room has `Tilemap` + `TileTestController` + `HexaTile` (neighbor-masked
  terrains). Painting = `Tilemap.SetTile` plus a `HexaTile` /
  `TerrainData` catalog (`terrainId`, autoconfig from sprite names).
  Neighbor tiles can differ. `encounter3` is a `MeshFilter` leftover,
  not the pattern to copy.
- Props: `EncounterData.encounterObjs` →
  `EncounterEntitiesGenerator.InstantiateObject` uses
  **`prefabReference` PPtr** and world `xPos` / `yPos`. `prefabName` /
  `propId` sit on the struct but the instantiate path ignores them.
  Cinematics load scenario prefabs by name
  (`CinematicHelper.InstantiateGenericPrefab` →
  `AssetBundleManager.LoadAsset<GameObject>("scenario", prefabName)`).
  Drag-in props need a **named palette** from `scenario` / `stuff`,
  then Lab `Instantiate` at a hex. They do not auto-block walkability;
  Lab must paint `isPassable` (or stamp `hasObstacle` for display).
  Prop-name inventory is **not** dumped yet — do that when the visual
  editor phase starts, not for v1.

### Exploration vs combat

Vanilla facts (unchanged). The Harmony path is Phase 1c.

- No vanilla mode with units on a HexBoard, turns happening, and
  `isFighting == false`. `StartFight` sets the flag and requires
  `initiative.ActiveUnit`.
- `isFighting` is only read in a handful of places (`Stage`, hex/target
  HUD, fight nav, initiative bar, lifebars). Those gates **want** the
  flag true so movement and skills keep working.
- Parked enemies as `NOT_IN_INITIATIVE_BAR` drop out of `CheckFightEnd`
  → instant player win unless that method is fenced.
- `EncounterLogic` is Lua cinematics, not exploration.
- Combat end raises `FightEnded`; `LevelManager.FightEndedHandler`
  starts victory / defeat / next-room. `EmbeddedFightHost.OnFightEnded`
  already `Stop()`s the hole — pocket wipe must not fire that event.

### Authoring (the visual editor)

- The Play hole can host brushes later: click-to-hex exists on the
  fight camera; drag-from-list-to-hex does not (Lab UI). Units drop
  via `AddUnit` at `HexToCenter`.
- Leftover Unity editor is dead. Reuse `LevelBoardSave` in
  `encounter.json` (or a sidecar) for width/height + sparse
  impassable cells. Store units as OffsetCoord. Store props as
  `prefabName` + col/row once a palette exists. Store tiles as
  `terrainId` per hex once the `HexaTile` catalog is dumped.
- v1 placement stays inspector fields. Brushes are post-8.

Later phases after 8, in this order: visual map editor (grid + drag
units/props + tile paint), then exploration-combat. Triggers need a
board you authored. Harmony patch list is Phase 1c.

Deliverable: written answer above. Not code.

---

## Phase 1c — Harmony patch plan

**Status:** done 2026-08-16 (decompile + existing LokrLab embed patches).
**Research only.** Do not add these patches until the post-8 visual
editor / exploration phases. v1 Play reuses the embed as-is.

This codebase already replaces tight fight methods for the Lab hole.
Encounter should **extend that host**, not invent a second embed or put
fight-flag patches in `LokrPatch` / `LokrCharacterLoader`.

### What already exists (reuse)

| Patch | What it does | Encounter use |
|---|---|---|
| `EmbeddedFightStagePatch` | Full-method `Stage.Update` while `EmbeddedFightHost.IsActive` (`SafeUpdateWithoutEncounter`). Calls `CheckFightEnd` from **our** loop. | Exploration fence belongs here (or a Prefix on `CheckFightEnd` gated the same way). Do not write a second Update replacement. |
| `EmbeddedFightStartFightSpawnPatch` | Prefix `StartFight` (priority 600); spawns roster before `FightStartedEvent`. | Generalize `SandboxRoster` / `TrySpawnRosterBeforeFight` for N combatants. |
| `EmbeddedFightHexInputPatch` | Prefix `UnitController.OnFingerTap`; hole-camera → hex. | Click-to-place and drag-drop land on this path. |
| `EmbeddedFightCameraPatches` | Replaces edge-scroll with hole drag + wheel zoom. | Keep. Do not re-apply vanilla `encounterLimits` clamps. |
| `EmbeddedSceneHexGridPatch` | Parents `HexGridRoot` under the fight scene. | Keep so a resized board unloads with Stop. |
| HUD NRE guards (`InitiativeBar`, `UnitViewComponent`, `PortraitSkill`, `PowerBarsVisibility`) | Embed-only. | Keep. |

Guard new prefixes with embed-active **and** an Encounter mode flag so
Sandbox 1v1 and campaign fights stay vanilla.

### Board and camera

| Target | Kind | Why |
|---|---|---|
| Lab calls `Stage.CreateBoard` + `HexBoardViewComponent.SetBoard` after the fight scene is ready | call, not a patch | Vanilla `LevelManager` already does this from `boardMetadata` + padding. Calling again replaces `Stage.board`. |
| `HexBoardViewComponent.EnsureGridItemsExist` / `SetBoard` | Postfix | Pool **grows only**. After shrink, hide or destroy leftover pooled hexes (`SetStatus(false)` disables the walk sprite). |
| `CameraBase.ClampTargetCameraPosition` / `SetCameraLimits` / `GrowCameraLimits` + `inGameMaxOrthoSize` | embed-only prefix/postfix | Sandbox and Setup stay unclamped. Encounter Play with an authored `camera` writes those limits and lets vanilla clamp run; missing `camera` keeps today's unlock. Campaign fights stay vanilla. |
| `HexGrid.OddRToMapDataIndex` | **do not patch globally** | Clamps off-board col/row to the edge. Campaign and pathfinding rely on that. Lab always `IsCoordInBounds` first (Sandbox already does). |

Do **not** Harmony-replace `HexBoard` / `GameHexGrid` with a sparse or
streaming grid. `PathFinder` + `BinaryHeap.Expand` **throws above
262144 nodes**. A 200×200 board (40k cells) is inside that; a 512×512
is the hard stop. "Infinitely expandable" means the **editor grows the
rect as the author paints**, then `CreateBoard` + `SetBoard`. Measure
frame cost in the hole before promising city-scale maps.

### Visual editor

| Target | Kind | Why |
|---|---|---|
| Units | none | `Stage.AddUnit` at `HexToCenter`. Hex tap already patched. Drag-from-palette is SimpleUI. |
| Walkability | none (or tiny) | Write `GameHexGridItemData.isPassable` the same way `LevelManager` stamps `boardState`. `ModifyHexPassable` is an ability action, not an editor API. |
| Floor tiles | Lab first; optional Prefix | `Tilemap.SetTile` + `ScriptableObject.CreateInstance<HexaTile>()` cloning `terrainData` from a tile already on `fighttesterempty`. `HexaTile.RefreshTile` updates neighbors. `TileTestController.ConstrainMap` **deletes** tiles outside its `width`/`height` — bump those fields before refresh, or Prefix `ConstrainMap` while Lab is painting. Do not enable SR `TilemapHack` (bakes a mesh and disables the Tilemap). |
| Props | Lab `LoadAsset` first; optional Prefix | `EncounterEntitiesGenerator.InstantiateObject` uses `prefabReference` and ignores `prefabName`. Cinematics already do `AssetBundleManager.LoadAsset<GameObject>("scenario", name)`. Prefer Lab `Instantiate` at a hex. Prefix `InstantiateObject` only if we later fill vanilla `TemplateObjectData` with a name and null PPtr. Props do not auto-block walk; Lab paints `isPassable`. Dump the `scenario` name palette when this phase starts. |

### Exploration-then-combat (preferred Harmony path)

Keep `isFighting == true` so the existing turn loop, hex input, skills
bar, and HUD keep working. Fence the wipe check. Do not invent a
Lab-owned movement loop.

| Target | Kind | Why |
|---|---|---|
| `Stage.CheckFightEnd` | Prefix, return false while Encounter exploration is on | One method. Stops instant win when enemies are `NOT_IN_INITIATIVE_BAR`. Stops `FightEnded` from firing on a pocket that is not the encounter end. Cleaner than a hidden `PREVENT_END_FIGHT` dummy. |
| `EmbeddedFightStagePatch.SafeUpdateWithoutEncounter` | extend | Already the embed `Stage.Update`. After a move / end-turn, run a Lab aggro watcher (hex `Distance` or painted trigger). On trigger: `states.Disable("NOT_IN_INITIATIVE_BAR")` on that pocket and clear the fence. |
| `LevelManager.FightEndedHandler` | Prefix skip when embed + Encounter | Belt-and-suspenders if `FightEnded` still raises (true encounter end vs pocket). Vanilla starts victory / defeat / next-room coroutines. |
| `EmbeddedFightHost.OnFightEnded` | Lab change | Today it `Stop()`s the hole. True encounter end unloads; pocket wipe must not. |
| Initiative / HUD | none extra | `NewInitiativeHandler` already excludes `NOT_IN_INITIATIVE_BAR`. Lifebars hide those units. `TakeOverAICheat` still keys off `isFighting`. |

Do not invent trigger Lua until this loop exists. `EncounterLogic`
(`OnStart` / `OnEndTurn`) is cinematic, not aggro.

Returning to exploration on the **same** board (multiple pockets) is
Lab state: re-enable the `CheckFightEnd` fence after a pocket wipe,
leave units where they stand, do not unload. Full encounter end is a
Lab decision (leave the hole, or a painted exit).

### Where patches live

```
LokrLab/Encounter/Patches/     (new Encounter-only prefixes)
LokrLab/Character/Patches/     (extend embed host / roster / OnFightEnded)
```

Not `LokrPatch` (vanilla bugfixes). Not `LokrCharacterLoader` (content
resolvers). Not `LokrLabApi` (contracts only).

### Do not patch

- `HexBoard` / `GameHexGrid` constructors (no sparse/infinite engine).
- `HexGrid.OddRToMapDataIndex` globally (clamp is load-bearing).
- `_LevelEditorStuff` / `LevelEditorRuntimeHelpers` (returns null).
- Emitting `EncounterDefinition` prefabs.
- Campaign `LevelManager.CreateLevelFromFile` for all fights.

Deliverable: this section. Not code.

---

## Phase 2 — Editor design (gate)

**Status:** locked 2026-08-16. Implement from
[`LokrLab/docs/encounter/editor-design.md`](../../LokrLab/docs/encounter/editor-design.md).
Phase 3 may start. Do not put a drawn-board editor in v1.

Goal was the Ability-overhaul equivalent of "nested cards" — pick the
shape before code.

**Phase 1b/1c verdict (one line):** **high with Harmony** — grow-and-paint
boards and a visual editor are Lab calls + small view/camera/tile
patches; exploration is Prefix `CheckFightEnd` plus the existing embed
`Stage.Update` (keep `isFighting`, park enemies until aggro). Not
infinite streaming. Not v1.

### Locked decisions

| Piece | Lock |
|---|---|
| Type id | `encounter` (`LokrLabApi.EncounterTypeId`) |
| Shape | Many-projects (`IsSingleton = false`), not Ability's old singleton |
| Folder | `Mods/LokrLab/LokrEncounterLab/<slug_token>/` |
| `ScanCategory` | `LokrEncounterLab` |
| Code | `LokrLab/Encounter/`, namespace `LokrLab.Encounter` |
| `ReferenceableProjectTypes` | `character` only |
| Workspaces | **Setup** (priority 0, default) and **Play** (priority 10). Setup is the map viewport (Phase 9) plus walkability paint (Phase 10). Not a single Play tab. |
| Bottom panels | none |
| Create sheet | Name / Slug / Alias via `LabSlugCreateFields` (`hoverPrefix` `encounter.create`) |
| Node Tree | `Encounter` root → `Combatants` folder → one `Combatant` each; `Aliases` like Character / Ability |
| Add Combatant | one node factory on `Combatants` (modal: Character ref or vanilla unit id) + File → Add Combatant |
| Jump | `OnNodeActivated` on a Character combatant → `JumpToProject`. Missing folder: inspector warning, no jump |
| Spawn | Do **not** grow `EmbeddedFightRequest`. Suite-internal `EncounterRoster` (generalize `SandboxRoster`). Pass first `GoodSide` as `CasterUnitId`; ignore default BanditRaider when the roster override is set |
| Save | `EncounterSession.IsDirty`; File → Save / Ctrl+S writes `encounter.json`. Wire `LabSaveUx.TrySaveCurrent` (today only Character / Ability) |
| schema v9 | template + combatants + sparse walkability `overrides` + tiles + terrains + props (`snap` / `x` / `y`) + optional `camera`. Triggers later |

### Data

`project.json` holds identity (same marker as Ability):

```json
{
  "projectType": "encounter",
  "schemaVersion": 1,
  "displayName": "Bandit Ambush"
}
```

`encounter.json` is the fight payload. `displayName` lives only on
`project.json` so rename updates one file.

```json
{
  "schemaVersion": 6,
  "template": "fighttesterempty",
  "walkableDefault": false,
  "tilesDefault": false,
  "overrides": [
    { "col": 8, "row": 10, "walkable": false }
  ],
  "tiles": [
    { "col": 8, "row": 10, "terrainId": 1, "template": "combat_bridge" }
  ],
  "terrains": [
    { "terrainId": 1, "name": "Ice", "source": "import", "template": "combat_bridge" }
  ],
  "combatants": [
    {
      "id": "gerald_1",
      "side": "GoodSide",
      "source": "character",
      "projectId": "necromancer_ad8174",
      "level": 1,
      "col": 6,
      "row": 10,
      "flipped": false
    },
    {
      "id": "banditraider_1",
      "side": "BadSide",
      "source": "unit",
      "unitId": "BanditRaider",
      "flipped": true
    }
  ]
}
```

| Field | Rule |
|---|---|
| `schemaVersion` | Required. v6 writes `tilesDefault`. v1–v5 files still load. |
| `template` | Prefab name. Default `fighttesterempty`. Picker also offers `combat_bridge`. |
| `walkableDefault` | New files write false (blank blocked canvas). Missing key = true (template cells stand). |
| `tilesDefault` | New files write false (strip the template floor). Missing key = true (v1–v5 keep the host Tilemap). |
| `width` / `height` | Legacy 0.12.53 only. Expanded into walkable overrides; not rewritten. Size is derived from walkable hexes. |
| `overrides[]` | Sparse walkability deltas from the loaded template. `col`, `row`, `walkable`. Empty array is legal. |
| `tiles[]` | Sparse floor-tile stamps. `col`, `row`, `terrainId`, optional `template` when the art is not from the host. Empty plus `tilesDefault` true means the template Tilemap stands. |
| `terrains[]` | Node Tree catalog. `terrainId`, `name`, `source` (`template` / `import` / `custom`), `template` prefab. Empty means scan the host room. |
| `combatants[].id` | Required, unique, legal slug. Mint from character slug / `unitId` + index (`gerald_1`). |
| `side` | `GoodSide` or `BadSide` only. Reject anything else. |
| `source` | `character` or `unit`. |
| `projectId` | Required when `source` is `character` (Character folder id). Resolve lazily; missing folder stays listed. |
| `unitId` | Required when `source` is `unit`. |
| `level` | Optional, default `1`. Hero ranks / Character only. |
| `col` / `row` | Optional OffsetCoord. Omitted = Play uses Sandbox center-offset. Phase 5 authors them. |
| `flipped` | Optional, default `false`. |

Unknown keys: rewrite may drop them (typed model, same as Ability).
Empty `combatants` is legal to save, illegal to Play. Play also refuses
zero `GoodSide`. Empty `overrides` means the template cells stand.

Not in schema v6: props, triggers, `OwnSide`, `cinematicId`,
`hasInitiative` (Play units always enter initiative).

### Hover keys (copy in Phase 8)

`encounter.create.Name` / `.Slug` / `.SlugAuto` / `.Alias` / `.AliasAuto`
/ `.IdPreview`; `encounter.template`; `encounter.combatants.Add`;
`encounter.combatant.Source` / `.Project` / `.UnitId` / `.Side` /
`.Level` / `.Col` / `.Row` / `.Flipped` / `.Clear` / `.Remove`;
`encounter.play.Start` / `.Stop`; `encounter.setup.Show` / `.Hide` /
`.Place` / `.Block` / `.Unblock` / `.Tile` / `.Erase` / `.Terrain`.

### Setup vs Play

| Workspace | v1 | Later |
|---|---|---|
| **Setup** | Summary: name, template, Good/Bad counts, read-only combatant list. Inspector still edits the selected node. | Map editor (draw grid, drag units/props, paint tiles). |
| **Play** | Embed hole + Start / Stop. Same `StartEmbeddedFight` / `fighttesterempty` host as Sandbox / Stage. | Unchanged host; exploration fence is Phase 1c / post-8. |

Opening an Encounter project lands on Setup. Switching to Play does not
auto-start the fight.

---

## Phase 3 — Project type + save

**Status:** Done. Confirmed in-game 2026-08-16 (LokrLab 0.12.36).

Implement [editor-design.md](../../LokrLab/docs/encounter/editor-design.md).

- `LokrLabApi.EncounterTypeId = "encounter"`.
- `EncounterProjectType.Register()` from suite `Awake` next to Character
  and Ability.
- Paths, `project.json` marker, create / load / delete, display name.
- `EncounterSession` with `IsDirty` on edits; File → Save writes
  `encounter.json` (empty combatants list is legal to save, illegal to
  Play). `LabSaveUx.TrySaveCurrent` calls `EncounterSession.TrySave`.
- Setup workspace summary (no Play, no combatant factory yet).
- Project Browser shows the type; New Project wizard includes it.
- xUnit: empty and combatant JSON round-trip; `ValidateCombatant` rejects
  unknown side / bad id; invalid rows are skipped on parse.

No Play yet. Create / reopen / dirty star / close prompt confirmed
in-game 2026-08-16.

---

## Phase 4 — Combatants

**Status:** Done. Confirmed in-game 2026-08-16 (LokrLab 0.12.37).

- Node Tree + Add Combatant (Character ref and vanilla unit id).
- Inspector: side, level (Character / hero ranks only), remove.
- Jump to referenced Character (switch session + back breadcrumb).
- Missing Character folder: inspector warning, still listed.
- xUnit: JSON round-trip, reject unknown `side`, slug id, mint unused
  `stem_n`.

Placement can default to Sandbox's center-offset heuristic until Phase 5.
Add Combatant (Character + unit), Jump + Back, missing-folder warning,
and dirty star confirmed in-game 2026-08-16.

---

## Phase 5 — Placement

**Status:** Done. Confirmed in-game 2026-08-16 (LokrLab 0.12.38).

- Author `col` / `row` / `flipped` (Phase 1a locked OffsetCoord).
- Clamp to the **live** board (authored + LevelManager pad 8×4).
  `fighttesterempty` / `combat_wip` are 24×24. Empty hex = Play
  center-offset.
- Warn on duplicate hex and partial col/row. Play still rejects
  duplicates.
- v1 is inspector fields, not a click-to-place hex overlay. Drag-onto-hex
  is the target editor (Phase 1b / post-8), not a v1 gate.

Clamp, Clear placement, flipped, and duplicate warning confirmed
in-game 2026-08-16.

---

## Phase 6 — Play in embed

**Status:** Done. Confirmed in-game 2026-08-16 (LokrLab 0.12.39).

- Play workspace hole; Start / Stop.
- Spawn the authored roster **before** `Stage.StartFight` (same
  `TrySpawnRosterBeforeFight` rule as
  [fight-started-empty-initiative-nre.md](../../issues/resolved/fight-started-empty-initiative-nre.md)).
- Refuse Play with zero `GoodSide` units.
- Fight-end unloads the hole; lab stays on Encounter Play.
- Do not call `ReopenAfterFight`. Do not enable the vanilla debug spawn
  panel unless we explicitly want it (default: off — this is an authored
  fight, not Sandbox iterate).
- Ability Stage and Character Sandbox 1v1 must still work.
- Do not add "load Encounter" to Sandbox in this phase. That consumer
  comes after Encounter Play is confirmed.

Code: `EncounterPlay` (arm flag), `EncounterRoster` (spawn),
`EncounterPlayRules` (Unity-free validate), `EncounterPlayViewport`
(Start / Stop hole). `EmbeddedFightHost` uses the session `template`
and the Encounter roster when armed. Play uses the in-memory payload
(no auto-save).

Start / Stop, authored roster spawn, GoodSide validation, and Stage /
Sandbox 1v1 confirmed in-game 2026-08-16.

---

## Phase 7 — Arena template picker

**Status:** Done. Confirmed in-game 2026-08-16 (LokrLab 0.12.41).

- Dropdown of Phase 1's empty-enough template names; default
  `fighttesterempty` (open field). Second entry: `combat_bridge`
  (bridge corridor, no enemies). Both live 24×24. `combat_wip` looks
  like the default, so it is not offered.
- Changing template dirties the project and clamps placement; Play uses
  the in-memory name.
- Two usable templates exist, so the picker is shown. An unknown saved
  name stays on the list until the author picks an empty host.
- If only one usable template exists, skip the picker and document that.

Code: `EncounterTemplateRules` (Unity-free names / options). Encounter
inspector dropdown replaces the free-text field.

Dropdown, `combat_bridge` vs open field, dirty star, and Play using the
in-memory name confirmed in-game 2026-08-16.

---

## Phase 8 — Hover copy

**Status:** Done. Confirmed in-game 2026-08-16 (LokrLab 0.12.42).

- `LokrLab/Sidecars/encounter-hover.md` plus optional
  `Mods/LokrLab/encounter-hover.md` overlay.
- Extend `AbilityHoverCopy.Reload` / `LabHoverInfo` the same way
  character-hover was added (third sidecar, later files win per key).
- Bind create sheet, combatant fields, Play / Stop, template.
- Copy rules: engine meaning + gotcha + legal values
  ([lab-hover-coverage.md](../completed/lab-hover-coverage.md)).

`LabHoverInfo` loads the third sidecar after character-hover. Later
files win per key. Compiled fallbacks cover `encounter.template`,
`.play.Start`, and `.combatant.Side`.

Hover strip, create sheet, template, combatants, and Play / Stop keys
confirmed in-game 2026-08-16.

---

## Phase 9 — Setup board hole + click-to-place

**Status:** Done and confirmed in-game 2026-08-16 (LokrLab 0.12.47).

First visual-editor slice. Taps write existing `col` / `row`.

- Setup toolbar: Show board / Hide board, hint, template line, hole.
- `EncounterEdit` arms the embed; `EncounterRoster` previews the
  authored roster. Empty roster is legal. No GoodSide uses
  `BanditRaider` as caster id only — do not spawn the default 1v1.
- Prefix `Stage.CheckFightEnd` while edit is armed so the preview
  does not auto-defeat. The embed `Stage.Update` skips the turn loop;
  fight HUD stays hidden; walkable hexes are painted (not a move range).
- Tap a preview unit to select that combatant. Tap an empty hex with
  a combatant selected to write col/row, dirty Save, and move the
  preview. Reject OOB, duplicate, and impassable hex. Do not
  call `SelectPoint`.
- Play Start still works. Stage / Sandbox stay 1v1.
- Wipe / win unloads the hole. Does not Single-load victory or defeat.

Confirmed in-game 2026-08-16:

- Setup → Show board: template appears; empty roster does not auto-defeat.
- Select a combatant, tap a hex: inspector col/row update, dirty `*`, preview moves.
- Tap a preview unit: that combatant selects in the tree.
- Duplicate / OOB / impassable tap: status bar, no write.
- Hide board / leave Setup: embed stops. Play Start still works. Stage / Sandbox stay 1v1.
- No AI turns; no fight HUD; overlay is walkable hexes only.

---

## Phase 10 — Walkability paint

**Status:** Done and confirmed in-game 2026-08-16 (LokrLab 0.12.52).

Sparse authored walkability on the stock template.

- Schema v2: `overrides: [{ col, row, walkable }]`. v1 files still
  load (empty overrides). Always write schema 2 (until Phase 11 writes 3).
- Setup tools: Place / Block / Unblock. Default Place.
- Block / Unblock tap an empty hex, dirty Save, write live
  `isPassable`, refresh the walkable-only overlay. Occupied hex:
  select the unit and refuse paint.
- Apply overrides before roster spawn on Show board and Play.
- Play AI-to-player HUD:
  [`play-ai-first-missing-walk-and-skills.md`](../../issues/resolved/play-ai-first-missing-walk-and-skills.md).

Confirmed in-game 2026-08-16: Place / Block / Unblock, Play uses
overrides, fight-end stays in Lab, AI-first player turn shows walk
hexes and the skills bar.

---

## Phase 11 — Grow-board

**Status:** Done and confirmed in-game 2026-08-16 (LokrLab 0.12.59).

Grow or shrink the live HexBoard from walkable hexes. No stored
width/height.

- Schema v3. Live size is derived from walkable overrides and
  placements (template live minimum 24×24, cap 64). Leftover 0.12.53
  `width` / `height` expand into walkable overrides and are not rewritten.
- Setup Unblock on the one-hex impassable ring past the walkable edge
  grows the board. Block those outer walkable cells shrinks back to the
  template minimum. Play has no halo.
- Drag-paint Block / Unblock. Off-board clicks use unclamped `PointToHex`
  and grow to the cursor hex. Hover ghost marks the off-grid target.
- Embed camera is unclamped (pan + wheel zoom). Place snaps without
  `Unit.Move` occupancy so no leftover invalid hex.

Confirmed in-game 2026-08-16: grow-to-cursor, drag-paint, hover ghost,
no stray pool hexes, cannot Block under a unit, Place leaves no trailing
invalid overlay, camera pan/zoom in the hole.

---

## Phase 12 — Floor-tile paint

**Status:** Done and confirmed in-game 2026-08-16 (LokrLab 0.12.63).

Sparse `HexaTile` stamps on the template Tilemap. No props. Size still
comes from walkable hexes.

- Schema v4: `tiles: [{ col, row, terrainId }]`. v1–v3 still load
  (empty tiles). Always wrote schema 4 (v5 now).
- Setup Tile / Erase. Only terrains with neighbor-masked hex sprites
  paint. Names like `MountainDarkDirt` that only have an `errorSprite`
  are omitted. Left-drag paints; Erase or right-drag restores the
  template. Off-board: Unblock first.
- Map odd-r hexes onto the vanilla rectangular Grid. Each combat hex
  is two cells wide (left + right A/B sprites) — stamp both or only
  the left half fills. Odd rows shift +1. Reuse a `HexaTile` already
  on the map. While Encounter owns the embed, a `GetTileData` postfix
  swaps `errorSprite` for an interior hex sprite when neighbor masks
  miss.
- Prefix `TileTestController.ConstrainMap` while Encounter owns the
  embed so vanilla crop does not delete painted cells past the template
  rect. Campaign fights stay vanilla.
- Apply on Show board and Play.

Confirmed in-game 2026-08-16: two-cell hex stamps sit on the hexes;
Erase restores the template; Tile does not grow the board.

---

## Phase 13 — Terrain catalog

**Status:** Done and confirmed in-game 2026-08-16 (LokrLab 0.12.70).

Move terrains out of the Setup toolbar and into the Node Tree so
imported stage art and later custom terrains have a home.

- Schema v6: `tilesDefault` false on new files (strip the template
  floor). `terrains: [{ terrainId, name, source, template }]`.
  Optional `tiles[].template` when the stamp is not from the host.
  v1–v5 still load (missing `tilesDefault` keeps the host floor).
  Always write schema 6.
- Terrains folder beside Combatants. Host hex-art terrains scan from
  the already-loaded `templates` bundle (do not call `LoadAssetBundle`
  again — that nulls the cache and Show board NREs). Import from
  another prefab. Custom mints `custom_N` (no art yet).
- Select a terrain node (or Use for Tile) to switch Setup to Tile.
  Toolbar dropdown is gone.
- Paint resolves `HexaTile` from the source prefab, not only the live
  host Tilemap. Custom without art refuses paint.
- Lab embeds hide vanilla Paralax foregrounds (leaves, vines). The
  unclamped embed camera makes those layers sit wrong. Campaign
  fights keep them.

Confirmed in-game 2026-08-16: Terrains folder lists host art; import
from another stage paints that sheet; custom is a stub; Paralax
foregrounds stay off in the embed.

---

## Phase 14 — Scenario props

**Status:** Done and confirmed in-game 2026-08-16 (LokrLab 0.12.71).

Place `scenario` deco prefabs on hexes. Vanilla rooms store props as
PPtrs; Lab loads by name the same way cinematics do
(`LoadAsset("scenario", name)`, lowercased). Palette dump:
[scenario/catalog/](../../character-reference/_extracted/base-game/scenario/catalog/).

- Schema v7: `props: [{ id, prefabName, col, row, flipped }]`.
  v1–v6 still load (missing key = empty). Schema v9 adds `snap`
  (default true) and free-move `x` / `y`. Always write the current
  schema.
- Props folder beside Terrains. Add Prop picks a deco name (asset
  path contains `deco`). File → Add Prop.
- Select a prop, Place, tap a live hex. Does **not** auto-block walk
  (use Block). Does **not** grow the board (Unblock first).
- Show board and Play instantiate under `HexGridRoot`. Campaign
  fights stay vanilla.

Confirmed in-game 2026-08-16:

- Add Prop lists deco names. Pick one; a Node Tree row appears.
- Place on a live hex: the prefab appears. Save / reload / Show /
  Play keep it. Flipped mirrors X.
- The hex stays walkable until Block. Off-board taps do not grow.
- Stage / Sandbox / campaign rooms are unchanged.

---

## Phase 15 — Play camera bounds

**Status:** Done and confirmed in-game 2026-08-16 (LokrLab 0.12.77).

Author a world-space AABB in Setup and apply it only during Encounter
Play. Setup stays unclamped so the rect can be drawn. Sandbox and
campaign fights stay vanilla. Do not grow `EmbeddedFightRequest`.

- Schema v8 optional `camera`: `{ minX, minY, maxX, maxY, lockZoom,
  orthoSize? }`. Missing object = today's unclamped embed. v1–v7 still
  load.
- Setup Camera tool: drag to create, handles to resize, interior to
  move. Cyan overlay. Encounter inspector: numbers, lock zoom, Use
  current view (copy the Setup hole frustum), Clear.
- Play writes `CameraBase.cameraLimits`, enables vanilla
  `ClampTargetCameraPosition`, and skips wheel zoom when `lockZoom` is
  on. Authored `orthoSize` is clamped so the view still fits the rect.
  `extendEncounterLimitsWidth` stays false on authored bounds.

Confirmed in-game 2026-08-16:

- Show board, Camera tool (or Use current view), Save, Play: pan stays
  inside the cyan rect and zoom stays locked when the toggle is on.
- Clear camera (or a v7 file) keeps Play unclamped.
- Setup still pans and zooms freely while drawing the rect.
- Sandbox and campaign fights are unchanged.

---

## Phase 16 — Exploration-then-combat

**Status:** Done and confirmed in-game 2026-08-16. Sub-phase 16a
(pockets, per-unit aggro radius, fight-end fence, LokrLab 0.12.90) and
sub-phase 16b (painted trigger regions with a catalog + pocket
targeting, LokrLab 0.12.96) both confirmed.

Entering an Encounter doesn't have to mean the fight has already
started. The player moves GoodSide units on the board — `isFighting`
stays true so the existing turn loop, hex input, skills bar, and HUD
keep working — while BadSide combatants sit parked
(`NOT_IN_INITIATIVE_BAR`, no turn, hidden from the bar) until a **pocket**
of them aggroes. True multi-pocket: independent enemy groups wake
independently, a partial kill never falsely ends the encounter, and a
real party wipe or a true full clear (every pocket, parked or not) still
fires normally with zero changes to `LevelManager.FightEndedHandler` or
`EmbeddedFightHost.OnFightEnded` — see the fence design below.

### Key fence insight (why no pocket bookkeeping is needed in `CheckFightEnd`)

Vanilla `Stage.CheckFightEnd` excludes `NOT_IN_INITIATIVE_BAR` units from
its living-side counts. GoodSide is never parked, so a real party wipe is
always detected correctly. The only bug case: some BadSide units are
parked-but-alive while the currently-active pocket is fully dead, so
vanilla's *filtered* BadSide count hits 0 and declares victory early.

**Correction found in first in-game test:** the fence must not scan
`stage.units` for *any* `BadSide && NOT_IN_INITIATIVE_BAR` unit — some
unit definitions (dummy / hazard / trap kinds, e.g. `IcicleRainDummyUnit`,
`DummyUnitThornTrap`) ship `NOT_IN_INITIATIVE_BAR` **and**
`NON_TARGETABLE` baked into their own `states` block, permanently, by
design, unrelated to exploration. A blind scan treats such a unit as an
eternally-unaggroed pocket and blocks victory forever even after every
authored enemy is dead. The fence instead asks
`EncounterExploration.HasLivingParkedMembers()` — true only for units
this system actually parked and is still tracking. Units that already
carry `NOT_IN_INITIATIVE_BAR` right after spawn (before Encounter's own
`Enable` call) are skipped from pocket tracking entirely in
`EncounterRoster.BeginExploration`, left exactly as authored. With that
scoping: **is any exploration-tracked BadSide unit alive and still
parked?** If not, delegate straight to the original method — covers
mid-fight, a true full clear, and a real defeat identically.

### Sub-phase 16a — pockets, per-unit aggro radius, fight-end fence

**Status:** Done and confirmed in-game 2026-08-16 (LokrLab 0.12.90).

- Schema v10: file-level `exploration` (bool, default false — off is
  today's instant-fight behavior byte-for-byte) and `defaultAggroRadius`
  (int, default 4). Per-BadSide-combatant `pocket` (string, optional —
  shared non-empty value wakes together; empty = solo pocket keyed by
  the combatant's own id) and `aggroRadius` (int, optional — overrides
  the file default for that unit only). v1–v9 files still load.
- `EncounterRoster.Spawn` → `BeginExploration`: when `exploration` is
  true, every BadSide unit that does **not already** carry
  `NOT_IN_INITIATIVE_BAR` right after spawn parks
  (`states.Enable("NOT_IN_INITIATIVE_BAR")`) and is grouped into pockets
  by `pocket`/id, each member carrying its resolved radius. A unit that
  is *already* parked at spawn (dummy / hazard / trap `UnitDefinition`s
  with `NOT_IN_INITIATIVE_BAR` baked into their own `states` block) is
  skipped — never tracked, never woken, never touched.
- `EncounterExploration.Tick`, wired into
  `EmbeddedFightStagePatch.SafeUpdateWithoutEncounter` right after the
  `EncounterEdit.IsArmed` branch (no early return — normal turn logic
  keeps running for GoodSide's own turns): every embed frame, checks
  still-parked pockets against living GoodSide hexes via
  `EncounterExplorationRules.PocketsToAggro` (Unity-free hex-distance
  math). A pocket wakes the instant **any** living member's own radius
  reaches a GoodSide unit — mixed short/long-range members in the same
  pocket are allowed. Once aggroed, a pocket is not rescanned. Waking a
  member also calls `InitiativeBar.initiativeInst.AddPortrait(unitView)`
  — the bar's `initiativePositions` is a one-time snapshot built at
  `FightStartedEventHandler` from whichever units aren't parked *then*;
  nothing else re-adds a portrait for a unit that becomes visible later,
  so this call is required or the woken unit fights with no bar entry.
  Guarded against units with no `ExoSkeletonData` (vanilla's own
  `AddPortrait` NREs on that; dummy/hazard kinds have none, but they're
  already excluded from tracking above, so this is a defensive backstop).
- `EncounterExplorationFightEndPatch` prefixes `Stage.CheckFightEnd`
  per the fence insight above — asks
  `EncounterExploration.HasLivingParkedMembers()`, not a raw
  `stage.units` scan.
- Inspector: root Encounter node gets an `Exploration` toggle and
  `Default Aggro Radius` field; each BadSide combatant gets `Pocket`
  and `Aggro Radius` fields (shown only while Exploration is on).
- xUnit: schema round-trip for `exploration` / `defaultAggroRadius` /
  per-combatant `pocket` / `aggroRadius`; `EncounterExplorationRules`
  pocket-aggro math (in/out of radius, multiple pockets, per-member
  radius, no GoodSide hexes, empty pockets).

Confirmed in-game 2026-08-16:

- `exploration:false` (default/legacy file): Play behaves identically
  to today — every combatant joins initiative immediately.
- Two pockets (a tagged pair sharing `pocket`, plus a solo untagged
  enemy) with different `aggroRadius` per member: enemies stand on the
  board but are absent from the initiative bar, skills bar, and AP bar;
  the player can move freely turn after turn without any enemy acting.
- Approaching only the solo enemy wakes just it and adds its portrait
  to the initiative bar; killing it does not end the encounter (no
  premature victory) while the tagged pair stays parked and inert.
- Approaching the tagged pair wakes both together, both get portraits;
  clearing everything ends the fight normally (victory fires, hole
  tears down as today).
- A dummy/hazard/trap combatant (already `NOT_IN_INITIATIVE_BAR` from
  its own definition) in the same encounter never joins initiative,
  never gets a portrait, and never blocks victory once every real
  enemy is dead.
- Save / reload keeps `exploration`, `defaultAggroRadius`, and every
  `pocket` / `aggroRadius`.
- Setup, Sandbox's own 1v1, and campaign fights are unaffected.
  Sandbox Load Encounter (Phase 17) must run this same exploration
  path — see 0.12.100.

### Sub-phase 16b — painted trigger regions

**Status:** Done and confirmed in-game 2026-08-16 (LokrLab 0.12.96).
Redesigned once already (below) from first-pass feedback before ever
confirming — schema v11 (same-day) does not migrate to v12.

Adds a drawable alternative to plain radius: a **trigger catalog**
(mirrors Terrains: a real Node Tree row per trigger, not inferred from
painted cells) where a trigger can name a **target pocket** — entering
the painted region wakes that whole pocket directly, which is the
primary authoring path (tag your pocket, paint one region, done — no
per-unit bookkeeping). A combatant can *also* opt into a trigger
individually via its own `Trigger` field, independent of which pocket
that trigger targets, for one-off "this specific unit also wakes on
this region" cases. Either path can fire; a pocket wakes on whichever
condition (its own trigger, a member's radius, or a member's individual
trigger) is satisfied first.

**First-pass feedback that drove this redesign:** Add Trigger didn't
show in the tree until a cell was painted (ids were inferred from
painted/referenced data, not a real catalog row); the paint overlay
only updated on hover, not on tool/selection change; there was no
rename; and forcing every pocket member to set its own `Trigger` field
was redundant busywork instead of one assignment on the trigger itself.

- Schema v12: **`triggers`** is now the catalog —
  `[{ id, pocketKey? }]` — one row per trigger, `pocketKey` optional
  (which pocket this trigger wakes as a whole). **`triggerCells`** is
  the sparse paint — `[{ col, row, triggerId }]`, one triggerId per hex,
  last paint wins (same model as `tiles`). Per-BadSide-combatant
  `triggerId` (string, optional) is unchanged: an individual opt-in,
  independent of the trigger's own `pocketKey`. v1–v10 files still
  load; v11 (same-day, never confirmed) does not migrate — that shape
  reused the `triggers` key for painted cells directly, which v12's
  catalog now owns.
- `EncounterTriggerRules.cs` (Unity-free), catalog half: `Find(file,
  id)`, `Add`, `Rename` (cascades to every painted cell and every
  combatant's `triggerId`), `RemoveDefinition` (drops the catalog row,
  every painted cell, and every combatant reference), `CatalogIds`,
  `CombatantsUsing` (individual opt-ins), `PocketMembers` (BadSide
  combatants sharing the trigger's `pocketKey`, matching the same
  "blank Pocket = solo keyed by id" rule as 16a), `MintTriggerId`. Cell
  half unchanged in shape, renamed to operate on `TriggerCells`:
  `Find(file, col, row)`, `Set`, `Clear`, `RemoveAllCells`, `HexesFor`.
- `EncounterExplorationRules.PocketsToAggro` gained an optional
  `pocketRegions` parameter (`pocket key → List<HashSet<HexPos>>`):
  checked per pocket *in addition to* member conditions — a pocket
  wakes if either its own named-trigger region is entered, or any
  member's own radius/region condition fires. Looked up only for
  pockets already present in `parkedPockets`; a trigger naming a
  pocket that isn't tracked (already fully aggroed, or a typo) is a
  safe no-op. `EncounterRoster.BeginExploration` builds this map from
  every catalog trigger with a non-empty `pocketKey`, resolved via
  `OffsetCoord.RoffsetToCube` same as per-member regions.
- Setup: `Trigger` tool unchanged (left-drag paints the Node-Tree-
  selected id, right-drag erases, `EncounterPaintRules.ForEachOnLine`,
  off-board needs Draw Hex first, `AREA_DAMAGE` hex overlay). **Fixed:**
  the overlay now repaints (`EncounterEdit.ShowFullGrid()`) on every
  tool switch and every trigger selection change (toolbar button, Node
  Tree Paint button, Add Trigger), not only on hover. **Fixed:**
  `EmbeddedFightCameraPatches`'s right-drag-owns-paint check
  (`paintOwnsRight`) only listed `DrawHex`/`PaintTerrain`, so right-drag
  erase on the Trigger tool also panned the embed camera underneath the
  stroke. Added `EncounterEditTool.Trigger` to that list. **Fixed:**
  `PaintTriggerLine`/`EraseTriggerLine` dirtied Save and refreshed the
  Setup toolbar per stroke but never called
  `LokrLabApi.LokrLabApi.RequestRefresh()`, so the open trigger's
  inspector (painted-hex count, connected-units lists) went stale while
  painting — Tile/Terrain painting never needed this since their
  inspectors don't show a live paint-derived count. Both now call it.
  **Fixed:** cells were keyed by `(col, row)` alone (one trigger per
  hex, matching Tile's one-terrain-per-hex model), so painting trigger B
  over a hex already owned by trigger A silently stole it — and
  right-drag erase while A was selected could erase B's cell at that
  hex. Cells are now keyed by `(col, row, triggerId)`: `Find(file, col,
  row)` is gone; `HasCell`/`Set`/`Clear` all take the trigger id, so
  each trigger owns its own independent hex set and regions can overlap
  on the same hex without disturbing each other.
- **Fixed, shared embed input (not Encounter-specific):**
  `LokrCharacterLab.Patches.EmbeddedFightHexInputPatch` (the
  `UnitController.OnFingerTap` Prefix every embedded fight uses —
  Sandbox, Ability Stage, Encounter Setup/Play) never checked which
  mouse button caused the tap. LeanTouch's mouse-simulated finger fires
  `OnFingerTap` for right- and middle-clicks too, so panning the embed
  camera with the middle button (or right-drag on a non-paint tool)
  also selected, placed, or moved a unit underneath the drag. Added
  `IsNonLeftMouseTap()`: swallows the tap when a mouse button is
  involved and it isn't specifically a left-button release; pure touch
  input (no mouse buttons down or just released) is unaffected.
- Node Tree: `Triggers` folder lists `file.Triggers` (the catalog)
  directly, so **Add Trigger appears immediately** — mints into the
  catalog, arms the tool, selects the new node. Each row: **rename**
  (id text field, cascades), **Pocket** field (`pocketKey`, blank =
  none), cell count, Paint, a live list of connected units split into
  "Pocket members" (via `pocketKey`) and "Individually opted in" (via
  each combatant's own `Trigger` field), and Remove (full cascade).
- Per-BadSide-combatant inspector: `Trigger` dropdown sourced from the
  catalog (`CatalogIds`), unchanged position/behavior otherwise.
- Hover copy: added `encounter.trigger.Rename`, `encounter.trigger.Pocket`;
  updated `encounter.triggers.Add`, `encounter.trigger.Paint`,
  `encounter.trigger.Remove`, `encounter.combatant.TriggerId` for the
  catalog + pocket-targeting model.
- xUnit: `EncounterTriggerRulesTests` rewritten for the catalog API
  (Add/Rename-cascades/RemoveDefinition-cascades/CombatantsUsing/
  PocketMembers/MintTriggerId) plus cell storage; `EncounterExplorationRulesTests`
  extended for `pocketRegions` (wakes regardless of member conditions,
  no false trigger outside the region, safe no-op for an untracked
  pocket key).

Confirmed in-game 2026-08-16:

- Add Trigger: the row appears in the Triggers folder immediately, with
  zero painted cells.
- Select a trigger (toolbar button or Node Tree Paint): the painted
  region shows the `AREA_DAMAGE` overlay immediately, without hovering.
- Rename a trigger: painted cells and any combatant's Trigger field
  still resolve correctly under the new id.
- Set a trigger's Pocket to a tagged pocket (no per-unit Trigger
  fields set): entering the painted region wakes every member of that
  pocket at once.
- A combatant outside that pocket can still individually select the
  same trigger from its own Trigger field and wake on the same region.
- The trigger's inspector lists the right pocket members and individual
  opt-ins as combatants are added/changed.
- Remove Trigger clears the catalog row, every painted cell, and every
  combatant reference (both pocket-targeting and individual opt-in
  paths stop firing).
- Two triggers painted over the same hex: each shows its own correct
  cell count; right-drag erasing one while it's selected leaves the
  other's cell on that hex untouched.
- Painting off-board does not grow the board; Draw Hex first does.
- Save / reload / Show board / Play all keep the catalog, cells, and
  every combatant's Trigger field.
- Setup, Sandbox's own 1v1, and campaign fights are unaffected.
  Sandbox Load Encounter (Phase 17) must run this same exploration
  path — see 0.12.100.

---

## Phase 17 — Hero spawn points + Sandbox "Load Encounter"

**Status:** Confirmed in-game 2026-08-17 (LokrLab 0.12.104).

0.12.102 removes Encounter Play and Ability Stage. Character, Ability,
and Encounter all use a Sandbox workspace (Start sandbox / Stop
sandbox) and shared `LabSandboxChrome`. The live-fight arm is
`EncounterSandbox`.

0.12.101 folds Sandbox Load Encounter into `EncounterPlay` (optional
spawn fill + debug panel). One live-fight arm: tiles, exploration,
camera bounds, enemy AI, and win/lose. The exploration fight-end fence
uses vanilla's living-GoodSide filter so a dead hero ends the fight
even while pockets are still parked. See
[`docs/issues/resolved/sandbox-load-encounter-hero-death-does-not-end.md`](../../issues/resolved/sandbox-load-encounter-hero-death-does-not-end.md).

0.12.99's Sandbox load put every enemy into initiative on an
`exploration` encounter: parking, aggro/trigger tick, and the
fight-end fence were Play-only. 0.12.100 ran that path on a third arm.
Confirmed in-game 2026-08-17. See
[`docs/issues/resolved/sandbox-load-encounter-skips-exploration.md`](../../issues/resolved/sandbox-load-encounter-skips-exploration.md).

0.12.98's Sandbox load left the host `fighttesterempty` grass instead of
the authored floor: the tile crop/sprite patches only treated Setup and
Play as "Encounter owns the embed." 0.12.99 includes Sandbox-loaded
Encounter in that gate and re-applies tiles after fight start. Confirmed
in-game 2026-08-17. See
[`docs/issues/resolved/sandbox-load-encounter-drops-authored-tiles.md`](../../issues/resolved/sandbox-load-encounter-drops-authored-tiles.md).

0.12.97's first in-game pass found three bugs, fixed in 0.12.98: adding
a spawn point restarted the whole Setup preview (full board reload),
leaving the "Loading board…" overlay stuck visible over the already-
loaded board; clicking a hex to place a spawn point spawned a broken
placeholder unit there (the click-to-place path called
`EncounterRoster.TrySpawnOne`, which had no spawn-row skip — only
`EncounterRoster.Spawn`, the full-roster path, did); and spawn points
were a third source button mixed into the Combatants catalogue instead
of their own thing. See below for what changed.

Every GoodSide row before this phase was a **fixed** hero (a specific
Character project or vanilla unit id) — fine for an encounter authored
to always fight the same named hero, but unusable for Sandbox loading
an Encounter (the hero should be whichever character is currently open
in Character Lab) or, later, Custom Adventures (heroes are the
player's dynamically assembled party, never known at authoring time).
Vanilla already has this exact concept for campaign rooms —
`LevelPieceConfig.IS_HERO_SPAWN` / `isLegendSpawn` mark a **position**,
not an identity. This phase brings that into the Lab schema as an
authored **Hero Spawn Point**: a GoodSide combatant row with a hex
position and no fixed Character/unit reference, filled at load time by
whoever spawns into the encounter.

**Locked:** Encounter Lab's own standalone Play does **not** fill spawn
points — they're reserved but empty, and "needs at least one GoodSide
combatant" only counts real (Character/unit) rows. An encounter
authored entirely with spawn points can't be Play-tested standalone;
Sandbox-load is how you test it with a real character. The schema
supports **multiple** spawn points (any number of `source="spawn"`
rows); Sandbox's loader only ever fills the **first**, since it only
ever has one hero — a future Adventures feature extends the same fill
mechanism to loop over a party, no further schema change needed then.

- Schema v13: combatant `source` gains `"spawn"` (GoodSide only, no
  `projectId`/`unitId` written). v1–v12 files still load (no spawn rows
  existed before, nothing to migrate).
- `EncounterPlayRules.CanPlay`: the "needs one GoodSide" check now
  counts only non-spawn rows; a spawn row skips the "no unit id" check
  but must have both Col and Row set, else Play refuses with "Hero spawn
  point '&lt;id&gt;' needs a hex — place it before Play." `FirstGoodSide`
  skips spawn rows (so a real authored hero, if any, still gets tagged
  `isHero` correctly); new `FirstSpawnPoint` finds the first spawn row.
- `EncounterRoster.Spawn` gained optional `fillUnitId`/`fillLevel`
  parameters (default null — every existing caller is unaffected). A
  spawn row with no fill available is skipped silently (an intentionally
  empty slot, not an error); the first spawn row is filled when a fill
  is supplied, resolved the same way a unit-sourced combatant already
  is (`SandboxRoster.ResolveDefinitionAtLevel`). If resolving or placing
  the first spawn row fails, the fill rolls over to try the next one.
- Setup preview: spawn points show a persistent cyan marker (distinct
  from the yellow hover-ghost and the red trigger overlay) instead of a
  spawned unit — no persistent multi-instance board marker existed
  before this (`EncounterEdit`'s `hoverGhost` was a single shared
  instance for the mouse cursor only). Refreshed on board show and on
  any placement change.
- Node Tree: Spawn Points is its own top-level folder, a sibling of
  Combatants/Terrains/Props/Triggers, not a third Combatants-catalogue
  source. "Add Spawn Point" mints a row and selects it directly (no
  catalogue, no card — mirrors Triggers' "Add Trigger"). The row
  inspector shows an explanatory line and placement fields only (no
  Character/Unit fields, no Side dropdown — always GoodSide).
- `EncounterRoster.TrySpawnOne` (the click-to-place path used when
  placing a combatant by tapping a hex, as opposed to `Spawn`'s
  full-roster pass) now also skips `source="spawn"` rows, and
  `EncounterEdit.SpawnPreviewCombatant` short-circuits to a marker
  refresh before calling it at all — placing a spawn point by clicking
  a hex no longer spawns anything there.
- Adding or placing a spawn point never restarts the live Setup
  preview (`AfterSpawnPointsChanged` always passes `restartPreview:
  false` and calls `EncounterEdit.RefreshSpawnMarkers()` directly) — a
  spawn point needs a marker repositioned, not a full roster respawn.
- Sandbox Load Encounter arms `EncounterPlay` with a fill (current
  character + level) and `ShowDebugPanel`. Same live-fight path as
  Encounter Lab Play: roster, tiles, exploration, camera bounds, enemy
  AI, win/lose. Spawn points stay empty on standalone Play. Sandbox's
  own 1v1 (Start sandbox, no project) is unchanged.
- Sandbox gets a "Load Encounter" toolbar button reusing the existing
  `ProjectReferencePickerModal` (no new picker UI needed — it already
  lists projects of any type). Refuses a pick with no Hero Spawn Point.
  On load: current character + selected level fill the first spawn
  point; every other authored combatant, terrain, prop, trigger, and
  exploration rule (pockets, aggro radius, painted regions) plays as
  authored.
- Hover copy: `sandbox.LoadEncounter`, `encounter.spawnpoints.Add`,
  `encounter.spawnpoint.Remove`.
- xUnit: `EncounterFileModelTests` (spawn round-trip, no projectId/unitId
  written, rejects spawn+BadSide); `EncounterPlayRulesTests` (spawn rows
  excluded from the GoodSide-count / unit-id checks, blocked without
  placement, `FirstGoodSide`/`FirstSpawnPoint` skip/find correctly). The
  roster fill mechanism and Sandbox UI are Unity-coupled, consistent
  with the rest of those files not being unit-tested.

In-game confirm (do not mark this phase done until these):

- Spawn Points is its own Node Tree folder next to Combatants. Add
  Spawn Point does not restart the Setup preview or leave "Loading
  board…" stuck on screen.
- Place a spawn point by clicking a hex (Place tool): only the cyan
  marker appears, never a placeholder/broken unit.
- Add a Hero Spawn Point, place it: Setup preview shows the cyan
  marker, not a spawned unit.
- Standalone Play with only a spawn point (no other GoodSide row):
  refused with a clear message. Add a real hero alongside it: Play
  works, the spawn point stays empty, the real hero is still the
  skills-bar / facing hero.
- Sandbox → Load Encounter → pick a project with a spawn point: the
  currently open character spawns at the authored position and facing,
  at Sandbox's selected level. The authored floor (not
  `fighttesterempty` grass), combatants, props, and triggers play as
  authored. An `exploration` encounter parks BadSide pockets until
  aggro radius or a painted trigger; killing a woken pocket does not
  end the fight while another pocket is still parked. Hero death is a
  defeat even while pockets are still parked. Authored Play camera
  bounds apply. Stop / Start Sandbox's own 1v1 afterward still works
  unaffected.
- Two spawn points authored: Sandbox-load fills only the first; the
  second stays empty.
- Loading an Encounter with no spawn point: Sandbox refuses with a
  clear status message, does not start the embed.
- Save / reload keeps `source="spawn"` rows and their placement.

---

## Phase 18 — Cinematic-id tagging

**Status:** Confirmed in-game 2026-08-17 (LokrLab 0.12.127). Raised
2026-08-17 at the user's request after
[vanilla-encounter-edit.md](vanilla-encounter-edit.md) Phase 5's
real-campaign confirm surfaced enemies invisible during a locked room's
opening cinematic. Full background:
[encounter-fidelity-gaps.md](../not-started/encounter-fidelity-gaps.md)
items 1–2.

**Round 3 (in-game confirm):** after fixing the InitializeEncounter-time
spawn timing (see below) and re-resolving the same room's hex
collisions a second time (the fix from Phase 5's testing didn't carry
over to a fresh re-import under a new project id), the user confirmed:
"No more overlapping units. The cinematic plays with all units
visible." All 20 combatants (4 heroes + 16 enemies) and both villager
decorations render correctly and are visible throughout the opening
cinematic. Also fixed as part of this: the old campaign-spawn code
silently dropped any combatant landing on an already-occupied hex; the
new InitializeEncounter-time code has no such check (matching vanilla's
own CreateUnit, which never needed one), so a raw import with
colliding positions now needs its hex collisions resolved before
locking — not silently hidden by dropped spawns. Whether to keep this
room's full 16-enemy raw import or prune it down is a separate,
still-open authoring decision for the user, not a code issue.

**Round 1 (0.12.125):** schema v16 adds `cinematicId`/`cinematicIds`
to the three models; `VanillaEncounterImporter` captures both
`LevelPieceConfig` keys on import; a new `EncounterCinematicTags.Apply`
helper re-tags spawned entities via `EncounterDefinition.ConfigureCinematicIds`.
In-game test: import/lock captured the tags correctly (confirmed by
reading the actual `encounter.json`), but enemies/villagers were still
invisible during the cinematic — no crash, no clue why.

**Round 2 (0.12.126, diagnostics):** added `LogInfo`/`LogWarning` to
`EncounterCinematicTags.Apply`. Retest showed **every tag applying
successfully** (`"tagged '...' with '...'"` for all 8 enemies/villagers,
no failures) — yet the cinematic's own "Could not find cinematicEntity"
warnings for the exact same ids *still* fired. Comparing log line
numbers directly settled it: the cinematic's failed lookups were at
lines 244–258; this patch's successful tagging was at lines 267–281 —
**the tagging was happening after the cinematic already looked and
failed to find anything.**

**Root cause, found by reading the actual decompiled source
(`lokr-modding/ih-original/Ironhide.Legends/LevelManager.cs`,
`CreateLevelFromFile`, and `EncounterDefinition.cs`):**
`InitializeEncounter` — the method this whole track already hooks —
does hero placement *and* `InstantiateEnemyTeam`/`InstantiateCinematicUnits`
all together, synchronously, as part of `CreateLevelFromFile`. The
OnStart cinematic doesn't run until much later, inside
`LevelManager.StartEncounterFight`'s coroutine, and critically — that
coroutine reaches the cinematic *before* it ever calls
`Stage.StartFight()`. This track's enemy/decoration spawning was
deferred to `Stage.StartFight` time on the assumption that `stage.board`
wasn't ready yet at `InitializeEncounter` — true, but irrelevant: vanilla's
own `EncounterDefinition.CreateUnit` doesn't touch `stage.board` at all.
It builds each `Unit` from raw world position (`data.spawnPos + this.gridPos`)
and calls `Stage.instance.AddUnit(unit)` directly; per-unit hex
association happens automatically, later, for every unit in the scene
regardless of when it was created, via `LevelManager.SetUnitsObstacleStatus`
(called from `Start()`, after `CreateBoard`). So spawning before the
board exists isn't a workaround — it's exactly what vanilla itself
already does.

**Fixed (0.12.127):** enemies and decorations are now spawned directly
inside `EncounterCampaignOverridePatch`'s `InitializeEncounter` prefix,
alongside heroes — a new `SpawnEnemiesAndDecorations`/`WorldPosition`
pair mirrors `CreateUnit`'s world-position approach instead of reusing
`SandboxRoster.SpawnAt`'s board/hex-based one. `EncounterCampaignSpawnPatch`
(the `Stage.StartFight` patch) now only handles the InitiativeBar
portrait fix, which was unrelated and already confirmed working — the
now-redundant `EncounterRoster.SpawnCampaignEnemiesAndDecorations` was
deleted. Also confirmed (in the same decompiled read) a genuine,
independent base-game bug: `InitializeMetaGameUnit`'s inverted
`IsNullOrEmpty(spawnUnitData.cinematicId)` check can never successfully
add a hero's *singular* top-level `cinematicId` field — not a concern
here since this track only ever uses the *plural* `cinematicIds`
`LevelPieceConfig` key, which is unaffected. 248 xUnit tests pass.
**Next: retest the real campaign fight and confirm tagging now lands
before the cinematic runs, and that enemies/villagers are visible
during it.**

**Key reframing that shrinks this phase's scope:** a locked room's own
`EncounterLogic` Lua — `OnStart`/`OnEnd`/`OnLose`/`OnEndTurn` cinematics,
dialogs, room/encounter `AbilityContext` — is **never touched** by the
vanilla-edit track. `EncounterManager.LoadEncounterLogic` still loads
and runs it completely untouched; only spawn *composition* is
intercepted (`InitializeEncounter`). So this is not "rebuild a
cinematic engine" — vanilla's own Cinematic mini-VM already runs
correctly against whatever units/props/decorations exist on the board.
The actual gap is narrower: Lab-spawned entities don't carry the
`cinematicId`/`cinematicIds` `LevelPieceConfig` tag vanilla's own spawn
path (`EncounterDefinition.ConfigureCinematicIds`) would have given
them, so the cinematic's own `FindCinematicUnit(cinematicId)` lookups
come back null. Confirmed in-game: this is exactly what "villager01"
was ([vanilla-encounter-edit.md](vanilla-encounter-edit.md) Phase 5's
confirmed crash) and almost certainly what makes
`combat_woodscrossroads`'s enemies invisible during its OnStart
cinematic (that same Phase 5's confirmed cosmetic gap) — the intro
likely has a scripted "reveal the ambush" step keyed to enemy
`cinematicId`s.

**Implementation sketch:**

1. **Schema.** Add `CinematicId` (string) and `CinematicIds` (string,
   raw pipe-separated — matches vanilla's own storage, don't parse it
   apart at the schema layer) to `EncounterCombatantModel`,
   `EncounterDecorationModel`, and `EncounterPropModel`. Schema version
   bump.
2. **Import.** In `VanillaEncounterImporter.ImportSpawns` /
   `ImportDecorations` / `ImportProps`, read
   `data.config.GetConfig("cinematicId", null)` and
   `data.config.GetConfig("cinematicIds", null)` (the two
   `LevelPieceConfig` constants `CINEMATIC_ID`/`CINEMATIC_IDS`) and
   persist onto the new fields when non-empty.
3. **Re-tag at spawn time.** `EncounterDefinition.ConfigureCinematicIds(GameObject
   go, LevelPieceConfig config, bool isUnit)` is public — call it for
   every spawned combatant/decoration (`isUnit: true`, on
   `unit.unitView.gameObject`) and prop (`isUnit: false`) that has a
   tag, building a throwaway `LevelPieceConfig` via `SetConfig("cinematicId",
   ...)`/`SetConfig("cinematicIds", ...)`. Needs a live
   `EncounterDefinition` to call the instance method on — two options,
   pick whichever proves simpler in practice: (a) stash the `__instance`
   from `EncounterCampaignOverridePatch.Prefix` alongside `PendingFile`
   for `EncounterCampaignSpawnPatch` to reuse, or (b) resolve it fresh
   via `LevelManager.instance.GetCurrEncounter().selectedEncounterDef`
   at spawn time — `InitializeEncounterTemplate` (which sets
   `selectedEncounterDef`) already runs *before* `InitializeEncounter`
   in the untouched load path, so it should already be populated by the
   time `Stage.StartFight` fires. Apply on both the campaign-override
   path (`EncounterRoster.SpawnCampaignEnemiesAndDecorations`,
   `EncounterDecorations`, `EncounterProps`) and the embed path
   (`EncounterRoster.Spawn`) for consistency, even though Setup/Sandbox
   don't run cinematics today.
4. **Verify the null-guard is still needed.** Keep
   `LokrPatch.Patches.CinematicOverrideAnimationNullUnitPatch` regardless
   — it's a real, independent base-game bug fix, not a crutch for this
   gap specifically. But after this phase ships, its warning log should
   stop firing for `combat_woodscrossroads`; if it still fires, the
   tagging isn't reaching whatever the cinematic actually looks up.
5. **In-game verify:** re-import `combat_woodscrossroads`, confirm the
   two villager decorations carry `cinematicId`s in the new JSON fields,
   lock it, walk into the real quest, confirm enemies are now visible
   during the opening cinematic (not just present-but-invisible).

**Known unknowns going in:** whether `ConfigureCinematicIds`'s
`CinematicIdsComponent` return value needs anything done with it, and
whether decorations specifically (spawned via `SandboxRoster.SpawnAt`
same as enemies, per `EncounterDecorations.Spawn`) need any additional
setup beyond the tag itself to be found correctly by
`FindCinematicUnit`/`FindCinematicUnitOptional`. Treat as research
items for this phase, not assumed-solved.

## Phase 19 — Wall definitions import

**Status: closed, not building — dead base-game feature, confirmed
2026-08-17 from decompiled source.** No research batch-scan needed;
the decompiled source settles it outright. `EncounterTemplate.InitializeEncounterTemplate`
does call `selectedEncounterWall.Initialize(...)` whenever a room's
`encounterWallDefinitions` list is non-empty
(`lokr-modding/ih-original/Ironhide.Legends/EncounterTemplate.cs`) —
but `EncounterWallDefinition.Initialize` is a one-line method that
unconditionally throws:

```csharp
public void Initialize(Vector2 gridPos)
{
    throw new Exception("The wall definition is currently being deprecated");
}
```

If any shipped room actually populated `encounterWallDefinitions`,
loading that room would crash the base game every time, in a shipped,
stable game — which hasn't happened. That's conclusive without needing
to check all 610 prefabs individually: no shipped room can have wall
data, or it would already be unplayably broken. This is Ironhide's own
abandoned, mid-deprecation feature, not an underused one. Importing it
would import nothing, ever — not worth building. See
[encounter-fidelity-gaps.md](../not-started/encounter-fidelity-gaps.md)
item 4, updated to match.

## Phase 20 — Per-spawn `LevelPieceConfig` fidelity

**Status: done, LokrLab 0.12.128 — not yet confirmed in-game.**
Schema v17 adds `ForcedStates`/`InitiativeModifierCircumstance`/`IsLegendSpawn`
to `EncounterCombatantModel` and `ForcedStates`/`InitiativeModifierCircumstance`
to `EncounterDecorationModel`. `VanillaEncounterImporter` captures all three
from `LevelPieceConfig` at import time (`forcedStates`/`initiativeModifierCircumstance`
for combatants and decorations; `isLegendSpawn` for hero-list combatants only,
matching where vanilla itself reads it). Spawn-time reapplication mirrors
vanilla's `EncounterDefinition.CreateUnit` tail (`forcedStates` split on `|`,
each trimmed and `unit.states.Enable`'d; `initiativeModifierCircumstance`
written via `unit.stats.SetStatValue`) via a new shared `EncounterSpawnConfig.Apply`
helper, called from `EncounterRoster.Spawn`, `EncounterDecorations.Spawn`, and
`EncounterCampaignOverridePatch.SpawnEnemiesAndDecorations`. Heroes get
`InitiativeModifierCircumstance` through `BuildConfig` instead (vanilla's own
`InitializeMetaGameUnit` already reads `initiativeModifierCircumstance` back
out of config) — `ForcedStates` is not vanilla behavior for heroes, so it's
not force-applied there. `IsLegendSpawn` reorders the campaign override's
hero-slot list (not the real party) so the Legend-flagged slot lands at index
0, mirroring vanilla's Legend-first guarantee without replicating its
random-shuffle for the remaining heroes — a deliberate scope narrowing.
xUnit coverage: `SpawnConfigRoundTrip_SurvivesOnCombatantAndDecoration`,
`SpawnConfigRoundTrip_DefaultsWhenUnset` (250 tests passing).

**Setup UI:** inspector fields shipped in [Phase 24](#phase-24--fidelity-fields-in-setup-ui)
(LokrLab 0.12.131).

## Phase 21 — Sub-decoration import (`TemplateObjectDataChild`) and `spawnChance`

**Status: done, LokrLab 0.12.129 — not yet confirmed in-game.**
`TemplateObjectDataChild.prefabReference.name` resolves exactly like the
parent prop's — Phase 1's "no name field" note was about the struct
shape in general, not the child's own `prefabReference`, which is a
`GameObject` field identical in kind to the parent's. Each child is now
flattened into its own independent `EncounterPropModel` row at import
time (`VanillaEncounterImporter.ImportChild`): room-local position is
the parent's `xPos`/`yPos` plus the child's own local `pos.x`/`pos.y`
(no hex/pad conversion, same reasoning as the parent), `pos.z` is
dropped (vanilla itself overwrites it with a pieceOrder-derived
draw-order value, not the authored one). Unresolved children (null or
unnamed `prefabReference`, no string fallback the way the parent has
`prefabName`) are counted and skipped, folded into the existing
per-parent warning.

`spawnChance` turned out to be dead at runtime — grepped the full
decompiled source; `EncounterEntitiesGenerator.InstantiateObject`, the
only consumer of either `TemplateObjectData` or `TemplateObjectDataChild`,
never reads the field, and every child is unconditionally instantiated.
Same shape as Phase 19's wall-definition finding: this is serialized
data vanilla itself never rerolls at load time, so there's no
"roll-once-at-import vs. authorable field" decision to make — either
would add randomization vanilla doesn't actually have. Closed, no code
needed, see [encounter-fidelity-gaps.md](../not-started/encounter-fidelity-gaps.md)
item 5, updated to match.

Schema v18 adds `rotX`/`rotY`/`rotZ` to `EncounterPropModel` (the first
rotation field this schema has ever needed — the parent-level
`TemplateObjectData` never carried one, only children do, via
`TemplateObjectDataChild.rotation`) so a rotated sub-decoration doesn't
silently lose that rotation on import; `EncounterProps.Spawn` applies it
via `transform.localEulerAngles`. xUnit coverage:
`PropRotationRoundTrip_SurvivesToJsonAndBack`,
`PropRotationRoundTrip_DefaultsToZeroWhenUnset` (252 tests passing).

**Setup UI:** `rotX`/`rotY`/`rotZ` inspector shipped in
[Phase 24](#phase-24--fidelity-fields-in-setup-ui) (LokrLab 0.12.131).
Sub-decoration rows already appear as ordinary props after import; they
do not need a separate folder.

## Phase 22 — Quest-variant groups

**Status: core mechanism done, LokrLab 0.12.130 — originally planned Setup UI superseded by Phase 25, not yet confirmed in-game.**
Raised 2026-08-17 at the user's request:
"planned in the roadmap... a built-in feature so you would not have to
prune." Supersedes the original, smaller "collision tooling" idea (just
warning about collisions) with a real feature that eliminates them
structurally. See [encounter-fidelity-gaps.md](../not-started/encounter-fidelity-gaps.md)
item 3 for the full background — auto-filtering `CheckCanSpawn`-gated
entries by presence alone was already tried and reverted (LokrLab
0.12.120 → 0.12.121; it deleted every enemy in `combat_woodscrossroads`,
since all 16 of its entries are gated). This phase takes a different
approach: don't try to guess which entries are "real" — instead
represent the *choice* itself as data, and let the author (or a
sensible default) pick.

**Core insight, already empirically validated on `combat_woodscrossroads`:**
`CheckCanSpawn`-gated entries that are mutually-exclusive alternates
share the exact same room-local hex position — vanilla's hex-grid model
only allows one live occupant per hex, so two entries at the same hex
can never both be active in a real playthrough. Every hex collision
Phase 5's testing hit (`orcarcher_1`/`orcwarrior_2`/`goblin_4` all at
`(12,16)`, etc.) was exactly this pattern. That makes "same hex" a
reliable grouping signal that needs no live quest-state evaluation at
all — which is what made the earlier presence-based filter attempt
unfixable in principle.

**Schema (done):** new `EncounterFileModel.VariantGroups: List<EncounterVariantGroupModel>`
(`Id`, `MemberIds: List<string>`, `ActiveId: string`, `memberIds` stored
pipe-separated on disk, matching this schema's existing multi-value
convention); new optional `VariantGroupId` field on
`EncounterCombatantModel` and `EncounterDecorationModel` (empty =
ungrouped, unchanged from today). Schema v19.

**Import-time detection (done, `VanillaEncounterImporter` +
`EncounterVariantRules.Redetect`):** unchanged — every entry still
imports as an individual row, no data loss. A new pass *after* the
existing import loop buckets combatants + decorations by `(Col, Row)`;
any bucket with 2+ entries becomes a `VariantGroup`. `ImportSpawns`/
`ImportDecorations` now track which entry ids were gated during the
same pass that builds these buckets; default `ActiveId` is the first
*ungated* member in the bucket if one exists (an "always spawns" entry
is the closest thing to "the normal one"), else the first member
overall — a best-effort default, not a guarantee, matching Phase 1's
already-established finding that resolving `variant-chance`/
`variant-quest-context` correctly needs live state unavailable at
import time. Loss-list report gains a count: "N quest-variant group(s)
detected (same-hex alternates) -- review the picked default before
locking."

**Spawn-time resolution (done -- `EncounterRoster.Spawn` for the embed,
`EncounterDecorations.Apply` for embed decorations,
`EncounterCampaignOverridePatch.SpawnEnemiesAndDecorations` for the
campaign override, all via `EncounterVariantRules.IsActiveMember`):**
skips any combatant/decoration whose `VariantGroupId` is set and whose
`Id` doesn't match that group's `ActiveId`. Only the active member of
each group is ever spawned, so hex collisions from variant groups
become structurally impossible -- not filtered by a guess, just never
spawned alongside its own alternates. Sandbox `CanStart` /
`DuplicateHexId` (LokrLab 0.12.132) use the same rule: same-hex
alternates no longer block Start (Woods Crossroads imported as spawn
points plus four variant groups used to fail with a status-bar-only
"share a hex" and no BepInEx line). (A genuinely independent,
non-grouped collision -- two unrelated authored entries that happen to
share a hex -- is rarer and still needs the manual nudge/reposition
workflow Phase 5's testing already used once.) Setup's live
single-row preview (`EncounterEdit.SpawnPreviewCombatant` →
`EncounterRoster.TrySpawnOne`) deliberately stays unfiltered -- when
the author places or edits one specific row, they need to see it
regardless of active/inactive, since that preview is the authoring
surface itself.

**Retroactive tool (done, `EncounterVariantRules.Redetect` with no
`gatedIds`, not yet wired to a Setup button):** re-runs the same
same-hex bucketing pass over the *currently loaded* file's
combatants/decorations, not the original vanilla data (that
`CheckCanSpawn` context is already gone by import time, same limitation
as always). Preserves an existing group's `ActiveId` when the same
member set reappears, so re-running doesn't silently flip an author's
already-reviewed choice. Useful for any project with accidental hex
collisions, imported or hand-authored -- including the current
`combat_woodscrossroads` project, imported before this phase existed.

**Setup UI -- superseded by Phase 25, do not build as specified here.**
The originally planned Variants folder (one row per same-hex group, an
`ActiveId` picker, active/inactive badges, a re-detect button) was a
static "pick which alternate is on" surface. That is not the product:
[Phase 25](#phase-25--runtime-variant-rules) replaces it with named
variants that carry spawn *rules* (chance / context), combatants nested
under each variant in the node tree, a board-only preview filter, and
an importer that maps vanilla `CheckCanSpawn` onto those rules. Until
Phase 25 lands, `variantGroups` / `activeId` in
`encounter.json` remain the authoring surface for the 0.12.130
mechanism. Do not spend a pass building the simpler picker first.

**Known limitations to state up front, matching every other phase's
practice of not overpromising:**
- Detection is same-hex-only. A variant that *also* relocates to a
  different hex per quest state won't be auto-grouped — stays an
  individual, ungrouped row, same as today.
- The default active member has no live-state awareness. It's a
  starting point for the author to review, not "the normal
  composition" guaranteed correct.
- Props aren't covered — they use `spawnChance`, a different mechanism
  from `CheckCanSpawn`, already tracked separately as item 5 / Phase 21
  (and, per Phase 21's finding, dead at runtime regardless).

xUnit coverage: `VariantGroupRoundTrip_SurvivesToJsonAndBack`,
`VariantGroupRoundTrip_DefaultsToEmptyWhenUnset`, plus
`EncounterVariantRulesTests` (`IsActiveMember_*`, `Redetect_*`) —
260 tests passing.

## Phase 23 — Variant-count measurement and camera fidelity polish

**Status: done, LokrLab 0.12.131 — measurement complete; no multi-variant
schema. Camera MeshFilter fallback in. Not a pixel-exact in-game
confirm against a live vanilla fight.**

**(a) Variant counts.** Re-dumped every `EncounterTemplate` in the
`templates` bundle (AssetStudio `dump`, grouped by container). Serialized
Array sizes:

| List | 610 rooms |
|---|---|
| `encounterDefinitions` | **1** on all 610 |
| `encounterBkgDefinitions` | **1** on all 610 |
| `encounterWallDefinitions` | **0** on all 610 (matches Phase 19) |

The earlier 609/610 `EncounterDefinition` figure in `board-sizes.csv`
was a byte-size heuristic; `variantstest` was the one "2" and is
actually size 1 on the prefab. Authoritative file:
[variant-counts.csv](../../character-reference/_extracted/base-game/templates/catalog/variant-counts.csv).
Index-0 import is the whole room. No Lab schema for multiple combatant
layouts or board-art variants — empirically there is nothing to store.
The importer still warns if a future room ever has `Count > 1`.

**(b) Camera.** `TryComputeCameraFromTiles` already used vanilla
`EncounterBkgDefinition.Initialize`'s TileTestController formula
(`width/height * Grid.cellSize`, offset by the tile grid's local
position). Added `TryComputeCameraFromMesh` for the MeshFilter branch
vanilla takes when there is no TileTestController (`sharedMesh.bounds`
on the cold prefab; vanilla reads `.mesh` after instantiate). Hex-corner
estimate remains the last fallback.

Remaining gap vs a live vanilla fight: the cold prefab's world position
(identity on the asset) versus the room's placed transform.
`Initialize`'s `gridPos` argument is unused, so this is not a missing
offset from that call. Lab camera bounds are Sandbox Play of the
imported room, not the campaign override (that keeps vanilla's own
`encounterLimits`). Pixel-exact confirm against a running vanilla fight
is still not done; the formula match plus the mesh fallback is the
code change this phase justified.

## Phase 24 — Fidelity fields in Setup UI

**Status: done, LokrLab 0.12.131 — inspector + hover copy, not yet
confirmed in-game.**

Phase 19 is out: wall definitions are a dead base-game feature, there
is nothing to expose.

**Combatant inspector** (`DrawCombatant`, unit-source rows):

- `cinematicId` / `cinematicIds` (Phase 18; also still JSON-only).
- `forcedStates` (pipe-separated unit-state names, matching the schema).
- `initiativeModifierCircumstance` (optional float; empty = vanilla default 0).

**Spawn-point inspector** (`DrawSpawnPoint`):

- `isLegendSpawn` toggle. Vanilla only reads this on hero-list entries;
  do not show `forcedStates` here (Phase 20: not vanilla behavior for
  heroes).
- `initiativeModifierCircumstance` and cinematic ids, which heroes
  already carry through `BuildConfig`.

**Decoration inspector:** cinematic ids, `forcedStates`,
`initiativeModifierCircumstance` — same keys as unit-source combatants.

**Prop inspector:** cinematic ids, plus `rotX` / `rotY` / `rotZ`
(Phase 21). Flip already exists; rotation is the missing sibling.
Sub-decoration rows imported in Phase 21 already show up as ordinary
props — no new folder.

Bind new `LabHoverInfo` keys (`encounter.combatant.ForcedStates`,
`encounter.combatant.CinematicId`, `encounter.prop.Rotation`, and the
matching decoration / spawn-point keys). Do not invent extra widgets
for values the schema does not already store.

Variant assignment is **not** this phase — that belongs on the Phase 25
Variants node, and putting a dead `variantGroupId` dropdown here would
be wiring UI to a model Phase 25 is about to replace.

Hover copy: `Sidecars/encounter-hover.md` plus compiled fallbacks in
`AbilityHoverCopy`. xUnit: `encounter.combatant.ForcedStates` /
`encounter.prop.Rotation` keys resolve.

## Phase 25 — Runtime variant rules

**Status:** Done in LokrLab 0.12.133 (schema v20), confirmed in-game 2026-08-18. Raised 2026-08-17 at the user's request, as
an expansion of Phase 22 rather than a coat of UI on it. Phase 22's
same-hex `VariantGroup` + static `ActiveId` is a collision fix: the
author (or a default) picks one occupant, the rest never spawn. This
phase is the actual vanilla mechanic — units vary by **context or
chance**, including both "several candidates on one hex, pick one"
and "a single unit on a hex that may or may not appear."

**Product.**

A new **Variants** folder in the Encounter tree, replacing the flat
Combatants folder. Each child is one named variant: a **set of
rules** that decide how units under it spawn. Combatant rows are
**children of that variant** in the node tree, so every combatant
stays visible (expand the tree) while still being grouped. Unassigned
combatants (always spawn) live under an implicit **Ungrouped** child
of Variants, so they do not vanish. Selecting a named variant, or a
combatant / decoration in one, **filters the Setup board** to Ungrouped
plus that variant — stacked same-hex alternates are a board problem,
not a tree problem. The tree itself is never filtered.

Two spawn shapes the rules have to cover, both vanilla:

1. **Exclusive pick.** Several assigned units share a hex. At most one
   of them is present. Vanilla authors this as mutually exclusive
   `CheckCanSpawn` entries on the same tile (the Phase 22 grouping
   signal).
2. **Independent gate.** One unit on a hex that sometimes appears and
   sometimes does not — a 50/50 `variant-chance`, a quest-context
   match, a darkness band, `notInQuest`. No alternate sitting on the
   same tile; the hex is empty when the gate fails.

**Rules** (authorable, and the import target). Mirror vanilla
`EncounterDefinition.CheckCanSpawn`'s four axes, each optional on a
variant:

- chance (`variant-chance`)
- quest context (`variant-quest-context`)
- darkness min / max
- not-in-quest (`notInQuest`)

A Lab-authored variant can use any mix. Empty rules = always spawn
(the assigned units are just a named view group). Do not invent a
fifth axis until a real room needs one.

**Setup vs Play vs campaign** — three different evaluations of the
same data:

- **Setup** never rolls and never reads live quest state. The node
  tree always shows every combatant, nested under its variant (or
  Ungrouped). Selecting a named variant, or a combatant / decoration
  that belongs to one, filters only the **board preview** so same-hex
  alternates are not stacked while editing. Selecting Variants /
  Ungrouped / the encounter root, or an ungrouped row, shows the
  unfiltered board.
- **Campaign override** evaluates the rules against live run state,
  the way vanilla `CheckCanSpawn` does: chance rolls, quest context
  and darkness come from the actual fight. This is what makes a
  locked Woods Crossroads room vary across playthroughs instead of
  freezing on whichever `ActiveId` the importer picked.
- **Sandbox Play** has no live quest. Honor chance (it can roll). For
  context / darkness / not-in-quest, treat the currently selected
  variant as the resolved context — Play matches the composition the
  author is looking at. The Sandbox toolbar has a Variant dropdown
  (All variants, or a named variant), seeded from the tree selection.
  Recorded as the default; if Play-of-a-locked-room-in-Sandbox should
  instead roll everything, that is a one-line policy change, not a
  schema change.

**Import.** `VanillaEncounterImporter` should reconstruct this system
from vanilla `CheckCanSpawn` keys, not just same-hex buckets:

- Distinct gate key-sets become named variants whose rules are those
  keys (so every enemy with `variant-quest-context=foo` lands in one
  variant, every enemy with a 50% `variant-chance` and no other gate
  lands in a chance variant, a lone gated entry with no same-hex
  alternate is a spawn-or-not variant).
- Same-hex entries that differ by *which unit they are* under
  complementary contexts become exclusive-pick across those variants
  (the Phase 22 signal, kept): at spawn time, after rules resolve,
  at most one occupant per hex still holds.
- Ungated entries stay unassigned and always spawn.
- Stop treating `ActiveId` as the runtime filter. A migrated
  `ActiveId` can seed Setup's selected variant so a previously
  reviewed project does not flip its preview, but Play / campaign
  go through the rules.

Existing v19 `VariantGroups` migrate onto the new shape (schema bump).
The 0.12.130 `IsActiveMember` / `ActiveId` path is the compatibility
stand-in until this phase ships; do not keep both as author-facing
models.

**UI (`EncounterNodes`) — combatants nest under variants.**

The node tree already supports this. `LabNode.Children` and
`UiTree.Flatten` are recursive with no depth cap; indent is
`depth * Theme.TreeIndent`. Encounter already uses three levels
(Encounter → Combatants → row). Phase 25 needs one more
(Encounter → Variants → variant → combatant). No widget change.

Tree shape:

```
Encounter
  Variants
    Ungrouped          (implicit, always-spawn, empty rules)
      goblin_1
    <named variant>
      orcarcher_1
      orcwarrior_2
  Terrains / Props / Decorations / Triggers / Spawn Points
```

- The flat Combatants folder goes away. Combatant `Kind` is unchanged,
  so the existing combatant inspector still matches. Register the
  Add-combatant factory on the variant kind (and Ungrouped) as well
  as on Variants itself.
- The visual catalogue that currently keys off `CombatantsKind` moves
  to the Variants folder (and stays up when a variant / Ungrouped /
  combatant child is selected, same as today's folder → row). Adding
  from a named variant assigns the new row to that variant; adding
  from Variants / Ungrouped leaves it unassigned.
- Variant inspector: name, the rule fields above, Remove. Member list
  is the child nodes, not a second widget. Re-detect can live here as
  "rebuild variants from current gates / hexes," folding Phase 22's
  unwired `Redetect` into this surface.
- Combatant inspector: a Variant dropdown (Ungrouped + every variant
  id). Changing it moves the row to that parent on the next tree
  rebuild — that is still "units can be set to a variant," including
  drag-reparent onto another variant row if Play-time persistence is
  wired through `OnReordered` (today Refresh discards in-memory
  reparents; this phase should persist a combatant drop onto a
  variant as assignment).
- Decorations stay in the Decorations folder (variant dropdown, not
  nested) unless the inspector pass shows they belong in the same
  tree. Mixing decoration rows into the combatant variant children
  is the noisy option; assignment without moving folders is the
  default.
- Selecting a variant node filters the Setup **board**, not the
  tree. Expanding Variants shows every combatant in the project.

**Out of scope, same as Phase 22:**

- Props. `spawnChance` is dead at runtime (Phase 21).
- `EncounterDefinition` / `EncounterBkgDefinition` list randomization
  (Phase 23).
- A Lua quest VM. Rules are the four `CheckCanSpawn` keys, evaluated
  against live campaign state or the Setup selection, not against
  arbitrary room Lua.

**Open questions to settle in the implementation pass, not here:**

- Naming on import (quest-context value vs generic `variant_1`).
- Whether two chance-gated units on the *same* hex are one chance
  variant with exclusive-pick, or two independent 50/50s that need a
  hex-collision fallback when both roll true. Vanilla never has two
  live occupants of one hex, so exclusive-pick after the roll is the
  safe default.
- Whether decorations nest under the same variant nodes as
  combatants (vanilla gates both). Default: assignment + spawn
  only, they stay in the Decorations folder.

xUnit: round-trip the new variant shape, import mapping of the four
`CheckCanSpawn` axes onto variants, exclusive-pick after rule
resolution, unassigned rows always spawn, Setup filter is not a
spawn filter.

**Implementation (0.12.133; unit-select + Sandbox picker in 0.12.135; variant inspector in 0.12.140; weighted pool in 0.12.141, schema v21; spawn-rule lists in 0.12.143, schema v22).** `EncounterFileModel.Variants` plus
`variantId` on combatants and decorations (schema v20). v19
`variantGroups` / `variantGroupId` / `activeId` migrate on load via
`EncounterVariantRules.MigrateLegacyGroups` and are not rewritten.
Import maps distinct `CheckCanSpawn` key-sets onto named variants
(`GateKey` / `NameForGate`). Setup never rolls: the tree shows every
combatant nested under its variant or Ungrouped; selecting a named
variant, combatant, or decoration filters only the board (Ungrouped +
that variant). Variants / Ungrouped / encounter root / ungrouped rows
stay unfiltered. Sandbox rolls chance (matching vanilla's
`Random < chance` fail comparison) and uses the toolbar Variant
dropdown (or the tree selection it was seeded from) as the quest /
darkness / not-in-quest stand-in. All variants leaves context gates
passing. Campaign reads live darkness and
`EncounterManager.QuestStatus.context` (not a string dictionary on
MapQuestStatus), rolls chance, then exclusive-picks at most one occupant
per hex. Decorations stay in the Decorations folder with a Variant
dropdown. `IsActiveMember`, `Redetect`, and author-facing `ActiveId`
are gone. Named-variant selection shows spawn-rule fields above the
Combatants catalogue (0.12.140); Add from that catalogue assigns to
the selected variant. Persistent hosts still win over registry drawers,
so the fields live on the catalogue host rather than `DrawVariant`.
Chance is one independent roll per owner; passing owners spawn
alongside each other and Ungrouped, then exclusive-pick at most one
occupant per hex. Schema v21 added optional `weight`: owners that
reach a weight rule share one 1-based pool (variant file order, then
combatant owners; slices like 7 then 10 → 1-7 / 8-17). Exactly one of
those owners wins. 0.12.142 rolls that pool once per eval; an earlier
build re-rolled per row and could spawn two weighted variants in the
same fight. Schema v22 (0.12.143) stores `rules` on each variant and
combatant. Spawn walks the unit list first, then that unit's variant
list; the first rule that grants wins. Empty unit list falls through
to the variant; empty on both means always spawn. Chance and weight
cannot share an owner (Add menu grays the other), but a failed unit
chance still falls through to the variant's chance or weight. Quest
context may repeat; chance, weight, darkness, and not-in-quest are
unique per owner. Leftover v21 flat fields migrate on load. Combatants
and named variants share `EncounterRulesEditor` (collapsible cards,
Add menu). Decorations stay variant-assignment only.

Settled open questions: import names come from the gate tuple; two
chance-gated units on the same hex exclusive-pick after the roll;
decorations are assignment-only.

---

## Phase 26 — Trigger-driven music

**Status:** Confirmed in-game 2026-08-21 (LokrLab 0.12.196) — Setup,
Sandbox, Adventure Play, and locked campaign fights all play the
authored cue. Schema v23 + LokrModAPI 1.0.1 (`PlayMusic` / `StopMusic`).
Raised
2026-08-18 at the user's request: different music should play when a
trigger is hit, hooked into the existing trigger system rather than a
separate mechanism. **Playback path (2026-08-21):** a cue is either a
WAV in the encounter's `music/` folder (played through `ModAPI.Audio`)
or a vanilla MasterAudio track (Music playlist clip / HUD music group).

**What already exists to build on.** Phase 16b's trigger system
(`EncounterTriggerModel`/`EncounterTriggerRules`, schema v12) is
already a named catalog (`EncounterFileModel.Triggers`) plus sparse
per-trigger painted hex sets (`TriggerCells`, keyed by `(col, row,
triggerId)` so regions can overlap), and Phase 16a/16b's aggro-fence /
pocket-target watcher (`EncounterExploration`/`EncounterExplorationRules`,
run from the embed's `Stage.Update` replacement — see Phase 1c) already
detects the moment a trigger fires and un-fences that pocket's
combatants. Music watches the same painted regions independently of
pocket wake: a trigger with a music cue and painted cells fires even
when it has no `pocketKey`.

**Same fire moment for cinematics (added 2026-08-21).** Phase 27's
cinematic player/runtime is also required to hook this same trigger-fire
site — a trigger can activate a cinematic the same way it cues music.
See Phase 27's [trigger-activated cinematics](#phase-27--custom-encounter-scripting-lua)
requirement; do not invent a second detection path.

**Settled research questions:**

- What can be selected: WAV files in the encounter project's `music/`
  folder, **and** vanilla MasterAudio tracks (songs on the live "Music"
  playlist plus `DynamicSoundGroupHUDMusic*` banks in the sounds bundle).
  Browse copies a WAV into `music/`.
- Playback: WAV → `ModAPI.Assets.LoadAudioClip` then `ModAPI.Audio.PlayMusic`
  (looping, music-volume pref), after `StopPlaylist` so vanilla does not
  layer. Vanilla playlist song → stop Lab WAV, start that song's playlist
  (not always `"Music"`) then `TriggerPlaylistClip`. Vanilla HUD group
  (Main Theme, fight banks) → `StopPlaylist` then `PlaySound` of the
  groups inside the prefab. `stop` silences both. Setup and Sandbox
  both apply the encounter cue; Adventure Play and a locked campaign
  override use the same Arm/Tick path on the live fight. A later vanilla
  `StartPlaylist("Music")` is re-applied over so fight load cannot steal
  the track.
- Exclusive: a new cue replaces the previous Lab track. Empty field =
  no change. `stop` ends Lab music. No "revert on
  leaving the region" in this phase.
- Same-hex overlap: catalog order, first still-unfired trigger with a
  cue wins; every overlapping unfired trigger is consumed that tick so
  a second cue cannot start on the next frame.

**Schema v23.** `music` on the encounter (Sandbox start) and on each
trigger (region entry). Value is a project-relative WAV (`music/forest.wav`),
a vanilla MasterAudio track name, or `stop`. v1–v22 files load with empty music.

**Out of scope:** composing new audio in Lab. Reproducing a vanilla
room's own Lua `NextMusicInPlayList` cues — that stays vanilla, per the
Lua-untouched decision; see
[vanilla-encounter-edit.md](vanilla-encounter-edit.md)'s music row.
Pocket **aggro** (not walking the painted hex) used to skip trigger
music — filed as
[`encounter-pocket-aggro-skips-trigger-music.md`](../../issues/resolved/encounter-pocket-aggro-skips-trigger-music.md);
the pocket-as-node design is [Phase 28](#phase-28--pocket-nodes-music-and-other-start-behavior)
(hit-wake confirmed in-game 0.12.258).
Forfeit leaving the cue on the atlas is
[`campaign-lab-encounter-music-leaks-to-atlas.md`](../../issues/resolved/campaign-lab-encounter-music-leaks-to-atlas.md)
(confirmed in-game, LokrLab 0.12.249).

---

## Phase 27 — Custom encounter scripting (cinematics)

**Status:** v1 code complete (2026-08-21) — schema, runtime, actor
resolution, `OnStart` gating, all three-caller wiring, and a Setup
authoring UI are implemented per the "Relative snapshots" research
lock below; 433/433 xUnit passing. **Not yet confirmed in-game** — no
in-game test has been run yet; see "v1 implementation" at the end of
this section for exactly what was built and what still needs a real
Sandbox/Adventure Play pass before this can move past "code complete."

Research first, same as Phase 26. Raised
2026-08-18 at the user's request, after confirming vanilla itself uses
this mechanism (below) and that the roadmap had no phase for it —
"What v1 is not" and the vanilla-encounter-edit fidelity table both
flag `encounterHelper`/`EncounterLogic` Lua as explicitly out of scope
today; this phase is where that changes, for **Lab-authored** content
only. Widened same day into a full survey of every Lua surface in the
game, not just this one:
[custom-scripting-survey.md](../not-started/custom-scripting-survey.md)
— read its #2 (`CinematicHelper`, 159 public methods — the actual
scripting language `OnStart`/etc. are built from) and #12 (Ability
Lab's Lua card precedent, including why its viewer fences out
`encounterHelper`/cinematic globals) before designing this phase's own
global surface.

**What vanilla actually does (confirmed against decompiled source,
`Ironhide.Legends.Model.Metagame.Encounters`).** `EncounterHelper.Init()`
loads every `TextAsset` under the Unity `Resources` path
`Balance/EncounterDefinitions` via `IronhideScriptLoader`, one Lua
script per room (or per themed groups of rooms); `LoadEncounterLogic(name,
missingName)` falls back to a generic script when `scriptManager.ScriptExists(name)`
is false, so **not every room has a custom script** — this is real but
not universal. Each script builds an `EncounterLogic` with up to four
named `Cinematic` hooks (`OnStart` / `OnEnd` / `OnLose` / `OnEndTurn`,
`EncounterLogic.cs` constants) plus `Dialog`s, run through a MoonSharp
`Script` (`EncounterHelper.CreateScript()`) with `encounterHelper`,
`cinematicHelper`, `abilitiesHelper`, `UnitGroup`, `Ease`, and `Color`
registered as globals — the interpreter has real access to units,
`AbilityContext`, hex-grid data, and FX. Confirmed concretely for a
real room during [vanilla-encounter-edit.md](vanilla-encounter-edit.md)
Phase 5/[Phase 18](#phase-18--cinematic-id-tagging)'s testing:
`combat_woodscrossroads`'s `OnStart` cinematic reveals its ambush by
`cinematicId` lookup. It is also a live modding mechanism today —
`IronhideScriptLoader` explicitly supports per-mod
`<mod>/Lua/<scriptName>.lua` overrides, and this repo already has two
real examples authored against it
(`lokr-modding/Official Pack/Mods/new_heroes_lib/Lua/combat_stormcloudMBF.lua`,
`combat_tutBreach.lua`).

**Precedent to read first, not copy wholesale:** the Ability Lab Lua
card ([ability-lab-overhaul.md](../completed/ability-lab-overhaul.md)
Phase 7, shipped 0.12.34) is a *different* Lua surface — a typed
Advanced card authoring an ability's `Action` field
(`return function(ctx) end`), not `EncounterHelper`'s per-room
`OnStart`/`OnEnd`/`OnLose`/`OnEndTurn` hooks. Reuse the *pattern*
(typed field, multiline editor, seeded stub, vanilla-shape KV/JSON
round-trip, `return function(ctx) end` convention) — but note that
phase's own viewer-safety table deliberately **fences `encounterHelper`
/ cinematic globals out** of the ability card's preview environment
("Phase 7 cards must not crash the viewer") specifically because
Ability Lab's Sandbox/mannequin viewer has no live encounter/cinematic
context to run them against. Encounter Creator's Setup/Play *does* have
that context (the embed host, board, and — after Phase 26 — the
trigger system), so this phase does not inherit that fence, but has to
design its own: which of `EncounterHelper.CreateScript()`'s globals a
Lab author gets, and what happens when Setup's non-fighting preview
calls something that expects a live `Stage`.

**Natural hook points already in the Lab, no new detection needed:**

- Encounter-level `OnStart`/`OnEnd`/`OnLose`/`OnEndTurn`, matching
  vanilla's own four hooks, authored on the Encounter project itself.
- Per-trigger cinematics — Phase 16b's trigger catalog
  (`EncounterTriggerModel`/`EncounterTriggerRules`) and its fire-moment
  hook (the same one Phase 26 uses for music) is a **required caller** of
  the cinematic player/runtime, not a later add-on. A trigger names a
  cinematic sequence the same way it names a pocket; firing it can
  un-fence the pocket, cue music, **and** play the cinematic together.
  Required explicitly 2026-08-21: cinematics must also work with the
  trigger system, so that **triggers activate cinematics**.

**Open research questions (Phase 27a, before any code):**

- Storage shape: raw Lua text as a new `encounter.json` field (Ability
  Lab's precedent) vs. a sidecar file per script. `EncounterFileModel`
  is JSON, not vanilla's KV format, so there is no round-trip
  constraint forcing one or the other the way Ability Lab had.
- Global surface: which of `encounterHelper` / `cinematicHelper` /
  `abilitiesHelper` / `UnitGroup` / `Ease` / `Color` (and which methods
  on each) are safe/meaningful to expose to a Lab author, versus ones
  that assume vanilla-only state (`MetagameManager`, quest context) and
  need Encounter Creator's own null-safe equivalents — same class of
  problem `LokrPatch.VanillaCheatsPatch` already solved once for
  SRDebugger's `MapCheats` (null-safe wrappers instead of the raw
  vanilla surface).
- Setup preview vs. Play/Sandbox: Setup already runs a non-fighting
  embed (Phase 9) with no turn loop and no fight HUD — does a
  Lua-authored `OnStart` cinematic even fire there, or only in Play?
  Does a script error there need to degrade to a warning instead of
  breaking the board preview?
- Authoring UX: a raw multiline Lua field (Ability Lab's shape) versus
  a constrained subset — decide after seeing how much of the real
  global surface actually gets exposed; do not design a visual
  scripting layer speculatively.
- Trigger fire vs. cinematic playback: does entering a trigger pause
  exploration until the cinematic finishes (vanilla `OnStart` blocks
  fight start), or can units keep moving under it? Same-hex trigger
  overlap is already legal (Phase 16b) — needs the same tie-break
  Phase 26 already flags for music if two overlapping triggers both
  name cinematics. A trigger with no `pocketKey` (already legal — wakes
  only individually-opted combatants) must still be able to play a
  cinematic: cinematic is an independent side effect, not gated on
  waking a pocket.
- Campaign/locked-room interaction: explicitly **not** this phase.
  [vanilla-encounter-edit.md](vanilla-encounter-edit.md) Phase 5/18
  already decided a locked room's own vanilla `EncounterLogic` stays
  untouched and keeps running as-is; this phase only adds scripting to
  **new, Lab-authored** encounters. Revisiting the untouched decision
  is a separate, later question, not implied by this phase.

**Direction update, 2026-08-19 (answers the Authoring UX question
above).** Raised in conversation about
[shared-encounter-runtime-api.md](../not-started/shared-encounter-runtime-api.md):
the user's plan is a **snapshot-based, C#-native cinematic system**,
not raw Lua text — author a sequence of actions relative to each
actor's own position (a hero walks two hexes, stands still and plays
a talk animation, …), chaining into a snapshot. **Relative, not
absolute** — see "Relative snapshots (locked, 2026-08-21)" below;
this is not vanilla's own named-marker model. This is the
standing "port vanilla Lua to C# on-touch" principle
([custom-scripting-survey.md](../not-started/custom-scripting-survey.md#long-term-direction-port-vanilla-lua-to-c-on-touch-not-upfront),
Third instance) applied to `CinematicHelper`'s primitives: transcribe
what the primitives actually express (move, animate, wait, camera,
curtain, …) into a real snapshot/action schema, don't embed a second
scripting language. Supersedes this phase's original "raw Lua field"
framing; the storage-shape and global-surface questions above become
"what snapshot/action vocabulary" and "which vanilla primitives get a
C# equivalent" instead.

Sandbox is the first planned caller (a live-preview cinematic editor —
set a snapshot, see it on the board, define the next one) — explicitly
planned as a **player/runtime separate from the authoring UI**, so
later callers can reuse the same runtime against a live `Stage` without
a second implementation. This is the same shape
`EncounterCampaignSubstitution` already proved out for board/terrain/prop
application this session (see `shared-encounter-runtime-api.md`) — build
the mover/driver once, call it from wherever a live `Stage` exists.

**Trigger-activated cinematics (required, 2026-08-21).** Raised at the
user's request: the cinematic system must also work with Phase 16b's
trigger system, so that **triggers activate cinematics**. This is not a
later add-on and not a second detection path. Phase 16b already detects
the fire moment (the same hook Phase 26 uses for music); a trigger
names a cinematic sequence the same way it names a pocket (and, after
Phase 26, a music cue). Firing it can un-fence the pocket, cue music,
**and** play the cinematic together. A trigger with no `pocketKey`
(already legal — wakes only individually-opted combatants) must still
be able to play a cinematic: cinematic is an independent side effect,
not gated on waking a pocket.

The cinematic player/runtime therefore has three planned callers, not
two: Sandbox (live-preview editor, first), **trigger fire during
Play/exploration** (this requirement), and Adventure Play (Lab-authored
quest cinematics, later). All three call the same runtime against a
live `Stage`.

### Relative snapshots (locked, 2026-08-21)

Raised at the user's request: a large painted trigger region means the
party is not guaranteed to be standing where the author placed them
when the trigger fires, unlike `OnStart`, where units sit on known
spawn hexes. **Locked:** every move step is relative to **that actor's
own current hex** at the moment the sequence plays — "hero 1, two
hexes right" means hero 1 walks `+2` from wherever they stand right
now, not from the trigger-entry cell and not to a named board marker.
`OnStart` uses this same relative model; at fight start the current
hex is simply the spawn hex, so it needs no second, absolute dialect.
Absolute hex targets (and a trigger/aggro actor plus path preview)
were requested 2026-08-24 as an add-on, not a replacement — see
[Phase 29](#phase-29--cinematic-authoring-absolute-moves-trigger-actor-path-preview).

**Confirmed against real fight Lua**, since none of it does this.
Every walk in the two real Official Pack combat scripts on disk
(`combat_tutBreach.lua`, `combat_stormcloudMBF.lua`) is
`CinematicHelper.MoveCinematicUnit(cinematicId, posId, isRunning)` —
walk `FindCinematicUnit(cinematicId)` to `FindCinematicPos(posId)`,
where `FindCinematicPos` is `transform.Find(posId).position` on the
encounter prefab, a baked world point — or `MoveTeamToTarget` against
a list of those same named `Vector3`s. There is no "+2 hexes" anywhere
in vanilla; a Lab trigger region cannot reuse that model, because
there is no fixed prefab Transform to walk toward. Playback still goes
through the same underlying primitive vanilla uses
(`MoveCinematicUnitF`, which pathfinds and snaps an impassable dest to
the nearest passable hex) — only the destination is computed as
`current OffsetCoord + (dCol, dRow)` instead of a named marker.

**Actor resolution is not one thing.** `hero1`/`hero2` in
`combat_tutBreach.lua` are spawn-slot `cinematicId` tags
(`MoveCinematicUnit("hero1","heroPos1")`), and vanilla's own
`EncounterDefinition.InitializeMetaGameUnit` has an inverted
empty-string check that often fails to apply that singular
`cinematicId` in the first place — Lab must not depend on the game
tagging a party member `hero1`. `combat_stormcloudMBF.lua` instead
walks `CinematicHelper.GetHeroTeam()`, the live party list, which is
the reliable one. Character tags (`Legend`, `Gerald`, `Asra`,
`UnitDefinition.cinematicTags` + `UnitExists`) are a third, later
concept. Lab's actor id resolves as: `hero:N` → `GetHeroTeam()[N-1]`
(1-based); `cinematic:<id>` → `FindCinematicUnit` / Phase 18's
cinematic tag; `combatant:<rowId>` → a Lab combatant row. A missing or
dead actor no-ops that step — vanilla's own `Find*` methods frequently
NRE on a miss (documented on `CinematicHelper`), and Lab must not copy
that.

**Facing is not a walk.** `LookAt(unitsProvider, "Left"/"Right")`
flips a unit's sprite; it never moves anything. Walk direction stays
purely `dCol`/`dRow`. Lab needs a separate `face` step (actor + `Left`
or `Right`, or "face another actor") so "hero 1, two hexes right" and
"guard, face right" cannot collide into one overloaded field.

**A flat step list cannot express a real intro.** Both real fight
scripts open with `Parallel` of several `Sequence`s running at once —
`combat_tutBreach.lua`'s intro is one hero's walk, the curtain/bars,
the camera pan, and two more heroes' walks, all under one `Parallel`;
`combat_stormcloudMBF.lua`'s does camera plus `MoveTeamToTarget` plus
an enemy's own walk the same way. The Lab schema needs a **tree**, not
a list: `sequence` and `parallel` nodes (the same two combinators
`CinematicHelperBase` itself is built from) containing leaf steps or
more nodes.

**Speech balloons, not `ShowDialog`, are the real talk primitive.**
Both scripts drive nearly every line of dialogue through
`ShowComment(cinematicId, text, seconds)` paired with
`PlayInstantAnimation(unit, "Speak")`; the heavier `ShowDialog` tree
is comparatively rare and can stay a later addition. A `comment` leaf
(actor + text + duration) is required in v1 or an authored intro plays
as a mute walk.

**v1 leaf-step vocabulary**, transcribing only what a snapshot player
needs from `CinematicHelper`'s 159 methods, not the whole class:
`move` (actor + `dCol` + `dRow` + walk/run → `MoveCinematicUnitF`),
`wait` (seconds → `Sleep`), `animate` (actor + clip name), `face`
(actor + `Left`/`Right` or toward another actor → `LookAt`), `comment`
(actor + text + duration → `ShowComment`), `camera` (follow an actor
or a `UnitGroup` — `CameraFollowGroup`/`CameraLooksAtGroup`, never a
named world point, so camera stays relative too), `bars`/`curtain`/
`hud` (visibility, matching vanilla's own opening framing), and
`startFight` (legal only inside the encounter's `onStart` sequence;
ignored anywhere else). Combinators are `sequence` and `parallel`.
Deferred to a later slice: `ShowDialog` trees, unit spawn/despawn
(`SpawnUnitI`), and FX.

No field for any of this exists in code yet —
[`EncounterTriggerModel`](../../../LokrLab/Encounter/EncounterFileModel.cs)
today has only `Id`, `PocketKey`, and `Music`. The future trigger field
is `cinematic` (a sequence id), sitting alongside `music` exactly the
same way: no `pocketKey` still plays it, and it fires at the same Tick
[`EncounterMusic.Tick`](../../../LokrLab/Encounter/EncounterMusic.cs)/
[`EncounterMusicRules.Consume`](../../../LokrLab/Encounter/EncounterMusicRules.cs)
already use for music, not a second detector. Encounter-level hooks
name a sequence too: `onStart` now, `onEnd`/`onLose`/`onEndTurn` later,
matching vanilla's own four. Same-hex overlapping triggers resolve the
same way Phase 26 already does for music: catalog order, first
still-unfired trigger with a `cinematic` wins, the rest are consumed
that tick without playing.

**Vanilla's own click-blocking curtain must be driven by the player,
not left to today's stopgap.** The overlay Lab already fixed once —
`ScreenHUD/Curtain` on `CinematicManagerComponent` — is a Lua-callable
helper (`CinematicHelper.SetCurtain(bool up)` does
`curtain.SetActive(!up)`, so **`SetCurtain(true)` lowers it**) that
every real vanilla `OnStart` calls early, in parallel with its opening
walks, once the intro is ready to show the board. No Lab-embedded
fight ever ran an `OnStart`, so the curtain — active by default in the
template — stayed up and ate every click; confirmed in-game 2026-08-19,
raycast diagnostics showed it as the frontmost EventSystem hit over
both the hex board and the fight HUD. Fixed today by
[`CinematicCurtainStartFightPatch`](../../../LokrLab/Encounter/Patches/CinematicCurtainStartFightPatch.cs)
(postfix `Stage.StartFight`, lowers the curtain directly when no
cinematic ran) — see
[`lab-embed-cinematic-curtain-blocks-all-clicks.md`](../../issues/resolved/lab-embed-cinematic-curtain-blocks-all-clicks.md).
That patch stays as the safety net for fights with no authored
sequence at all, but it is not the real "player cannot click during a
cinematic" lock — that is `CinematicManagerComponent` itself
(`isCinematicRunning`, `RunCinematicCoroutine`, cinematic HUD/letterbox,
skip). The Lab player must play every sequence through that same
manager path — for `onStart` and for a mid-fight trigger cinematic
alike, one lock, not a second one invented for triggers — and must
drive `SetCurtain` the way vanilla scripts do (a `curtain` step lowers
it once the board should be visible), never re-raising the load
curtain over a trigger cinematic that plays mid-fight.

**Mid-fight vanilla cinematics (confirmed against Krum'thak, and the
identical Stormcloud pattern) are ability-queued named keys, not
painted hexes — a later, fourth caller of the same runtime, not v1.**
Krum's own ability KV shows the mechanism even though
`combat_krumcoliseum`'s room Lua itself is not extracted in this repo:
`krum_main_trait`'s `OnTurnStarted` takes over the camera and queues
`#KrumFocus` every turn; `krum_dialog_ability`'s first action queues
`#KrumDialog` or, once the throne phase ends, `#KrumDialogGoDown`;
`krum_trigger_lightning_ability` queues `#KrumFinishedLightning` once
its lightning volley finishes. Stormcloud's `mbf_harbinger_main_trait`/
`mbf_glare_tower_main_trait` do the identical `QueueCinematic` from
`OnTurnStarted`, and those cinematic bodies are on disk in
`combat_stormcloudMBF.lua` (camera, bars/HUD, `ShowComment`, sometimes
`SpawnUnitI`/`MoveCinematicUnit` to named markers, then
`ReleaseCameraControl`). `QueueCinematicAction` only writes
`EncounterLogic.queueCinematic`; `LevelManager.FightEndTurnCorutine`
plays that queued name at end of turn, then `OnEndTurn{turnCount}` —
the same `Cinematic` dictionary `OnStart` uses. The Lab runtime should
accept a sequence id from any caller (`onStart`, a trigger, or later
an ability-queued name) rather than hard-coding "only triggers can
start a cinematic"; wiring an actual `QueueCinematic`-equivalent hook
for a Lab-authored boss is deferred, not part of this lock.

**Still open, does not block this lock:** whether `ScreenHUD/Curtain`
is an opaque cover or only a raycast-eater (only changes whether a
`curtain` step can stay up mid-playback; the `CinematicManagerComponent`
lock is required either way); the exact pause mechanism for
exploration/input while a trigger cinematic plays (vanilla's own
`OnStart` blocks until `StartFight()`; the Lab analog should pause the
same way until the sequence finishes); Sandbox's live-preview editor
UX. None of these change the schema above.

**Why this phase matters beyond Encounter Creator's own scope.**
`shared-encounter-runtime-api.md` Phase 4 found that whether a fight
can safely defer hero spawning until after `Stage.CreateBoard` exists
(matching Sandbox's own timing, eliminating a whole class of
stale-reference bug — see `adventure-quest-lab-encounter-stale-hexgriditem-after-board-resize.md`)
depends entirely on whether an authored `OnStart` cinematic might
reference a hero by id before spawn. Verified this session, reading
real shipped room Lua
(`docs/character-reference/_extracted/base-game/resources/filter-Skill/*.txt`)
plus the decompiled source directly:

- `LevelManager.SetupHexasBeingHiddenByProps`/`FadePropsHiddingUnit` —
  confirmed harmless regardless of hero-spawn timing. The hex→prop map
  is built purely from level geometry (hex positions vs. prop sprite
  bounds), never from units; `FadePropsHiddingUnit` (the only thing
  that reads it) has exactly one caller in the whole decompiled
  source, `Stage.UnitEnteredNode` — a per-movement-step event, not a
  one-time fight-start call. Even today, with heroes spawned early, a
  hero's starting hex gets no prop-fade correction until it first
  moves.
- `encounterLogic.init()` — confirmed harmless. Every real shipped
  room that defines `init` (`combat_skillTestForest1`/`Mountain1`/
  `Wasteland1.txt`, three of the four real room-Lua samples available
  in this repo) uses it for exactly one thing:
  `cinematicHelper.InstantiateDynamicSoundGroup(...)`, preloading a
  music bank. `EncounterHelper.CreateScript()`'s own global
  registration list (`encounterHelper`/`cinematicHelper`/`UnitGroup`/
  `Ease`/`abilitiesHelper`/`Color`) gives room Lua no direct "party" or
  "heroes" handle at all, so there is no natural way for `init` to
  reference a hero even if it wanted to.
- **The real fork point: the `OnStart` cinematic itself**, which runs
  between `InitializeEncounter` and `Stage.StartFight` and routinely
  references specific spawned units by id (confirmed:
  `combat_woodscrossroads`'s own `OnStart` cinematic does exactly this
  lookup — see `LokrPatch.CinematicOverrideAnimationNullUnitPatch`'s
  own history). Deferring hero spawn to `Stage.StartFight` is safe
  only for a fight with no authored cinematic to break.

Net: safe to defer today for **Lab-authored quests specifically**
(`AdventureQuestEncounterOverridePatch`, confirmed `cinematic == null`
via this session's own diagnostic logging) but not for the
vanilla-room-name-claim path (`EncounterCampaignOverridePatch`, always
points at a real room that may carry a real authored cinematic). Once
this phase gives Lab-authored content its own cinematic concept, "does
this fight have one" becomes the uniform rule for all three contexts,
not a per-path guess.

**Out of scope:** full quest/dialog-tree authoring across multiple
encounters — that is Custom Adventures'
([extensions.md](../not-started/extensions.md)) job, not a single
room's script. Rewriting or intercepting a locked vanilla room's own
Lua. A second Lua VM or sandbox — reuse MoonSharp/`UserData` the way
`EncounterHelper.CreateScript()` already does.

### v1 implementation (2026-08-21, not yet confirmed in-game)

Built exactly the schema and compiler design the "Relative snapshots"
research lock above specifies — a compiler onto vanilla's own
`Cinematic`/`CinematicItem` tree, not a second interpreter:

- **Schema v24**
  ([`EncounterCinematicModel.cs`](../../../LokrLab/Encounter/EncounterCinematicModel.cs)):
  `EncounterCinematicStep` (the `move`/`wait`/`animate`/`face`/`comment`/
  `camera`/`bars`/`curtain`/`hud`/`startFight`/`sequence`/`parallel`
  leaf/group vocabulary the lock specified, `dCol`/`dRow` deltas, no
  named markers) and `EncounterCinematicModel` (id + root step list).
  `EncounterFileModel.Cinematics` (the catalog), `.OnStartCinematic`
  (encounter-level hook), and `EncounterTriggerModel.Cinematic`
  (per-trigger hook, parallel to `Music`) parse/serialize in
  [`EncounterFileModel.cs`](../../../LokrLab/Encounter/EncounterFileModel.cs)
  the same nested-array-extraction way `Rules` already does, recursively
  for `children`.
- **Rules layer**
  ([`EncounterCinematicRules.cs`](../../../LokrLab/Encounter/EncounterCinematicRules.cs)):
  `Consume` mirrors [`EncounterMusicRules.Consume`](../../../LokrLab/Encounter/EncounterMusicRules.cs)
  exactly (catalog-order wins, every overlapping trigger consumed, no
  `pocketKey` requirement) with its own independent `fired` tracking —
  a trigger's music and cinematic cues consume separately. `ContainsStartFight`
  and `ValidateForContext` enforce the `startFight`-only-in-`OnStart`
  rule. `Add`/`Rename`/`Remove`/`MintCinematicId` manage the catalog,
  cascading id changes onto `OnStartCinematic` and every trigger.
- **Actor resolution**
  ([`EncounterCinematicActors.cs`](../../../LokrLab/Encounter/EncounterCinematicActors.cs)):
  `hero:N` resolves through vanilla's own live `CinematicHelper.GetHeroTeam()`;
  `cinematic:<id>` through vanilla's own `FindCinematicUnit` (already
  tagged at spawn by `EncounterCinematicTags`); `combatant:<rowId>`
  through a new shared registry every spawn path publishes into
  (`EncounterRoster.Spawn`, `EncounterCampaignSubstitution.PlaceHeroes`/
  `SpawnEnemiesAndDecorations`). A missing/dead actor resolves to null;
  every leaf no-ops on null rather than throwing. `RelativeWorld`
  computes `current OffsetCoord + (dCol, dRow)` via `HexToCenter`,
  exactly the lock's math, with a same-position fallback if the board
  isn't available.
- **Runtime player**
  ([`EncounterCinematic.cs`](../../../LokrLab/Encounter/EncounterCinematic.cs)):
  `Arm`/`Tick`/`Reset` mirror `EncounterMusic`'s shape. `Play` compiles
  a sequence's step tree into a real `CinematicHelper`-built `Cinematic`
  (`Sequence`/`Parallel` combinators; leaves call `MoveCinematicUnitF`,
  `Sleep`, `PlayInstantAnimation`, `LookAt`, `ShowComment`,
  `CameraFollowGroup`, `SetCinematicBarsVisibility`/`SetCurtain`/
  `SetIngameHudVisibility` directly, or wrap them in
  `CinematicItemWithDelegate` when the primitive itself isn't already a
  `CinematicItem`) and hands it to
  `CinematicManagerComponent.RunCinematic` — the same click-lock/HUD/skip
  path vanilla uses, for `OnStart` and trigger-fired playback alike, per
  the lock's "one lock, not a second one" rule. `comment`'s balloon
  anchors through vanilla's own `FindCinematicUnit(cinematicId)` lookup,
  so only `cinematic:<id>` actors get a real anchor today — `hero:N`/
  `combatant:<rowId>` actors show an unanchored (but harmless) balloon
  until they also carry a cinematic tag; documented as a known v1 gap,
  not silently swallowed.
- **`OnStart` gating**
  ([`EncounterCinematicStartFightPatch.cs`](../../../LokrLab/Encounter/Patches/EncounterCinematicStartFightPatch.cs)):
  a `Stage.StartFight` Prefix defers (returns `false`) when an
  `OnStartCinematic` is armed and unplayed, plays it, and its compiled
  `startFight` leaf calls the real `Stage.StartFight()` back through a
  reentry guard — reproducing vanilla's own "cinematic unblocks the
  fight" shape exactly. [`CinematicCurtainStartFightPatch`](../../../LokrLab/Encounter/Patches/CinematicCurtainStartFightPatch.cs)
  is untouched and still covers the no-`OnStart` case.
- **Wiring:** `Arm`/`Tick`/`Reset` added at every site
  `EncounterMusic` already uses — `EncounterRoster.Spawn`,
  `EncounterCampaignOverridePatch`, `AdventureQuestEncounterOverridePatch`,
  the embed's own `Stage.Update` replacement
  (`EmbeddedFightStagePatch`), a new `EncounterCinematicTickPatch`
  postfix alongside `EncounterMusicTickPatch` for non-embed fights,
  and every existing `EncounterMusic.Reset()` call site
  (`EncounterSandbox`/`EncounterEdit.Disarm`, `AdventurePlay.Stop`/
  `HandleTransition`, `EncounterMusicFightEndPatch`).
- **Setup UI:** a new Cinematics catalog (Node Tree folder + rows,
  mirroring Triggers) with
  [`EncounterCinematicStepEditor`](../../../LokrLab/Encounter/EncounterCinematicStepEditor.cs) —
  an Add-step menu, collapsible cards per step (mirroring
  `EncounterRulesEditor`'s shape) with up/down reorder buttons since
  step order matters, and recursive nested editors for `sequence`/
  `parallel` children. `OnStart Cinematic` picker on the encounter root;
  `Cinematic` picker on each trigger, next to `Music`.
- **Tests:**
  [`EncounterCinematicRulesTests.cs`](../../../LokrModding.Tests/LokrLab/EncounterCinematicRulesTests.cs)
  (`Consume` catalog-order/overlap/independent-of-music-fired,
  `ContainsStartFight`/`ValidateForContext`, catalog Add/Rename/Remove)
  plus v24 round-trip and old-schema-default tests in
  `EncounterFileModelTests.cs`. Actor resolution, the hex-delta math,
  and the vanilla-`Cinematic` compiler are Unity-dependent and cannot
  be xUnit-tested in this repo's harness — confirmed to *compile*
  against the real game assemblies (every `CinematicHelper`/
  `CinematicManagerComponent`/`CinematicItemWithDelegate` signature
  this phase assumed turned out correct on the first build), but not
  yet run.

**Still needed before this can be called done, not just "code
complete":** an in-game Sandbox pass authoring a trigger-fired
sequence and an `OnStart` sequence, confirming the curtain/HUD/skip
behavior matches vanilla's own framing, and confirming the `comment`
anchoring gap above is as harmless in practice as `FindCinematicUnit`'s
own warn-not-throw miss behavior suggests. Ability-queued mid-fight
cinematics (Krum/Stormcloud's `QueueCinematic` pattern) remain the
deferred fourth caller, unimplemented, per the lock.

### First in-game Sandbox pass (2026-08-21) — five bugs found, four fixed

Ran exactly the in-game pass called for above: a test encounter's
`OnStartCinematic` (hud/bars/comment/parallel camera+move+face+animate/
wait/bars/hud/curtain/startFight) and a `test_trigger`-fired `Cinematic`
(comment/move). Root-caused via `LogOutput.log`, not guesswork. Four
fixed, all 433 xUnit passing after each:

1. **Fixed — curtain lowered on the wrong `Stage.StartFight` call.**
   `CinematicCurtainStartFightPatch`'s Postfix logged "lowered the
   curtain" *immediately* on `EncounterCinematicStartFightPatch`'s gated
   (first, intercepted) call, not just the real one at the end — a
   Harmony postfix on one patch class still runs even when a different
   patch class's prefix on the same method returns `false`. This left
   the whole `OnStart` intro unprotected from frame one: the player
   could click through the curtain and pan/zoom the camera freely
   during what should have been a blocked cinematic. Fixed via a new
   `EncounterCinematicStartFightPatch.JustGatedThisCall` flag the
   curtain Postfix checks.
2. **Fixed — mid-fight trigger cinematic could soft-lock the fight.**
   `EncounterCinematic.Tick` fired a trigger cinematic the instant a
   GoodSide unit's `HexGridItem.coord` entered the region — which
   updates before that unit's own move coroutine finishes walking
   there. A cinematic `move` step (or `RunCinematic`'s own
   `StartCinematicHud`/`EndCinematicHud` HUD takeover) racing the still-
   resolving player move left the ability bar hidden and end-turn
   unresponsive; confirmed in-game as a genuine stuck fight (log ends
   mid session with `UIFightNavController` oscillating `DEFAULT`/`HUD`
   and vanilla's own `MoveAndSkillInterface` logging `ROOOOOOOOTED` —
   the unit had a zeroed walk budget). Fixed by deferring the whole
   tick (not just the play call, so `Consume`'s trigger-fired
   bookkeeping doesn't run either) while any unit's `Unit.IsStuffHappening`
   is true — the same "only touch the board at a guaranteed-idle
   point" principle vanilla's own `LevelManager.FightEndTurnCorutine`
   uses for its Lua `QueueCinematic` mechanism, without needing to hook
   that vanilla, Lua-registry-backed system directly.
3. **Fixed — `CanvasHUDBars` inactive, so the `bars` step silently
   failed.** `CinematicManagerComponent.Start()` only enables
   `canvasHUDBars` when `LevelManager.runCinematics` was true at scene
   load, never the case for a Lab-embedded fight; every `bars` step's
   tween coroutine failed with `Coroutine couldn't be started because
   the game object 'CanvasHUDBars' is inactive!`, confirmed on every
   run in the log. Fixed by forcing that GameObject active in
   `EncounterCinematic.Play` before compiling/running — harmless on a
   real room where it is already active.
4. **Also fixed in the same pass — `comment` balloon was fully
   invisible, not just unanchored.** The v1 gap noted above understated
   the symptom: `ShowComment`'s `FindCinematicUnit(cinematicId)` miss on
   a `hero:N`/`combatant:<rowId>` actor (or an empty actor) doesn't
   degrade to an unanchored-but-visible balloon — it shows nothing at
   all (confirmed in-game: `Could not find cinematicEntity`/
   `...cinematicUnit` warnings, no balloon, matching the user's "not
   sure what a balloon is supposed to look like"). Fixed by having the
   compiled `comment` step's id provider lazily tag the resolved unit's
   GameObject with its own actor id via `CinematicHelper.AddCinematicIds`
   the first time it runs, so `FindCinematicUnit` finds it; units
   without a pre-existing `CinematicIdsComponent` still degrade
   harmlessly (best-effort, try/catch).
5. **Unresolved — authored `camera` step's follow not visibly
   panning.** The `OnStart` cinematic's `CameraFollowGroup(GoodSide)`
   step ran (the overall sequence completed normally) but the camera
   never visibly moved, with no errors logged for that step
   specifically. Hypothesis: same class of bug as #3 — a Lab-embedded
   fight scene not replicating some GameObject/component activation
   state a real campaign room has (`CinematicManagerComponent` has
   distinct `gameplayCamera`/`cinematicCamera` fields; if the second
   one isn't the one actually driving `Camera.main` in this scene,
   `CameraFollowGroup` would target a component nobody renders
   through) — but unconfirmed without live debug logging. Filed as
   [`cinematic-camera-follow-not-visible.md`](../../issues/unresolved/cinematic-camera-follow-not-visible.md)
   rather than guess-patched blind.

### Second in-game pass (2026-08-21) — same four symptoms recurred unchanged

Re-tested after the four fixes above (LokrLab 0.12.196, freshly rebuilt
and confirmed redeployed). User report: "Nothing seems to have changed.
All the same problem" — camera still static and player-pannable during
`OnStartCinematic`, the trigger `Cinematic` still leaves the ability bar
gone and end-turn unresponsive, still no visible comment balloon, and
death still leaves combat stuck. All four symptoms recurring completely
unchanged after four independent, mechanism-level fixes is itself a
signal: it is more consistent with one shared root cause (or a stale
build never actually loading) than four independent misdiagnoses.

Rather than guess a fifth time, added targeted, easy-to-grep
`[CinematicDebug]` logging (LokrLab 0.12.197) at every decision point
in the chain instead of patching further blind:

- `EncounterCinematic.Arm`/`Play`/`CompileStep` — entry/compile-time
  trace of every step kind compiled, `canvasHUDBars`/`curtain`
  active-state snapshots before and immediately after `RunCinematic`,
  and full exception `ToString()` (was `.Message`, hiding the stack
  trace) if compiling or running throws.
- `EncounterCinematic.Tick` — edge-triggered logs when the
  `IsStuffHappening` deferral starts/stops (naming the busy unit), and
  when a trigger is actually consumed and its cinematic fired.
- A new `WatchCinematicRunningFlag` watchdog inside `Tick`: logs the
  instant `CinematicManagerComponent.isCinematicRunning` flips true or
  false, and a warning every 5 real-time seconds it stays true — directly
  tests the "a cinematic's `RunCinematicCoroutine` never reaches
  `EndCinematicHud`" hypothesis, which would explain all four symptoms
  at once (per base-game docs, `EndCinematicHud` is what restores the
  ingame HUD/ability-bar interactivity and clears `isCinematicRunning`;
  a coroutine stuck on one un-completing leaf explains a permanently
  hidden ability bar, an unresponsive end-turn, and (if death-flow
  checks also gate on that same flag) a stuck post-death screen, without
  three separate root causes).
- Per-leaf runtime logs (not just compile-time) in `move`/`face`/
  `animate`/`comment`: actor-id resolution result, `unitView` presence,
  and (for `move`) the computed source/delta/destination — so a stuck
  leaf is identifiable by which `[CinematicDebug]` line is the last one
  printed before the log goes quiet for that cinematic.
- `LogCameraDiagnostics` (compile-time, on every `camera` step): dumps
  `Camera.main`'s name/position/orthographic size plus a reflection
  read of `CinematicManagerComponent`'s private `gameplayCamera`/
  `cinematicCamera` fields (component type, GameObject name,
  `activeInHierarchy`, `enabled`, position) — directly tests the
  camera-follow hypothesis from bug #5 above.
- `EncounterCinematicStartFightPatch.Prefix` and
  `CinematicCurtainStartFightPatch.Postfix` — log `HasPendingOnStart`/
  `allowReentry`/`JustGatedThisCall` and curtain active-state on every
  call, to directly confirm or refute bug #1's fix is actually taking
  effect this time.

Plugin version bumped (0.12.196 -> 0.12.197) specifically so the
existing "`{Name} v{Version} loaded`" boot log line lets a next pass
confirm the rebuilt DLL is the one actually running before reading any
further log lines — ruling out a stale-build explanation before
re-diagnosing anything. 433/433 xUnit passing; deployed DLL's embedded
version string confirmed to read `0.12.197` post-build.

### Third in-game pass (2026-08-21) — root-caused via the new logging, two real fixes

User ran three Sandbox sessions against the same `LogOutput.log`. The
new `[CinematicDebug]` lines confirmed the earlier four fixes are all
correctly deployed and firing (`hero:1` resolves and moves/animates,
`IsStuffHappening` deferral works, curtain gating is correct, HUD bars
force-active), and gave hard evidence for the two still-open symptoms:

1. **Root-caused — camera never follows, pan/zoom stays live.** The
   earlier reflection dump targeted `CinematicManagerComponent` for
   `gameplayCamera`/`cinematicCamera` and found neither field (logged
   every time: "field ... not found via reflection"). Base-game docs
   confirm those two fields actually live on **`CameraBase`**
   (`MonoSingleton<CameraBase>`), not `CinematicManagerComponent` —
   `StartCinematicHud` presumably still sets
   `gameplayCamera.CameraAdjust=false`/`cinematicCamera.CameraAdjust=true`
   on the right object internally, but a Lab-embedded fight scene may
   hold a stale/duplicate `CameraBase` (the same class of "lab backdrop
   vs. the hole" duplicate-instance issue `EmbeddedSceneCameraBasePatch`
   already works around for `Camera.main` alone, per its own doc
   comment) such that the toggle never reaches the live instance the
   player actually sees. Fixed by having `EncounterCinematic.Play`
   read `MonoSingleton<CameraBase>.Instance` itself and force
   `gameplayCamera.CameraAdjust=false`/`cinematicCamera.CameraAdjust=true`
   directly before compiling, with a matching restore
   (`true`/`false`) appended as the very last item of every compiled
   sequence — independent of whatever vanilla's own
   `StartCinematicHud`/`EndCinematicHud` do internally. `LogCameraDiagnostics`
   also now reads the correct type.
2. **Hardened — trigger cinematic intermittently left the ability bar
   hidden.** User: cinematic_2 restored the HUD on the first Sandbox
   run but not an outwardly identical second run; this class's own
   `isCinematicRunning`-based watchdog showed *identical* timing both
   times (0.8s), so the difference is downstream of that flag. Base-game
   docs on `PowerBarsVisibility` (the actual ability/AP-bar slider,
   separate from `CinematicManagerComponent`) note `ShowHudInGame` only
   restores `Time.timeScale`/calls `ShowHud`/`ShowPowerBarButtons`
   *"if not hidingHUD"* — a `hidingHUD` flag cleared asynchronously by
   `HideHudInGame`'s own tween `OnComplete`. A restore call landing
   while `hidingHUD` is still true (a race, not a permanent break) would
   silently no-op with no error logged, exactly matching "worked once,
   didn't the next time" with no visible difference in our own timing.
   Rather than patch that vanilla race directly, appended
   `SetIngameHudVisibility(true)` + `SetCinematicBarsVisibility(false)`
   as the last two items of every compiled sequence (idempotent no-ops
   when the author's own steps already did this, like `cinematic_1`) so
   the ability bar gets a second, later-timed chance to actually show.
   Added `LogPowerBarsState` (`IsDoingStuff`/`isActive`/`barTweening`/
   `hidingHUD`/`Time.timeScale`) at both ends of `Play` to confirm or
   refute this mechanism directly if it recurs.
3. **Not (yet) tied to cinematics — stuck after GoodSide dies.** The
   `LogOutput.log` for the user's third run (the one testing death) shows
   the freeze happening while **no cinematic was active or ever fired**
   in that session (no `Tick: trigger consumed` line appears at all
   before the log goes silent) — ruling out a stuck `isCinematicRunning`
   as the cause for this specific capture. The log shows the classic
   vanilla `ROOOOOOOOTED` (zeroed walk budget) message from enemy AI
   right as `EncounterExploration` aggroes the pocket, then several
   `Tick` idle/busy transitions across three units, then nothing further
   ever logs — consistent with the main thread genuinely hanging (not
   just a state flag stuck), most likely in vanilla's own AI pathing
   after a rooted unit rather than in this phase's code. Needs a repro
   that never touches `OnStartCinematic`/a trigger `Cinematic` at all to
   confirm whether this is pre-existing and unrelated to Phase 27, or a
   fresh log where a cinematic genuinely was mid-flight at the freeze
   moment.

Also fixed the test encounter's two `comment` steps, which had no
`actor` field at all (an authoring gap in the original test data, not a
code bug) — explains "not sure what a balloon is supposed to look
like" from the first pass, since `ShowComment` had nothing to anchor to
either way. Both now target `hero:1`.

LokrLab bumped to 0.12.198 (real behavioral fixes, not just logging);
433/433 xUnit passing; deployed DLL confirmed to read `0.12.198`
post-build. Awaiting the user's next `LogOutput.log`.

### Fourth in-game pass (2026-08-21) — ability bar confirmed fixed; camera and death-stuck root-caused further

User ran three more Sandbox sessions against 0.12.198's log. Ability
bar restoration held for all three runs (item 2 above is confirmed
fixed). Camera and comment balloon still failed; death-stuck got a much
narrower repro.

1. **Root-caused — camera pan/zoom stays live during a cinematic.**
   `0.12.198`'s own diagnostics prove `ForceCameraAdjust` genuinely sets
   `gameplayCamera.CameraAdjust=false`/`cinematicCamera.CameraAdjust=true`
   on the correct live `CameraBase` every time (the fix from the third
   pass above is real) — so item 1's "stale duplicate CameraBase" theory
   was wrong; the flags were never the problem. The actual mouse-drag
   pan and scroll-wheel zoom in a Lab-embedded fight are not vanilla's
   `CameraBaseMousePan` at all: `EmbeddedFightCameraPatches` fully
   replaces its `LateUpdate` (a Harmony prefix that returns `false`
   unconditionally whenever `EmbeddedFightHost.IsActive`) with its own
   hole-aware drag/zoom implementation, and that replacement never once
   checked `CinematicManagerComponent.isCinematicRunning`. `CameraAdjust`
   was never wired to it either way. Fixed by adding an
   `isCinematicRunning` check to the top of that prefix: while a Lab
   cinematic is running, the prefix now returns `false` and does nothing
   at all, blocking drag and wheel zoom outright — the same effect the
   curtain has on clicks, just for camera input instead.
2. **Root-caused — camera never visibly follows a `camera` step's
   target.** `CompileCamera` used vanilla's own
   `CinematicHelper.CameraFollowGroup`, which drives
   `CinematicCamera.LateUpdate` through `CameraBase.KeepTargetsOnCamera`.
   That exact method is already Harmony-prefixed off by
   `EmbeddedFightKeepTargetsOnCameraPatch` whenever
   `EncounterCamera.SuppressFightAutofocus` is true — which is simply
   `EncounterSandbox.IsArmed`, true for every Sandbox test run. That
   patch exists because vanilla's own autofocus math is fullscreen-
   `CameraWindow`-based and lands in the wrong place inside the Lab
   embed hole (`docs/issues/resolved/sandbox-encounter-camera-autofocus-wrong.md`
   — the same known, deliberately-not-yet-fixed limitation), so
   unblocking it for cinematics too would trade "does not move" for
   "moves to the wrong place," not a real fix. Instead of touching that
   patch, `CompileCamera` no longer calls `CameraFollowGroup` at all: it
   now sets a static follow target (a `UnitGroup` or single actor id)
   that a new `TickCameraFollow`, called every frame from
   `EncounterCinematic.Tick`, drives directly — averaging the followed
   group's live `unitView` world positions (or one actor's position),
   lerping `CameraBase.transform.position` (and the hole camera's
   transform) toward it, and reusing `EncounterCamera.ClampPlayPosition`
   for authored-bounds clamping. This is genuinely hole-aware (same
   `ScreenToWorldPoint`/hole-camera approach `EmbeddedFightCameraPatches`
   already uses for drag pan) rather than reusing the known-wrong vanilla
   math. The follow target clears in the same trailing-restore delegate
   that already resets `CameraAdjust` at the end of every cinematic.
3. **Still unresolved — comment balloon never visible.** All resolution
   steps report success in the log (`hero:1` resolves, `AddCinematicIds`
   succeeds, `idProvider` returns the tagged id) with no exception
   anywhere, so `CommentViewManager.ShowComment`'s `Find(cinematicId)`
   is succeeding and *something* is being instantiated — it just is not
   visible. Added `LogCommentContainerState` (dumps
   `CommentViewManager.commentContainer`'s active state and full parent
   chain right before `ShowComment` fires) to test the same "inactive
   ancestor swallows Lab-embedded UI" pattern already confirmed for
   `canvasHUDBars` in the first pass, rather than guess a fix blind
   again. Needs the next `LogOutput.log`.
4. **Narrowed, not yet root-caused — stuck after a loss.** New user
   detail: winning or losing after the authored `Cinematic` trigger
   works every time; losing after the fight starts purely from
   `EncounterExploration` aggro range (no manual trigger at all) stays
   stuck. The `0.12.198` log for this exact repro shows
   `EncounterExploration: pocket 'island' aggroed, 2 unit(s) woken`
   mid-fight, then several frames of this class's own `Tick`
   `IsStuffHappening` defer/resume pairs for the newly-woken
   `BanditArcher`/`BanditRaider`, then the log goes completely silent
   with no exception — and critically, **no `[CinematicDebug]` line
   appears anywhere in this repro's log at all**: no cinematic ever
   armed, compiled, or ran. This rules out Phase 27's own code as the
   cause outright; the freeze is somewhere in vanilla's AI/turn
   resolution or `EncounterExploration`'s mid-fight pocket-wake path
   reacting to a `ROOOOOOOOTED` (zero walk-budget) unit, both pre-existing
   systems this phase never touches. Filed separately as
   `docs/issues/resolved/exploration-aggro-loss-soft-lock.md` rather
   than continue investigating it under Phase 27 — it needs its own
   targeted logging pass, not another guess bundled in with cinematics.

LokrLab bumped to 0.12.199 (two more real behavioral fixes plus one
more diagnostic-only addition); 433/433 xUnit passing; deployed DLL
confirmed fresh post-build. Awaiting the user's next `LogOutput.log` for
the comment balloon, plus a from-scratch death-stuck repro for the newly
filed separate issue.

### Fifth in-game pass (2026-08-21) — camera confirmed fixed; balloon and death-stuck need deeper tools

User confirmed **the camera now works** (both fixes from the fourth pass
hold) across a couple of runs, including with an imported base-game
character in place of a custom rig (ruling out a custom-rig gap as the
balloon's cause too). Two items remain:

1. **Comment balloon still invisible.** The new
   `LogCommentContainerState` diagnostic shows `commentContainer` fully
   active in the hierarchy with no inactive ancestor at all (`Comment`
   under `CommentManager`, both `active=True`) -- ruling out the
   "inactive ancestor swallows Lab UI" pattern that explained the
   ability bar. Since the container itself is fine, the next question is
   what `CommentViewManager.ShowComment` actually instantiates inside
   it. Added `CommentViewManagerDebugPatch` (Harmony postfix on
   `CommentViewManager.ShowComment`) to dump the balloon child's active
   state, world position, and nearest ancestor `Canvas`
   (`renderMode`/`worldCamera`/`sortingOrder`) and `CanvasGroup.alpha`
   right after it is created -- the same class of check (Screen Space -
   Camera canvas tied to a stale/wrong camera reference, or a
   `CanvasGroup` alpha stuck at 0) that explained the camera-follow bug's
   root cause. Diagnostic only; needs the next `LogOutput.log`.
2. **Death-stuck still happens; log reached its diagnostic limit.** A
   second, independent capture reproduced the exact same signature as
   the fourth pass with different unit instances: the `'island'` pocket
   aggroes a `BanditArcher`/`BanditRaider` pair mid-fight, then the log
   goes **completely silent** -- not just silent from this phase's own
   `[CinematicDebug]` lines, but with zero further Unity console output
   of any kind (no more UI click/nav events either). That total silence
   points at a genuine main-thread hang (an unyielding loop or deadlock,
   most likely in vanilla's own AI/pathing for the newly-woken unit)
   rather than a recoverable per-frame exception, since Unity normally
   does log uncaught exceptions from `MonoBehaviour.Update`. This is
   past what managed log-line diagnosis alone can resolve; see the
   updated `docs/issues/resolved/exploration-aggro-loss-soft-lock.md`
   for what a debugger-attach or hang-dump investigation would need to
   check next, and whether a win (not just a loss) with this same pocket
   also hangs.

LokrLab bumped to 0.12.200 (one diagnostic-only patch, no behavioral
change this round); 433/433 xUnit passing; deployed DLL confirmed fresh
post-build. Awaiting the user's next `LogOutput.log` for the balloon.

### Sixth in-game pass (2026-08-21) — comment balloon: found a real candidate cause plus a real timing gap

`CommentViewManagerDebugPatch`'s dump on `0.12.200`'s log showed the live
balloon instance (`DialogCommentBaloonComicNew(Clone)(Clone)`) is fully
active, alpha 1, and positioned at a plausible world point (matching the
camera's own position/forward -- expected for a `ScreenSpaceCamera`
canvas with no further anchor override) -- so the balloon genuinely
exists and by these numbers should render. Two things stood out:

1. **A likely-stale `worldCamera` reference.** The balloon's own nested
   `Canvas` (independent of the container's canvas, `sortingOrder=2`)
   has `renderMode=ScreenSpaceCamera` and a serialized `worldCamera`
   that only matched by *name* ("WorldCamera") in the log, not confirmed
   identity -- exactly the class of bug `EmbeddedSceneCameraBasePatch`
   already works around for `Camera.main` (a Lab-embedded fight scene
   can hold more than one GameObject with that name). Fixed
   `CommentViewManagerDebugPatch` to compare instance ids against
   `EncounterCamera.ResolveHoleCamera()` (the same camera drag/zoom/
   follow already use) and force-reassign `canvas.worldCamera` onto it
   whenever they differ, logging the identity check either way so the
   next log confirms whether this was ever actually the mismatch.
2. **The `comment` step likely does not block the sequence for its
   authored `seconds`.** The user's own hint ("actions happen pretty
   quickly, maybe it needs time to hang on") lines up with the numbers:
   the whole `cinematic_1` sequence was measured completing in ~2.4s
   (`isCinematicRunning` watchdog) despite `comment`'s authored `seconds:
   2` being sequenced *before* a `parallel` block containing a move,
   face, and animate, followed by a separate `wait: 0.5`. If `comment`
   actually blocked for its full 2 seconds first, total runtime should
   exceed 2.5s by a comfortable margin (move/animate take real time on
   top); a 2.4s total instead suggests `CinematicHelper.ShowComment`'s
   `CinematicItem` completes near-instantly and only the *balloon's own*
   destroy-after-`time` coroutine actually waits -- meaning the balloon's
   2-second lifetime was overlapping with the hero moving/animating and
   the camera panning to follow, all of which could easily draw the
   player's eye away from a small, screen-centered balloon. Added
   `Time.realtimeSinceStartup` to both the `comment` step's `idProvider`
   log and the `move` step's actor-resolve log so the next capture
   directly measures the real gap between them and confirms or refutes
   this. Also bumped the test encounter's two `comment` steps from
   `seconds: 2` to `seconds: 5` (test-data change only, not a schema/code
   change) purely to remove "too quick to notice" as a variable for the
   next test pass.

LokrLab bumped to 0.12.201 (one real fix attempt -- the camera force-
reassign -- plus two new timing diagnostics, no other behavioral change);
433/433 xUnit passing; deployed DLL confirmed fresh post-build. Awaiting
the user's next `LogOutput.log`.

### Seventh through tenth in-game passes (2026-08-21/22) -- balloon paused, everything else confirmed

Four more passes ruled out every remaining candidate for the invisible
`comment` balloon (camera identity, non-blocking timing, layer culling,
early deactivation, a null `DialogBalloonComponent.tracking`, and a
stale `Camera.main` cache in vanilla's own `DialogBalloonComponent.Awake`)
without ever reproducing a visible balloon. Two real, confirmed-harmless
fixes were kept (`DialogViewConfigComponent` tagging in
`EncounterCinematic.CompileComment`; a Harmony postfix reassigning
`DialogBalloonComponent`'s private `mainCamera` field). Per the user's
request ("Everything else in cinematics works, so I will return to this
issue later"), all `[CinematicDebug]` diagnostic logging was removed
(LokrLab 0.12.205) and the issue stays open, paused, at
[`docs/issues/unresolved/cinematic-comment-balloon-not-visible.md`](../../issues/unresolved/cinematic-comment-balloon-not-visible.md)
-- full pass-by-pass detail lives there and in `CLAUDE.md`, not
duplicated here. Every other Phase 27 symptom (trigger firing, relative
move, curtain, camera pan/zoom block, camera follow, ability-bar
restore, `startFight` gating, and the separately-filed
`docs/issues/resolved/exploration-aggro-loss-soft-lock.md` death-stuck
case) is confirmed working in-game.

### First Adventure Play pass with a trigger cinematic (2026-08-22) -- ability bar regressed, root-caused for real

The "ability-bar restore" item above had only ever been confirmed in
Sandbox. The user's first Adventure Play test of a Lab-authored quest's
substituted Encounter (start cinematic + exploration both worked)
reproduced the exact same symptom on the trigger cinematic: after it
finished, only the initiative bar was visible, with no ability bar and
no way to end turn. `LogOutput.log` showed no exception anywhere in
either the working `OnStartCinematic` run or the broken trigger run --
both looked identical from the outside, again pointing at something
downstream of any flag this class itself watches.

Rather than add more logging, read vanilla's own decompiled
`CinematicHelper`/`PowerBarsVisibility` source directly. This
disproved the "second, later-timed chance" theory the earlier Sandbox
fix rested on: `CinematicHelper.SetIngameHudVisibility(bool)` compiles
to `MonoSingleton<PowerBarsVisibility>.Instance.isActive = value;` --
literally nothing else. It never calls `ShowHud()` or
`ShowPowerBarButtons()`, so it was never capable of undoing a
`hidingHUD` flag stuck true by an earlier hide whose tween's
`OnComplete` never fired -- `ShowPowerBarButtons()` itself starts with
`if (this.hidingHUD || this.barTweening) return;`. The Sandbox fix
"working" for three runs was luck (a `hidingHUD` race that usually
clears in time on its own), not the appended call actually forcing
anything. `SandboxFightControls.EnsureFightHud(Stage)` already exists
and already does this correctly for `PowerBarsVisibility.Init`'s own
version of this race: force `hidingHUD = false`, call `ShowHud()`
(bypasses the `hidingHUD` gate entirely -- it only checks `isActive`),
then `ShowPowerBarButtons()` for the active unit (guarded the same way
vanilla's own turn-start path guards it: not AI, not HUD-exempt). It is
already `internal` specifically so a real-campaign patch could reuse
it, so no separate Lab-embed gate was needed here either. Fixed by
having the trailing restore's closing delegate call
`SandboxFightControls.EnsureFightHud(stage)` in addition to (not
instead of) the existing `SetIngameHudVisibility(true)` step, so
`isActive` is guaranteed true first (in case an authored `hud` step
left it false) and then the actual show/reveal calls run unconditionally
right after. Applies uniformly to Sandbox, Adventure Play, and a real
campaign fight, like the rest of `EncounterCinematic.Play`. LokrLab
bumped to 0.12.211; 469/469 xUnit passing; deployed DLL confirmed fresh
post-build.

**Confirmed in-game 2026-08-22**: same Adventure Play combat node,
same trigger, ability bar and end-turn both came back correctly after
the cinematic finished. Filed and resolved as
[`docs/issues/resolved/adventure-play-trigger-cinematic-ability-bar-stuck-hidden.md`](../../issues/resolved/adventure-play-trigger-cinematic-ability-bar-stuck-hidden.md).

---

## Phase 28 — Pocket nodes (music and other start behavior)

**Status:** Confirmed in-game 2026-08-26 (LokrLab 0.12.258–0.12.259).
Hit-wake plays the pocket's music and cinematic. Music/cinematic
authoring is pocket-only (triggers no longer expose those fields; v24
trigger cues copy onto the pocket on load). Hit-wake cinematic
mid-attack freeze confirmed gone
([`hit-wake-cinematic-freezes-attack-animation.md`](../../issues/resolved/hit-wake-cinematic-freezes-attack-animation.md)).
Raised 2026-08-24 from
[`encounter-pocket-aggro-skips-trigger-music.md`](../../issues/resolved/encounter-pocket-aggro-skips-trigger-music.md).

Phase 16a pockets were a string tag on combatants. Phase 16b triggers
optionally named a `pocketKey` and owned painted hexes plus music /
cinematic. Aggro-range wake (`EncounterExploration`) started the
pocket's fight without firing that trigger, so authored music did
not play. Hitting a parked enemy also did not wake the pocket.

**Direction (user):** a pocket is a first-class Setup node. Enemies
and triggers hook onto it. Music and cinematic live on the pocket.
Waking the pocket — trigger hex, aggro, or a hit on a parked member —
runs the same hook. Hex-walk `Consume` skips triggers that name a
pocket so those cues cannot double-play.

**Shipped in 0.12.258:** `EncounterPocketRules` + `pockets` in
`encounter.json`; Setup Pockets folder and pocket dropdowns on
combatants and triggers; `EncounterExploration.Wake` plays
`EncounterMusic.PlayForPocket` / `EncounterCinematic.PlayForPocket`;
`Unit.DoHit` / `Unit.DoDamage` postfix wakes a still-parked pocket.
v24 files synthesize catalog rows from combatant `pocket` / trigger
`pocketKey` on load.

**0.12.259:** Trigger inspector no longer has Music or Cinematic;
those live on the pocket. Hex-walk Consume no longer plays trigger
cues. Hit-wake cinematics wait until the attacking unit is idle.

---

## Phase 29 — Cinematic authoring: absolute moves, trigger actor, path preview

**Status:** Confirmed in-game 2026-08-26 (LokrLab 0.12.260–0.12.261,
schema v26). Already-there dest skip and `nontrigger:N` confirmed
with the rest of the phase
([`encounter-cinematic-absolute-move-and-trigger-actor.md`](../../issues/resolved/encounter-cinematic-absolute-move-and-trigger-actor.md)).
Raised 2026-08-24.

Phase 27 v1 locked self-relative `move` deltas and actors
`hero:N` / `cinematic:<id>` / `combatant:<rowId>`. This phase adds:

- Optional **absolute** hex targets (`absolute` + `col`/`row` on a
  `move` step). Relative `dCol`/`dRow` stays the default. Playback still
  uses `MoveCinematicUnitF`; only the dest provider changes.
- Actor id **`trigger`**: the GoodSide unit that woke the pocket
  (aggro, trigger hex, or hit). Published at `EncounterExploration.Wake`,
  snapshotted when the cinematic compiles so a later wake cannot retarget
  an in-flight move.
- Actor id **`nontrigger:N`**: the Nth live party member that is not
  that trigger unit (identity skip, not spawn-slot guess). Lets a
  parallel block park `hero:1-4` and still send the unknown starter
  somewhere else without double-booking.
- Setup **path preview**: orange line + dest marker on the selected
  cinematic's previewable moves. Relative `trigger` / `nontrigger`
  moves have no authored start hex and are skipped; absolute dest-only
  still marks the hex. Pick hex on board writes the dest.
- Setup **Actor** is a kind dropdown (Hero / Combatant / Cinematic tag
  / Trigger / Other heroes) plus a context value list — not free text.
- A `move` whose dest is the actor's current hex **skips** the walk.
  Vanilla `MoveCinematicUnitF` treats an occupied dest as impassable
  and snaps to a neighbor, which looked like "they always take one
  extra step" when the trigger unit had already landed on that hex.

Same compiler / runtime as Phase 27 — schema + Setup UI + wake capture.
`nontrigger` is an actor string, not a schema bump (still v26).

See also [shared-content-runtime.md](../not-started/shared-content-runtime.md)
if a later pass wants Lab and vanilla cinematic authoring to share
more than this player.

---

## Later (not v1)

After Phase 25:

- `stuff` bundle deco names, if any are missing from `scenario`.
- **Vanilla room import / remix / load override** is a new research
  track: [vanilla-encounter-edit.md](../started/vanilla-encounter-edit.md).
  Reconstruct a `templates` prefab into `encounter.json`, play it in
  Sandbox, then (if locked) a **guarded** campaign load hook so that
  room name uses Lab JSON. Do not write prefabs back. Do not globally
  rewrite every `CreateLevelFromFile` call.

Still not this track:

- Custom Adventures (map, quest chain, multiple rooms, rewards).
- Waves / `encounterHelper` Lua.
- Custom win/lose beyond vanilla wipe.
- Authoring Encounter inside Sandbox.
- Third-party spawnable types (Sandbox's deferred extension point).

---

## Risks

| Risk | Mitigation |
|---|---|
| Over-fitting `ProjectTypeRegistration` to Character/Ability | Encounter is the many-projects + cross-ref validation; keep Ability's library shape unchanged |
| Bloated `EmbeddedFightRequest` breaks Stage | Suite-internal roster spawn; Stage stays 1v1 |
| Empty `GoodSide` auto-defeat | Validate before Play; spawn before `StartFight` |
| Template prefabs with hidden units | Phase 1 empty-board filter; default `fighttesterempty` |
| Coordinate space guess | Locked: OffsetCoord; convert with `HexToCenter` |
| Scope creep into Adventures | Rooms, map, rewards stay out of v1 |
| Drawn-board / BG3 exploration swallowed into v1 | Phase 1b/1c is **high with Harmony**; visual editor + exploration patches are post-8 |
| Global hex-clamp / HexBoard rewrite | Do not patch `OddRToMapDataIndex`; do not replace `HexBoard` with streaming |
| Fight-flag patches in LokrPatch | Encounter prefixes stay in LokrLab, gated on embed + Encounter mode |
| Calling inspector-only Encounter "done" | Target editor section; do not close the track without the map UI if 1b said yes |
| Encounter UI growing inside Sandbox | Own project type; Sandbox only loads |

---

## Related docs

- [sandbox-workstation.md](../completed/sandbox-workstation.md) — embed + spawn; later load-Encounter consumer
- [HexBoard.html](../../api/base-game/Ironhide/Legends/Model/Game/HexBoard.html)
- [TemplateObjectData.html](../../api/base-game/TemplateObjectData.html)
- [EncounterBkgDefinition.html](../../api/base-game/EncounterBkgDefinition.html)
- [HexBoardViewComponent.html](../../api/base-game/Ironhide/Battlechest/Client/View/HexBoardViewComponent.html)
- [GameHexGridItemData.html](../../api/base-game/Ironhide/Battlechest/Common/Game/Gameboard/GameHexGridItemData.html)
- [editor-redesign.md](editor-redesign.md) §2.5, §6.3, Phase 10
- [lab-suite-merge.md](../completed/lab-suite-merge.md) — suite ownership
- [lab-save-ux.md](../completed/lab-save-ux.md)
- [lab-hover-coverage.md](../completed/lab-hover-coverage.md)
- [human-readable-ids.md](../completed/human-readable-ids.md)
- [extensions.md](../not-started/extensions.md) — Custom scripting, Custom Adventures
- [shared-content-runtime.md](../not-started/shared-content-runtime.md) — Lab vs vanilla one-runtime research (raised 2026-08-24)
- [mods-folder-structure.md](../../mods-folder-structure.md)
- [templates/catalog/](../../character-reference/_extracted/base-game/templates/catalog/) — 610 names + board sizes
