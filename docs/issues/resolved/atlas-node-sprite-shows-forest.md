# Atlas node sprite still shows the Forest polaroid

Area: `AtlasRuntimePopulator` (LokrLab).
Status: resolved

As of 2026-08-24 (0.12.234/0.12.235): the Map sprite showed (Chad PNG)
but Forest still drew on top of it, with the gold arrow on top of
Forest. A 0.12.235 attempt (a Lab overlay GameObject re-applied every
`LateUpdate`, hiding every polaroid `SpriteRenderer` except the
overlay) did not resolve it in-game and contributed to the unclickable
polaroid regression tracked in
[`atlas-owner-background-not-visible.md`](atlas-owner-background-not-visible.md).

**Fix applied** (LokrLab 0.12.236): stop layering an overlay on top of
Forest at all. A Lab polaroid clone's own largest-area photo graphic
(a `SpriteRenderer` by area, falling back to the largest non-arrow/
non-in-run/non-lock `Image`) has its `sprite` replaced in place with
the node's Map sprite -- no second GameObject, no per-frame re-hide.
`AdventurePolaroid.enabledAdventureImage` (the gold arrow),
`inARunImage`, and `lockedImage` are matched by reference and always
skipped. A polaroid tap is driven by `OnPressOnTable`/its own
`Collider2D`, not by Image/SpriteRenderer state, so replacing the
sprite in place cannot affect clicks the way disabling components did.

**In-game 0.12.236:** Map sprite + gold arrow confirmed (no Forest under
Chad). Polaroid tap reached vanilla `SelectAdventure` but the brief
failed because the HUD had been reparented -- see
[`atlas-owner-background-not-visible.md`](atlas-owner-background-not-visible.md).

**In-game 0.12.237:** HUD came back; vanilla Forest polaroid also came back
(bottom-left, covering the bar) because nothing was reparented (`moved 0`).
See [`atlas-owner-background-not-visible.md`](atlas-owner-background-not-visible.md).
Dump: Forest polaroid is World Space; its photo `Image` has `sprite=null` at
scene load (gold arrow is `Enabled` / `Asst_SelectAdventure01`). 0.12.238
hides baked polaroids on Owner atlases and skips `EnabledSelected` when
choosing the photo `Image` for `MapSprite`.

**In-game 0.12.240:** MapSprite applied to the clone's root Image after
that Image had become a 1920x1080 Overlay canvas (reparent off
`CanvasTable`). The Forest-looking rectangle on Test Atlas is that
broken clone, not a leftover baked polaroid (`inHierarchy=False`).

**Fix applied** (LokrLab 0.12.241): clone as a CanvasTable sibling so
the photo Image stays 200x300 World Space before MapSprite is applied.

**In-game 0.12.241:** vanilla polaroids and the brief work. The Lab clone
still showed Forest because MapSprite was written onto the empty root
Image, then the Forest template's Unlocked animator painted the vanilla
landscape after OnEnable.

**Fix applied** (LokrLab 0.12.242): disable every Animator on the clone
and stamp the Lab PNG onto all photo Images / RawImages / SpriteRenderers
(never the gold arrow / lock / in-run). `AtlasPolaroidTag` re-applies for
three LateUpdates so the animator cannot win the same frame.

**In-game 0.12.242:** Chad appeared on the root Image; Forest's animated
camp still drew under it. MapSprite applied to exactly one Image -- Forest
art is a sibling `Content` / `AdventureUnlocked` canvas.

**Fix applied** (LokrLab 0.12.243): hide those Forest photo children on
the clone and disable leftover world Renderers.

See [atlas-creator.md](../../roadmaps/started/atlas-creator.md).

Resolved: 2026-08-24

Resolution: confirmed in-game. User reported the Lab Map sprite shows
without the Forest camp underneath. `[AtlasDebug]` dumps removed in
0.12.244.
