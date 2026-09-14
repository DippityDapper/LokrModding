# Adventure quest win-reward cinematic crashed resolving `itemChance` config key

Area: `AdventureQuestBuilder`/`AdventureQuestResultProvider` (LokrLab).
Status: resolved

As of 2026-08-22 (LokrLab 0.12.211): Stage 0 of the
[Finish Adventure Creator](../../roadmaps/started/adventure-creator.md)
plan asked to play-test Phase 7a-i's reward tiers by winning a
Lab-substituted `combat_wolfRoad` fight. The user won the fight, got no
rewards, and the adventure map soft-locked (could not move to other
nodes). `LogOutput.log` showed:

```
ScriptRuntimeException: cannot convert a boolean to a clr type System.Int32
  ... ScriptToClrConversions.DynValueToObjectOfType
  ... AdventureQuestBuilder.ResolveIntConfig
  ... AdventureQuestResultProvider.AddItemReward
  ... AdventureQuestResultProvider.Get
  ... CinematicMapHelper.InstantiateResults
  ... CinematicMapHelper.ShowRewards
```

**Root cause**: vanilla's `Config` key `rewards.itemChance.mid` is a
coin-flip authored as a Lua closure returning a real `bool` — confirmed
against the dumped `sample-WolfRoad.lua.txt`:
`quantity = || config.rewards.itemChance.mid() and 1 or 0`. The `and 1
or 0` conversion happens in the *calling* Lua, not inside the config
closure itself. `AdventureQuestResultProvider.AddItemReward` called
this key through `AdventureQuestBuilder.ResolveIntConfig`, which
requests `Config.GetConfig<Func<int>>(key)` — MoonSharp's
`RegisterSimpleFunc<T>` converts the closure's return value to
whatever `T` the caller asks for via `DynValue.ToObject<T>()`, and
converting a `bool` `DynValue` to `System.Int32` throws instead of
implicitly converting the way Lua's own `and`/`or` would. This crashed
`NewMapManagerComponent`'s `RunCinematicCoroutine` partway through
`onWinCombat`'s `ShowRewards`, before the reward results were fully
built and before whatever vanilla bookkeeping marks the quest/node
complete ran — explaining both the missing rewards and the soft-lock.

**Fix applied**: added `AdventureQuestBuilder.ResolveBoolConfig`
(requests `Func<bool>` instead of `Func<int>`) and switched
`AdventureQuestResultProvider.AddItemReward`'s gate check to use it.
Also added a dev-only `AdventureQuestBuilder.DebugForceComplex`
override (exposed via a new SRDebugger `AdventureCheats > RewardTier`
dropdown, `AdventureRewardTierCheatsPatch`) so a tester can force the
simple/complex reward branch without needing to actually level a real
party past `starLimit.normal` — `PartyStars` is real save progression,
not something safe to fake by mutating hero data mid-test.

469/469 xUnit passing (no new test: exercising the real MoonSharp
`Config`/`ScriptHelper` conversion path needs the live Lua runtime, not
mockable from the Unity-free test project); LokrLab bumped to 0.12.212;
deployed DLL confirmed fresh post-build.

Resolved: 2026-08-22

Resolution: confirmed in-game. The user re-won the same
`combat_wolfRoad`-labeled node with the new `RewardTier` cheat and
reported the complex tier paid out more XP and gold than the simple
tier, with no crash and no soft-lock either time — validating both the
`ResolveBoolConfig` fix and the difficulty-split reward wiring end to
end.
