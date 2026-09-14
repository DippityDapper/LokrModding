# Encounter Setup viewport shows live fight HUD

Area: `EncounterEdit.HideFightHud`, `EncounterEditHudPatch`,
`EmbeddedSceneHudFitter` (LokrLab)
Status: resolved

As of 2026-08-24: in Encounter Setup the editor hole showed fight HUD
— Settings, a unit portrait, and End Turn. Setup is a non-fighting
preview (`EncounterEdit.IsArmed`); those controls should stay hidden.

`HideFightHud` deactivated PowerBars / initiative / skills / End Turn
once, but `EmbeddedSceneHudFitter` remapped Settings / portrait / End
Turn into the hole every LateUpdate.

Resolved: 2026-08-25

Resolution: LokrLab 0.12.250–0.12.252. Canvases are skip-fitted and
disabled (`Canvas.enabled = false`) instead of `SetActive(false)`, so
vanilla `UIFightNavController.GetState`, `CanvasHUDBars`, and
`InitiativeBar` keep ticking. Setup skips `AddUnitView` (no portraits);
`FightStartedEventHandler` is skipped when the portrait list is empty
so layout does not index `[0]`. Confirmed in-game 2026-08-25: hole HUD
gone, GetState / CanvasHUDBars spam gone, ArgumentOutOfRange gone.

A leftover Settings gear in the hole was
[`encounter-setup-settings-button-in-viewport.md`](encounter-setup-settings-button-in-viewport.md)
(resolved same day).
