# Custom Scripting Survey

**Status:** Research complete 2026-08-18. Not an implementation plan —
an inventory of every distinct Lua scripting surface in the base game,
so future custom-scripting phases (in Encounter Creator, a later
Custom Adventures track, or a dedicated scripting plugin per
[extensions.md](extensions.md)) can be scoped against the real system
instead of guessed one area at a time. Modeled on
[encounter-fidelity-gaps.md](encounter-fidelity-gaps.md)'s role for
Encounter Creator: this doc is the evidence catalog, not the phase
list — closing an item means a phase on the roadmap that owns that
area, cross-linked below, not a phase here.
**Raised:** 2026-08-18 — the user asked "is Lua scripting used in the
vanilla game, to what extent, and is it planned for Encounter Creator"
(answered: yes, not universally, and only Phase 27 existed for it),
then asked to survey *every* area so custom scripting can be supported
as broadly as possible, not just encounters.
**Owner:** Cross-cutting — LokrLab suite (Encounter Creator, and any
future Custom Adventures / Ability Lab work) plus `LokrCharacterLoader`
for the shared `CharacterAPI.ResolvingScript` hook.

Every row is sourced from decompiled `Ironhide.Legends` source
(`lokr-modding/ih-original/`), not speculation — file paths and public
method names are real. `grep -rl "MoonSharp" --include="*.cs"` inside
that tree turned up 25 files; every one is accounted for below.

---

## Shared infrastructure — read this before scoping any single area

All of the below runs through the same three pieces, which is why this
doesn't need a per-area sandbox or plumbing design:

- **One sandbox everywhere.** `ScriptManager.CreateScript()` returns
  `new Script(CoreModules.Preset_SoftSandbox)` — every surface below
  uses that same MoonSharp preset. `ScriptHelper`'s generic
  `Func`/`Action`/`Dictionary` CLR-conversion registration is likewise
  reused by every helper class, not reinvented per area.
- **Two fundamentally different loading shapes, not one:**
  1. **Named-file scripts (most systems).** `IronhideScriptLoader`
     bulk-loads every `TextAsset` under a Unity `Resources` path
     (`Balance/<X>`) by name at boot (`IScriptManager.LoadScripts(path)`);
     a consumer later resolves one script by name (`ScriptExists`/`DoFile`).
     Every `Balance/*` path found: `EncounterDefinitions`,
     `QuestsDefinitions`, `Configs`, `LootTables`, `MapModifiers`,
     `Items`, `QuestsCustomFunctions`, `DialogDefinitions`.
  2. **Inline KV-embedded scripts.** Abilities' `Action` field
     (`AbilityParser.cs`) calls `ScriptManager.CreateScript()` directly,
     once per ability parse — no named-file resolution at all, since
     the Lua text already lives inline inside the ability's own KV
     data. This is a different shape from every other row in this doc.
- **Named-file scripts are already overridable by name, uniformly,
  right now.** `LokrCharacterLoader/Patches/IronhideScriptLoaderPatches.cs`
  is a full-method Harmony replacement of `IronhideScriptLoader.LoadScripts`
  that asks `CharacterAPI.ResolvingScript` (first-non-null-wins) for
  each name before loading it; `RegisterDefaults()` wires the built-in
  answer — `Mods/<Mod>/Lua/<scriptName>.lua`, same file-convention the
  original pre-BepInEx mod used (`lokr-modding/docs/content-systems.md`
  §7). `docs/capabilities-and-gaps.md` already lists this as covering
  "Lua scripts (quests/encounters/loot tables) — Full script override
  by name." This is real, shipped infrastructure, not a gap.
- **The actual gap, and it recurs on almost every row below: override
  only, not add.** `IronhideScriptLoaderPatches.Prefix` only calls the
  resolver for names vanilla's own `Resources.LoadAll<TextAsset>(path)`
  already enumerated — it iterates that list and asks the resolver to
  replace each entry, but never asks "are there more names I don't
  know about yet." A brand-new quest id, loot table id, item id, or a
  wholly new room's own encounter Lua (one that isn't overriding an
  existing vanilla name) has nowhere to register today. Any Lab
  authoring surface that wants to *add* content rather than *override*
  a known vanilla script needs a new, additive hook — not present for
  any area — rather than reusing `ResolvingScript` as-is. Noted once
  here instead of repeated on every row.
