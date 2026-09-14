# Cinematic input curtain stays up in a polaroid-started Lab encounter, swallowing clicks

Area: `CinematicCurtainStartFightPatch`.
Status: resolved

As of 2026-08-24 (LokrLab 0.12.246): after the exploration instant-win
fence was widened, the same polaroid-started boss fight
(`lab_quest_1` → Lab Encounter `test_ageb8x` on `fighttesterempty`)
reached playable HUD (`UIFightNavController` DEFAULT/HUD) but clicks
did nothing. `LogOutput.log` has the OnStart gate and the exploration
arm line, and never prints
`CinematicCurtainStartFightPatch: lowered the cinematic input-blocking curtain`.

Root cause: the same Sandbox/Adventure-Play-only gate as the
exploration fence. `CinematicCurtainStartFightPatch` only lowered
`ScreenHUD/Curtain` when `EmbeddedFightHost.IsActive || AdventurePlay.IsActive`.
A real campaign fight is neither. `fighttesterempty` ships that
curtain active; vanilla rooms lower it with `CinematicHelper.SetCurtain(true)`
(`SetActive(!up)`). A Lab OnStart sequence that has no authored
`curtain` step (or whose skip-fade never reaches one) leaves it up.
Unity's EventSystem then delivers every click to the curtain.

This is the campaign-context recurrence of
[`lab-embed-cinematic-curtain-blocks-all-clicks.md`](lab-embed-cinematic-curtain-blocks-all-clicks.md).

Resolved: 2026-08-24

Resolution: LokrLab 0.12.247. The StartFight postfix lowers a
still-active curtain on the real (not gated) call with no Play/Sandbox
requirement; every compiled cinematic also appends `SetCurtain(true)`
in its trailing restore so a skip-fade still drops it. Confirmed
in-game same day on the same polaroid-started boss fight: clicks
registered after the start cinematic.
