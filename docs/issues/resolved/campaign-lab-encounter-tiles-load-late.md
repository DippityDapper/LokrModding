# Campaign Lab encounter: custom floor tiles appear 2–3 seconds into the start cinematic

Area: `EncounterTiles.ApplyAuthoredTiles`, `AdventureQuestEncounterOverridePatch`,
`EncounterEnvironment.Apply` (LokrLab)
Status: resolved

As of 2026-08-24: a polaroid-started Lab adventure whose encounter uses
an authored tilemap shows empty/template floor for the first 2–3
seconds of the opening cinematic, then the custom tiles pop in.
Reproduced on the test atlas / adventure / encounter. Setup and
Sandbox are not reported.

**Not the sprite-patch gate** (LokrLab 0.12.254): widening
`EncounterHexaTileSpritePatch` to `AuthoredFloorLive` did not change
the delay. Confirmed still broken in-game 2026-08-25 on 0.12.254.

**Root cause**: vanilla `LevelManager.StartEncounterFight` plays the
template's `GetCinematic("OnStart")` *before* `Stage.StartFight`. Lab
tiles were applied from a StartFight prefix, so `fighttesterempty`'s
floor was on screen for that whole intro. Setup/Sandbox set
`runCinematics = false` and never run that cinematic. Log from the
0.12.254 repro: `RunCinematic - PRE` (skip/OnStart) at scene load,
then `gating Stage.StartFight` only after that cinematic finishes.

Resolved: 2026-08-25

Resolution: LokrLab 0.12.255. Board/tiles/props stamp from a
`Stage.CreateBoard` postfix (after `InitializeEncounter` has set
`pendingTerrainFile`, before `StartEncounterFight`). Nested
`CreateBoard` from a board resize is skipped with a reentrancy guard.
StartFight still resyncs hex items and starts exploration. Confirmed
in-game same day: authored floor loads with the encounter from the
first cinematic frame.
