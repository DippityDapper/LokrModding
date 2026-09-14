# Atlas: settings Exit / Main Menu confirm is missing its background panel

Area: `AtlasRuntimePopulator` / `AtlasVanillaRootRules` (LokrLab), vanilla
`UIOptions` confirm dialog on `krlegendsatlasscreen`
Status: resolved

As of 2026-08-24: on the atlas screen, open Settings, then Exit to
Desktop or Main Menu. The confirm popup still shows its border and
buttons, but the filled background panel is gone. Reported on a real
save (not Lab Play).

Atlas population keeps `IUIWindow` / Overlay subtrees and reparents
vanilla world art under `__lokrVanillaAtlasRoot`
(`AtlasRuntimePopulator`, `AtlasVanillaRootRules`). A confirm sheet
that is not itself an `IUIWindow` (or whose background `Image` lives
on a sibling treated as table art) can lose that graphic while the
buttons stay up. Distinct from
[`sandbox-forfeit-confirm-behind-settings.md`](../unresolved/sandbox-forfeit-confirm-behind-settings.md)
(Lab embed z-order).

**Root cause**: `UISimpleModalDialog` is not `IUIWindow`.
`SweepNamedTableArt` reparents any transform named `Background (1)`
(vanilla table fill) under `__lokrVanillaAtlasRoot`, which Owner
atlases deactivate. The confirm panel's fill uses that same name.

Resolved: 2026-08-25

Resolution: LokrLab 0.12.254. `HasHudWindow` treats
`UISimpleModalDialog` like HUD; `SweepNamedTableArt` skips named art
under `IUIWindow` / `UIManager` / `UISimpleModalDialog`. Confirmed
in-game same day: Settings → Exit and Settings → Main Menu show a
filled panel.
