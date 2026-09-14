# Atlas Creator

**Status:** Started 2026-08-23. Phases 1–5 code complete (Phase 5,
atlas music, code complete 2026-09-14); none of Phase 5 confirmed
in-game yet. First
in-game atlas-screen pass 2026-08-23 confirmed Extension + Owner polaroids
at their Lab-authored positions (LokrLab 0.12.223). Overlay NRE on that
pass is filed as
[`atlas-switch-overlay-label-graphic-nre.md`](../../issues/resolved/atlas-switch-overlay-label-graphic-nre.md)
(confirmed in-game 2026-08-23: "Error is gone."). Polaroid play-through of a Lab adventure from a modded Owner atlas is confirmed in-game 2026-08-24 (authored map, boss fight, victory screen back to atlas; LokrLab 0.12.231). Phase 1 (adventure unlock progression): node-to-node
(`RequiredNodeId` on each Atlas Adventure Node), the per-slot
`AdventureProgressStore` sidecar keyed by `atlasId/nodeId`, a polaroid-start
stash so a win marks the node that launched the run, the
`AdventureManager.IsUnlocked` enforcement Postfix, and the Atlas inspector's
Node id + Required node dropdown are all in. Lab Play does not mark atlas nodes. Phase 2 (Atlas data model + vanilla
runtime population): `AtlasFileModel`/`AtlasAdventureNodeModel`/`AtlasMode`,
`AtlasCollisionRules` (unit-tested), `AtlasCampaignRegistry`, and a reworked
`AtlasPolaroidInjector` populating the real vanilla atlas from resolved,
collision-filtered nodes with real per-node sprite loading; the earlier
Stage 2b overlay fields/Lab-launch bridge were fully reverted first. One
hand-authored test Extension project (`test_atlas_ext`, targeting `vanilla`,
one node pointing at the real `test_cwykzd` adventure) is in place on disk
for the in-game checkpoint. Phase 3 (Atlas project type + Setup UI):
`AtlasProjectType`/`AtlasLabPaths`/`AtlasSession`, a Setup board
(`AtlasMapBoard`/`AtlasSetupViewport`, Select/Place only, forked from
`AdventureMapBoard`'s pan/zoom core) with a per-node sprite picker and
hot-swappable `AdventureId` dropdown, Owner-mode background/bounds/display-order
fields, and an Extension-mode read-only reference layer (dimmed ghost nodes
+ bounds outline) showing the target atlas -- including a hardcoded vanilla
reference box (`AtlasMapRules.VanillaMinX`/etc, sourced from the same
2026-08-22 diagnostic dump Phase 2's positions use) since vanilla has no
project of its own to read bounds from. Phase 4 (custom-atlas runtime +
switch-arrow overlay): `AtlasRuntime`/`AtlasRuntimePopulator` swap the real
`CameraAtlasController`'s pan bounds and backdrop live (`collider2d`/`leanZoom`
are public fields, confirmed against the decompiled source -- no reflection
needed), hide every vanilla-baked polaroid, and spawn clones for whichever
atlas is active; `AtlasSwitchOverlay` is a screen-anchored Left/Right pair
(plain UGUI injected into the atlas scene, following `ModMenuOverlay`'s own
convention rather than SimpleUI's Lab-shell widgets) that only builds itself
when at least one Owner atlas exists, cycling vanilla + every Owner atlas by
`DisplayOrder` with wrap-around. First in-game atlas-screen pass confirmed
Extension + Owner polaroids at Lab-authored positions; the overlay NRE from
that pass is
[`atlas-switch-overlay-label-graphic-nre.md`](../../issues/resolved/atlas-switch-overlay-label-graphic-nre.md)
(confirmed in-game 2026-08-23).

**Raised:** 2026-08-22/23 — after [adventure-creator.md](adventure-creator.md)'s
Phase 7a-ii (WolfRoad C# port) confirmed in-game, the user asked to finish
Adventure Creator's remaining atlas-integration work. [adventure-creator.md](adventure-creator.md)
Phase 1j/1k already researched this (atlas is scene-baked, one hand-placed
`AdventurePolaroid` per adventure, no connectivity graph, camera bounds from
a single `BoxCollider2D` — structurally simpler than the map layer's road
system) but left it explicitly excluded from that doc's own Phase 2 design
lock. This doc is that atlas design, split out on its own since it grew into
a real project type (visual node authoring, cross-mod collision rules,
Owner/Extension modes) rather than a small addendum.

**Owner:** LokrLab suite (new project type, same shape as Character /
Ability / Encounter / Adventure), reusing `AdventureCampaignRegistry`-style
cross-mod scanning and `AdventureMapBoard`-style drag/pan/zoom board code.

See also [adventure-creator.md](adventure-creator.md) Phase 1j (atlas
research) and Phase 1k (switch-arrow research), both done 2026-08-18.

---

## Why a separate roadmap

Adventure Creator's own Phase 2 design lock explicitly excluded atlas
integration pending real polaroid-position research, which Phase 1j then
did — but by the time the user was ready to act on it, the design had grown
past "add a polaroid to `adventure.json`" into its own project type with
real architectural decisions (who owns node placement, how cross-mod
contributions merge, how a node's visual can differ per atlas). Tracking it
as its own doc keeps that decision history out of the already-3000-line
adventure-creator.md.

---

## Already decided

Design discussion happened directly with the user (not re-derived from
scratch); recorded here so a later session doesn't re-litigate it.

| Decision | Why |
|---|---|
| The **atlas owns node placement**, not the adventure. Adventures declare nothing about atlases. | User: "the atlas should be the owner of its adventures... certain paths that lead to certain areas." An `AdventureFileModel.ShowOnVanillaAtlas`/`VanillaAtlasX`/`VanillaAtlasY` design was built, then reverted, before this was settled. |
| A reusable **Adventure Node** = position + sprite + `AdventureId`. Sprite lives on the node, not the adventure. | User: "the same adventure on different atlases may want to have a different visual to represent it... a general adventure node that you can set an adventure id and sprite on so you can easily hot swap adventures." |
| Two atlas modes: **Owner** (a real atlas identity — background/bounds/its own core nodes) and **Extension** (no identity of its own, contributes more nodes onto an existing `TargetAtlasId`, including the reserved id `"vanilla"`). | Reconciles "atlas owns layout" with "other mods can still inject adventures onto other atlases" (user's explicit ask) — the injecting mod authors its own Extension project rather than editing someone else's Owner project. |
| Collision rule: merge an Owner's core nodes + every matching Extension's nodes, keep a deterministic winner (alphabetical by `AdventureId`), skip the rest, log a warning naming every colliding id. Runs uniformly over the whole merged set. | User: "there should still be collision rules." Uniform (not trusting Owner nodes by default) is simpler and equally safe. |
| A blank-`AdventureId` node is a placeholder — no polaroid spawned, excluded from collision checks — until filled in. | Supports pre-building a themed layout before content exists, confirmed with the user directly. |
| Real gameplay never routes through the Lab. An injected polaroid uses vanilla's own unmodified `SelectAdventure`/start-adventure flow. | User: "I want real gameplay to lead to the real adventure, not the lab." A first pass built a Lab-launch bridge and click interception for this; both were reverted once `AdventureDefinitionInjectPatch`'s existing always-unlocked registration was confirmed sufficient for vanilla's own flow to just work unmodified. |
| Adventure-to-adventure unlock progression (beat A, unlock B) does **not** invent new achievement ids. | This codebase has an established, explicitly documented policy against inventing achievement ids (Character Lab's hero unlock only ever references real vanilla achievement ids; a `LokrPatch` issue says "Do not invent Steam achievements"). Vanilla's own adventure-chain unlock is achievement-based, so it can't be reused as-is for two brand-new modded adventures with no matching vanilla achievement. Per the user, this is pure adventure-completion tracking for now; modded achievements are a deferred, separate feature that could plug into the same shape later. |
| Unlock requirements are authored on the **Atlas Adventure Node**, as **one other node id**, not adventure ids. | User: "I think it should be authored by the atlas, not adventure" then "The id you choose should be based on the adventure node in the atlas... beating this specific adventure node unlocks this other adventure node" then "each node can only have one node to unlock it." Completion is recorded per `atlasId/nodeId`. |

---

## Phase 1 — Adventure unlock progression

**Status:** node-to-node gate, new-save isolation, and return-to-Owner
atlas (unlock card + camera pan) confirmed in-game 2026-08-26. Padlock
visibility and remaining unlock art are still in
[`atlas-polaroid-unlock-art-and-save-slot.md`](../../issues/unresolved-tested/atlas-polaroid-unlock-art-and-save-slot.md).
Mid-clip atlas switch looping the padlock is deferred —
[`atlas-switch-loops-unlocking-padlock.md`](../../issues/unresolved/atlas-switch-loops-unlocking-padlock.md).
Vanilla decorations vanishing after a switch (wasteland portal): 0.12.272
camera-park confirmed in-game. 0.12.273 hides camera-locked table fills
on Owner so the Lab backdrop is not dimmed, not yet confirmed —
[`atlas-switch-hides-vanilla-decorations.md`](../../issues/unresolved-tested/atlas-switch-hides-vanilla-decorations.md).
Gate is one node unlocking one other node (`RequiredNodeId`): beating
node A unlocks node B, and hot-swapping either node's `AdventureId`
leaves the chain intact. Node ids are author-editable. The Node Tree
folder is named Adventures. Polaroid start → authored map → boss win →
victory → atlas is confirmed (see Phase 4 below).

- New `AtlasAdventureNodeModel.RequiredNodeId` plus an editable `NodeId`.
- `AtlasUnlockRules` resolves the current atlas node for an adventure id and
  returns that node's required **node** id. The same class now also picks
  locked / unlocked / beaten polaroid PNGs and whether a gated node should
  play vanilla's unseen unlock cinematic (`AdventureProgressStore.unlockSeen`).
- `AdventureProgressStore` records `atlasId/nodeId` completions and
  unlock-seen flags. A Prefix on `AdventurePolaroid.SelectAdventure` stashes
  the tagged Lab node's id; a Prefix on `VictoryWindow.Awake` marks that node
  beaten. Lab Play does not mark atlas nodes.
- `AdventureManager.IsUnlocked` Postfix enforces the current atlas node's
  `RequiredNodeId`. `GetUnlockedUnseenAdventures` / `HasNewUnlock` append
  Lab-gated unseen ids so the polaroid Unlocking animator and camera pan
  can run (Lab adventures inject with `unlockAchievement` null, so vanilla
  never listed them).
- Atlas inspector: Node id field and a single Required node dropdown (none,
  or one other node on this atlas including the target's reference layer),
  plus locked / unlocked / beaten map sprites and a save-slot PNG.

## Phase 2 — Atlas data model + vanilla runtime population (no Setup UI yet)

**Status:** code complete 2026-08-23, LokrLab 0.12.221, 488/488 xUnit.
Confirmed in-game 2026-08-23: the hand-authored `test_atlas_ext` Extension
polaroid appears on the real vanilla atlas at the Lab-authored position.

- New `AtlasFileModel`/`AtlasAdventureNodeModel`/`AtlasMode` (Owner/Extension),
  following `AdventureFileModel`'s load/parse/save shape.
- New `AtlasCollisionRules` (pure, unit-tested) implementing the collision
  policy above.
- New `AtlasCampaignRegistry.ScanAll()` (cross-mod `LokrAtlasLab` scan,
  mirroring `AdventureCampaignRegistry`) plus a merged-node resolver for a
  given atlas id.
- Revert the earlier `AdventureFileModel.ShowOnVanillaAtlas`/`VanillaAtlasX`/
  `VanillaAtlasY` fields and the Lab-launch bridge (`AtlasAdventureLaunch`,
  `AtlasPolaroidSelectPatch`, `CharacterLabScene.PendingWorkspaceOverride`,
  `AdventurePlayViewport.AutoStartRequested`).
- Rework `AtlasPolaroidInjector` to populate the real vanilla atlas from the
  resolved+collision-filtered node list for `"vanilla"`, loading each node's
  own sprite instead of reusing the cloned template's art, with no click
  interception.
- Hand-author one test Extension `atlas.json` (by hand, since the board
  doesn't exist yet) targeting `"vanilla"` with one node pointing at a real
  Lab adventure id, to confirm real, non-Lab, persistent gameplay end to end
  from the real atlas before building the authoring UI.

## Phase 3 — Atlas project type + Setup UI

**Status:** code complete 2026-08-23, LokrLab 0.12.222, 488/488 xUnit. First
in-game Setup pass (same day) found File → Save clearing dirty without
writing `atlas.json` -- `LabSaveUx.TrySaveCurrent` had no `AtlasSession`
branch, the same miss Encounter/Adventure each hit on their own first land.
Fixed 0.12.222; user then confirmed a Lab-authored Owner atlas's node
appears on the real atlas screen at the Lab-authored position (disk write
held). Close/reopen confirmed 2026-08-25. See
[`atlas-save-does-not-write-nodes.md`](../../issues/resolved/atlas-save-does-not-write-nodes.md).

Full `AtlasProjectType`/`AtlasLabPaths`/`AtlasSession` registration plus a
Setup board (forked from `AdventureMapBoard`'s drag/pan/zoom core, Select/
Place tools only) so Owner and Extension atlases are authored visually
instead of by hand-editing JSON — including a per-node sprite picker, an
`AdventureId` field, and a read-only reference layer under Extension mode
showing the target atlas's own background/bounds/nodes (vanilla's captured
layout, or another Owner atlas's own).

## Phase 4 — Custom-atlas runtime + switch-arrow overlay

**Status:** confirmed in-game 2026-08-23 (LokrLab 0.12.223). Owner-atlas
population and Lab-matching node positions confirmed on the first pass;
the switch-arrow overlay NRE (`Image` + `Text` on one GameObject) was
fixed the same day and the user confirmed the error is gone. See
[`atlas-switch-overlay-label-graphic-nre.md`](../../issues/resolved/atlas-switch-overlay-label-graphic-nre.md).

When a non-vanilla Owner atlas is the active displayed atlas: populate its
own background/bounds/nodes (core + matching Extensions), suppress
vanilla's own scene content, and add the screen-anchored switch-arrow
overlay (researched in [adventure-creator.md](adventure-creator.md) Phase
1k) cycling through vanilla + every Owner atlas, with wrap-around and a
camera reset per atlas.

**Polaroid start of an authored map, 2026-08-24 (LokrLab 0.12.228).**
Selecting a Lab adventure from a modded Owner atlas loaded an empty
Forest map: `AdventureMapPreparePatch` only rewrote the host graph
during embedded Play (an open `AdventureSession`). A real polaroid
has no session, so Forest host art stayed and Lab node ids did not
match. The patch now uses `GameManager.CurrentAdventure` on a live map
load as well. Filed as
[`atlas-polaroid-starts-empty-forest.md`](../../issues/resolved/atlas-polaroid-starts-empty-forest.md)
(0.12.228 still failed in-game: singleton live-map gate skipped the rewrite;
0.12.229 parent-walks the map instance instead). Confirmed in-game 2026-08-24
end to end: authored layout applied, start → boss, WolfRoad intro and
combat, then (after 0.12.231) rewards → victory screen → atlas
([`lab-boss-win-returns-to-map.md`](../../issues/resolved/lab-boss-win-returns-to-map.md)).

**Atlas visuals, 2026-08-24 (LokrLab 0.12.235).** Custom Owner backdrop
is confirmed in-game (0.12.234). Remaining: Forest polaroid still drew
on top of Map sprite (Forest `SpriteRenderer` can share a GO with the
gold-arrow Image, so 0.12.234 skipped hiding it), and a vanilla
windmill-sail decoration remained -- Screen Space Camera canvases were
treated as HUD, and vanilla clips can re-enable hidden renderers.
0.12.235 hides every polaroid SpriteRenderer except the Lab overlay,
hides lock Image, sorts the Lab photo under the arrow, suppresses
Screen Space Camera decorations, and re-hides table art every LateUpdate.
That LateUpdate sweep regressed further in-game: HUD buttons (SELECT
PARTY / ENCYCLOPEDIA) dimmed, a vanilla icon sat on top of ENCYCLOPEDIA,
the windmill sail was still visible, and the polaroid became unclickable
(`hidden=647` in the log -- the keep-list missed something the sweep
depended on).

**One-active atlas root, 2026-08-24 (LokrLab 0.12.236).** Root-caused:
per-component `Renderer`/`Image` `enabled` toggling re-applied every
frame can never fully win against vanilla's own animators/clips, and
widens over time as more "just hide this too" cases get added -- it is
the wrong layer. Replaced with structural reparenting: on first atlas
scene load, every vanilla-only world subtree (table, decorations, baked
polaroids) is walked once and reparented under a synthetic
`__lokrVanillaAtlasRoot`; a subtree is only moved when nothing inside it
must always stay up (no `Camera`, `EventSystem`,
`FullMetagameSessionData`, `UIAdventureBrief`, or Screen Space Overlay
`Canvas` anywhere inside it), so HUD/camera/brief popup are structurally
protected rather than depending on a keep-list re-applied every frame.
`Populate(atlasId)` now does exactly one `SetActive` on that root plus
one on a reusable `__lokrAtlasRoot_<id>` holding the current Owner's
backdrop and clones -- a GameObject under an inactive parent cannot run
`Update()`/animator logic at all, so nothing can silently re-enable
itself, and `OwnerArtGuard`'s LateUpdate re-hide is gone entirely.
Separately, the Forest-under-Chad fix no longer layers a Lab overlay
GameObject on top of Forest: a clone's own largest-area photo graphic
(`SpriteRenderer` by area, or the largest non-arrow/non-in-run/non-lock
`Image`) has its sprite replaced in place, since a polaroid tap is
driven by its own `Collider2D`/`OnPressOnTable`, not by graphic state --
this cannot affect clicks. `AtlasPolaroidArt.cs` (the overlay/LateUpdate
approach) is deleted.

**In-game 0.12.236:** Owner ocean + Chad polaroid (no Forest) showed, but
the classifier moved `UIMainMenu` (Screen Space Camera `IUIWindow` with
Images) under the vanilla root. Switching to an Owner atlas hid SELECT
PARTY / ENCYCLOPEDIA / settings, and a polaroid tap NREd in
`UIMainMenu.CloseWindow` while opening the brief. 0.12.237 keeps every
`IUIWindow` / `UIManager` / HUD `GraphicRaycaster` up; polaroids still
move as a unit; first load logs moved names plus the Forest template's
photo vs arrow graphics.

**In-game 0.12.237:** HUD restored, but `moved 0` -- parent canvas
`GraphicRaycaster` blocked walking into World Space Forest polaroids.
0.12.238: raycaster is not a keep-signal; `IUIWindow`/Overlay stay as
whole subtrees; baked polaroids are deactivated on Owner atlases even
when not reparented.

**In-game 0.12.238:** polaroid tap NREd in `UIMainMenu.CloseWindow`
because `CanvasTable` was deactivated (`Find` cannot see it). 0.12.239
keeps CanvasTable, reparents only polaroid children. Owner backdrop and
Forest-under-sprite are confirmed (0.12.243–0.12.244):
[`atlas-owner-background-not-visible.md`](../../issues/resolved/atlas-owner-background-not-visible.md),
[`atlas-node-sprite-shows-forest.md`](../../issues/resolved/atlas-node-sprite-shows-forest.md).

Open atlas issues from the 2026-08-24 list:
[`atlas-settings-confirm-popup-background-missing.md`](../../issues/resolved/atlas-settings-confirm-popup-background-missing.md)
(confirmed 0.12.254),
[`atlas-polaroid-sprite-stretched.md`](../../issues/resolved/atlas-polaroid-sprite-stretched.md) (confirmed 0.12.249),
[`atlas-no-custom-music.md`](../../issues/unresolved-tested/atlas-no-custom-music.md) (Phase 5 below).

## Phase 5 — Atlas music

**Status:** Code complete 2026-09-14 (LokrLab 0.12.276), 617/617 xUnit.
Raised 2026-08-24 from
[`atlas-no-custom-music.md`](../../issues/unresolved-tested/atlas-no-custom-music.md).
Not yet confirmed in-game.

New `AtlasFileModel.Music` (Owner only — same cue-value shape as
`EncounterFileModel.Music`: a project-relative WAV under `music/`, a
vanilla MasterAudio track token, `EncounterMusicRules.StopId`, or
empty) plus an `AtlasNodes.DrawMusicField` Setup-inspector row
(dropdown of stop/vanilla tracks/project WAVs + a Browse WAV button,
mirroring `EncounterNodes.DrawMusicField`'s own convention — not
merged into one shared method since that one is written against
`EncounterSession`, not `AtlasSession`, and both are thin wrappers
around the same `EncounterMusicRules`/`EncounterMusicCatalog`/
`EncounterMusic` primitives).

Runtime: reused `EncounterMusic` rather than a second player, per this
phase's own original plan. New `EncounterMusic.ArmAtlas(folder, cue)`
plays the cue immediately (WAV or vanilla) and remembers it;
`OnVanillaPlaylistStarted`'s existing atlas-scene branch (which
previously *unconditionally* stopped Lab music and cleared watches
whenever vanilla started its own atlas playlist — the exact leak this
phase exists to close) now re-asserts the armed atlas cue instead, if
one is set, falling back to its old stop-and-let-vanilla-play behavior
when the atlas has no authored cue. `AtlasRuntimePopulator.Populate`
calls `ArmAtlas` on every populate (scene load and switch-arrow cycle):
the vanilla atlas or any Owner atlas with an empty `Music` field passes
`null`, releasing control back to vanilla's own atlas playlist;
an Owner atlas with a cue arms it (looked up via
`AtlasCampaignRegistry.TryFind`, matching how bounds/background are
already resolved per atlas in that same method).

`AtlasFileModelTests.RoundTrip_PreservesOwnerBoundsAndDisplayOrder`
covers the schema round-trip; the runtime playback path (MasterAudio/
`ModAPI.Audio`-dependent, same as `EncounterMusic` itself) has no
Unity-free unit test, consistent with the rest of this codebase's
music code.

Also stops a leaked encounter cue when the atlas loads — that stop
is
[`campaign-lab-encounter-music-leaks-to-atlas.md`](../../issues/resolved/campaign-lab-encounter-music-leaks-to-atlas.md)
and already shipped independently of this phase.

**Not yet confirmed in-game** — next step is authoring a Music cue on
an Owner atlas, confirming it plays on scene load and survives a
switch-arrow cycle away and back, and confirming switching to vanilla
(or an atlas with no cue) restores vanilla's own atlas playlist.
