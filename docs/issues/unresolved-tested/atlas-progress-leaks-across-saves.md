# Atlas unlock art leaks across new saves in the same slot

Area: `AdventureProgressStore`, `AtlasUnlockRules` (LokrLab)
Status: unresolved-tested

As of 2026-08-26 (LokrLab 0.12.263): starting a new save and opening a
modded Owner atlas showed test adventure 1 with the unlocked-beaten
sprite and test adventure 2 already unlocked. That is leftover Lab
progress from an earlier save in the same slot, not a PNG assignment
bug.

`AdventureProgressStore` wrote `Mods/LokrLab/LokrAdventureLab/_progress/slot_<n>.json`
keyed only by slot index. Vanilla `SaveGame.saveGuid` is the stable
identity of a save in that slot (`revGuid` changes on every
`CreateSaveGame`). Deleting or overwriting the slot did not clear the
sidecar, so a new game reused beaten / unlock-seen flags.

**Fix applied** (LokrLab 0.12.264):

- Persist `saveGuid` in the sidecar. Load treats a missing or
  mismatched guid as empty progress (pre-0.12.264 files have no guid
  and are discarded).
- Harmony postfix on `SaveGameManager.DeleteSlot` deletes that slot's
  sidecar.
- Writes are skipped when no live `SaveGuid` is available.

Same build also moves each Adventure Node's PNGs into
`nodes/<nodeId>/` (`brief.png`, `map.png`, `map_locked.png`,
`map_beaten.png`, `slot.png`). Opening or saving an Atlas project
migrates leftover root `node_<id>_*.png` files; runtime load still
accepts the old names until that migrate runs.

Do not mark resolved until in-game confirm: a brand-new save on a
previously used slot shows adventure 1 unlocked-not-beaten (or
whatever its empty-requirement art is) and adventure 2 locked, with
no beaten sprite until that node is won on the new save. Also confirm
Lab File → Save puts each node's PNGs in `nodes/<nodeId>/`.

See [atlas-creator.md](../../roadmaps/started/atlas-creator.md).

## Unit tests

- `AtlasUnlockRulesTests.SidecarMatchesSave_RequiresBothGuidsAndEquality`
- `AtlasMapRulesTests.SpriteFile_UsesPerNodeFolder`
- `AtlasMapRulesTests.TryMapLegacySpriteFile_RewritesRootNames`
- `AtlasMapRulesTests.TryMapCanonicalToLegacy_RoundTripsFolderPaths`
- `AtlasMapRulesTests.AddSpriteLookupRelatives_IncludesLegacyAndCanonical`
- `AtlasMapRulesTests.TryRenameNode_RewritesSpriteFieldsIntoNewFolder`

Date: 2026-08-26
