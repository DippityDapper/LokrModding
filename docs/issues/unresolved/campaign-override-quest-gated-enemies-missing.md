# Campaign override: quest-gated enemies never spawn

Area: LokrLab Encounter campaign override (`EncounterSpawnContext.Campaign`,
`EncounterCampaignOverridePatch`)
Status: unresolved

As of 2026-08-18 (LokrLab 0.12.135): start a real adventure fight on a
locked imported room whose enemies are named Variants with
`questContext` (Woods Crossroads: `variant=1` through `variant=4`). The
override logs, two ungrouped villagers spawn, and the fight ends in
instant victory. Log:

```
EncounterCampaignOverridePatch: 'combat_woodscrossroads' is locked by ... -- overriding this fight.
EncounterCinematicTags: tagged ... villager02
EncounterCinematicTags: tagged ... villager01
Could not find cinematicEntity with cinematicId: orcWarrior01
...
ACHIEVEMENT-INCREMENT: unharmed_combat_spree
```

Vanilla `EncounterDefinition.CheckCanSpawn` reads
`MetagameManager.instance.EncounterManager.QuestStatus.context.GetObject(key)`
(`SerializableAbilityContext`). Phase 25's campaign eval looked for an
`IDictionary<string,string>` named `questContext` on `MapQuestStatus`.
That field does not exist — the bag is `context` — so `QuestValues` was
always null, every quest-gated row failed, and ungrouped decorations
were the only things left.

Intended fix (LokrLab 0.12.136): copy `QuestStatus.context` into the
eval bag (stringify int/float items so `variant=1` still matches), use
`EncounterManager.IsInQuest` and `MapManager.DarknessLevel`, and log
when the bag is missing or zero combatants pass.

Reproduce: lock an imported Woods Crossroads, start that fight from a
campaign save. Enemies for the live `variant` value should spawn.
Cinematic ids `orcWarrior01` / `orcArcher01` / `goblin01` should
resolve.

Do not mark resolved until a running campaign fight on that locked room
has enemies.
