# Lab-authored quest's substituted Lab Encounter loaded with combatants only -- no board sizing, tilemap, or props

Area: `AdventureQuestEncounterOverridePatch` (Adventure Creator Phase 7b,
Lab-authored quests referencing a Lab Encounter project directly).
Status: resolved

As of 2026-08-19: a Lab-Encounter-substituted quest fight loaded with
only its combatants placed -- no authored board sizing, terrain tiles,
or props, and unwalkable hexes (nothing could be clicked to move or
act). Root cause: `EncounterCampaignSubstitution` (this quest's
combatant/decoration spawn path) deliberately runs before
`Stage.instance.CreateBoard` exists, using raw world positions instead
of hex/board lookups -- so it never called
`EncounterEdit.ApplyAuthoredBoard`/`EncounterTiles.ApplyAuthoredTiles`/
`EncounterProps.Apply`, all of which require a live `stage.board`.
Sandbox's own, independently-implemented spawn path
(`EncounterRoster.Spawn`) already calls all three, later in the
lifecycle, once its own board exists.

A first attempt called these three from a `LevelManager.CreateLevelFromFile`
postfix -- board exists there, so props/walkability got applied, but
props were the only one visible in-game; tilemap and hex-click
interaction still failed, because that hook runs far earlier than
Sandbox's own application point (before camera setup,
`EncounterManager.LoadEncounterLogic`, `SetUnitsObstacleStatus`, and
the whole `StartEncounterFight` coroutine).

Suggested fix: apply board/terrain/props at the exact same hook Sandbox
uses -- `EmbeddedFightStartFightSpawnPatch`, a priority-600 prefix on
`Stage.StartFight`.

Resolved: 2026-08-19

Resolution: `ApplyTerrainAfterBoardExistsPatch`, a priority-600 prefix
on `Stage.StartFight` (matching Sandbox's own hook exactly), applies
`ApplyAuthoredBoard`/`ApplyAuthoredTiles`/`EncounterProps.Apply` there
instead. Confirmed in-game (LokrLab 0.12.176) that props render
correctly at this timing; the tilemap and hex-click gaps that remained
even after this fix are tracked separately -- see
[`lab-test-arena-tilemaphack-deactivates-tilemap.md`](lab-test-arena-tilemaphack-deactivates-tilemap.md)
and [`lab-embed-cinematic-curtain-blocks-all-clicks.md`](lab-embed-cinematic-curtain-blocks-all-clicks.md).
