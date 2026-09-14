# Atlas polaroid starts an empty Forest map instead of the Lab adventure

Area: `AdventureMapPreparePatch` (LokrLab).
Status: resolved

As of 2026-08-24 (LokrLab 0.12.227): from the real atlas, switching to a
modded Owner atlas and selecting a Lab-authored adventure loaded an
empty base-game Forest map (Forest backdrop and Forest node slots, no
authored nodes/roads/quests). Embedded Lab Play of the same adventure
was already correct.

**Root cause**: Phase 5's `AdventureMapPreparePatch` rewrote the host
`mapPrefab` (Forest) only when `LokrLabApi.CurrentSession` was an
`AdventureSession` with `AuthoredMap`. A real polaroid uses vanilla's
own `SelectAdventure` → `AdventureStartNew` and never opens a Lab
session, so `PrepareNodes` left Forest's graph in place. The assigner
still injected the Lab adventure's own node ids, which do not exist on
Forest — Forest nodes fell through to the reserved empty quest group.

**Fix applied** (LokrLab 0.12.228): the patch now stamps an authored
layout on a live map load. Embedded Play still prefers the open
session; a polaroid start uses the on-disk project for
`GameManager.CurrentAdventure`. Polaroid clones also set
`adventureId` before `SetActive(true)` so `AdventurePolaroid.Start`
sees the Lab id.

**Retest 2026-08-24 (0.12.228 still failed):** on-disk data is correct
(Owner atlas `atlas_n1adxk` node `adventure_1` → `test_cwykzd`; that
adventure is `authoredMap: true` with `start`/`boss` and a road).
`LogOutput.log` loaded 0.12.228 and
`startedAdventure - adventureId=test_cwykzd`, then only
`Processing Node start` (Forest has a `start` node; the Lab `boss`
never appeared). The 0.12.228 live-map gate required
`MonoSingleton<NewMapManagerComponent>.IsInstanceValid` and
`Instance.map == map`. The same log already warned
`cant find a gameobject of instance NewMapManagerComponent` on the
atlas scene; a missing/stale singleton then skipped the rewrite.

**Fix applied** (LokrLab 0.12.229): live-map detection is
`GetComponentInParent<NewMapManagerComponent>()` on the map instance
(discovery prefabs have no such parent). An info line logs when the
authored layout is actually applied.

See [adventure-creator.md](../../roadmaps/started/adventure-creator.md)
Phase 5 and [atlas-creator.md](../../roadmaps/started/atlas-creator.md).

## Unit tests (unresolved-tested)

Moved: 2026-08-24
Tests:
- LokrModding.Tests.Lab.AdventureMapRulesTests.TryResolveAuthoredLayout_PlaySessionWinsOverDisk
- LokrModding.Tests.Lab.AdventureMapRulesTests.TryResolveAuthoredLayout_PolaroidStartUsesDiskWhenPlayIsNotActive
- LokrModding.Tests.Lab.AdventureMapRulesTests.TryResolveAuthoredLayout_ReusedPrefabSessionFallsThroughToDisk
- LokrModding.Tests.Lab.AdventureMapRulesTests.TryResolveAuthoredLayout_FalseWhenNeitherIsAuthored

Resolved: 2026-08-24

Resolution: confirmed in-game. From a modded Owner atlas, selecting the
Lab adventure applied the authored layout (`Adventure map: applied
authored layout for 'test_cwykzd'.`), walked start → boss, and loaded
the boss encounter. A later black screen after that fight's intro
cinematic is a separate issue
([`wolfroad-intro-cinematic-black-screen.md`](../resolved/wolfroad-intro-cinematic-black-screen.md)).
