# Atlas polaroid unlock cinematic, state art, save-slot thumbnail, and gold arrow

Area: `AtlasRuntimePopulator`, `AtlasUnlockRules`, `AdventureProgressStore` (LokrLab)
Status: unresolved-tested

As of 2026-08-26 (LokrLab 0.12.262): node-to-node unlock already worked
in-game, but a newly unlocked Lab polaroid did not play vanilla's atlas
Unlocking cinematic (camera pan + polaroid animator). Lab clones also
hid `AdventureUnlocked` / `AdventureUnlocking` and disabled every
Animator, which removed the gold pointing arrow
(`enabledAdventureImage`) that vanilla bobs over an in-progress
adventure. Main-menu save slots showed a white rectangle for a Lab
adventure because `DataHelper.LoadMapSlot` looks up
`Asst_SlotAdventure_<id>` in the images bundle.

**Fix applied** (LokrLab 0.12.262):

- Hide Forest landscape (`Content` / `ForestAdventure`); leave
  unlock-state canvases and the polaroid Animator running.
- Feed gated, unseen Lab nodes into
  `AdventureManager.GetUnlockedUnseenAdventures` /
  `HasNewUnlock` via `AdventureProgressStore.unlockSeen`.
- Per-node optional PNGs: locked, unlocked-not-beaten (existing Map
  sprite), beaten, and save-slot (`LoadMapSlot` / `LoadMapUnlock`).

Do not mark resolved until in-game confirm of: gated polaroid plays the
unlock cinematic once; gold arrow hovers on a Lab polaroid with an
active run; locked / unlocked / beaten art swap; save slot uses the
authored thumbnail instead of white.

**In-game 0.12.262:** switching to the Owner atlas NREd in
`AdventurePolaroid.CenterCameraOnAdventureJustUnlocked` from
`SpawnClone` (vanilla FindObjectOfType with no null check). Populate
aborted, so the Lab polaroid never appeared. 0.12.263 stops calling
that from spawn, guards the vanilla method, and isolates spawn failures
so one clone cannot wipe the atlas.

**In-game 0.12.264:** a new save no longer inherits beaten/unlock art
(guid-bound sidecar). Beating adventure 1 still returned to the vanilla
atlas with no unlock cinematic, and the gold arrow stayed missing.

**Fix applied** (LokrLab 0.12.265):

- Returning from a run restores the last viewed / polaroid-started
  atlas (`AtlasUnlockRules.ResolveReturnAtlasId`) instead of forcing
  vanilla on every `krlegendsatlasscreen` load. Lab unseen ids are
  appended against that atlas, so `HasNewUnlock` / `ShowUnlocks` can
  fire before polaroid `Start`.
- Gold arrow: `Content` was deactivated as a "Forest photo" node, which
  hid `Enabled` (`Asst_SelectAdventure01`) — not a Unity layer bug.
  Content stays up; only non-overlay children hide; stamps skip overlay
  names/sprites and raise Content/`Enabled` in sibling order.

**In-game 0.12.265:** beating adventure 1 restored the Owner atlas and
the unseen-unlock card / camera pan ran. The padlock sprite and
Unlocking polaroid animation stayed invisible (map PNG was stamped onto
`AdventureLocked` / `AdventureUnlocking`, and `Content` was raised in
front of them). Owner atlas camera started at `ZoomMax` (full backdrop),
farther out than vanilla; the unlock tween's mid-range zoom looked
correct. Switching atlases mid-unlock on vanilla looped Unlocking.

**Fix applied** (LokrLab 0.12.266):

- Do not stamp unlock FX canvases; raise them above Content; hide
  Forest leftover `AdventureUnlocked`.
- Owner resting zoom is vanilla's unlock formula
  `ZoomMax - (ZoomMax - ZoomMin) / 2`.
- Cycle arrows are disabled while `UIUnlockReward` is open or any
  polaroid `IsUnlocking`.

**In-game 0.12.266:** padlock still invisible. Owner zoom started closer
but unlock zoomed in further and stayed there (switch-and-back reset
it). Save load opened the last Owner atlas. Atlas arrows unlocked
before the padlock clip finished; switching then looped Unlocking.

**Fix applied** (LokrLab 0.12.267):

- Padlock canvases (`AdventureLocked` / `AdventureUnlocking`) are not
  moved under `__lokrVanillaAtlasRoot`. Unlocking polaroids stay active
  across atlas switches until `FinishedUnlocking`, then retire if they
  are off-atlas. Arrows only lock while the reward card is open.
- Save load / new game (`MetagameManager.StartGame`) forces vanilla.
- After padlock Unlocking finishes on an Owner atlas, zoom and pan
  restore to the pre-unlock rest pose.

**In-game 0.12.267:** swapping away mid-padlock and back still looped
the open-lock clip on vanilla (keep-alive paused Unlocking so the
animation event never fired).

**Fix applied** (LokrLab 0.12.268): an atlas-arrow switch force-completes
any `IsUnlocking` polaroid (`SetUnlockedState`, hide padlock canvases,
`FinishedUnlocking`) before roots are deactivated.

**In-game 0.12.268:** swap mid-padlock and back still looped. Split out
and deferred —
[`atlas-switch-loops-unlocking-padlock.md`](../unresolved/atlas-switch-loops-unlocking-padlock.md).
Does not block gameplay.

Do not mark this file resolved until in-game confirm of the remaining
unlock-art items (padlock visible on a Lab polaroid; gold arrow; locked
/ unlocked / beaten art; save-slot thumbnail).

## Unit tests

- `AtlasUnlockRulesTests.IsUnseenUnlock_RequiresGatedCompletedAndUnseen`
- `AtlasUnlockRulesTests.AppendUnseenUnlockAdventureIds_SkipsAlwaysUnlockedAndSeen`
- `AtlasUnlockRulesTests.ResolveArtState_LockedUnlessUnseenUnlock`
- `AtlasUnlockRulesTests.ResolveMapSpriteFile_FallsBackToUnlocked`
- `AtlasUnlockRulesTests.ResolveSlotSpriteFile_PrefersSlotThenMapThenBrief`
- `AtlasVanillaRootRulesTests.IsForestPhotoNode_MatchesLandscapeOnly`
- `AtlasVanillaRootRulesTests.IsPolaroidOverlayName_MatchesGoldArrow`
- `AtlasMapRulesTests.ResolveRestingZoom_MatchesVanillaUnlockTweenFromMax`
- `AtlasUnlockRulesTests.ShouldBlockAtlasSwitch_WhenRewardWindowOpen`
- `AtlasUnlockRulesTests.ShouldForceCompleteUnlockOnSwitch_OnlyWhenSwitching`
- `AtlasVanillaRootRulesTests.IsPolaroidUnlockFxName_MatchesLockCanvases`
- `AtlasFileModelTests.RoundTrip_PreservesExtensionModeAndNodes`

Date: 2026-08-26
