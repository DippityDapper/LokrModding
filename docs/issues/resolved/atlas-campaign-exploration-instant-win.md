# Lab encounter with exploration wins instantly after the start cinematic (real campaign / atlas)

Area: `EncounterExplorationFightEndPatch` and
`AdventureExplorationTickPatch`.
Status: resolved

As of 2026-08-24 (LokrLab 0.12.245): a Lab adventure started from an
atlas polaroid (real campaign, not Lab Adventure Play) reached a boss
node whose quest names a Lab Encounter with `exploration: true` and an
OnStart cinematic. The start cinematic played. When it ended, the
fight declared victory immediately, paid map rewards, and (because
the node is `boss`) went to the victory screen then the atlas.

`LogOutput.log` shows the substitution and parking both ran:

- `EncounterCinematicStartFightPatch: gating Stage.StartFight for an armed OnStartCinematic.`
- `EncounterRoster: exploration armed with 1 pocket(s), 2 parked unit(s).`
- then `krlegendsmap_roguelike` → rewards → `krlegendsvictory` → atlas,
  with no pocket-wake line in between.

Root cause: the same "Sandbox-only gate later widened to Adventure
Play" miss as
[`adventure-quest-lab-encounter-exploration-never-starts.md`](adventure-quest-lab-encounter-exploration-never-starts.md)
gap 3, now on a third context. `AdventureQuestEncounterOverridePatch`
substitutes and parks for any live quest that names a Lab Encounter
id -- including a polaroid-started campaign -- but
`EncounterExplorationFightEndPatch` still required
`EmbeddedFightHost.IsActive || AdventurePlay.IsActive`. Vanilla
`Stage.CheckFightEnd` excludes `NOT_IN_INITIATIVE_BAR` from the living
BadSide count, so two parked enemies read as BadSide == 0 the moment
the gated `StartFight` re-enters after the cinematic. Adventure Play
never set that flag on this path (real slot 2, real map/victory
scenes). `AdventureExplorationTickPatch` had the same Play-only gate,
so pockets would not have woken even if the win fence had held.

Resolved: 2026-08-24

Resolution: LokrLab 0.12.246. The fight-end prefix keys only off
`EncounterExploration.HasLivingParkedMembers()` (a vanilla room never
calls `BeginExploration`, so it stays a no-op); the Stage.Update
postfix ticks exploration on any non-Sandbox live fight;
`EncounterMusicFightEndPatch` also resets exploration tracking when a
real fight actually ends. Confirmed in-game same day: the same
polaroid-started boss fight stayed in combat after the start cinematic
(playable HUD, then the follow-up curtain/click pass) instead of
instantly winning.
