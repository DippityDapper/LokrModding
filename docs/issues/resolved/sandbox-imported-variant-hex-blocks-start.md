# Imported vanilla encounter Sandbox Start fails silently on variant hexes

Area: LokrLab Encounter Sandbox (`EncounterPlayRules.CanStart`,
`EncounterPlacementRules.DuplicateHexId`)
Status: resolved

As of 2026-08-17: importing `combat_woodscrossroads` (4 hero spawn
points, 16 enemies, 4 quest-variant groups) then clicking Start sandbox
does nothing visible and writes no BepInEx error. Setup preview loads
fine. The BepInEx log ends after Setup unload (`ProjectileViewManager
disabled`); there is no `Sandbox: starting encounter` line.

Woods Crossroads has no real GoodSide combatants, so Start opens a
character picker first (easy to miss; previously no log). After a pick,
`CanStart` still treated every same-hex variant alternate as a
duplicate and `SetStatus("… share a hex")` with no log. Spawn already
skips inactive members (`EncounterVariantRules.IsActiveMember`);
validation did not.

The `CanvasHUDBars` inactive coroutine during Setup is a separate HUD
hide; it is not what blocked Start.

Suggested fix: `DuplicateHexId` (and Setup `CanPlace`) ignore inactive
variant members and same-group alternates. Log CanStart rejections and
the spawn-point picker. Confirm Woods Crossroads Start sandbox after
picking a Character Lab project actually embeds the fight.

## Unit tests (unresolved-tested)

Moved: 2026-08-17
Tests:
- LokrModding.Tests.Lab.EncounterPlayRulesTests.CanStart_SameHexVariantGroup_SucceedsWithFill
- LokrModding.Tests.Lab.EncounterPlacementRulesTests.DuplicateHexId_SameVariantGroup_IsNotDuplicate
- LokrModding.Tests.Lab.EncounterPlacementRulesTests.DuplicateHexId_UngroupedOnActiveHex_IsDuplicate
- LokrModding.Tests.Lab.EncounterEditRulesTests.CanPlace_SameVariantGroupHex_Succeeds
Confirmed in-game 2026-08-17.

Resolved: 2026-08-17

Resolution: DuplicateHexId / CanStart skip inactive quest-variant members and same-group alternates. Woods Crossroads Sandbox Start after picking a Character Lab project embeds the fight. LokrLab 0.12.132.
