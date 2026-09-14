# WolfRoad opening cinematic left a black screen after skip-fade

Area: `AdventureQuestBuilder` onReach (LokrLab) and
`CinematicOverrideAnimationNullUnitPatch` (LokrPatch).
Status: resolved

As of 2026-08-24 (LokrLab 0.12.229 / LokrPatch 1.0.19): a Lab-authored
adventure started from a modded Owner atlas walked the boss node, loaded
vanilla `combat_wolfRoad` for the C# `WolfRoad` port, and played the
room intro cinematic. Skipping that cinematic faded the skip overlay to
black and never came back -- combat never started. Game still ticked
(`TICK: TimeSinceLastAction` kept growing).

`LogOutput.log` sequence:

```
COMBAT: Loading quest: WolfRoad with encounters: combat_wolfRoad
SKIP2238: RunCinematic - PRE
SKIP2405: SkipCinematic
SKIP2442: SkipCinematic-DoFade
Could not find cinematicEntity with cinematicId: wulf02
Could not find cinematicEntity with cinematicId: wulf04
NullReferenceException: CinematicHelper.PlayInstantAnimation
  ... CinematicItemLuaInstant.Run
  ... Cinematic.run
  ... CinematicManagerComponent.RunCinematicCoroutine
```

No `is locked by` line -- this was a real vanilla room, not a Lab
locked-encounter override. Not the atlas map-rewrite path either
(authored layout applied, `Processing Node boss` ran).

**Root cause (two layers):**

1. **Wolves never spawned.** Phase 7a-ii's C# WolfRoad port reused
   `AdventureQuestBuilder` and deliberately omitted the Lua
   `onReach` write `context.SetObject("variant", RandomItem({"1","2","3","4"}))`
   after a Lua-catalog scan found no reader for a single-room quest.
   That scan never saw `EncounterDefinition.CheckCanSpawn`, which
   matches spawn-row `variant-quest-context` (e.g. `variant=1`) against
   that live context key. Without it, gated cinematic units
   (`wulf02` / `wulf04`) are dropped; the room Lua still looks them up.

2. **Skip-fade never dismissed.** Vanilla `SkipCinematic` fades
   `fadeScreen` to 1, then remaining Instant items run at skip
   time-scale. `PlayInstantAnimation` dereferences the null view with
   no check (same family as the 1.0.12 `OverrideAnimationI` guard).
   The NRE aborts `RunCinematicCoroutine` before `FinishSkip`, so the
   fade stays at full black. `waitingForSkipping` stays true.

**Fix applied** (LokrLab 0.12.230 / LokrPatch 1.0.20):

- `AdventureQuestBuilder` onReach writes `variant` again (same four
  rolls as the Lua), via Unity-free `AdventureQuestOnReachRules`.
- `CinematicOverrideAnimationNullUnitPatch` also no-ops both
  `PlayInstantAnimation` overloads on a null view, and a Finalizer on
  `CinematicItemLuaInstant.Run` swallows a leftover Instant throw so
  `FinishSkip` can still run.

See [adventure-creator.md](../../roadmaps/started/adventure-creator.md)
Phase 7a-ii.

## Unit tests (unresolved-tested)

Moved: 2026-08-24
Tests:
- LokrModding.Tests.Lab.AdventureQuestOnReachRulesTests.RoomVariants_AreTheFourWolfRoadRolls
- LokrModding.Tests.Lab.AdventureQuestOnReachRulesTests.PickRoomVariant_WrapsIntoRange
- LokrModding.Tests.Lab.AdventureQuestOnReachRulesTests.DiffVariantValue_MatchesWolfRoadLua
- LokrModding.Tests.Lab.AdventureQuestOnReachRulesTests.ContextKeys_MatchCheckCanSpawnAndLua

Resolved: 2026-08-24

Resolution: confirmed in-game. Combat started and was playable after
the intro cinematic (skip-fade no longer stuck). Winning that boss-node
WolfRoad fight then returned to the map with rewards instead of ending
the adventure -- separate issue
([`lab-boss-win-returns-to-map.md`](lab-boss-win-returns-to-map.md)).
