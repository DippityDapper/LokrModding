# Winning the boss node did not end the Lab adventure

Area: `AdventureQuestBuilder` onWinCombat (LokrLab).
Status: resolved

As of 2026-08-24 (LokrLab 0.12.230): a Lab-authored adventure started
from a modded Owner atlas walked `boss`, won vanilla `combat_wolfRoad`
(C# `WolfRoad` port), collected map rewards, and stayed on the map.
The user expected the reserved boss node to end the run.

`LogOutput.log` after the win:

```
Scene loaded: krlegendsmap_roguelike
Adventure map: applied authored layout for 'test_cwykzd'.
UIMapNavController: changing state from BUSY to REWARDS
AfterCombatResultCinematic: WIN
```

On-disk `test_cwykzd` assigns `quest_1` → `WolfRoad` to the `boss`
node. That is a pooled combat quest, not Forest's forced boss quest
(`KrumThrone`).

**Root cause:** vanilla adventure-end is quest-authored, not
node-authored. `WolfRoad.onWinCombat` is `ShowRewards` only. Forest
never puts WolfRoad on `boss`; it forces `KrumThrone`, whose
`onWinCombat` is `GoToNextAdventure()` (vanilla's Forest→metagame hub
chain). A Lab map can put any combat quest on `boss`.
`AdventureQuestBuilder` copied WolfRoad's win cinematic for every
Lab-built combat quest, so a boss-node win paid out and returned to
the map.

**Fix applied** (LokrLab 0.12.231): after `ShowRewards`,
`onWinCombat` also `GoToVictoryScreen` when
`CinematicMapHelper.IsNodeBossI()` is true (`LastNodeVisited ==
"boss"`). That is the victory scene (Done returns to `atlasGame`),
not `GoToNextAdventure` -- a Lab adventure is not on vanilla's
metagame-N chain. Mid-map WolfRoad (vanilla Forest) is unchanged.

See [adventure-creator.md](../../roadmaps/started/adventure-creator.md)
Phase 7a (boss shape vs pooled combat).

## Unit tests (unresolved-tested)

Moved: 2026-08-24
Tests:
- LokrModding.Tests.Lab.AdventureQuestOnReachRulesTests.EndsAdventureOnWin_OnlyTheReservedBossNode

Resolved: 2026-08-24

Resolution: confirmed in-game. Winning WolfRoad on the Lab `boss`
node paid rewards, then opened the victory screen and returned to the
atlas. Combined with the polaroid authored-map start
([`atlas-polaroid-starts-empty-forest.md`](atlas-polaroid-starts-empty-forest.md))
and the intro cinematic
([`wolfroad-intro-cinematic-black-screen.md`](wolfroad-intro-cinematic-black-screen.md)),
a modded Owner atlas can start a Lab-authored adventure and play it
through to victory. Atlas Phase 1 (beat one polaroid to unlock
another) is a separate remaining checkpoint.
