# Encounter Setup shows the Settings gear in the board viewport

Area: `EmbeddedSceneHudFitter` (LokrLab)
Status: resolved

As of 2026-08-25: after Setup HUD hide (0.12.250–0.12.252), End Turn
and portraits stayed out of the hole, but the fight Settings button
(`InitiativeBar` / `OptionsButton`) still drew in the Encounter Lab
viewport as world-space UI.

`FitCanvas` returned early on `RenderMode.WorldSpace` before Setup
mute, and HUD detection only looked at children.

Resolved: 2026-08-25

Resolution: LokrLab 0.12.253. Setup hide/mute runs before the World
Space skip; HUD detection walks ancestors and the `OptionsButton`
name. Confirmed in-game same day: no Settings gear in Setup.
