# Deferring Lab-authored-quest hero/enemy spawn to `Stage.StartFight` crashed `Stage.Update` forever (infinite loading screen)

Area: `AdventureQuestEncounterOverridePatch` (LokrLab), `InitiativeBar` (vanilla).
Status: resolved

As of 2026-08-19 (LokrLab 0.12.187): `shared-encounter-runtime-api.md`
Phase 4 deferred `EncounterCampaignSubstitution.PlaceHeroes`/
`SpawnEnemiesAndDecorations` from `EncounterDefinition.InitializeEncounter`
into the same `Stage.StartFight` prefix that already applied
board/terrain/props, matching Sandbox's own spawn timing. User retest:
"Something broke. Errors in logs and infinite loading screen. This
happened when going into the test adventure play mode, going to the
combat node."

`LogOutput.log` showed `Stage.Update` NRE-ing every frame, forever.
Traced from the log's own line ordering (not guessed): several lines
before the repeating block, one exception with a full stack trace:

```
InitiativeBar.HighlightActiveUnit ()
InitiativeBar.FightStartedEventHandler (FightStartedEvent theEvent)
Events+<>c__DisplayClass7_0`1[T].<AddListener>b__0 (GameEvent e)
Events.Raise (GameEvent e)
LokrPatch.Patches.FightStartedActiveUnitPatch+StartFightPatch.Prefix (Stage __instance)
Stage.StartFight ()
StageControllerComponent.StartFight ()
LevelManager+<StartEncounterFight>d__37.MoveNext ()
```

Cross-referenced against the decompiled source
(`InitiativeBar.cs`): `HighlightActiveUnit` dereferences
`initiativePositions[0].portrait.HighlightActiveUnitPortrait()` with no
null check on `.portrait`. Under Phase 4's timing, a hero/enemy spawned
from inside the same `Stage.StartFight` call doesn't have a ready
portrait yet when `FightStartedEvent` fires synchronously moments
later, in that same frame -- unlike the original timing (spawn during
`InitializeEncounter`, at least one full frame earlier), which always
gave Unity time to initialize the unit's view first.

`LokrPatch.Patches.FightStartedActiveUnitPatch`'s own `StartFightPatch.Prefix`
fully replaces vanilla's `Stage.StartFight` body and is deliberately
tolerant of a null `ActiveUnit` -- but `Events.Raise` (vanilla, no
per-listener try/catch, confirmed by reading its call site) still lets
`InitiativeBar.FightStartedEventHandler`'s own NRE propagate up through
the whole multicast, aborting `StartFightPatch.Prefix` before it
reaches its own `__instance.unitController = Object.FindObjectOfType<UnitController>();`
line. `stage.unitController` is left permanently null, which is exactly
what makes vanilla's own unpatched `Stage.Update()` NRE every frame
after (`this.unitController.IsProcessingLogic` on a null reference) --
the fight never advances, reading as an infinite loading screen.

`EncounterCampaignSpawnPatch`'s own retry coroutine
(`SandboxFightControls.EnsureInitiativePortraitsLater`) does not cover
this: it only backfills portraits that were never added at all, not
this one synchronous call inside `FightStartedEvent` itself, which
needs the portrait to already exist *this* frame.

Suggested fix (not attempted): close the same-frame gap itself -- give
newly spawned units at least one real frame before `FightStartedEvent`
fires, e.g. a coroutine yield between spawn and the `StartFight` call,
rather than reverting to early spawn permanently. Not designed here.

**Fix applied for now**: reverted the deferred-spawn design entirely.
`AdventureQuestEncounterOverridePatch` is back to spawning immediately
inside `InitializeEncounter` (`pendingPlacements`/`pendingSpawnedById`
restored), matching `EncounterCampaignOverridePatch`'s timing again.
`ApplyTerrainAfterBoardExistsPatch`'s `[HarmonyPriority]` reverted
600 → back to 600 (was briefly 700 for the deferred-spawn attempt).
Terrain/props/`ResyncHexGridItems`/exploration-arming are still applied
from the `Stage.StartFight` hook (Phase 2's design) -- unaffected by
this bug, since none of that touches `InitiativeBar`. LokrLab 0.12.188,
413/413 xUnit.

See `docs/roadmaps/not-started/shared-encounter-runtime-api.md` Phase 4
for the full writeup and what would need to be true before attempting
deferred spawn again.

Resolved: 2026-08-21

Resolution: confirmed in-game. User: "The fight works now." Entering
the test Adventure quest's combat node no longer produces the infinite
loading screen / `Stage.Update` crash loop.
