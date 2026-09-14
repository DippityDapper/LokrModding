# Atlas switch hides vanilla decorations (wasteland portal)

Area: `AtlasRuntimePopulator.EnsureVanillaRoot` / `Populate` (LokrLab)
Status: unresolved-tested

As of 2026-08-28 (LokrLab 0.12.268): vanilla atlas decorations are
present on first load, then gone after cycling to an Owner atlas and
back. Confirmed in-game on the wasteland lava basin: the terrain and
lava stay; the portal overlay (magenta energy, floating rune stone and
shards) does not. Other vanilla overlays can vanish the same way. Does
not block selecting or playing an adventure.

`EnsureVanillaRoot` reparents named table art and any other
`Renderer`/`Image` subtree under `__lokrVanillaAtlasRoot`. Each switch
is `vanillaRoot.SetActive(isVanilla)`. Particle / animator overlays
often do not resume after that deactivate.

Same switch path as the deferred padlock loop —
[`atlas-switch-loops-unlocking-padlock.md`](../unresolved/atlas-switch-loops-unlocking-padlock.md).

In-game dumps 2026-08-28 (first vanilla / Owner / swap-back vanilla):
the portal is `WastelandAdventure` under `__lokrVanillaAtlasRoot`
(`ExoSkeletonUIGraphic` + `ExoSkeletonAnimator`). Same object is
`active=True` with the same components after swap-back; `Background (1)`
/ `DecosAnims` `*ATLASFX` particles are also still flagged active. The
static map Image returns; the exo/particle overlays do not resume after
the root `SetActive` cycle. `ForestAdventure`, `MountainAdventure`, and
the windmills are the same exo type. `AchievementNotificationCanvas` and
`CurtainOverAtlas` were also moved under that root (HUD, should stay).

**0.12.270** replayed exo/particle clips after `SetActive(true)`. Confirmed
in-game 2026-08-28: did not restore the portal.

**0.12.271** left the vanilla root active but still reparented decorations
and disabled Screen Space Camera fills plus baked polaroids. Confirmed
in-game: portal still gone after swap-back.

**Fix applied** (LokrLab 0.12.272): no reparent, no `SetActive` on vanilla.
Owner content parks in world space; the camera jumps. Confirmed in-game
2026-08-28: the wasteland portal stays after swap-back.

**0.12.273**: Owner backdrop was dimmed by vanilla's camera-locked fills
(`Background (2)`, `CanvasWorldBlock`). Those canvases are disabled on
Owner only (`Canvas.enabled`, objects stay active). Not yet confirmed.

Do not mark resolved until in-game confirm: Owner ocean is bright, and
the portal still plays after a swap-back.

## Unit tests

- `AtlasMapRulesTests.ResolveWorldOffsetX_VanillaStaysAtOrigin`
- `AtlasMapRulesTests.ResolveWorldOffsetX_OwnersParkByCycleIndex`
- `AtlasVanillaRootRulesTests.IsVanillaScreenSpaceTableChrome_MatchesCameraLockedFills`

Date: 2026-08-28
