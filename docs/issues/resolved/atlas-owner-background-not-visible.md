# Atlas Owner background PNG did not show in gameplay

Area: `AtlasRuntimePopulator` (LokrLab).
Status: resolved

Custom Owner backdrop **confirmed in-game** 2026-08-24 (LokrLab 0.12.234):
the sea/islands PNG fills the view. 0.12.235 then reported a leftover
vanilla windmill-sail decoration in the corner, dimmed HUD buttons
(SELECT PARTY / ENCYCLOPEDIA), a vanilla icon drawn on top of
ENCYCLOPEDIA, and an unclickable polaroid.

**Root cause of the 0.12.235 regression:** vanilla art was suppressed by
walking every `Renderer`/`Image` in the scene each `LateUpdate` and
forcing `enabled = false` -- a per-component fight against vanilla's own
animators/clips (which kept re-enabling hidden renderers), grown to
hundreds of components (`hidden=647` in the log) once Screen Space
Camera canvases were added to the sweep. That swallowed HUD-adjacent
graphics and likely a component the polaroid's own click path depended
on.

**In-game 0.12.236:** custom ocean and Chad polaroid showed, but SELECT PARTY /
ENCYCLOPEDIA / settings vanished, and tapping the polaroid threw
`NullReferenceException` in `UIMainMenu.CloseWindow` (via
`UIAdventureBrief.Show` -- the tap itself reached `SelectAdventure`).
Log: `Atlas: moved 6 root object(s) under __lokrVanillaAtlasRoot`. The
classifier treated any subtree with an `Image` as table art unless it
held a Screen Space Overlay canvas or `UIAdventureBrief`. The atlas HUD
is `UIMainMenu` (`IUIWindow`, Screen Space Camera), so it was moved and
then `SetActive(false)` with the vanilla root.

**Fix applied** (LokrLab 0.12.237): keep every `IUIWindow` / `UIManager`
/ HUD `GraphicRaycaster` up. Polaroids still move as a unit (their
Button/raycaster are table clicks). Windmill-sail leftovers are Screen
Space Camera decorations with no window and no raycaster; those still
move. First load now logs the moved GameObject names plus the Forest
template's SpriteRenderer/Image roles (photo vs gold arrow).

**In-game 0.12.237:** HUD came back, but the log showed `moved 0` -- a parent
canvas `GraphicRaycaster` was treated as HUD infrastructure, so classification
never walked down to World Space Forest polaroids or table art. Owner atlas
kept vanilla Forest + table on top of the custom ocean.

**Fix applied** (LokrLab 0.12.238): `GraphicRaycaster` is not a keep-signal.
`IUIWindow` / Overlay canvases stay as whole subtrees; camera/EventSystem
parents are walked so table children can still move. Baked polaroids are also
`SetActive(false)` on Owner atlases even when they were not reparented.
Polaroid dump: `AdventurePolaroid_Forest` is World Space; photo `Image`
sprite is null at load (arrow is `Enabled` / `Asst_SelectAdventure01`).

**In-game 0.12.238:** custom ocean looked right until a polaroid tap.
Log: moved `CanvasTable` (plus Background, CanvasWorldBlock, …).
`UIMainMenu.CloseWindow` `GameObject.Find("CanvasTable")` NREs (Find
skips inactive objects); `LateUpdate` then spam-NREs `OpenWindow` so
the brief cannot be clicked. 0.12.239 leaves CanvasTable active and
only reparents polaroid descendants out of it.

**In-game 0.12.239:** HUD stayed. Log: polaroids moved off CanvasTable
then dumped `canvasMode=ScreenSpaceOverlay` (0.12.238 had WorldSpace
while they still lived under CanvasTable). Vanilla atlas stacked every
adventure at center. Test Atlas still showed the Forest polaroid
rectangle. Owner backdrop z collapsed `(0, 0, 0.35)` (template z after
the canvas-mode change). Brief still unclickable. 0.12.240 is
diagnostic-only (`[AtlasDebug]` dumps) -- no hide/reparent change until
that log is in.

**In-game 0.12.240 dump:** before reparent, polaroids are World Space
under `CanvasTable/PolaroidsMenu/Content` (200x300, z=90). After
reparent onto `__lokrVanillaAtlasRoot`, each becomes Screen Space
Overlay at `(960,540)` sized 1920x1080. The Lab clone inherits that
Overlay canvas; every brief raycast hit[0] is
`AdventurePolaroid_Lab_test_cwykzd`. `Find(CanvasTable)` stays active.

**Fix applied** (LokrLab 0.12.241): do not reparent polaroids. Hide baked
ones with `SetActive` on Owner atlases and instantiate clones as
siblings under `CanvasTable` so World Space is kept. Diagnostic dumps
left in for the confirm pass.

**In-game 0.12.242:** Lab Map sprite (Chad) showed on the clone Image.
Forest's animated photo and the bottom-left landscape collage stayed --
those are not that Image. Owner dump still had `Background (1)` and
`AdventureUnlocked` (World Space, atlas camera) active; windmills too.

**Fix applied** (LokrLab 0.12.243): move `Background (1)` / windmills /
loose `AdventureUnlocked` under the vanilla root, and on Lab clones hide
Forest `Content` / unlock-state children plus every world `Renderer`.

See [atlas-creator.md](../../roadmaps/started/atlas-creator.md).

Resolved: 2026-08-24

Resolution: confirmed in-game. User reported Test Atlas works (custom
ocean, HUD intact, brief clickable, no leftover landscape). `[AtlasDebug]`
dumps removed in 0.12.244.
