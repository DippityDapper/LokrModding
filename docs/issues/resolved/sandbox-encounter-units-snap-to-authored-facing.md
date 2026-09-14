# Sandbox encounter: units snap back to authored facing after each action

Area: LokrLab Encounter Sandbox (`EmbeddedFightHost.FinishFightControls`,
`EncounterRoster.ApplyAuthoredFacing`)
Status: resolved

As of 2026-08-17: in an Encounter Sandbox fight (including an imported
vanilla room), a unit that turns to face a target during move/attack
snaps back to its authored `Flipped` facing as soon as the action
finishes. Vanilla combat keeps the live facing.

`ApplyAuthoredFacing` exists to undo vanilla `StartFight` LookAt once.
[`encounter.combatant.Flipped`](../../../LokrLab/Sidecars/encounter-hover.md)
says Sandbox re-applies after StartFight. The same helper also runs from
`EmbeddedFightHost.OnFightStartTurn` → `FinishFightControls`, and
`FightStartTurn` fires after each unit's `StartUserInteraction`, so
every turn start writes authored `Flipped` onto every spawned combatant.

Suggested fix: keep `EncounterRoster.ApplyAuthoredFacing` on
`FightStartedEvent` only. `OnFightStartTurn` still needs
`SandboxFightControls.Finish` (HUD / take-over-AI); drop the facing
stomp from that path.

Do not mark resolved until a running Encounter Sandbox fight shows a
unit keeping the facing it turned to after an action, instead of
snapping back to the inspector Flipped value.

## Attempted fix (LokrLab 0.12.115) — awaiting in-game confirm

Tried 2026-08-17. Do not mark resolved until confirmed in a running
Encounter Sandbox fight.

`FinishFightControls` still runs on `FightStartTurn` for HUD /
take-over-AI. `EncounterRoster.ApplyAuthoredFacing` now runs only from
`OnFightStarted`, after that HUD restore, so StartFight LookAt is still
undone once.

In-game verify: Encounter Sandbox (imported vanilla room or authored
project). Confirm spawn facing still matches inspector Flipped. Move or
attack so a unit turns toward a target; after the action it must keep
that facing, not snap back. Repeat for an enemy AI turn. Setup preview
facing is unchanged.

Resolved: 2026-08-17

Resolution: Confirmed in a running Encounter Sandbox fight. Units keep
the facing they turned to after an action instead of snapping back to
authored Flipped.
