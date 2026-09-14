# Lab-authored quest's substituted Lab Encounter ignores exploration/trigger pockets entirely

Area: `EncounterCampaignSubstitution` (Adventure Play's Lab Encounter
substitution) and `EmbeddedFightStagePatch.UpdatePatch` (Sandbox's own
`Stage.Update` replacement, which exploration ticking piggybacks on).
Status: resolved

As of 2026-08-19: a Lab-authored quest whose substituted Encounter
project authors `exploration: true` with trigger-gated pockets still
starts the fight with every enemy already in initiative -- nothing is
parked, nothing waits for a trigger.

Two independent gaps, confirmed by reading the source directly:

1. `EncounterRoster.Spawn` (Sandbox's own combatant spawn) is the only
   caller of `BeginExploration`, gated on
   `file.Exploration && EncounterSandbox.IsArmed`. `EncounterSandbox.IsArmed`
   is a Sandbox-only flag, never true for Adventure Play.
   `EncounterCampaignSubstitution` (Adventure Play's own, separate
   spawn path) has no exploration handling of its own at all -- so no
   unit ever gets parked (`NOT_IN_INITIATIVE_BAR`) in the first place.
2. Even if pockets were correctly parked, nothing would ever wake
   them: `EncounterExploration.Tick(stage)` is only called from
   `EmbeddedFightStagePatch.UpdatePatch`, a *prefix* on `Stage.Update`
   that fully replaces vanilla's own body with a hand-rolled
   reimplementation -- gated on `EmbeddedFightHost.IsActive`, again
   Sandbox-only. Adventure Play runs vanilla's real `Stage.Update`
   unmodified, which never calls `Tick` at all.

Suggested fix: (1) make `EncounterRoster.BeginExploration` reusable
(take the spawned-units map as a parameter instead of reading
`EncounterRoster`'s own private `lastSpawned` field) and call it from
`AdventureQuestEncounterOverridePatch` once combatants are spawned. (2)
Add a narrow *postfix* on `Stage.Update`, gated on
`AdventurePlay.IsActive`, that calls `EncounterExploration.Tick` --
deliberately not a prefix/replacement like Sandbox's own patch, since
Adventure Play's `Stage.Update` needs no workaround and replacing it
would be an unjustified, much larger change. Also reset
`EncounterExploration`'s static tracking on every Adventure Play scene
transition (mirroring `EncounterSandbox.Disarm()`'s own reset), so
stale pocket data from one fight can't leak into the next.

Fix landed same day (LokrLab 0.12.183): `EncounterRoster.BeginExploration`
now takes `Dictionary<string, Unit> spawnedById` explicitly;
`EncounterCampaignSubstitution.SpawnEnemiesAndDecorations` tracks
spawned combatants by id and `AdventureQuestEncounterOverridePatch`
calls `BeginExploration` from its own `Stage.StartFight` hook when
`file.Exploration` is true; a new `AdventureExplorationTickPatch`
postfixes `Stage.Update` to call `EncounterExploration.Tick` when
`AdventurePlay.IsActive`; `AdventurePlay.HandleTransition` now calls
`EncounterExploration.Reset()` on every transition.

**Third gap, found on retest (LokrLab 0.12.183 → 0.12.184):** entering
combat instantly declared victory even with initiative-capable enemies
still alive. Root cause: vanilla `Stage.CheckFightEnd` excludes
`NOT_IN_INITIATIVE_BAR` units from its living-BadSide count -- correct
for a parked unit that hasn't aggroed yet, but it means parking *every*
enemy at spawn (exactly what the fix above now does) makes BadSide read
as zero and declares an immediate win. A patch already existed for
exactly this --
`EncounterExplorationFightEndPatch` (`Stage.CheckFightEnd` prefix,
overrides the false end while `EncounterExploration.HasLivingParkedMembers()`
is true) -- but it was gated on `EmbeddedFightHost.IsActive`, the same
Sandbox-only flag behind the first two gaps, so it never applied to
Adventure Play either. Widened its gate to
`(!EmbeddedFightHost.IsActive && !AdventurePlay.IsActive)`.

Not yet confirmed in-game (LokrLab 0.12.184).

Resolved: 2026-08-22

Resolution: confirmed in-game. User walked a Lab-authored Adventure
quest into a combat node using a test Encounter with an
`exploration: true` pocket and trigger. `LogOutput.log` shows
`EncounterRoster: exploration armed with 1 pocket(s), 2 parked unit(s)`
at fight start (gap 1: parking works) and, later,
`EncounterExploration: pocket 'island' aggroed, 2 unit(s) woken, 0
pocket(s) still tracked` when the trigger fired (gap 2: ticking/waking
works) -- with no instant-win in between (gap 3: the `CheckFightEnd`
override holds). User: "The start cinematic works and exploration
worked." All three gaps confirmed closed in Adventure Play.