- Abilities (inline shape) don't have this problem — Ability Lab's Lua
  card edits the KV field directly, so "new ability" was never gated
  on a Resources-enumeration step in the first place.

---

## The surfaces

### 1. Encounters — `EncounterHelper` / `EncounterLogic`

`Ironhide.Legends.Model.Metagame.Encounters`. Per-room `OnStart`/`OnEnd`/
`OnLose`/`OnEndTurn` cinematics plus dialogs, MoonSharp with
`encounterHelper`/`cinematicHelper`/`abilitiesHelper`/`UnitGroup`/`Ease`/
`Color` globals (`EncounterHelper.CreateScript()`). Loaded from
`Balance/EncounterDefinitions`; not universal — `LoadEncounterLogic`
falls back to a generic script when a room has none of its own.

**Already has a home:** [encounter-creator.md](../started/encounter-creator.md)
Phase 27 (raised 2026-08-18, research-first, no code yet).

### 2. Fight cinematics — `CinematicHelper` — 159 public methods

`Ironhide.Legends.Model.Metagame`. The richest single scripting surface
tied to combat: camera (`CameraLooksAtGroup`/`CameraZoom`/`ShakeCamera`/
`CameraFollowGroup`), units (`FindCinematicUnit`/`SpawnCinematicUnit`/
`KillUnit`/`MoveCinematicUnit`/`TeleportUnit`/`ChangeUnitGroup`),
animation override, FX, sound *and music* (`NextMusicInPlayList`/
`StopPlayListMusic` — vanilla Lua music; Lab Phase 26 instead plays WAV files through `ModAPI.Audio`, bypassing MasterAudio), skill use, quest-status reads,
exit-to-map/next-quest, victory screen.

Shares `CinematicHelperBase` (`Cinematic`/`Parallel`/`Sequence`/`While`/
`Instant`/`WaitUntil`/`Wrap`/`ConditionalIf(Else)`, `RandomItem`/
`RandomChance`/`Filter`) with #3 below — **this base class is the
actual authored-scripting language**, not something specific to
encounters. `DialogLuaHelperLoader` also hands dialog scripts this
same `CinematicHelper` as their `cinematicHelper` global (not #3's
`CinematicMapHelper`), so a dialog node can call fight-flavored camera/
FX/sound methods too, worth confirming intentional before designing
around it.

**Overlaps #1 directly** — the `OnStart`/etc. hooks in Encounter
Creator's Phase 27 are *built from* this class's primitives. Phase 27
should design its Lab-safe global subset against `CinematicHelper`
itself, not invent a smaller parallel DSL.

