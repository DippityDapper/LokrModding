# Setup: clicking a variant reloads the board

Area: LokrLab Encounter Setup (`EncounterNodes.OnSelectionChanged`, `EncounterEdit.RefreshVariantFilter`)
Status: resolved

As of 2026-08-18 (LokrLab 0.12.133): in Encounter Setup, click a named
variant in the Node Tree. The viewport reloads, the "Loading board"
overlay sits on top of the already-visible board, and walkable hex
overlays disappear until the mouse hovers a hex.

Selecting a variant is a Setup board **filter** (Ungrouped plus that
variant). It should not tear down `StartEmbeddedFight`. A full Restart
board is what shows the loading overlay and lets vanilla `SetBoard`
wipe walk overlays until hover (same wipe `ScheduleShowFullGrid`
already exists to recover from).

Intended fix (LokrLab 0.12.134): `EncounterEdit.RefreshVariantFilter`
shows or hides preview combatants and decorations in place, then
re-stamps walk overlays. Clicking Variants / Ungrouped / the encounter
root uses the same path.

Resolved: 2026-08-25

Resolution: Confirmed in-game. Clicking a named variant in Setup
filters combatants in place; the hole stays, Loading board does not
flash, and walk hexes stay painted.
