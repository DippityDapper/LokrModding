# Encounter Fidelity Gaps

**Status:** Inventory feeding a real build plan — Phases 18–25 on
[encounter-creator.md](../started/encounter-creator.md), added 2026-08-17
at the user's request (these are Encounter Lab authoring capabilities,
not just fixes narrow to the vanilla-import path, so they live with the
editor's own roadmap rather than `vanilla-encounter-edit.md`). This doc
stays the source of evidence and priority ordering; the phases carry
the actual "what to build, how" implementation detail. Phases 18–24's
code is in (18 confirmed in-game; 19 closed as dead; 20–24 not yet
in-game confirmed); Phase 25 is not started.
**Raised:** 2026-08-17 — Phase 5's first in-game campaign-override test
(a real `combat_woodscrossroads` fight) crashed twice against vanilla
mechanics the Lab's `EncounterFileModel` schema has no representation
for at all.
**Last updated:** 2026-08-19 (P0 #1 note: its fix only covers locked
rooms reusing their own vanilla cinematic — new Lab-authored
cinematics are Phase 27, direction updated the same day; was 2026-08-17,
Phase 24 fidelity Setup UI + Phase 25 runtime variant rules added to
encounter-creator.md)
**Owner:** LokrLab Encounter

This is not an implementation plan for one feature — it is an inventory
of everything a shipped `templates` combat room can do that
`VanillaEncounterImporter` / `EncounterFileModel` / the Encounter Lab
editor cannot currently reconstruct, ranked by how much it matters for
[vanilla-encounter-edit.md](../started/vanilla-encounter-edit.md)'s two
products (Sandbox remix, and the Phase 5 guarded campaign override).
Every row below is sourced from a real base-game class/field (via
`docs/api/base-game/`) or an in-game crash, not speculation. Closing an
item means either a new Phase on `encounter-creator.md` (Phases 18–25
already map each numbered item below to one), or — for the handful
marked **permanent limitation** — a documented, deliberate decision not
to chase full parity.

Read this alongside `vanilla-encounter-edit.md`'s own "Fidelity
ceiling" table (Phase 1), which already covers several of these at a
glance; this doc goes deeper on each and adds several the fidelity
table doesn't mention at all (wall definitions, per-spawn config
extras, cinematic-id tagging).

---

## How to read the priority column

- **P0** — breaks a locked campaign override outright (crash / hang) for any room that uses the mechanic. Confirmed by an in-game crash.
- **P1** — a locked override "works" but shows the wrong thing (wrong enemies, missing walls) for a large fraction of rooms.
- **P2** — a locked override is visually/behaviorally close but not exact; affects individual units or dressing, not the room's core shape.
- **P3** — polish / edge-case fidelity; low frequency or low visible impact.
- **Permanent limitation** — reimplementing this correctly means reimplementing a Lua VM's worth of vanilla scripting; not planned. Document and design around it (skip, warn, or let the author replace it by hand in Setup) rather than build it.

---

## P0 — breaks a locked override outright

### 1. Cinematic / `EncounterLogic` Lua events

**What vanilla does:** every combat room's Lua file (`Balance/EncounterDefinitions`, loaded by `EncounterManager.LoadEncounterLogic`) can define `OnStart` / `OnEnd` / `OnLose` / `OnEndTurn` `Cinematic` sequences, `Dialog`s, and an `AbilityContext` for room/encounter custom functions
(`Ironhide.Legends.Model.Metagame.Encounters.EncounterLogic`: `events: Dictionary<string, Cinematic>`, `dialogs: Dictionary<string, Dialog>`, `roomContext`/`encounterContext: AbilityContext`, `GetCinematic`/`AddCinematic`/`GetDialog`). `Cinematic` itself is a real mini-VM (`CinematicItemSequence`, `CinematicItemParallel`, `CinematicItemConditional`, `CinematicItemLuaInstant`, `CinematicItemWaitUntil`, …) that can move units, play animations, show dialog, wait on conditions, etc.

**Current Lab behavior:** none. `EncounterFileModel` has no field for any of this — no cinematic script, no dialog, no room-level Lua. A locked room's Lua still loads and runs untouched (this track only intercepts spawn composition), so any cinematic that references something the Lab didn't recreate correctly will run and can crash.

