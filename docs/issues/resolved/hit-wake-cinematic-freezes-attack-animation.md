# Hit-wake pocket cinematic freezes the attack animation and soft-locks combat

Area: `EncounterCinematic.PlayForPocket`, `EncounterExploration.WakeIfParked` (LokrLab)
Status: resolved

As of 2026-08-26: hitting a parked enemy correctly wakes the pocket
and starts the pocket's music and cinematic (Phase 28). When that
pocket has a cinematic, the character animation for the cinematic
freezes and combat soft-locks. The same hit with no cinematic is
fine.

`WakeIfParked` runs from a `Unit.DoHit` / `DoDamage` postfix, inside
the attacker's still-running attack. `PlayForPocket` then started the
cinematic immediately. Trigger-hex cinematics already deferred on
`Unit.IsStuffHappening`; hit-wake did not.

Resolved: 2026-08-26

Resolution: LokrLab 0.12.259. `PlayForPocket` defers when `BoardBusy`
(any `IsStuffHappening` or `isCinematicRunning`). `Tick` plays the
queued sequence once idle. Confirmed in-game: hitting a parked enemy
in a pocket with a cinematic plays the cinematic without freezing,
and combat stays controllable afterward.