**Direction updated 2026-08-19** (see "Long-term direction" below,
Third instance): Phase 27 is no longer planned as a raw-Lua-text
authoring surface against this class. Instead, a snapshot-based,
C#-native cinematic system — author a sequence of actions (move N
hexes, play an animation, …), chain into a snapshot — ported from what
this class's primitives actually express, not a Lua card exposing them
directly. **Locked 2026-08-21:** unlike every real `MoveCinematicUnit`/
`MoveTeamToTarget` call in vanilla's own room Lua, which always targets
a named, baked prefab `Transform` (`FindCinematicPos(posId)`), a Lab
move step is a **self-relative `OffsetCoord` delta** (`dCol`/`dRow`
off the actor's own current hex) — required so a trigger-fired
mid-fight cinematic still works when the party is not standing where
the author expected. See
[encounter-creator.md](../started/encounter-creator.md#relative-snapshots-locked-2026-08-21).

### 3. Map / campaign cinematics — `CinematicMapHelper` — 127 public methods

`Ironhide.Legends.Model.Metagame`. The overworld equivalent of #2:
achievements, currency (fame/gems), hero recruitment (`AddHero`), loot
grants, map camera (`CameraMoveToNode`/`CameraZoomMap`), darkness
(`ChangeDarkness`, `DarknessLevel`, `DarknessBar` — directly relevant
to the darkness mechanic this session started with), node travel/reveal
(`ForcePartyToNode`/`ReenterNode`/`CustomTravelNewNode`), quest filtering
(`FilterQuests`/`FilterNodes`/`FilterHero`), party stats, stores
(`ShowStore`/`ShowBuffStore`), rewards (`ShowRewards`, `Result`,
`ExecuteResult`), comics, notifications, tutorials.

This is the actual scripting language behind a quest's `cinematics`
dictionary (#4) on the map side. **No Lab track touches this today.**
This is the single biggest "as many areas as possible" opportunity —
and the single biggest single undertaking, since it's effectively the
entire campaign game-feel layer, not one feature.

### 4. Quests / map nodes — `MapQuestDefinition` + `LuaMapQuestDefinitionLoader`

`Ironhide.Legends.Model.Metagame.Map.Quests`(`.Lua`). **The central
authoring object for the whole map/adventure graph.** A quest is: five
`Func<MapQuestStatus, bool>` predicates (`shouldRun`/`isBlocked`/
`autoRevealWhenClose`/`canAbandonCombat`/`canReenter`), an `encounters`
list (room names — #1's namespace), a `cinematics` dict (#3), a
`results` dict (#7), a `logicEvents` dict (#5), reveal distances,
interrupt priority/slots, tags, `init`/`added` callbacks, `maxInstancesInGame`/
`maxInstancesInAdventure`, and a raw `config` table. `LuaMapQuestDefinitionLoader.Init`
boots five sibling systems together in one script context: `Configs`
(a generic global config table, `ConfigContainer`), `LootTables` (#6),
`MapModifiers` (#8), `Items` (#9), and `QuestsCustomFunctions` (an
author-shared Lua helper library, loaded into a `custom` global table)
— none of those four were read past their loader wiring here.

**This is what a real Custom Adventures track needs.**
[extensions.md](extensions.md) already names Custom Adventures as
depending on Encounter Creator and describes it as "quest chains / maps,
presumably" — this finding replaces the "presumably": the map/quest
graph is 100% Lua-defined today, so Custom Adventures is concretely
"author `MapQuestDefinition`s (and the four systems it boots
alongside itself)," not an underspecified new format.

### 5. Map event logic — `MapLogicHelper`

`Ironhide.Legends.Model.Metagame.Map.Logic`. Small (43 lines):
registers a prioritized `AbilityContext` event handler
(`Handler(priority, Action<AbilityContext>)`) — the primitive a quest's
`logicEvents` dict is built from.

### 6. Loot tables — `LootTableLuaLoader`

`Ironhide.Legends.Model.Metagame.Map.Loot`. A small generator DSL —
`item`/`allOf`/`oneOf`/`anyOf`/`itemList` — loaded from
`Balance/LootTables`, referenced by id from quest results (#7) and
item results.

**Read 2026-08-19** (Adventure Creator Phase 7 research): two
TextAssets (`LootTables`, `AdventureMetagameLootTables`). Combat
quests only reference `lowHealing` / `midHealing` / `highHealing`
via `itemList`. `quantity` is a `Func<int>` evaluated at roll time.
Shipped tables write `chanceSlots` / `slot`; the C# `oneOf` parser
only reads `slots` (default 1), so authored weights do not reach
the roller — see adventure-creator.md Phase 7. 7a should call
`GetLootTable` rather than re-parse MoonSharp tables. New loot-table
authoring stays a later slice.

### 7. Rewards / consequences — `ResultLuaHelper`

`Ironhide.Legends.Model.Metagame.Results`. 14 built-in result kinds:
`guild.attribute`, `unit.attribute`, `doDamage`, `doHeal`, `addUnit`,
`applyModifier`, `changeModifier`, `gainXP`, `giveXP`, `giveStar`,
`text`, `item`, `darkness`, `checkInjuries`. This is the DSL behind
every dialog reward node (#10) and every quest's `results` dict.

### 8. Hero map modifiers — `MapModifierLuaParser`

`Ironhide.Legends.Model.Metagame.Common`. Buffs/debuffs applied to
heroes on the map (category/level/icon/visible, plus `AbilityContext`+
`MapHeroModifierInstance` event executions), loaded from
`Balance/MapModifiers`. Includes `CheckChance`, an escalating-probability
helper (chance grows with each failed attempt) used for map events.

### 9. Items — `ItemLuaParser`

`Ironhide.Legends.Model.Metagame.Inventory`. Item definitions
(icon/cost/`autoConsume`/`targetUnit`/`mapUseHandler`/
`mapCanUseOnTarget`/`parameters`), loaded from `Balance/Items`.

### 10. Dialogs — `DialogLuaHelperLoader` / `Dialog` / `DialogNode`

`Ironhide.Legends.Model.Metagame.Dialogs`. Full branching dialog trees:
per-node `text`/`who`/`narrator`/`icon`/`condition`/`enabled`/`onChoose`/
`jumpTo`/`onEnter`/`onAfter`/`anim`, `inheritFrom` (node reuse), plus
four built-in "Custom" node subtypes — `diceChallenge` (wired to #11),
`rewards` (wired to #7), and `item`/`loot` requirement gates (checked
against live inventory/guild-loot state). Loaded from
`Balance/DialogDefinitions`; also invocable inline from quest scripts
via the same `dialogs` global (`LuaMapQuestDefinitionLoader.Init`
registers `DialogLuaHelperLoader.Helper` too, so a quest script can
build a dialog on the fly, not just load one from its own folder).

### 11. Dice challenges — `ChallengeLuaHelper` / `RandomChallenge`

`Ironhide.Legends.Model.Metagame.Dialogs.Challenges`. Small (39 lines):
weighted random-outcome tables, referenced from a dialog's
`diceChallenge` custom node (#10).

### 12. Abilities — `AbilityParser` / `AbilitiesLuaHelper` — already shipped, different shape

`Ironhide.Legends.Model.Game.Units.Abilities`(`.LuaParser`). Inline KV
`Action` field, not a named-file system (see infrastructure note
above — this is the one surface that doesn't share the override/add
plumbing gap). [Ability Lab's Lua card](../completed/ability-lab-overhaul.md)
Phase 7 (shipped 0.12.34) is the existing, correct authoring answer;
nothing new needed here structurally. Its own scoping note is a useful
precedent for every other row: its viewer table explicitly **fences
`encounterHelper`/cinematic globals out** of the ability card's preview
environment, because Ability Lab's Sandbox/mannequin viewer has no live
encounter/cinematic context to run them against — every area above
that gets a Lab authoring surface will need to make the same call for
its own preview environment (Setup vs. Play vs. Sandbox), not inherit
this one.

---

## Suggested ownership (a proposal, not phases)

| Area | Where it belongs |
|---|---|
| #1 Encounters, #2 fight-cinematic half | Encounter Creator — already [Phase 27](../started/encounter-creator.md#phase-27--custom-encounter-scripting-lua) |
| #3 Map cinematics, #4 Quests, #5 Map logic, #6 Loot, #7 Results, #8 Map modifiers, #9 Items, #10 Dialogs, #11 Dice challenges | **Started 2026-08-18:** [adventure-creator.md](../started/adventure-creator.md) — assignment-layer research through Phase 1i is done (field catalog + Lua skeleton in 1i). **Phase 7 raised 2026-08-19** (custom / Lab-authored quests): **direction locked same day** to this doc's long-term C# port-on-touch rule (no new Lua files, no embedded-Lua field); **research pass done same day** (quest/loot Lua + C# loaders); schema not designed. Recommended first slice ports `WolfRoad` onto a C# quest API and lets Lab combat quests share it. Dialog/event/store/loot-table slices stay later 7b+ (each ports its vanilla Lua when that kind is the feature). Whether loot/items/results become a standalone editor before more quest kinds exist is still an open sequencing question. |
| #12 Abilities | Already done — Ability Lab Lua card. |

Nothing here is scheduled. Turning any row into an actual phase should
start the same way Phase 27 did: read the owning class fully (most
rows above only cite method names, not full bodies), then write a
Phase 2-style design gate before code, per this repo's established
pattern.

## Long-term direction: port vanilla Lua to C#, on-touch, not upfront

**Decided 2026-08-18**, prompted by the tavern/recruit design in
[adventure-creator.md](../started/adventure-creator.md) Phase 6 hitting
this exact question. The game is abandoned by its developers — its
Lua content is frozen, never patched again. That removes the one real
cost of porting Lua to C# (a ported copy silently drifting out of sync
with a future vanilla update, since there is no future vanilla update).
What's left is only upside: compile-time-checked data instead of
regex/bracket-matching text splices, direct C# calls instead of
reverse-engineering Lua-side mechanisms (e.g. `IGuildManager.AddLoot`
instead of `RequiredLootChallenge`), and no ceiling on how deep a
Lab-authored system can integrate with vanilla's own content.

**Scope rule: port a system when we're about to build real extension
work on top of it, not as a standalone rewrite initiative.** Twelve
Lua surfaces are cataloged above; porting all of them upfront would be
a multi-month content rewrite with no corresponding feature work to
justify it yet. Each row above gets ported (fully, hardcoded vanilla
content included, not just override hooks) the same day a real phase
needs to build past what `CharacterAPI.ResolvingScript`'s
override-only model can reach.

**First instance:** adventure-creator.md Phase 6's tavern/recruit
system — supersedes the Phase 6b text-splice approach (shipped, works,
but override-only and per-anchor-fragile). The port transcribes
`TavernNew`/`SilveroakTavern`/`WastelandTavern`'s hardcoded hero lists
(17 heroes total) plus the structurally different `SecondWind`, all
the way to real `DialogNode` object graphs built directly in C#, with
Lab-registered recruits merged into the exact same C# data shape —
one unified recruit system, vanilla and custom heroes alike, instead
of two side-by-side mechanisms.

**Second instance (decided 2026-08-19):** [adventure-creator.md](../started/adventure-creator.md)
Phase 7 — custom / Lab-authored quests. Same rule: a C# construction
API for `MapQuestDefinition` (the type is already C# with
`Func`/`Action` fields; Lua only fills them today), port the vanilla
quests that phase needs onto it, use the C# object instead of the
Lua file. First transcription is `WolfRoad`; other quest kinds wait
until a later slice actually needs them. Phase 1b's "enumerable JSON
+ embedded Lua" conclusion is superseded for this area.

Same discipline as every other change in this repo applies per-port:
verify against the real decompiled/extracted source, build + test,
confirm in-game before marking a ported system done — transcription
error is a real risk independent of the frozen-assets argument (this
session already hit two real bugs in far smaller Lua-adjacent work:
a roster/archetype-id mismatch, a `Resources.Load` access-pattern bug).

**Third instance (decided 2026-08-19, v1 code complete 2026-08-21):**
encounter cinematics — #2 (`CinematicHelper`) above, the primitives
behind vanilla's `OnStart`/`OnEnd`/`OnLose`/`OnEndTurn` hooks. The
compiler this phase built is exactly the confirmation this rule
predicted: it transcribes `CinematicHelper`'s own primitives
(`MoveCinematicUnitF`, `Sleep`, `ShowComment`, `SetCurtain`, …) into a
real vanilla `Cinematic` object at runtime — no MoonSharp, no second
Lua file, no embedded-Lua field. Raised in
[encounter-creator.md](../started/encounter-creator.md) Phase 27
originally as a raw-Lua-text authoring surface (Ability Lab's Lua-card
precedent); superseded by a **snapshot-based, C#-native** authoring
model instead — author a sequence of actions (a hero walks two hexes,
stands still and plays a talk animation, …), chaining into a snapshot.
Answers Phase 27's own still-open "Authoring UX" question (raw Lua
field vs. a constrained subset) in favor of the constrained,
structured side, consistent with this section's whole rule: transcribe
vanilla's primitives into a real C# shape, don't embed a second
scripting language. **Locked 2026-08-21:** those actions are
**self-relative `OffsetCoord` deltas** off each actor's own current
hex, not vanilla's `posId`-marker model — every real `MoveCinematicUnit`/
`MoveTeamToTarget` call in the two Official Pack fight scripts on disk
targets a fixed, baked `Transform`, which cannot work for a trigger
firing mid-fight against an unpredictable party position. Full
research lock (actor-id resolution, `sequence`/`parallel` tree,
`face` vs. `move`, `comment`, the `CinematicManagerComponent` vs.
`ScreenHUD/Curtain` click-lock, and Krum/Stormcloud's ability-queued
`QueueCinematic` mid-fight pattern as a later, non-v1 fourth caller)
lives in
[encounter-creator.md](../started/encounter-creator.md#relative-snapshots-locked-2026-08-21).
**Trigger-activated cinematics required 2026-08-21:** the same
player/runtime must also hook Phase 16b's existing trigger fire
moment, so triggers activate cinematics — not a later add-on and not a
second detection path (same site Phase 26 uses for music).

Raised specifically as a step toward
[shared-encounter-runtime-api.md](shared-encounter-runtime-api.md):
today, whether a fight can safely defer hero spawning until after
`Stage.CreateBoard` depends on which code path loaded it (Sandbox:
always safe; a locked vanilla room: only if its own Lua `OnStart`
cinematic doesn't reference a hero by id, unverifiable per-room without
reading each room's script; a Lab-authored quest: always safe today,
only because it has no cinematic concept at all yet). A Lab-native
cinematic system makes that question a property of the authored
content instead of the loading path — "does this encounter define an
opening sequence" — the same rule regardless of which of the three
contexts is running it. See that doc's Phase 4 for the full analysis.

## Not researched here

- Full method bodies of `CinematicHelper` (159 methods) and
  `CinematicMapHelper` (127 methods) — only names were enumerated;
  characterizing which are Lab-safe to expose (vs. assume live
  campaign/fight state) is real work for whichever phase picks this up.
- `Balance/Configs` and `Balance/QuestsCustomFunctions` content — only
  their loader wiring was read, not what they actually configure.
- Whether an additive (not override-only) `ResolvingScript`-style hook
  is feasible to build, and for which loading shape first — flagged as
  the one concrete infrastructure gap above, not designed. **Advanced
  2026-08-18 for one concrete case**: [adventure-creator.md](../started/adventure-creator.md)
  Phase 6 researches vanilla's tavern/recruit-hero system (part of this
  survey's own area #3, `CinematicMapHelper.AddHero`/`ShowTeamManage`)
  and finds the old mod's full-file Lua override is real but
  non-composable across mods (first-match-wins); proposes a targeted
  text-splice registration as a composable alternative. Still not
  designed/built — the general question for other named-file areas
  stays open.
- The original mod's per-mod `Lua/` override folder convention's exact
  interaction with today's `ModAPI.Files.TryFindFile` resolution order
  when multiple mods provide the same script name.

## Related docs

- [extensions.md](extensions.md) — where "custom scripting" tracks are listed; both scripting rows there now point here.
- [encounter-creator.md](../started/encounter-creator.md) Phase 27 — the one area already scoped.
- [encounter-fidelity-gaps.md](encounter-fidelity-gaps.md) — the doc this one is modeled on.
- [ability-lab-overhaul.md](../completed/ability-lab-overhaul.md) Phase 7 — the one area already shipped.
- `docs/capabilities-and-gaps.md` — documents `CharacterAPI.ResolvingScript`'s existing override-by-name coverage.
