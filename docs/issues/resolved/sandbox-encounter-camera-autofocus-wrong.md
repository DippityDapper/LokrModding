# Sandbox encounter: fight-camera autofocus lands in the wrong place

Area: LokrLab Encounter Sandbox (`GameplayCamera`, `CameraBase.KeepTargetsOnCamera`,
`EncounterCamera`, `EmbeddedFightGameplayCameraPatch`)
Status: resolved

As of 2026-08-17: in an Encounter Sandbox fight, vanilla combat camera
autofocus still runs (active unit, skill target, projectile, hex
select). Most of those pans miss or jump to the wrong position. The
hole camera is cropped and `CameraWindow` / `WorldToViewportPoint` math
is still fullscreen-fight. Manual drag and wheel zoom are fine.

This is not authored Play `camera` bounds (those still clamp). Character
/ Ability 1v1 Sandbox is a separate, smaller board.

Suggested fix (temporary): turn autofocus off for Encounter Sandbox
until hole-space targeting is rewritten. Leave drag / wheel zoom and
authored-bounds clamp on. Do not patch campaign fights.

Do not mark this issue resolved when the disable is confirmed. That is
only the hold. Resolve later when autofocus pans to the right place
inside the hole.

## Attempted hold (LokrLab 0.12.116) — awaiting in-game confirm

Tried 2026-08-17. `EncounterCamera.SuppressFightAutofocus` is true while
`EncounterSandbox` is armed. That skips `GameplayCamera.LateUpdate`,
`CameraBase.KeepTargetsOnCamera`, and `CameraBase.ZoomOnAction`, and
leaves `CameraAdjust` off in `ApplyPlay` / `UnlockCamera`.

In-game verify: Encounter Sandbox. Start a fight, take turns, cast, and
click hexes. The camera must stay where the player left it (plus
authored-bounds clamp). Drag and wheel zoom must still work. Campaign
fights and Character 1v1 Sandbox are unchanged.

Resolved: 2026-08-17

Resolution: Confirmed in a running Encounter Sandbox fight. Autofocus
stays off; the camera stays where the player left it. Drag, wheel zoom,
and authored-bounds clamp still work. Hole-space autofocus is later
work, not this issue.