**Confirmed impact:** `combat_woodscrossroads`'s `OnStart` cinematic calls `CinematicHelper.OverrideAnimationI` against a unit looked up by `cinematicId: "villager01"`. Since the Lab's decoration spawn never tags that id (see #2), the lookup returns null and vanilla's own animation-override code NREs with no null check, hanging the fight on the loading screen. Confirmed in-game 2026-08-17.

**First mitigation attempt (0.12.119) made things worse, reverted
same day.** `EncounterCampaignOverridePatch` set `LevelManager.runCinematics
= false` for any locked room, the same escape hatch LokrLab Sandbox
uses. Confirmed in-game: this traded the crash for an infinite loading
screen — the exact symptom [`campaign-fight-loading-stuck.md`](../../issues/resolved/campaign-fight-loading-stuck.md)
already documented. Disabling cinematics wholesale also skips whatever
normally dismisses the campaign fight's loading overlay.

**Fixed properly (0.12.124):** `LokrPatch.Patches.CinematicOverrideAnimationNullUnitPatch`
null-guards `CinematicHelper.OverrideAnimationI` directly instead —
this is flagged as a general base-game bug in the API docs themselves
("Missing cinematic ids usually warn+null then NullReferenceException
on `.GetUnit()`"), independent of this track. The generated
`OverrideAnimation` `CinematicItem` wrapper still marks itself done
after calling the I-method regardless of what happens inside it, so
skipping just the broken step lets the rest of the cinematic sequence
— including the loading-screen dismiss — continue normally.
`runCinematics` is no longer touched anywhere in this track.

**Reframed 2026-08-17 — this item is smaller than it first looked.**
The room's own `EncounterLogic` Lua is never touched by this track at
all: `EncounterManager.LoadEncounterLogic` still loads and runs it
completely untouched, since only spawn *composition* is intercepted
(`InitializeEncounter`). So closing this gap is not "rebuild a
cinematic mini-VM" — vanilla's own Cinematic system already runs
correctly against whatever exists on the board. The actual gap is just
#2 (Lab-spawned entities don't carry the `cinematicId` tag the
cinematic's own lookups need) — closing #2 properly should make most
cinematics "just work" against a locked override, no VM reimplementation
required. Tracked as [encounter-creator.md](../started/encounter-creator.md)
Phase 18 — **confirmed in-game, LokrLab 0.12.127.** Two in-game rounds
needed: the first (0.12.125) tagged correctly but too late —
decompiled source proved enemy/decoration spawning was deferred to
`Stage.StartFight`, well after the room's OnStart cinematic already ran
and failed its lookups. Fixed (0.12.127) by spawning enemies/decorations
at `InitializeEncounter` time instead, mirroring vanilla's own
`CreateUnit` (world position, no board dependency). User confirmed:
"No more overlapping units. The cinematic plays with all units
visible." See `encounter-creator.md` Phase 18 for the full citation.

This item's resolution only covers a **locked room reusing its own
real vanilla cinematic** — a Lab author still cannot *author* a new
cinematic for new, Lab-created content. That's tracked separately as
[encounter-creator.md](../started/encounter-creator.md) Phase 27,
direction updated 2026-08-19 to a snapshot-based C#-native system
(not raw Lua text) — see that phase and
[shared-encounter-runtime-api.md](shared-encounter-runtime-api.md)
Phase 5 for why it also matters beyond fidelity: it closes a real
divergence between how Sandbox, Adventure Play, and vanilla combat
each decide whether hero spawning can be deferred until the board
exists.

---

## P1 — wrong composition for a large fraction of rooms

### 2. Cinematic-id tagging on spawned units/decorations/props

**What vanilla does:** `ConfigureCinematicIds(GameObject go, LevelPieceConfig config, bool isUnit)` (on `EncounterDefinition`) splits a `cinematicIds` config string on `|` and attaches `CinematicIdsUnitComponent` (units) or `CinematicIdsSimpleComponent` (props) so cinematic Lua can find that specific GameObject later by id. Every `SpawnUnitData`/`TemplateObjectData` in the prefab can carry this tag via its `LevelPieceConfig`.

**Current Lab behavior:** `VanillaEncounterImporter` never reads `SpawnUnitData.config`/`TemplateObjectData`'s config beyond a handful of specific keys (`unitGroup`, `notInQuest`, `variant-chance`, `variant-quest-context`, `isCinematic`). `cinematicId`/`cinematicIds` is dropped entirely, for combatants, decorations, and props alike. Even with #1 built, nothing the Lab spawns is ever findable by cinematic id.

**Confirmed impact:** direct cause of the crash in #1 (`"villager01"` is a decoration's cinematic id, never imported).

**Fix scope:** add `CinematicId`/`CinematicIds` fields to `EncounterCombatantModel`/`EncounterDecorationModel`/`EncounterPropModel`, capture them at import, and call the equivalent of `ConfigureCinematicIds` when the campaign-override path spawns each one (mirrors what `InitializeMetaGameUnit` already does for heroes, which is why heroes don't have this problem). Prerequisite for a real fix to #1. Tracked as [encounter-creator.md](../started/encounter-creator.md) Phase 18 — **code complete, LokrLab 0.12.125, not yet confirmed in-game.**

### 3. `CheckCanSpawn` quest-variant disambiguation

**What vanilla does:** `EncounterDefinition.CheckCanSpawn(SpawnUnitData)` gates each spawn entry on up to four independent, live-state-dependent axes (quest-vs-editor `notInQuest`, probabilistic `variant-chance`, a darkness band, and `variant-quest-context`), so a room's `spawnDataEnemies` list on the prefab is a **superset** of what any single playthrough shows.

**Current Lab behavior:** already documented and deliberately chosen in Phase 1 ("import everything, flag gated entries" — filtering was judged impossible at import time since state is unavailable). Every gated entry becomes a real, always-present `EncounterCombatantModel`.

**Confirmed impact:** `combat_woodscrossroads` imports 16 enemy entries (vanilla's own normal playthrough shows 4). All 16 are gated. Several share hexes with their mutually-exclusive alternates, so Setup can only place 9 of them — a result that matches **none** of vanilla's real quest-context variants. Locking this project as-is means the campaign override shows an incoherent mash of quest states, not vanilla's actual room.

**Third in-game crash (2026-08-17) — confirmed independent of this gap,
not caused by it.** With #1/#2's `runCinematics` mitigation in place, a
real `combat_woodscrossroads` fight got past cinematics and hero
placement, spawned the 9-of-16 mismatched enemies (7 dropped to "no
hex" collisions), then NREd every frame in `InitiativeBar.HighlightActiveUnit()`,
freezing the fight in a per-frame crash loop. After the hex collisions
were resolved (all 20 combatants placed, no drops), the crash still
happened identically — ruling out composition/count as the cause. Real
root cause: `SandboxRoster.SpawnAt` (what spawns campaign-override
enemies) builds a `Unit` directly and calls `stage.AddUnit`, but never
registers an `InitiativeBar` portrait the way vanilla's own spawn paths
(`CreateUnit`/`InitializeMetaGameUnit`) do. Whenever the initiative-sorted
active unit was one of these spawned enemies, `HighlightActiveUnit`
looked up a portrait that was never created. LokrLab already has a fix
for exactly this in the Setup/Sandbox embed
(`SandboxFightControls.EnsureFightHud`, which walks `stage.units` and
`AddPortrait`s anything missing) — reused rather than reimplemented,
called from `EncounterCampaignSpawnPatch` right after enemy spawn and
before vanilla's `FightStartedEvent` fires. Shipped as 0.12.122 —
**did not fix the crash**, confirmed in-game (identical stack trace).
Root cause of that miss: `EnsureFightHud`'s portrait fixup is itself
gated on the unit already being in `SkillsBar.skillPerUnits` (the
player's 5-slot skill bar), which Sandbox populates for every unit via
`Finish(takeOverAll: true)` but a real fight never does for genuine AI
enemies — Encounter contexts already pass `takeOverAll: false`, so
enemies never get a skill-bar entry and never satisfied that gate.
Fixed properly by adding `SandboxFightControls.EnsureInitiativePortraits`
— the same `AddPortrait` loop with the `SkillsBar` gate removed,
calling it unconditionally the way vanilla's own enemy spawn path must
already do for any normal fight to have enemy initiative portraits at
all. Fixed 2026-08-17 (0.12.123); re-confirm pending.

**Tried and reverted same day (2026-08-17): filtering out every gated
entry by default.** Implemented, shipped (0.12.120), tested, reverted
(0.12.121) within the same session — worth recording exactly why, since
it changes what "fix options" even means here. `combat_woodscrossroads`
turned out to have **every one of its 16 enemy entries** carrying some
gating key (the earlier "16 enemy, 16 gated" log line was a 100% match,
not "4 clean + 12 flagged"). A gating key's mere *presence* does not
mean an entry never spawns — `CheckCanSpawn` evaluates the key's
*value* against live state (a `variant-chance` that currently rolls
true, or a `variant-quest-context` that matches the live quest, still
spawns). Filtering on presence alone imported **zero** enemies for this
room, confirmed in-game. The likely real explanation: this room
randomizes its enemy composition per fight via `variant-chance` on
every slot — there may be **no single fixed composition** to
reconstruct at all, independent of filtering strategy. "Pick the
always-spawn ones" presumes a fixed set exists; for a room like this,
it doesn't.

**Clarified 2026-08-17: pruning is a choice, not a requirement.** The
whole point of this track is letting an author edit a vanilla room to
whatever they want — keeping all 16 enemies alive simultaneously is a
legitimate choice, not something that needs "fixing" down to vanilla's
usual 4. What *is* required regardless of how many are kept: every
combatant needs a distinct hex, since several of these entries were
authored at the exact same tile as their mutually-exclusive vanilla
alternates (they were never meant to occupy the board together). For
`combat_woodscrossroads`, all 7 collisions were resolved by nudging the
losing entry to the nearest free, in-bounds, non-blocked neighbor hex
(odd-r BFS from its original position) rather than deleting anything —
all 20 combatants (4 heroes + 16 enemies) now have unique positions.

**Fix options (superseded 2026-08-17 — see below):**
- ~~Manual pruning in Setup after import.~~ Was the shipped default while nothing better existed. Still fine as a fallback for collisions this phase's detection misses.
- ~~Detect and warn about hex collisions.~~ Superseded by a real fix, not just a warning — see below.
- A value-aware resolution (actually evaluate `variant-chance`/`variant-quest-context` against a chosen quest state) would be the only way to know *which* variant a specific playthrough would show, and still needs real design work — not attempted, and may not have one correct answer for a room that genuinely randomizes every fight. Not what was built below; see the note there.

**Built as a real feature, not just tooling (2026-08-17, at the user's
request — "a built-in feature so you would not have to prune"):**
represent mutually-exclusive same-hex entries as an explicit
`VariantGroup` (one "active" member, the rest inactive-but-preserved)
instead of either deleting alternates or guessing which one is real.
This sidesteps needing to know which variant a given playthrough would
show — the room-local hex position alone (vanilla can never have two
simultaneously-active occupants of one hex) is enough to detect that a
group of entries *are* alternates for the same slot, without needing to
resolve *which* one live quest state would pick.

**Core mechanism done, LokrLab 0.12.130 — static `ActiveId` stand-in;
the real product is Phase 25.**
`EncounterFileModel.VariantGroups` (schema v19) plus `VariantGroupId` on
combatant/decoration rows; `VanillaEncounterImporter` auto-detects
groups at import time via the same-hex bucketing described above,
preferring an ungated member as the default active pick when one exists
(`EncounterVariantRules.Redetect`, also usable as a retroactive
"re-detect" pass on an already-imported project like the current
`combat_woodscrossroads`); `EncounterRoster.Spawn`,
`EncounterDecorations.Apply`, and
`EncounterCampaignOverridePatch.SpawnEnemiesAndDecorations` all skip any
non-active group member via `EncounterVariantRules.IsActiveMember`, so
hex collisions from these groups are now structurally impossible rather
than merely nudge-avoided. That is the collision fix, not vanilla
`CheckCanSpawn`: spawn does not roll chance or match quest context, and
a lone gated entry with no same-hex alternate is not represented as
spawn-or-not. The originally planned Setup picker (Variants folder +
`ActiveId` + badges) is superseded — do not build it. Tracked as
[encounter-creator.md](../started/encounter-creator.md) Phase 22 (the
0.12.130 mechanism) and Phase 25 (runtime rules, Variants node, view
filter, import that maps the four `CheckCanSpawn` axes onto those
rules). Phase 25 (LokrLab 0.12.133, schema v20) replaced
`variantGroups` / `activeId` as the authoring surface; leftover v19
files migrate on load.

### 4. ~~Wall definitions (`EncounterTemplate.encounterWallDefinitions`)~~ — closed 2026-08-17, dead feature

**What vanilla does:** `EncounterTemplate` holds a **third** list, separate from `encounterDefinitions`/`encounterBkgDefinitions`: `List<EncounterWallDefinition> encounterWallDefinitions`. Each `EncounterWallDefinition` has its own `List<TemplateObjectData> objectDatas` — on paper, destructible/blocking wall objects distinct from both combatant spawns and decorative props.

**Closed, not a real gap.** Decompiled source
(`lokr-modding/ih-original/Ironhide.Legends/EncounterTemplate.cs` /
`EncounterWallDefinition.cs`) settles this without needing a batch
prefab scan: `InitializeEncounterTemplate` does call
`selectedEncounterWall.Initialize(...)` whenever a room's
`encounterWallDefinitions` list is non-empty, but
`EncounterWallDefinition.Initialize` unconditionally
`throw new Exception("The wall definition is currently being deprecated")`.
If any shipped room populated this list, that room would crash on
every load in the shipped, stable game — which hasn't happened. No
shipped room can have wall data. This is Ironhide's own abandoned,
mid-deprecation feature, not an underused Lab gap — permanent
limitation, in the sense that there's nothing to import, ever. See
[encounter-creator.md](../started/encounter-creator.md) Phase 19 for
the full citation.

---

## P2 — individual unit/dressing fidelity

### 5. `TemplateObjectDataChild` sub-decorations and `spawnChance`

**What vanilla does:** a `TemplateObjectData` prop can have nested `TemplateObjectDataChild` entries (`pos`, `rotation`, `spawnChance`, `flipX`, `prefabReference`) — attached extras such as a second barrel stacked on the first.

**Current Lab behavior (resolved 2026-08-17, LokrLab 0.12.129):** each child is flattened into its own independent `EncounterPropModel` row at import time, resolved via `prefabReference.name` exactly like the parent (the "no name field" note in Phase 1 was about the struct shape in general, not this field specifically). Room-local position is the parent's `xPos`/`yPos` plus the child's own local `pos.x`/`pos.y`; rotation is captured via new schema v18 `rotX`/`rotY`/`rotZ` fields on `EncounterPropModel` (the first rotation support this schema has needed, since the top-level `TemplateObjectData` never carried one). `spawnChance` on both the parent and child structs turned out to be dead at runtime — grepped the full decompiled source; `EncounterEntitiesGenerator.InstantiateObject`, the only consumer of either struct, never reads it, and every child is unconditionally instantiated regardless of its value. Same shape as item 4/Phase 19's wall-definition finding: serialized data vanilla itself never rerolls at load time, so importing "spawn chance" as a real feature would add randomization vanilla doesn't actually have, not close a fidelity gap.

**Fix scope:** done. Tracked as [encounter-creator.md](../started/encounter-creator.md) Phase 21, done — not yet confirmed in-game.

### 6. Per-spawn `LevelPieceConfig` extras dropped

**What vanilla does:** beyond the keys the importer already reads, `LevelPieceConfig` (via its `IS_LEGEND_SPAWN`, `FORCED_STATES`, `INITIATIVE_MODIFIER_CIRCUMSTANCE` constants) can mark an individual spawn as a required-legend slot, force specific unit states on spawn (e.g. start stunned/hidden), or modify initiative order for that one spawn. `InitializeMetaGameUnit`'s own doc note calls out "initiativeModifierCircumstance" explicitly as something it configures per hero.

**Current Lab behavior (resolved 2026-08-17, LokrLab 0.12.128):** all three keys are now captured at import time (`ForcedStates`/`InitiativeModifierCircumstance` on both `EncounterCombatantModel` and `EncounterDecorationModel`, `IsLegendSpawn` on `EncounterCombatantModel` for hero-list entries) and reapplied at spawn time via the shared `EncounterSpawnConfig.Apply` helper (`EncounterRoster.Spawn`, `EncounterDecorations.Spawn`, `EncounterCampaignOverridePatch.SpawnEnemiesAndDecorations`). Heroes get `InitiativeModifierCircumstance` through `BuildConfig` (vanilla's own `InitializeMetaGameUnit` reads it back out of config); `IsLegendSpawn` reorders the campaign override's hero-slot list so the Legend-flagged slot lands first, without replicating vanilla's random shuffle for the rest.

**Fix scope:** done. Tracked as [encounter-creator.md](../started/encounter-creator.md) Phase 20, done — not yet confirmed in-game.

### 7. `EncounterDefinition`/`EncounterBkgDefinition` variant randomization

**What vanilla does:** `EncounterTemplate.InitializeEncounterTemplate` randomly indexes both the encounter-definition list and the bkg-definition list at runtime (seeded), so a room can have multiple combatant layouts and/or multiple board art variants that alternate across playthroughs.

**Current Lab behavior (resolved 2026-08-17, LokrLab 0.12.131):** always
imports index 0 of each list, logging a warning when a list has more
than one entry. Phase 23 re-dumped every `EncounterTemplate`: **610/610
rooms have exactly one `EncounterDefinition` and exactly one
`EncounterBkgDefinition`** (and an empty wall list). The earlier 609/610
figure was a byte-size heuristic; `variantstest` was the false "2".
Multi-variant Lab schema is not justified. Catalog:
[variant-counts.csv](../../character-reference/_extracted/base-game/templates/catalog/variant-counts.csv).

**Fix scope:** measured; no schema. Tracked as [encounter-creator.md](../started/encounter-creator.md)
Phase 23, done.

---

## P3 — polish / edge cases

### 8. Camera fidelity is a best-effort re-derivation

Phase 1's `ComputeCamera` replicates `EncounterBkgDefinition.Initialize`'s `BoxCollider2D` math against a cold, uninstantiated prefab. Phase 23 (LokrLab 0.12.131) confirmed the TileTestController size/offset formula matches vanilla and added the MeshFilter branch vanilla uses when that controller is missing. Remaining gap is cold-prefab world position vs a placed live room (`Initialize`'s `gridPos` is unused). Lab camera is Sandbox Play of the imported room, not the campaign override. Pixel-exact confirm against a running vanilla fight is still not done. Tracked as [encounter-creator.md](../started/encounter-creator.md) Phase 23, done except that in-game pixel check.

### 9. Per-cell floor tile import (`tiles[]`)

Deferred since Phase 1's first cut and never revisited: importing the host Tilemap into `tiles[]` (vs. relying on keeping `template` art, per Phase 3's decision) is only useful if a future room ever needs to diverge from the host's own floor. Low priority while every locked room keeps 100% vanilla host art.

---

## Resolved interim workarounds

### 10. ~~`runCinematics = false` for every locked room~~ — resolved 2026-08-17

The first fix for #1 disabled **all** of a locked room's cinematics —
opening, end-turn, victory, and defeat — not just the one that would
have crashed. Confirmed in-game that this cost more than "lost cosmetic
flourish": it also broke the campaign fight's loading-screen dismiss
entirely (see #1's updated writeup), which is a correctness bug, not
just a fidelity gap. Superseded by
`LokrPatch.Patches.CinematicOverrideAnimationNullUnitPatch`, which
null-guards the one crashing call instead of disabling cinematics
wholesale — `runCinematics` is no longer touched by this track at all,
so this item is fully closed rather than just cheaper.

---

## Not this doc — explicitly out of scope elsewhere

- **Waves / `encounterHelper` Lua** — already flagged "still not this track" in both `encounter-creator.md`'s Later section and here; this is squarely inside #1's Lua-VM problem, not a separate mechanic.
- **Arena mode** (`EncounterManager.LoadEncounterLogic` rewrites `combat_` → `combatArena_` and falls back to `ArenaDefaultEncounter`/`MissingEncounter` Lua ids) — untested whether a locked override's claim-by-prefab-name even applies correctly to an Arena run's renamed lookup. Not confirmed broken, just never tested; worth a dedicated in-game check before recommending Locked for anything Arena-adjacent.
- **Custom Adventures** — depends on this track being solid first, tracked on [extensions.md](extensions.md).

---

## Recommended sequence

Formalized 2026-08-17 as real phases on
[encounter-creator.md](../started/encounter-creator.md) (moved there
from an initial draft on `vanilla-encounter-edit.md` at the user's
request, since these are Encounter Lab capabilities, not just
vanilla-import fixes) — this list now just maps priority to phase
number; the phases carry the actual implementation detail.

1. ~~**Phase 18 (#2, cinematic-id tagging)**~~ — confirmed in-game (LokrLab 0.12.127). Smallest of the P0/P1 items, and a prerequisite for a real fix to #1 rather than the blanket `runCinematics` workaround (already resolved a different way — see #10).
2. ~~Phase 19 (#4, wall definitions)~~ — closed, not building. Decompiled source proved it's a dead, abandoned base-game feature (see #4's writeup) — no measurement needed, there's nothing to import.
3. ~~**Phase 20 (#6, per-spawn `LevelPieceConfig` extras)**~~ and ~~**Phase 21 (#5, sub-decorations + `spawnChance`)**~~ — code done in 0.12.128–0.12.129; inspector UI is Phase 24. Neither confirmed in-game yet.
4. ~~**Phase 22 (#3, quest-variant groups)**~~ — collision-fix core done in 0.12.130 (same-hex `VariantGroup` + static `ActiveId`). Not vanilla `CheckCanSpawn`; Setup picker superseded.
5. ~~**Phase 24 (Setup UI for #2 / #5 / #6 fields)**~~ — inspector + hover shipped in 0.12.131. Not yet confirmed in-game.
6. ~~**Phase 25 (#3, runtime variant rules)**~~ — done in 0.12.133 (Variants folder, schema v20, chance/context/darkness/notInQuest spawn, Setup board filter, CheckCanSpawn import mapping). Not yet confirmed in-game. See [encounter-creator.md](../started/encounter-creator.md) Phase 25.
7. ~~**Phase 23 (#7 + #8, variant-count measurement + camera fidelity)**~~ — 610/610 rooms have one of each list; MeshFilter camera fallback added in 0.12.131. Pixel-exact live-fight confirm not done.
8. ~~`runCinematics` scoping (#10)~~ — moot, resolved by the `CinematicOverrideAnimationNullUnitPatch` guard; `runCinematics` is no longer touched at all by this track.

---

## Related docs

- [encounter-creator.md](../started/encounter-creator.md) Phases 18–25 — the build plan this doc feeds ("Later (not v1)" section lists Waves/`encounterHelper` Lua as still out of scope, distinct from what Phase 18 covers)
- [vanilla-encounter-edit.md](../started/vanilla-encounter-edit.md) — the import/override track whose Phase 5 in-game test surfaced this whole doc; Phase 1's "Fidelity ceiling" table
- Base-game: [EncounterData](../../api/base-game/EncounterData.html), [EncounterTemplate](../../api/base-game/EncounterTemplate.html), [EncounterDefinition](../../api/base-game/EncounterDefinition.html), [EncounterWallDefinition](../../api/base-game/EncounterWallDefinition.html), [TemplateObjectDataChild](../../api/base-game/TemplateObjectDataChild.html), [LevelPieceConfig](../../api/base-game/LevelPieceConfig.html), [EncounterLogic](../../api/base-game/Ironhide/Legends/Model/Metagame/Encounters/EncounterLogic.html), [CinematicIdsUnitComponent](../../api/base-game/Ironhide/Legends/View/Game/CinematicIds/CinematicIdsUnitComponent.html)
