# fighttesterempty's stale Paralax foreground layer showed during Adventure Play

Area: `EncounterForeground.Hide` (shared, `fighttesterempty`'s baked-in
Paralax leaves/vines layer).
Status: resolved

As of 2026-08-19: a Lab-Encounter-substituted Adventure Play fight
showed a foreground element (Paralax leaves/vines) baked into the
`fighttesterempty` template that should not have been visible. Root
cause: `EncounterForeground.Hide()` -- the method Setup/Sandbox already
call to hide this stale layer, since their unclamped embed camera puts
it in the wrong place -- was gated on `EmbeddedFightHost.IsActive`
alone, which is never true for Adventure Play (a real vanilla combat
load, not an `EmbeddedFightHost` request).

Suggested fix: widen the gate to also fire when `AdventurePlay.IsActive`,
and call it from the Adventure-quest substitution's own terrain-application
step.

Resolved: 2026-08-19

Resolution: `EncounterForeground.Hide()`'s guard widened to
`!EmbeddedFightHost.IsActive && !AdventurePlay.IsActive`; called from
`ApplyTerrainAfterBoardExistsPatch` alongside the board/tiles/props
application. Confirmed in-game (LokrLab 0.12.180): foreground no longer
shows.
