# Adventure Play trigger cinematic left the ability bar permanently hidden

Area: `EncounterCinematic` (LokrLab), `PowerBarsVisibility` (vanilla).
Status: resolved

As of 2026-08-22 (LokrLab 0.12.210): the user walked a Lab-authored
Adventure quest's combat node into a trigger region. The start
cinematic and exploration both worked, but the trigger cinematic left
"just the initiative bar" visible afterward — no ability bar, no way
to end turn or take actions. This is the same "ability bar disappears
after a trigger cinematic" symptom [Encounter Creator Phase
27](../../roadmaps/started/encounter-creator.md) had already supposedly
fixed for Sandbox (three confirmed-working runs there), but this was
the first time a trigger cinematic had ever run inside Adventure Play.

`LogOutput.log` for this session showed no exception anywhere, in
either the working `OnStartCinematic` sequence or the broken trigger
sequence — both looked identical from the outside, matching every
earlier pass of this same investigation.

Rather than add more logging, read vanilla's own decompiled
`CinematicHelper`/`PowerBarsVisibility` source directly. This disproved
the assumption the Sandbox fix rested on:
`CinematicHelper.SetIngameHudVisibility(bool)` compiles to exactly one
line, `MonoSingleton<PowerBarsVisibility>.Instance.isActive = value;`.
It never calls `ShowHud()` or `ShowPowerBarButtons()` at all, so
appending it to a compiled sequence was never actually capable of
undoing a `hidingHUD` flag left stuck `true` by an earlier hide whose
tween's `OnComplete` never ran — confirmed against
`PowerBarsVisibility.ShowPowerBarButtons()`'s own first line,
`if (this.hidingHUD || this.barTweening) return;`. The three
"confirmed working" Sandbox runs from the earlier pass were the race
clearing in time on its own, not the appended call doing anything.

`SandboxFightControls.EnsureFightHud(Stage)` already exists in this
codebase and already handles this exact race correctly for
`PowerBarsVisibility.Init`'s own version of it: it force-sets
`hidingHUD = false`, calls `ShowHud()` (which only checks `isActive`,
bypassing the `hidingHUD` gate entirely), then calls
`ShowPowerBarButtons()` for the current active unit (skipping AI/
HUD-exempt units, matching vanilla's own turn-start guard). It is
already `internal` rather than `private` specifically so other contexts
can reuse it (its own doc comment already calls out a real-campaign
patch as a precedent).

**Fix applied**: `EncounterCinematic.Play`'s trailing restore now calls
`SandboxFightControls.EnsureFightHud(stage)` from its closing delegate,
in addition to (not instead of) the existing `SetIngameHudVisibility(true)`
step — the latter still guarantees `isActive` is true first, in case an
authored `hud` step left it false, before `EnsureFightHud`'s unconditional
show/reveal calls run. `Play()` has no Lab-embed gate, so this now
applies uniformly to Sandbox, Adventure Play, and a real campaign fight.
469/469 xUnit passing; LokrLab bumped to 0.12.211; deployed DLL
confirmed fresh post-build.

Resolved: 2026-08-22

Resolution: confirmed in-game. User walked back into the same Adventure
Play combat node, hit the same trigger, and the ability bar/end-turn
came back correctly after the cinematic finished. User: "This seems to
have worked."
