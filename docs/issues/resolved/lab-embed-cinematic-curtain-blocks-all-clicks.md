# Vanilla's cinematic input-blocking curtain never lowered for Lab-embedded fights, swallowing every click

Area: `MonoSingleton<CinematicManagerComponent>.Instance.curtain`
(vanilla), shared by Sandbox's live fight and Adventure Play's Lab
Encounter substitution alike.
Status: resolved

As of 2026-08-19: even after the EventSystem-ownership fix (see
[`embeddedscenehost-eventsystem-blocks-adventure-play-clicks.md`](embeddedscenehost-eventsystem-blocks-adventure-play-clicks.md)),
hex clicks and fight-UI clicks (Skills, EndTurn) still did nothing in
Adventure Play; the user independently confirmed Sandbox's own live
fight had the mirror-image bug (HUD clicks did nothing there too,
though hexes/ability confirmations worked -- Setup's own hand-polled
`EncounterEdit.TickPointer` never uses EventSystem). Diagnostic
raycast logging on every click showed `ScreenHUD/Curtain` as the
frontmost hit, ahead of the actual Skill/EndTurn targets underneath it,
and the only hit at all over the hex board. Root cause, confirmed via
decompiled source: `CinematicHelper.SetCurtain(bool up)` --
`MonoSingleton<CinematicManagerComponent>.Instance.curtain.SetActive(!up)`
-- is a Lua-callable helper real vanilla room cinematics use to lower
a full-screen input-blocking curtain once their opening beat finishes;
nothing else in the base game ever touches that field. Every
Lab-embedded fight (Sandbox's `fighttesterempty` and any Adventure-quest
Lab Encounter substitution) has no authored cinematic at all, so
`SetCurtain(true)` never gets called and the curtain (active by default
in the template) stays up in front of everything. Unity's EventSystem
only delivers a click to the topmost hit's own handlers, so nothing
under the curtain ever received one, in either Sandbox or Adventure
Play.

Suggested fix: lower the curtain directly once combat is confirmed
ready, for any Lab-embedded fight (Sandbox or Adventure Play) lacking
an authored cinematic.

Resolved: 2026-08-19

Resolution: `CinematicCurtainStartFightPatch`
(`LokrLab/Encounter/Patches/`, shared, not Adventure-specific), a
postfix on `Stage.StartFight` gated on
`EmbeddedFightHost.IsActive || AdventurePlay.IsActive`, lowers the
curtain directly. Confirmed in-game (LokrLab 0.12.181) for both
Sandbox and Adventure Play.
