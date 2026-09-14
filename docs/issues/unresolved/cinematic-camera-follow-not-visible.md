# Cinematic camera doesn't visibly pan/follow in Lab-embedded fights

Area: LokrLab Encounter cinematics (`EncounterCinematic.CompileCamera`,
`EncounterCinematic.TickCameraFollow`, `EmbeddedFightCameraPatches`,
`EmbeddedFightKeepTargetsOnCameraPatch`)
Status: unresolved (fix attempted 2026-08-21, awaiting in-game confirm)

As of 2026-08-21 (Phase 27 v1): confirmed in-game via the test encounter's
`onStartCinematic`. A `camera` step ran inside the authored sequence (the
overall cinematic completed normally -- `startFight` fired, the fight
began), but the camera never visibly moved to frame the hero, and the
player could still freely pan/zoom the camera during the cinematic. No
warnings or errors were logged for either symptom.

## Root cause 1 (confirmed 2026-08-21): player pan/zoom never checked cinematic state

The player-drag-pan/scroll-wheel-zoom the user could still perform during
a cinematic is not vanilla's `CameraBaseMousePan` at all in a Lab-embedded
fight: `EmbeddedFightCameraPatches` fully replaces its `LateUpdate` with a
Harmony prefix (`return false` unconditionally whenever
`EmbeddedFightHost.IsActive`) that reads `Input.mousePosition`/
`Input.GetMouseButton` directly and writes `cameraBase.transform.position`
itself. That replacement never checked
`CinematicManagerComponent.isCinematicRunning`, so it kept honoring drag
and wheel input throughout every cinematic regardless of the curtain or
`CameraAdjust` state. (An earlier attempted fix -- gating
`CinematicCurtainStartFightPatch`'s Postfix so the curtain doesn't lower
prematurely -- was necessary for input-blocking clicks, but curtain
raycast-blocking was never going to stop this component, since it reads
raw `Input` state, not UI events.)

**Fix**: `EmbeddedFightCameraPatches.Prefix` now returns `false` (does
nothing) outright whenever `MonoSingleton<CinematicManagerComponent>
.Instance.isCinematicRunning` is true, blocking drag and wheel zoom for
the cinematic's whole duration.

## Root cause 2 (confirmed 2026-08-21): follow relied on an already-disabled vanilla path

`CompileCamera` originally called vanilla's `CinematicHelper
.CameraFollowGroup(group)`, which drives `CinematicCamera.LateUpdate`
through `CameraBase.KeepTargetsOnCamera`. That exact method is already
Harmony-prefixed off by `EmbeddedFightKeepTargetsOnCameraPatch` whenever
`EncounterCamera.SuppressFightAutofocus` is true -- which is simply
`EncounterSandbox.IsArmed`, true for every Sandbox test run. That patch
exists deliberately (see
`docs/issues/resolved/sandbox-encounter-camera-autofocus-wrong.md`):
vanilla's own autofocus math is fullscreen-`CameraWindow`-based and lands
in the wrong place inside the Lab embed hole, so a cinematic's follow
request was being silently swallowed by the same guard that (correctly)
blocks vanilla's regular per-turn autofocus.

**Fix**: `CompileCamera` no longer calls `CameraFollowGroup` at all. It
sets a static follow target (a `UnitGroup` or single actor id) that a new
`EncounterCinematic.TickCameraFollow`, called every frame from `Tick`,
drives directly: it averages the followed group's live `unitView` world
positions (or one actor's position), lerps `CameraBase.transform.position`
(and the hole camera's transform) toward it, and reuses
`EncounterCamera.ClampPlayPosition` for authored-bounds clamping -- the
same hole-aware `ScreenToWorldPoint`/hole-camera approach
`EmbeddedFightCameraPatches` already uses for drag pan, not vanilla's
known-wrong fullscreen math. The follow target clears in the same
trailing-restore delegate that already resets `CameraAdjust` at the end of
every cinematic.

## What's needed to confirm

An in-game Sandbox run of the test encounter's `OnStartCinematic`/trigger
cinematic: the camera should visibly ease toward the `GoodSide` group when
the `camera` step runs, and drag/scroll-wheel input should have no effect
for the cinematic's duration. LokrLab 0.12.199; 433/433 xUnit passing.

Do not mark resolved until both are confirmed in-game.
