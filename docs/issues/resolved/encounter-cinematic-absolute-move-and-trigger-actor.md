# Lab cinematics cannot author absolute moves or the unit that started the fight

Area: `EncounterCinematic.CompileMove`, `EncounterCinematicActors`
(LokrLab)
Status: resolved

As of 2026-08-24: Phase 27 locked every `move` step to a self-relative
`OffsetCoord` delta (`CompileMove` → `EncounterCinematicActors.RelativeWorld`).
There is no absolute hex target. There is also no actor id for "the
unit that walked onto the trigger / entered aggro" — only
`hero:N` / `cinematic:<id>` / `combatant:<rowId>`. No Setup tool
previews movement paths.

Feature request, not a regression. Tracked as
[encounter-creator.md](../../roadmaps/started/encounter-creator.md)
Phase 29: optional absolute `move` targets, a `trigger` / aggro
actor, and a Setup path preview. Keep relative moves as the default;
do not replace them.

Resolved: 2026-08-26

Resolution: LokrLab 0.12.260 (schema v26) added optional absolute
`move` targets, the `trigger` actor (pocket wake), and Setup path
preview. 0.12.261 skipped the walk when the actor already stands on
the dest (vanilla `MoveCinematicUnitF` would snap an occupied hex to
a neighbor), added `nontrigger:N` so a parallel block can send the
unknown starter one way and the other three party members another
without double-booking, and replaced the Actor text field with
kind+value dropdowns. Confirmed in-game: a unit that lands on the
cinematic dest hex stays there; a parallel `trigger` + `nontrigger:1-3`
block moves the starter and the other heroes to their own dests.

## Unit tests

2026-08-26, LokrLab 0.12.261.

- `EncounterCinematicMoveRulesTests` — `DestIsCurrent`;
  `TryMapNonTrigger` skips the trigger index; `nontrigger` preview
  matches `trigger`; Split/Join actor kinds; ValueChoices combatant /
  cinematic lists.
- Prior 0.12.260 coverage: relative/absolute preview, `trigger`
  dest-only, CollectMoves, ApplyAbsolute / ApplyRelative,
  `CinematicsRoundTrip_KeepsAbsoluteMoveTarget`, `TryStarterHex_*`.
