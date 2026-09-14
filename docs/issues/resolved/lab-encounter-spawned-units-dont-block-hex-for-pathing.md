# Units spawned via a Lab Encounter don't block their own hex for pathing until moved once

Area: `EncounterCampaignSubstitution.ResyncHexGridItems` (Adventure
Play's Lab Encounter substitution) and `EncounterRoster.Spawn`
(Sandbox's own live-fight combatant spawn) -- same root cause, both
paths.
Status: resolved

As of 2026-08-19, reported after the click/curtain fixes were confirmed
working: hexes with a unit standing on them don't register as occupied
for pathing -- another unit can walk straight through as if nothing
were there. Targeting for abilities works fine (that only needs a
correct `HexGridItem`, already fixed separately). Moving the affected
unit once resolves it for that unit.

Root cause, confirmed by reading `DynamicGridObstacle2D.UpdateUnitObstacleStatus`
directly: it sets `isPassable`/blocking state on `Stage.instance.board.PointToHexItem(unit.position)`
-- the exact same `HexGridItem.data.isPassable` flag
`EncounterEdit.ApplyAuthoredBoard` -&gt; `ApplyWalkability` -&gt;
`StampOccupiedWalkable` writes. `StampOccupiedWalkable` unconditionally
stamps every authored/occupied hex `isPassable = true, hasObstacle =
false` -- correct for Setup's own frozen, non-interactive preview (a
unit standing on a cell should not render as an error), wrong for a
live fight. Real vanilla combat handles blocking itself, once, via
`LevelManager.SetUnitsObstacleStatus` -- which real combat never
combines with `ApplyAuthoredBoard` at all, so it never hits this. Both
Lab spawn paths call `ApplyAuthoredBoard` (via `StampOccupiedWalkable`)
either before or interleaved with unit spawning, and nothing
afterward re-establishes the blocking `DynamicGridObstacle2D` would
otherwise have set.

Suggested fix: after spawning each unit (or after `ResyncHexGridItems`
for the Adventure Play path), call
`DynamicGridObstacle2D.Instance.UpdateUnitObstacleStatus(unit, false)`
directly, mirroring vanilla's own `SetUnitsObstacleStatus`. Skip this
for Setup's own frozen preview (`EncounterEdit.IsArmed`), where nothing
moves and the existing "occupied hexes render walkable" behavior is
correct UX.

Resolved: 2026-08-19

Resolution: fix landed in `EncounterCampaignSubstitution.ResyncHexGridItems`
and `EncounterRoster.Spawn`'s combatant-spawn loop (gated on
`!EncounterEdit.IsArmed` in the latter), both calling
`DynamicGridObstacle2D.UpdateUnitObstacleStatus(unit, false)` directly
after spawn. Confirmed in-game (LokrLab 0.12.182): "pathing fixed."
