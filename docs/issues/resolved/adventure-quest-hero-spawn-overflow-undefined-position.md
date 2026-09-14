# Lab Encounter substitution placed an overflow hero at an undefined position instead of skipping it

Area: `EncounterCampaignSubstitution.PlaceHeroes` (used by both the
vanilla-room-name-claim and Lab-authored-quest substitution paths).
Status: resolved

As of 2026-08-19: a Lab Encounter project supplying fewer hero-spawn
slots than the live party size produced an infinite loading screen.
Root cause, confirmed by reading `EncounterDefinition.InitializeMetaGameUnits`
directly: vanilla's own overflow case (`i >= list.Count`) skips the
hero entirely (`Debug.LogError`, no `InitializeMetaGameUnit` call at
all). `PlaceHeroes` instead called
`InitializeMetaGameUnit(unit, spawnData, setSpawnPos: false)` for the
overflow case -- reading `InitializeMetaGameUnit`'s body directly shows
`Stage.instance.AddUnit(unit)` still runs even with `setSpawnPos: false`,
adding a hero to the board with no valid position at all.

Suggested fix: match vanilla's real behavior exactly -- skip the
overflow hero, do not call `InitializeMetaGameUnit` for it.

Resolved: 2026-08-19

Resolution: `PlaceHeroes` now skips a hero with no available spawn slot
(logging a warning) instead of calling `InitializeMetaGameUnit` with
`setSpawnPos: false`, matching vanilla's overflow behavior exactly.
Confirmed in-game (LokrLab 0.12.173) as part of the same test pass that
led to the tilemap/props fixes below.
