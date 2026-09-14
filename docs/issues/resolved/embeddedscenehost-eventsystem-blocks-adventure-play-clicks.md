# EmbeddedSceneHost promoted the lab's own EventSystem over the fight scene's, breaking Adventure Play's camera/click input

Area: `EmbeddedSceneHost.FitScene` (shared additive-embed scene setup,
used by Sandbox/Setup/Character Lab and Adventure Play alike).
Status: resolved

As of 2026-08-19: after the tilemap fix, camera pan/zoom and every
hex/fight-UI click still did nothing in a Lab-Encounter-substituted
Adventure Play fight; keyboard input (ability hotkeys) kept working.
Diagnostic logging on `Stage.StartFight` confirmed `EventSystem.current`
was `"LabEventSystem"`, not the fight scene's own. Root cause:
`EmbeddedSceneHost.FitScene`'s `DisableExtraCameras` block (default
true on every `EmbeddedSceneRequest`, Adventure Play's included)
disables every `EventSystem` in the newly-loaded scene and
force-enables `"LabEventSystem"` instead. Correct for
Sandbox/Setup/Character Lab, which never route hex or fight-UI
interaction through Unity's EventSystem at all
(`EncounterEdit.TickPointer` hand-polls `Input.mousePosition` directly)
-- which EventSystem was "current" never mattered there. Wrong for
Adventure Play's fight scene, a real, live vanilla combat that does
depend on `EventSystem.current` for click/raycast handling and camera
drag/zoom. Never exercised before since earlier Adventure Play testing
(Phases 4-5) only needed map-node Canvas clicks, which route through
any active EventSystem generically; hex/world-space interaction does
not.

Suggested fix: for Adventure Play's own fight scene specifically (not
its map scene, and not any Sandbox/Setup/Character Lab embed), leave
the fight scene's own EventSystem enabled instead of disabling it, and
disable the lab's own EventSystem instead of promoting it. Must also
restore the lab's own EventSystem when the embed ends, or the lab's
own dock chrome goes unresponsive afterward.

Resolved: 2026-08-19

Resolution: `FitScene` gained a `keepSceneEventSystem` branch, gated on
`AdventurePlay.IsActive` and the loaded scene's name containing
"fight" -- leaves that scene's own EventSystem enabled and calls a new
`DisableLabEventSystem` instead of `EnableLabEventSystem`. `Stop()`
unconditionally calls `EnableLabEventSystem()` on unload to restore the
lab's own input handling regardless of embed type. Confirmed in-game
(LokrLab 0.12.180): raycasts reach the fight scene correctly (verified
via the same diagnostic logging); the remaining "clicks still do
nothing" symptom traced to a separate cause -- see
[`lab-embed-cinematic-curtain-blocks-all-clicks.md`](lab-embed-cinematic-curtain-blocks-all-clicks.md).
