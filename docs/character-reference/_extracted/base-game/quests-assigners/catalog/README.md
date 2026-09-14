# Vanilla quest-assigner catalog

Working cache for [Adventure Creator](../../../../../roadmaps/started/adventure-creator.md)
Phases 1e–1i. Regenerable; do not dump the full 32–46 KB per-campaign
assigner files or the hundreds of `Balance/QuestsDefinitions` Lua
scripts back into git.

## Files

| File | What |
|---|---|
| `AdventuresConfig.txt` | Identity/unlock JSON (`Balance/Adventures/AdventuresConfig`) — 6 ids |
| `questAssigner-roguelike.txt` | Default `GameManager.Assigner` — include-list of the 5 campaign files |
| `questAssigner-default.txt` | `{ "parent": "questAssigner-roguelike" }` |
| `questAssigner-forest-head.txt` | First ~160 lines of `questAssigner-forest` (identity, globals, `newMapGenerationConfig`) |
| `sample-IntroForest.lua.txt` | Start-node cinematic quest (no combat) |
| `sample-WolfRoad.lua.txt` | Typical pooled combat quest (encounters + variant roll + rewards) |

## Reproduce

```bash
GAME="$HOME/.local/share/Steam/steamapps/common/Legends of Kingdom Rush"
CLI="$HOME/dev/lokr-modding/lokr-modding/AssetStudioModCLI/AssetStudioModCLI_net9_linux64/AssetStudioModCLI"
DEST="/tmp/lokr-adventure-balance"

# TextAssets in resources.assets have empty Container paths — filter by name.
DOTNET_ROLL_FORWARD=LatestMajor "$CLI" "$GAME/legends_Data/resources.assets" \
  -m export -t textAsset --filter-by-name "questAssigner" -g none -o "$DEST/assigners" -r

DOTNET_ROLL_FORWARD=LatestMajor "$CLI" "$GAME/legends_Data/resources.assets" \
  -m export -t textAsset --filter-by-name "AdventuresConfig" -g none -o "$DEST/adventures" -r
```

Seven assigner names: `questAssigner-roguelike` (default), `-forest`,
`-mountain`, `-wasteland`, `-silveroak`, `-tutorial`, `-default`.
`ResourcesWrapper.Load<TextAsset>("Balance/QuestsAssigners/<name>")`
loads them by those names.

## Headline facts

- Six `AdventureDefinition`s: `tutorial`, `forest`, `mountain`,
  `wasteland`, `silveroak`, `arena`. `arena` is identity-only — it has
  no assigner entry (separate arena mode). Unlock is a linear
  achievement chain (`after_tutorial` → forest → mountain → …).
- Default assigner is an include-list, not a content file. Each
  campaign file holds **one** `AdventureConfig`.
- Forest: `mapPrefab` = `MapContentZogMapWIP`, 53 nodes (23 terminal +
  30 hyphenated intermediates), 15 quest groups, `newMapGenerationConfig.enabled
  = true`, `emergentInterruptChance = 0.75`.
- Shipped `globalQuests` never include `darkness_cost` /
  `check_darkness_rising` / `darkness_effects` — those three are
  commented out in the JSON. Matches `DarknessGlobalQuestsPatch`.

Phase 7 research (2026-08-19) exported additional named TextAssets
(`LootTables`, `Config`, representative quest Lua, `questAssigner-forest`)
to `/tmp/lokr-quest-research/` only — do not check those dumps in.
Writeup lives on [adventure-creator.md](../../../../../roadmaps/started/adventure-creator.md)
Phase 7.
