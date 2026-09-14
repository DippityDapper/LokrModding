# Substituted Lab Encounter units held a stale HexGridItem after an authored board resize

Area: `EncounterCampaignSubstitution` / `AdventureQuestEncounterOverridePatch`
(Adventure Creator Phase 7b).
Status: resolved

As of 2026-08-19, with an Encounter project whose authored walkable
hexes deliberately grow the live board to the 64x64 cap
(`EncounterGrowRules`): the fight loaded, but camera/hex interaction
was unreliable in ways not explained by the tilemap or curtain issues
alone. Root cause: `SandboxRoster.SpawnAt` (Sandbox's own combatant
spawn) always assigns `Unit.HexGridItem = hex` directly at construction
time, against an already-final board -- it never depends on anything
else for that association. This substitution path spawns combatants
far earlier (inside `EncounterDefinition.InitializeEncounter`, vanilla's
own hero-onboarding API, which only runs before `Stage.CreateBoard`
exists at all) and relied entirely on vanilla's own
`LevelManager.SetUnitsObstacleStatus` to backfill `HexGridItem` via
`Stage.instance.board.PointToHexItem(unit.position)` afterward -- a
substitute that only works as long as no board resize happens in
between. When `ApplyAuthoredBoard` (see
[`adventure-quest-lab-encounter-board-terrain-props-missing.md`](adventure-quest-lab-encounter-board-terrain-props-missing.md))
resizes the board, `Stage.CreateBoard` allocates an entirely new
`HexBoard`; every already-backfilled `HexGridItem` is left pointing at
the discarded one.

Suggested fix: after `ApplyAuthoredBoard` runs, directly reassign
`HexGridItem` for every substituted unit from its authored col/row
against the final board -- the same direct assignment Sandbox has
always had.

Resolved: 2026-08-19

Resolution: `EncounterCampaignSubstitution.ResyncHexGridItems`, called
right after `ApplyAuthoredBoard` in `ApplyTerrainAfterBoardExistsPatch`,
reassigns `HexGridItem`/`position` for each placed unit from the final
board. Confirmed in-game (LokrLab 0.12.181, verified together with the
tilemap and curtain fixes).
