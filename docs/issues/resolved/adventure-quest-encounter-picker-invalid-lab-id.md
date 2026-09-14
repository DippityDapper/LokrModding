# Lab-authored quest's Encounter picker offered invalid Lab Encounter ids, crashing the fight load

Area: Adventure Creator Phase 7a-i, Quests Setup folder's `Encounter` dropdown (`AdventureEncounterCatalog`).
Status: resolved

As of 2026-08-19: setting a Lab-authored quest's `Encounter` field to a Lab
Encounter project's own folder id (offered by the same dropdown as real
vanilla room names) and playing the quest produced an infinite loading
screen plus a logged error. `LevelRoom.CreateEncounterTemplateDef`
resolves each `MapQuestStatus.encounters` entry via exact-name lookup
into the real `templates` asset bundle
(`AssetBundleManager.LoadAsset<GameObject>("templates", templateTypeName)`)
-- a Lab Encounter project's own id is never a valid bundle asset name
there, so `templateType.GetComponent<TiledMap>()` NREs on the resulting
null.

Suggested fix: restrict the picker to curated real vanilla room names
only; a separate, later-added `LabEncounterId` field (Phase 7b) is the
correct way to reference a Lab Encounter project directly.

Resolved: 2026-08-19

Resolution: `AdventureEncounterCatalog.Options` now offers curated
vanilla room names only (`combat_wolfRoad`); `LiveLabEncounterIds`/
`LabEncounterOptions` moved to a separate, dedicated `LabEncounterId`
field instead. Confirmed in-game (LokrLab 0.12.171): the fight loads
without the NRE.
