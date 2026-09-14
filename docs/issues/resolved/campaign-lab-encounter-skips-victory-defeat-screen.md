# Campaign Lab encounter skips the in-fight victory / defeat screen

Area: `LevelManager.FightEndedHandler`, Lab campaign substitution
(`AdventureQuestEncounterOverridePatch`, `EncounterFightEndCinematics`,
`SandboxFightControls.EnsureFightHud`)
Status: resolved

As of 2026-08-24: winning or losing a Lab encounter in a real save
ends the fight immediately — no in-encounter victory or defeat
screen. Adventure-level victory / defeat (map rewards, then the
adventure victory window on a boss) still works.

Vanilla `LevelManager.ShowVictoryCoroutine` / `ShowDefeatedCoroutine`
run `GetCinematic("OnEnd")` / `GetCinematic("OnLose")`. Those
sequences are what show the in-room banner
(`CinematicHelper.ShowFightResume` / `ShowDefeated`) and wait for
Continue.

Distinct from
[`lab-boss-win-returns-to-map.md`](lab-boss-win-returns-to-map.md)
(which is the adventure-end destination after rewards).

## Why 0.12.256 was not enough

That build stamped missing `OnEnd` / `OnLose` after
`LoadEncounterLogic`. In-game (polaroid Lab encounter `test_ageb8x`,
quest `lab_quest_1` on `fighttesterempty`):

- Boot: LoKR Lab v0.12.256
- `stamped default OnLose` fired; **OnEnd was not stamped** (host Lua
  already had the key)
- Two wins: last combat line → `transitionscene` → map rewards. **No
  `RunCinematic - PRE` between fight end and the scene change.** OnStart
  had logged PRE at load, so `runCinematics` was true at fight start.
  No NRE at fight end.

Two separate misses:

1. **HUD restore cleared `runCinematics`.** Lab OnStart (and any later
   trigger cinematic) ends in `SandboxFightControls.EnsureFightHud`,
   which always set `LevelManager.runCinematics = false` so embed HUD
   would stay up. `ShowVictoryCoroutine` then skipped `OnEnd` entirely.
   That flag must stay true on a campaign fight; clear it only while
   `EmbeddedFightHost.IsActive`.
2. **Host `OnEnd` on empty-arena templates is tester Lua**, not the
   author's. Additive-only stamping left that key in place. Empty-arena
   Lab hosts now replace `OnEnd` / `OnLose` with `ShowFightResume` /
   `ShowDefeated`. A locked vanilla room that already has those keys is
   still left alone.

Resolved: 2026-08-26

Resolution: LokrLab 0.12.257. Campaign fights no longer clear
`runCinematics` from `EnsureFightHud`; empty-arena Lab hosts replace
tester `OnEnd`/`OnLose` with `ShowFightResume`/`ShowDefeated`. Confirmed
in-game same day: the in-fight victory / defeat banner plays on battle
end.

## Unit tests (unresolved-tested)

Moved: 2026-08-25
Tests:
- LokrModding.Tests.Lab.EncounterFightEndCinematicsRulesTests.NeedsOnEnd_LabEmptyArenaOrMissingKey
- LokrModding.Tests.Lab.EncounterFightEndCinematicsRulesTests.NeedsOnLose_LabEmptyArenaOrMissingKey
- LokrModding.Tests.Lab.EncounterFightEndCinematicsRulesTests.SuppressVanillaEndCinematics_OnlyWhileEmbedIsActive
