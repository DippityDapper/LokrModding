# Adventure Creator

**Status:** Started — Phase 1a (research vanilla adventures) done
2026-08-18. Phase 1b/1c (authoring feasibility, Harmony patch plan)
also done 2026-08-18, same research pass. Phase 1d (research: a
from-scratch map layout, not reused vanilla art) done 2026-08-18 at the
user's request — the goal is full custom map visuals, not permanently
deferred; see Phase 1d for the real feasibility split (background/nodes
high, road-curve authoring genuinely new UI work). Phases 1e–1i
(the remaining research Phase 1a deferred and Phase 2 was blocked on:
real assignment JSON, `newMapGenerationConfig`, MapManager / quest
registration, emergent interrupts, quest-behavior field catalog) done
2026-08-18, research only, no code. Phase 1j (atlas / adventure-select
screen — how a player reaches an adventure, adding a polaroid to the
vanilla atlas, and a wholly custom atlas) done 2026-08-18 at the user's
request, research only. Phase 1k (screen-anchored left/right arrows to
switch between atlases) done 2026-08-18, also at the user's request —
new Lab-side UI with no vanilla precedent; reuses `LokrModMenu`'s
overlay pattern and Phase 1j's not-yet-built atlas-population
operation. **Phase 2 (design gate) locked 2026-08-18** — schema,
project-type shape, and v1 scope line are set. Atlas integration
(Phase 1j/1k) is explicitly excluded from this lock, not merely
deferred by priority — real research gaps remain there (exact polaroid
positions) that Phase 2 could not resolve. **Phase 3 (project type
registration + save) code complete 2026-08-18**, LokrLab 0.12.144 —
type registered, `AdventureFileModel`/`AdventureSession` with
save/dirty wiring, Node Tree + bare Setup summary; 302/302 xUnit tests
passing. **Confirmed in-game 2026-08-18** — Project Browser lists
Adventure, create/open/save/delete all work. No Play workspace yet
(needs the Phase 1c campaign-injection Harmony patches, not built this
pass). **Phase 3a (node auto-scaffold + inline editing) confirmed in-game
2026-08-18**, LokrLab 0.12.145 — real node/quest-group rows in the
Node Tree, `MapNodesHelper.PrepareNodes`-based discovery on `mapPrefab`
selection; 305/305 xUnit tests. Discovery deliberately leaves every
new node's `questGroup`/`forcedQuest`/`quests` blank (see the doc's own
note below) — confirmed as intended, not a bug. **Phase 3b (Play
workspace + the two campaign-injection Harmony patches) code complete
2026-08-18**, LokrLab 0.12.148 — a real launch (not an embed) via
`AdventurePlayLauncher`, plus additive postfixes on
`MapQuestAssignerPerNodeList`'s constructor and `AdventureManager.Init`
that inject every Lab-authored adventure into vanilla's own loading
pipeline; 305/305 xUnit tests (no new pure-C# domain code this pass).
**Not yet confirmed in-game** — needs the user to actually play a
Lab-authored adventure end to end. **Phase 4 (embedded Play + dedicated
Lab-test slot) confirmed in-game 2026-08-18**, LokrLab 0.12.149 — Play is
an in-shell hole (no `CloseTo` launch). Isolation uses save slot 99
via `SaveGameManager.SetActiveSlot`; the player's in-memory save is
snapshotted before the switch and loaded back on Stop / tab leave /
Lab close, so slot 1 is never written. Map ↔ fight transitions are
redirected to additive `EmbeddedSceneHost` loads; victory/defeat
reload the map; atlas/title stop Play. 325/325 xUnit tests (20 new
`AdventurePlayRules` cases). In-game: map embed started
(`test_adventure_k5twkp`), nodes `start` / `start-plains1` / `plains1`
processed, Stop restored the metagame. Slot-99 `KREQ_ERR_CLOUD_REMOTE_CHANGED`
lines are vanilla cloud-sync noise (`LOCAL_NEWER`, local save already
succeeded), not a Lab failure. **Phase 5 (from-scratch map editor) code complete 2026-08-18**,
LokrLab 0.12.150 — schema v2 authored map (positions, straight roads,
camera bounds) with `mapPrefab` kept as host art; Setup board
(Select / Place / Connect); Play rewrites the host `MapContentData`
before `PrepareNodes`. Existing v1 projects keep working as reused
prefabs until converted. Custom background image shipped in 0.12.152; 0.12.153 keeps its
aspect, strips host backdrop/props/decor, fixes Connect, and adds
Setup pan/zoom. Node markers switched to the real shared node-slot
sprite at Play scale in 0.12.160 (found by dumping the `scenario`
bundle's own asset catalog, not guessing). **Confirmed in-game
2026-08-18** — an authored map played end to end through embedded Play:
nodes reachable, roads walkable, boss node reached. Per-node kind-icon
picker done in 0.12.162 (schema v2 `Kind` field, dropdown, Setup-board
flag overlay; Setup-board-only, no runtime effect). **Confirmed
in-game 2026-08-18** — flag icons render correctly on the Setup board.
**Curve editor shipped 2026-08-19**, LokrLab 0.12.163: Select clicks a
road to add a Hermite handle, drag to bend, right-click to remove;
Play samples the same curve into `cachedPath` + spline knots. Empty
`points` keeps the original five-point straight lerp. **Confirmed in-game
2026-08-19.** **Quest assignment pickers shipped 2026-08-19**, LokrLab
0.12.169: node inspector uses a vanilla quest catalog (live
`MapManager` ids unioned with a curated fallback) for Forced quest /
Default quest, a Quest group dropdown of the project's named pools, and
a one-line Play-fallback summary. Kind filters the Forced list and can
select a same-named pool. **Phase 7 (custom / Lab-authored quests)
raised 2026-08-19** at the user's request — research already sat in
Phase 1i (field catalog) and Phase 1g (injection hook); **research
pass done 2026-08-19** (quest/loot Lua + C# loaders); not designed,
no schema, no code. This is the track that lets a node run a Lab
encounter with Lab-authored rewards instead of a vanilla quest id.
**Phase 6 (tavern / recruit-node
hero pools) raised 2026-08-18** at the user's request, research done,
not designed — vanilla's tavern recruit list is hand-written twice per
hero inside each tavern's own Lua script (an availability scan plus a
matching dialog branch), unrelated to `CharacterAPI.BuildingHeroRoster`;
the old mod added heroes by hand-duplicating the whole ~1110-line
script per tavern, non-composably across mods. **Refined 2026-08-18**
with a concrete user spec: recruit fields live on the character
(`CharacterAPI`, not the tavern), with an All / Whitelist / Blacklist
availability mode and a per-tavern dropdown revealing that tavern's own
properties. Tavern identity is confirmed to be the vanilla quest id
(`TavernNew`/`SilveroakTavern`/`WastelandTavern`/`SecondWind`, list not
exhaustive). This reframes the mechanism toward one generic,
tavern-id-parameterized Lua template plus a character-side registry —
which would also give a Lab-authored custom tavern node real recruit
behavior with no Lab-authored Lua at all — instead of per-tavern
text-splicing. **Schema locked and Phase 6a shipped 2026-08-18**
(`LokrCharacterLoader` 1.1.19) after an exhaustive read of
`TavernNew.lua` (all 1110 lines) plus the hero-create/store-cost code
paths, per the user's "whatever can be manipulated... and other useful
properties, like recruit cost" — dialog text, gold/gem cost (a real but
dead 50/100 cost tier already sits unused in vanilla's own script),
achievement gate, cross-hero-tag gate, weight, and a tavern-level
offer count, plus the All/Whitelist/Blacklist mode the user specified.
`RecruitConfig`/`RecruitPropertySet`/`RecruitPoolRegistry` are built
and tested, riding on the existing `legend_*.json`/`companion_*.json`
roster convention. **Phase 6b (tavern injection) also shipped same
day**, `LokrCharacterLoader` 1.1.24, 379/379 xUnit — a verified
two-anchor text-splice (checked against the real
`TavernNew`/`SilveroakTavern`/`WastelandTavern` scripts, not just a
synthetic fixture) adds one shared "meet some travelers" recruit
option via `CharacterAPI.ResolvingScript`, fail-safe by construction
(any missing anchor leaves the vanilla script untouched). **Confirmed
in-game 2026-08-18** — the option appears at TavernNew and offers the
registered recruit, after two same-day fixes (roster-id vs.
archetype-id mismatch; wrong `Resources.Load` pattern for the original
script). **Superseded same-day by Phase 6c**, `LokrCharacterLoader`
1.1.26 (after one same-day fix), 384/384 xUnit — a full C# port (no
Lua at all for the injected content) that folds recruits directly into
vanilla's own "Ask for recruits." flow instead of a separate option,
with cost/dialogue now actually functional; the first instance of a
new standing long-term principle (port a vanilla Lua system to C# when
building real extension work on top of it — see
[custom-scripting-survey.md](../not-started/custom-scripting-survey.md#long-term-direction-port-vanilla-lua-to-c-on-touch-not-upfront)).
**Confirmed in-game 2026-08-18.**
**Raised:** 2026-08-18 — the user's overall goal is Custom Adventures;
Encounter Creator (v1 through Phase 25) and
[vanilla-encounter-edit.md](vanilla-encounter-edit.md) (Phases 1–5,
guarded campaign override) are both confirmed in-game, so
`extensions.md`'s stated gate for starting this track ("after
Encounter Creator + vanilla-edit research") is met.
**Owner:** LokrLab suite (new project type, same shape as Character /
Ability / Encounter) plus `LokrCharacterLoader` for any shared
resolver-style hooks, mirroring how Encounter Creator is owned.

See also [custom-scripting-survey.md](../not-started/custom-scripting-survey.md)
(area #4 Quests, #3 map cinematics, #5–#11 the systems a quest can
reach into), [extensions.md](../not-started/extensions.md) (names this
track and its dependency order), and
[encounter-creator.md](encounter-creator.md) (Phase 3's "keep template
art" host-prefab decision is the direct precedent this doc's own
Phase 1b conclusion follows).

---

## Why a separate roadmap

Same reasoning [encounter-creator.md](encounter-creator.md) gives for
itself: the shell decision ("Custom Adventures is the last extension,
depending on Encounter Creator") is one line in `extensions.md`, not
enough to build from. This doc is Adventure Creator's own Phase 1 —
research the real vanilla system before designing anything.

---

## Why this is not a map-prefab editor

Exactly the same shape of decision Encounter Creator made for combat
rooms (its own "Why this is not a Unity prefab editor" section), one
layer up the stack. Vanilla's adventure system is **four layers**, not
one, and only some of them are data an author can reasonably produce
without a Unity scene:

| Layer | What it is | Format | Authorable without Unity? |
|---|---|---|---|
| **Identity / unlock** | Which adventures exist, unlock-achievement gate, tutorial flag | Plain JSON (`AdventureDefinition`, `Balance/Adventures/AdventuresConfig`) | Yes — trivial |
| **Assignment** | Which quest goes on which physical node, starting party/inventory/guild resources, procedural "road" generation rules, tag-based quest caps | Plain JSON (`MapQuestAssignerPerNodeList.Config`/`AdventureConfig`, `Balance/QuestsAssigners/<name>.json`) | Yes — this is the real content-authoring surface, see Phase 1a |
| **Physical map** | Node positions, neighbor connections, path splines, "intermediate" curve nodes, node visuals | Baked Unity prefab today (`MapNodeDataComponent`/`MapNodeNeighbourComponent`/`MapNodeConnectionComponent`, `mapPrefab` in the `scenario` bundle) | **Not today, but not a dead end either** — see Phase 1d below, which breaks this into four sub-pieces and finds three of them are the same difficulty class as work Encounter Creator already shipped |
| **Quest behavior** | What a quest actually does once assigned to a node | Lua (`MapQuestDefinition`, `Balance/QuestsDefinitions`) — see [custom-scripting-survey.md](../not-started/custom-scripting-survey.md) #4 | Partially — JSON for the enumerable 80%, an embedded Lua field for the rest (design conclusion from the same research pass, recorded in Phase 1b below) |

**v1 sequencing recommendation (not a permanent limit):** don't build a
from-scratch map-layout editor as the *first* thing — same shape of
call as Encounter Creator's own drawn-board target editor, which took
until Phase 11 (grow-board) to even partially arrive. **Reuse an
existing vanilla `mapPrefab`** to ship a working adventure fast, then
build from-scratch map authoring as its own phase sequence — Phase 1d
below researches exactly what that sequence needs, at the user's
request, precisely so this isn't left as an undifferentiated deferral.

**Direction changed 2026-08-18, after Phase 3b's first Play test.** The
user confirmed the goal is now the **from-scratch map editor** — a full
visual authoring surface for the physical map layer, the same shape as
Encounter Creator's own board (place things from scratch, not just
annotate an existing layout) — and that this **replaces** the
reused-`mapPrefab` approach rather than sitting alongside it as a second
option. The sequencing call above (ship reuse first, build from-scratch
later) is superseded: from-scratch map authoring is the actual goal, not
a deferred "later" row. See Phase 5 below — this promotes Phase 1d's
already-done research from an evaluated option to the locked direction,
though the schema/UI for it still needs its own design gate, not written
yet. Phase 3/3a/3b's shipped infrastructure (project type, save,
node/quest-group authoring model, the two campaign-injection Harmony
patches) is not thrown away — Phase 5 changes *where the node graph
comes from* (author-built instead of read off a picked vanilla prefab),
not the rest of the pipeline.

---

## Phase 1a — Research vanilla adventures

**Status:** done 2026-08-18 (decompile only, no code). Sources:
`Ironhide.Legends.Model.Metagame.Adventures.*`,
`Ironhide.Legends.Model.Metagame.Game.GameManager`,
`Ironhide.Legends.View.Map.*`,
`Ironhide.Legends.Model.Metagame.Map.Assigners.*`.

### The four layers, in detail

**1. Identity / unlock — `AdventureDefinition` / `AdventureManager`.**
`AdventureDefinition` is tiny: `id`, `unlockAchievement`, `isTutorial`,
`victoryAchievements`. Loaded once (`AdventureManager.Init()` →
`ResourcesWrapper.Load<TextAsset>("Balance/Adventures/AdventuresConfig")`
→ `JsonUtility.FromJson`). `AdventureManager` itself is just unlock
gating (`IsUnlocked` checks the achievement + demo-build allowlist),
starting-party/difficulty selection (`CreateNewAdventure` sets
`gameManager.CurrentAdventure` and `heroManager.StartingHeroes`), save
routing, and which scene to return to after a fight
(`GetReturnToMetagameScene`). **No map or quest content lives here at
all** — this layer only decides which adventure ids exist and whether
the player is allowed to start one.

**2. There is exactly one overworld Unity scene, reused for every
adventure.** `SceneDB.ATLASGAME = "atlasGame"` — every adventure-start
path (`AdventureManager.CreateNewAdventure`, `LevelManager`,
`VictoryWindow`, `LoadAtlasScene`) transitions to the same scene name.
Adventures are **not** separate `.unity` scenes.

**3. Assignment — `MapQuestAssignerPerNodeList.Config`/`AdventureConfig`,
plain JSON, the real per-adventure definition.** Loaded via
`MapQuestAssignerProvider.Create(assignerStrategyName)` →
`ResourcesWrapper.Load<TextAsset>("Balance/QuestsAssigners/<name>")` →
`JsonUtility.FromJson` (comment-stripped, `Util.StripComments`). One
file typically holds **every** adventure as a list
(`Config.adventures: List<AdventureConfig>`) — `GameManager.CurrentAdventure`
(the id) just selects which entry to use
(`GameManager.LoadedAdventureConfig`). A real inheritance/diff system
exists on top: `Config.parent` + `includedAdventures` compose configs
from other files, and `CLEAR` / `-itemToRemove` / plain-add list-diff
syntax lets a child adventure override a parent's `party`, `inventory`,
`nodes`, `questGroups`, and `globalQuests` without repeating the whole
thing. Each `AdventureConfig` carries:

- `mapPrefab` — the physical map prefab name (layer 4, below) to
  instantiate from the `scenario` bundle.
- `nodes: List<ConfigNode>` — one entry per physical node id, each with
  an optional `questGroup` (named pool), `emergentQuestGroup`, an
  explicit extra `quests` list (`List<ConfigQuest>` with a `name`
  field, not bare strings), a `forcedQuest` (skip pooling
  entirely), and `tags`.
- `questGroups: List<ConfigQuestGroup>` — named pools of quest ids
  (`{ name, quests: List<string> }`).
- `globalQuests: List<string>` — quests not tied to any specific node
  (this is almost certainly where `LokrPatch`'s
  `DarknessGlobalQuestsPatch` fix — `darkness_cost`/
  `check_darkness_rising`/`darkness_effects` — actually lives.
  **Confirmed Phase 1e:** those three ids are commented out of every
  shipped assigner file; the patch injects them at assign time.
- `defaultQuest` / `defaultQuestGroup` / `defaultEmergentQuestGroup` —
  fallback when a node has no specific assignment or nothing in its
  pool survives filtering.
- `newMapGenerationConfig` — a `roads`/`rules`/`refineRules` system that
  assigns C/N/S type tokens onto existing prefab node ids (does **not**
  generate the physical map). Fully read in Phase 1f; live on all four
  campaign maps; v1 can omit it.
- `guild` (starting food/loot), `inventory` (starting items), `limits`
  (tag-based caps, e.g. "no more than N combat quests"),
  `emergentInterruptChance`, `level`, `mapOrientation`.

**The actual node→quest assignment algorithm — `RoadQuestAssigner.Assign`.**
Iterates the physical map's nodes in **random order**. Per node: if
`forcedQuest` is set, use it verbatim. Otherwise resolve the node's
`questGroup` (falling back to `config.defaultQuestGroup`), union that
group's `quests` with any node-specific extra `quests`, filter out
quest ids already used elsewhere in this adventure (no duplicates per
playthrough) and any quest whose tag exceeds its configured `limits`
count, optionally further filter by the node's own type tag (`COMBAT`/
`NARRATIVE`/`STORE`/`TREASURE`/`RECRUIT`, matched against the quest
definition's own tags via `RoadQuestAssigner.FindTypeTag`), then pick
**randomly** among the survivors — falling back to `config.defaultQuest`
if nothing survives. A quest id in a group's list can carry
`|extraLimitTag` suffixes to add ad hoc extra caps beyond the quest's
own declared tags. This is a genuine content-pool-plus-random-picker
system, not a fixed 1:1 authored map — it's *why* the same physical
map plays differently across runs.

**4. Physical map — Unity-baked prefab, not data.** `mapPrefab` (a
`scenario`-bundle prefab holding a `MapContentData` root) contains real
`MapNodeDataComponent`s (`nodeId`, `isIntermediate`, serialized
Transform position) wired together by `MapNodeNeighbourComponent`
(`neighbours: List<MapNodeConnectionComponent>`, precomputed paths to
every reachable "terminal" node, walking through `isIntermediate` curve
nodes along the way) and `MapNodeConnectionComponent` (the visual road
segment between two nodes). None of this is exposed as data at runtime
— it's Editor-authored Transform/serialized-reference wiring on
prefab children, the same class of asset `EncounterTemplate` combat
rooms are. `MapNodesHelper.PrepareNodes` and
`MapNodeNeighbourComponent.PrecalcPaths` only ever *read* this graph at
runtime, never build it from JSON.

**5. Quest behavior layer.** Already surveyed — see
[custom-scripting-survey.md](../not-started/custom-scripting-survey.md)
item #4 (`MapQuestDefinition`, Lua, `Balance/QuestsDefinitions`), which
is what a node's assigned quest id actually resolves to and runs.

### Not researched here (closed by Phases 1e–1i)

- `RoadAssignerHelper` / `newMapGenerationConfig` — **Phase 1f.**
- A real dump of `Balance/QuestsAssigners/*.json` — **Phase 1e**
  (catalog at `docs/character-reference/_extracted/base-game/quests-assigners/catalog/`).
- `MapManager` / `MapQuestStatus` / how a new quest id registers —
  **Phase 1g.**
- Emergent/interrupt quests — **Phase 1h.**
- Quest-behavior field catalog / Lua skeleton — **Phase 1i.**

---

## Phase 1b — Authoring feasibility

**Status:** done 2026-08-18, research only — no code, not a locked
design. Same verdict shape as Encounter Creator's Phase 1b/1c: **high**
for the assignment layer, **not v1** for the physical map layer.

| Goal | Feasibility | Why |
|---|---|---|
| Author a new adventure's assignment config (nodes→quest groups, starting resources, quest pools) | **High.** It's plain JSON already, matching the exact shape Lab authoring already does everywhere (`EncounterFileModel` and friends) — no Lua involved on this layer at all. | `AdventureConfig`/`ConfigNode`/`ConfigQuestGroup` are `[Serializable]` C# classes; a Lab project can mint the equivalent object graph directly, no text-format round-trip needed. |
| Reuse an existing vanilla `mapPrefab` | **High**, same precedent as Encounter Creator Phase 3 ("keep template art"). | The prefab is loaded by name (`AssetBundleManager.LoadAsset<GameObject>("scenario", loadedAdventureConfig.mapPrefab)`) exactly like `EncounterTemplate` rooms — swap in a vanilla name, author new *assignment* content on top of its existing nodes/tags. |
| Author a brand-new physical map (new node layout, new roads) | **Mixed — see Phase 1d.** Background art, node placement/visuals, and path precompute are all **high**; road-curve authoring is **medium**, real new UI work. Not a flat "low," and not blocked — just not a single undifferentiated problem. | Phase 1d breaks this into four sub-pieces and researches each individually; three are the same difficulty class as work Encounter Creator has already shipped. |
| Get a Lab-authored adventure to actually load in place of / alongside vanilla | **High**, see Phase 1c below. | JSON→C# object construction plus a Harmony postfix, no different from how Encounter Creator's campaign override builds `Unit`s directly — no Lua-loading-pipeline problem to solve at all for this layer, unlike the quest-*behavior* layer. |
| Author quest behavior for a new quest (`MapQuestDefinition`) | **Same conclusion as the JSON-vs-Lua question already settled this session:** JSON for the enumerable fields (id, tags, `encounters` list, reveal distances), a typed embedded-Lua field (Ability Lab Lua-card precedent) for the genuinely dynamic parts (`shouldRun`/`isBlocked`/etc. predicates, cinematics). Not designed here — this is squarely [custom-scripting-survey.md](../not-started/custom-scripting-survey.md) #4's territory, Phase 2's job to turn into an actual schema. | |

**Recommended v1 shape, following Encounter Creator's own "don't ship
the visual editor first" precedent:** a new adventure authored as
assignment-layer JSON on top of a **reused vanilla `mapPrefab`** — new
`AdventureConfig` (nodes→quest-group mapping, starting party/inventory/
guild, quest pools) referencing either vanilla `MapQuestDefinition`s
verbatim, or new Lab-authored ones once the quest-behavior schema
question above is settled. A from-scratch map layout is explicitly
**not v1**, same status as Encounter Creator's drawn-board editor
relative to its own v1.

---

## Phase 1c — Harmony patch plan

**Status:** done 2026-08-18, research only. Do not add these patches
until Phase 2 locks a schema. Mirrors Encounter Creator's own Phase 1c
role: identify *where* to intercept before building anything.

| Target | Kind | Why |
|---|---|---|
| `MapQuestAssignerProvider.Create` / `.GetJSON` (or `GameManager.LoadedQuestAssigner`/`LoadedAssignerConfig`/`LoadedAdventureConfig`) | Postfix, additive | Inject one or more Lab-built `MapQuestAssignerPerNodeList.AdventureConfig` objects into `Config.adventures` after vanilla's own JSON loads. **No additive-script-name problem here at all** — unlike the Lua-named-file systems the custom-scripting survey flagged, this is a single already-parsed C# object graph; appending to a `List<AdventureConfig>` is a normal Harmony postfix, not a new resolver-hook design. |
| `AdventureManager.Init()` / `AdventuresConfig` | Postfix, additive | Same shape, one layer up: append a matching thin `AdventureDefinition` (id, unlock gate) so the new adventure is legitimately selectable/unlockable, not just present in the assignment config. |
| `RoadQuestAssigner.Assign` | None (reuse as-is) | The random-pool-assignment algorithm doesn't care whether a `MapQuestDefinition` came from vanilla Lua or a future Lab-authored source — it only needs `MetagameManager.instance.MapManager.GetAllQuestDefinitions()` to already contain the quest by id. Whatever mechanism Phase 2 picks for quest behavior (see custom-scripting-survey #4) just needs to register into that same lookup before `Assign` runs; this assigner itself needs no patch. |
| `mapPrefab` loading (`AssetBundleManager.LoadAsset<GameObject>("scenario", name)`) | None (reuse as-is) | Same call already used for a vanilla name; a Lab-authored adventure's v1 `mapPrefab` field just names an existing vanilla prefab, per Phase 1b's host-reuse recommendation. No patch needed unless/until a from-scratch map layout phase happens. |
| `LuaMapQuestDefinitionLoader.LoadData` | Postfix, additive — **only if v1 authors new quest ids** | `MapManager.Init` copies this dict once and never mutates it. Appending a C#-constructed `MapQuestDefinition` here (or merging a second dict) is the clean injection point. Confirmed Phase 1g. Skip entirely if v1 only references vanilla quest ids. |
| `IronhideScriptLoader.LoadScripts` | Additive extra names — **only if v1 ships new Lua files** | Today's `IronhideScriptLoaderPatches` is override-only: it iterates `Resources.LoadAll` and never asks for extra names. New Lua files need extra keys in `loadedScripts` **and** `scriptsInPath["Balance/QuestsDefinitions"]` before `LoadData`'s `DoFile` loop. Prefer the LoadData-dict postfix above for JSON/C# quests; only extend LoadScripts for real Lua files. |
| `AdventurePolaroid` / atlas select UI | None for v1; **candidate for a later atlas-integration phase** — see Phase 1j | Polaroids are baked into the `atlasGame` (`KRLegendsAtlasScreen`) scene with a serialized `adventureId`, one hand-placed GameObject per adventure — no list to append to, no central registry. Injecting an `AdventureDefinition` does **not** make a polaroid appear. Phase 1j's candidate approach: clone an existing `AdventurePolaroid` at runtime (postfix on `FullMetagameSessionData`/`LoadAtlasScene` once the atlas scene is live), reposition, overwrite `adventureId`. `DataHelper.LoadMapPreview` also needs `Asst_MapPreview_<id>` in the `images` bundle plus `ADVENTURE_BRIEF_<id>_TITLE`/`_DESCRIPTION` loc keys once a polaroid is real. v1 start path is Lab Play → `FullMetagameSessionData.AdventureStartNew(id)` (same "don't ship the campaign chrome first" call Encounter Creator made) — atlas integration is explicitly a later phase, not v1. |
| `MapQuestAssignerProvider.GetJSON` | None if appending to the already-loaded `Config.adventures` | Only needed if v1 invents a new assigner filename. Prefer not to: changing `GameManager.Assigner` for a run would swap the whole campaign set. Append one `AdventureConfig` onto the default `questAssigner-roguelike` composed list instead. |

**Do not patch:** `MapNodeNeighbourComponent`/`MapNodeConnectionComponent`
(the physical graph) for v1 — no authoring surface needs to touch them
while reusing a vanilla `mapPrefab`. `RoadAssignerHelper` — live, not
dead (Phase 1f), but a v1 that uses `forcedQuest` on every node or
type-homogeneous pools can omit `newMapGenerationConfig` without
touching this class. `AdventurePolaroid` / `DataHelper.LoadMapPreview`
— atlas chrome, not v1.

---

## Phase 1d — Research: a from-scratch map layout

**Status:** done 2026-08-18, research only — no code, no design gate.
Raised at the user's request: the goal is **full custom map visuals**,
not permanently borrowing vanilla art — Phase 1b's "reuse a vanilla
`mapPrefab`" recommendation was a *v1 sequencing* call, not a verdict
that this is out of reach. This phase does the same depth of research
on the physical-map layer that Phase 1a/1b/1c already did for the
identity/assignment layers, so it can be scoped for real instead of
staying a permanent deferral.

**Reused source:** the same decompiled classes Phase 1a already found
(`MapContentData`, `MapNodeDataComponent`, `MapNodeNeighbourComponent`),
plus newly read this pass: `MapNodeConnectionComponent`,
`MapNodeConnectionIntermediateInfo`, `Spline2DComponent`/`Spline2D`,
`MapNodeVisual`/`MapNodeVisualSimpleSprite`, `NodeSlotComponent`,
`NewMapCamera`, `MapNodeDefinitionComponent`.

### Breaking the physical layer into its own sub-pieces

Vanilla's map-visual layer is not one monolithic thing — it splits
into four sub-pieces with genuinely different feasibility:

| Sub-piece | What it is | Feasibility | Why |
|---|---|---|---|
| **Background art + camera bounds** | One background sprite (`mapImageTransform`) with a `BoxCollider2D`; `NewMapCamera.SetMaxMinOrthosizeCamera` derives zoom min/max purely from that collider's bounds vs. screen aspect ratio. | **High.** | No tilemap, no multi-layer parallax system involved at all — `ParalaxEditorManager` (referenced from `LevelManager.cs`) is a **combat-room-only** decoration layer; `NewMapManagerComponent`'s own load path never touches it. Any custom background image plus a correctly-sized `BoxCollider2D` reproduces this exactly — simpler than Encounter Creator's own camera-bounds problem (which needed a `TileTestController`/mesh-fallback derivation for combat rooms). |
| **Node placement + visuals** | `MapNodeDataComponent` (`nodeId`, `isIntermediate`, Transform position, `tags`) + `MapNodeVisual`/`MapNodeVisualSimpleSprite` (a sprite state-machine — `VisualStateController` children keyed by name, driven by `Reveal()`/`SetState()`) for the node's on-map icon/quest-type art. | **High.** | Structurally the same class of problem Encounter Creator already solved for prop/decoration placement (Phase 14): position + a named prefab reference. `NodeSlotComponent` (selectable/confirm/targeted/visited/reenter sprites, banners, flag icons) is already **generic, shared infrastructure** instantiated per node regardless of adventure (`NewMapManagerComponent.nodeSlotPrefab`) — a custom map does not need to redo this at all, only supply node positions and per-node visual/kind art. |
| **Node graph connectivity (pathing)** | `MapNodeNeighbourComponent.PrecalcPaths()` walks each node's `neighbours` (`MapNodeConnectionComponent`s), resolving through `isIntermediate` curve nodes, to build cached node-paths and pixel-paths to every reachable non-intermediate ("terminal") node. | **High.** | This is real, callable logic on a live component graph, not baked/opaque data — the same algorithm can run against a Lab-spawned graph at runtime exactly as it already runs against the Editor-wired one. No reverse-engineering needed, only "spawn the components instead of hand-placing them in the Editor," the same move Encounter Creator's grow-board phase already made for hex grids (build the live graph at runtime, not rely on Editor-time wiring). |
| **Road / connection curves** | `MapNodeConnectionComponent` + `Spline2DComponent` (wraps an **in-house** `Spline2D` — Catmull-Rom-style, `points`/`closed`/`curvature`/`lengthSamplesPerSegment`, not a third-party plugin) draws the curved road between two nodes; `MapNodeConnectionIntermediateInfo` places extra curve-node control points along the spline (0–1 interpolation position) for multi-segment roads. `[ExecuteAlways]` + an `Update()` that no-ops at runtime (`if (Application.IsPlaying(this)) return;`) means **every road in the shipped game today was hand-drawn in the Unity Editor**, dragging node references and curve handles — nothing builds this from data anywhere in the existing codebase. | **Medium — real new UI work, no precedent to reuse.** | The curve *math* is fully available and reusable (`Spline2D` is decompilable, in-house, not a black-box asset) — the gap is the *authoring interaction*: a Lab tool would need actual 2D bezier/spline control-point editing (place two nodes, drag a curve, add/move intermediate control points), which is qualitatively different from — and harder than — Encounter Creator's hex-grid click-paint. No sibling Lab track has built anything like this yet. |
| `MapNodeDefinitionComponent.possibleQuestIds` | A small (`List<string>`) field on the node prefab. | **Dead.** | Grep across `ih-original` finds only the field declaration. Live assignment writes `MapNodeRuntimeComponent` from `Balance/QuestsAssigners` JSON via `RoadQuestAssigner` — putting ids here does not spawn quests. Same conclusion the Base Game HTML page already recorded. |

### Revised verdict

Building custom map visuals **end to end is feasible**, not a dead
end — three of the four sub-pieces (background, nodes, pathing) are
squarely in the same difficulty class as work Encounter Creator has
already shipped. The one genuinely new problem is **road-curve
authoring**, which has no existing pattern in this codebase to extend
and would need its own design pass (control-point placement, curve
preview, intermediate-node insertion/removal) — realistically its own
multi-step phase sequence once it's picked up, the same way Encounter
Creator's own visual editor took from Phase 9 through Phase 13 to reach
paint-and-catalog maturity.

**Sequencing options for Phase 2 to weigh, not decided here:**

1. Ship the reused-`mapPrefab` v1 from Phase 1b first (fast, matches
   Encounter Creator's own "don't ship the visual editor first"
   precedent), then layer in from-scratch map authoring as later
   phases — background/nodes/pathing first (all **high**), road-curve
   editing last (the **medium**, novel piece).
2. Skip straight to from-scratch authoring, accepting that road curves
   are the pacing item and background/nodes/pathing can be built in
   parallel while the curve editor is designed.

Both are legitimate; this doc doesn't pick one. What Phase 1d changes
is that "custom from scratch" is no longer an undifferentiated "not
v1" — it's three solved-shape sub-problems and one real design problem,
scoped enough for a real Phase 2 to sequence deliberately instead of
deferring the whole layer by default.

**Decided 2026-08-18 (after Phase 3b): option 1's sequencing, option 2's
destination.** Reused-`mapPrefab` already shipped as v1 (Phases 3/3a/3b)
before this direction change landed, so option 1's *order* happened by
default — but the user has now confirmed option 2's *outcome* is the
actual goal: from-scratch map authoring **replaces** reused-`mapPrefab`
rather than the two coexisting as parallel options. Practically this
means Phase 5 (below) builds background/node-placement/pathing first
(all **high**, per this table) with road-curve authoring last (the
**medium**, novel piece) — same order option 1 already recommended —
but the destination is now "replace," not "layer on top of." See the
callout in "Why this is not a map-prefab editor" above and Phase 5
below.

---

## Phase 1e — Real assignment JSON dump

**Status:** done 2026-08-18, research only. Sources: TextAssets exported
from `legends_Data/resources.assets` (empty Container paths — filter by
name, not folder). Catalog:
[`docs/character-reference/_extracted/base-game/quests-assigners/catalog/`](../../character-reference/_extracted/base-game/quests-assigners/catalog/README.md).

**Identity file — `AdventuresConfig`.** Six `AdventureDefinition`s:

| id | unlockAchievement | notes |
|---|---|---|
| `tutorial` | (none), `isTutorial: true` | `victoryAchievements`: `adventure_completed_tutorial`, `after_tutorial` |
| `forest` | `after_tutorial` | linear campaign chain starts here |
| `mountain` | `adventure_completed_forest` | |
| `wasteland` | `adventure_completed_mountain` | |
| `silveroak` | `adventure_completed_wasteland` | |
| `arena` | `adventure_completed_forest` | **identity only** — no assigner entry, separate arena mode (`AdventureManager.IsPlayingArena`) |

`AdventureDefinitionConfig.Parse` **requires** a `tutorial` key in
`adventuresById`. Appending a Lab id is safe; replacing the list is not
unless `tutorial` stays.

**Assigner files.** Default `GameManager.Assigner` is
`questAssigner-roguelike` (set by `MetagameManager` /
`FullMetagameSessionData.AdventureStartNew` when empty). That file is
not content — it is `includedAdventures: [forest, mountain, wasteland,
tutorial, silveroak]`. `questAssigner-default` is `{ "parent":
"questAssigner-roguelike" }`. Each campaign file holds **one**
`AdventureConfig`. `CreateNewAdventure` does **not** change `Assigner`;
it only sets `CurrentAdventure`. So a Lab adventure should append onto
the already-composed `questAssigner-roguelike` list, not swap the
assigner filename for the run.

**Worked example — forest (`questAssigner-forest`).**

- `mapPrefab`: `MapContentZogMapWIP`. Mountain = `MapTrollTavern`,
  wasteland = `MapContentWasteland`, silveroak = `MapSilveroak`,
  tutorial = `MapTutorial`.
- 53 `ConfigNode`s: 23 terminal ids (`start`, `woods1`–`woods8`,
  `plains1`–`plains8`, `zog1`–`zog5`, `boss`) plus 30 hyphenated
  intermediates (`start-woods1`, `woods1-woods2`, …). Intermediate
  nodes **are** assigned quests — `RoadQuestAssigner.Assign` iterates
  every `MapContentData.nodes` entry, not only terminals.
- Every node has a `questGroup`. Six have `forcedQuest` (`boss` →
  `KrumThrone`; four travel-path intermediates → `rlDefaultNoInterrupt`;
  one woods intermediate → `rlDefault`). The start node is the only one
  using the extra `quests: [{ "name": "IntroForest" }]` list (schema
  is `List<ConfigQuest>` with a `name` field, **not** `List<string>` —
  Phase 1a's schema note was slightly wrong here).
- 15 named pools. Difficulty-tiered combat/narrative pools
  (`introWoods`, `woods-easy`/`normal`/`hard`, same for plains) plus
  `empty`, `subNodes` (blockers: `BoulderBlock`, `Pitfall`, …),
  `stores`, `zogCombats`, `preBossQuests`, `zogLands`, `allEmergents`
  (17 travel-interrupt ids). 102 unique quest ids in forest groups;
  69 ids appear in more than one group. No `|extraLimitTag` suffixes
  in the shipped forest file (the C# path is real, just unused here).
- `defaultQuest`: `rlDefault`. `defaultQuestGroup`: `empty`.
  `defaultEmergentQuestGroup`: `allEmergents`. `emergentInterruptChance`:
  0.75 (tutorial 0.01, wasteland 0.6, others 0.75). `limits`: one
  entry `{ limitId: "BLOCKER", max: 3 }`.
- `globalQuests` (shipped): `add_xp_when_exploring`,
  `count_steps_taken_in_map`, `healing_when_walking_with_food_item`,
  `basic_achievements`, plus a per-adventure unlock
  (`asra_unlock_achievement` on forest). The three darkness globals
  `darkness_cost` / `check_darkness_rising` / `darkness_effects` are
  **commented out** in the JSON — confirms
  `DarknessGlobalQuestsPatch`. A Lab adventure that wants darkness
  must list those ids (or rely on the patch).
- `guild` / `inventory` on the JSON are a baseline
  (`NewMapManagerComponent.Start` applies them on first step). The
  start-node cinematic then **overrides** them — `IntroForest.onReach`
  calls `OverrideInventory` + `SetLoot`. Don't treat JSON inventory as
  the live starting kit if the start quest also sets one.
- `Config.party` is unused in every shipped file. Starting heroes come
  from `HeroRosterManager.Party` → `CreateNewAdventure` →
  `StartingHeroes`, with a fallback `AddHero` in
  `NewMapManagerComponent.Start` if the party list was empty. Don't
  author v1 party through `Config.party`.
- Unassigned prefab node ids do **not** keep a vanilla assignment —
  there is no vanilla-to-keep. `RoadQuestAssigner.Assign` gives
  `config.defaultQuest` to any `MapContentData` node with no matching
  `ConfigNode`. A new Lab `AdventureConfig` is a complete replacement
  for that adventure id's assignment.

**Unassigned-node Phase 2 answer:** v1 does not silently inherit
vanilla's assignment. Either author a `ConfigNode` per prefab nodeId
(including hyphenated intermediates) or accept `defaultQuest` on the
rest. Copying a vanilla campaign's node list and swapping pools/forced
quests is the practical "remix this map" path.

---

## Phase 1f — `newMapGenerationConfig` / `RoadAssignerHelper`

**Status:** done 2026-08-18, research only. **Verdict: live, not dead;
v1 can omit it.**

This does **not** place nodes, draw roads, or mutate the physical
graph. `RoadAssignerHelper.Assign` walks each `roads[].nodes` list of
**already-existing** prefab node ids and writes a type token (`C` /
`N` / `S`, then refine `S` → `SR`/`SS`/`ST`) onto
`RoadAssignerHelperDataTool.nodesAssigned`. `RoadQuestAssigner` later
reads that token through `typeMapping` (`C`→`COMBAT`, `N`→`NARRATIVE`,
`SS`→`STORE`, `ST`→`TREASURE`, `SR`→`RECRUIT`) and filters the node's
quest-group pool by `MapQuestDefinition.tags`. Nodes not on any road
get `type = null`, which means **no type filter** (`GetFilteredQuest`
accepts every candidate).

Rules: sorted longest-`key` first; a key matches the **suffix** of the
tokens assigned so far on that road; `GetResult` weighted-picks
`RuleResult.chance`. Forest/mountain/wasteland/silveroak all ship
`enabled: true` with the same 8-rule C/N/S table and one refine rule
on `["S"]`. Tutorial ships `enabled: true` but **zero roads** — Assign
iterates nothing, a no-op.

`ApplyOverrides` only copies `newMapGenerationConfig` when
`enabled` is true, so a child cannot turn it **off** by sending
`enabled: false` — it would leave the parent's config in place. A Lab
adventure that is a new id (not an override) must still mint a
non-null config with **empty** `roads`/`rules`/`refineRules` lists
(`Assign` always runs; omitted/null lists NRE).

**v1:** omit it if every node is `forcedQuest` or the quest groups are
already type-homogeneous. Include a copy of a vanilla campaign's
roads/rules if v1 wants the mixed combat/narrative/store cadence on
that reused `mapPrefab`. Not a Harmony target.

**Lab-author traps (from the decompile, not the dump):**

- `Assign()` **does not read `enabled`.** `enabled` only gates
  `ApplyOverrides` inheritance (`if (enabled) copy parent's block`).
  A child cannot turn a parent's generation **off**. Runtime always
  calls `roadAssignerHelper.Assign(...)`.
- Null `roads` / `rules` / `refineRules` NRE (`JsonUtility` does not
  default omitted lists). Lab C# injection must mint **empty lists**,
  not leave the object null. Empty lists no-op; every node stays
  untyped and type-filtering is skipped.
- `ConfigNode.tags` are **not** the COMBAT/STORE filter. They are
  copied onto `MapNodeDataComponent.tags` after assignment for Lua.
  Type filtering reads the helper's C/N/S token vs
  `MapQuestDefinition.tags`.
- `refineRules` re-runs on **all** assigned nodes after every road and
  can re-roll types (known quirk; empty-key refine would rewrite
  everything).

---

## Phase 1g — `MapManager` / `MapQuestStatus` / quest registration

**Status:** done 2026-08-18, research only.

**Load path.** `MetagameManager` constructs `LuaMapQuestDefinitionLoader`,
assigns it to `mapManager.questDefinitionLoaderCustomParser`, then
`MapManager.Init` → `LoadData()`. `LoadData` builds one MoonSharp
script, `DoFile`s `Config`, then every name in
`scriptManager.GetScriptsInPath("Balance/QuestsDefinitions")`. Each
Lua file calls `helper.AddQuest(quest)` into the dict that becomes
`MapManager.questDefinitions`. After Init the dict is **closed** —
nothing adds entries later. `GetMapQuestDefinition` /
`GetAllQuestDefinitions` / `RoadQuestAssigner.LoadBaseQuestLimitData`
all read that dict. A missing id is a `Debug.LogError` at assign time
and a null `quest` on the status (`AssignQuests` logs "Quest Missing",
then `QuestsAssigned` NREs on `status.quest.id`). Filename ≠ quest
id — one Lua file can `AddQuest` several ids; a C# inject does not
need a matching Resources name. Duplicate `id` throws after a warning.

**Additive hook.** `IronhideScriptLoaderPatches` only replaces names
vanilla already enumerated. Two clean options for a *new* quest id:

1. **Preferred for C#/JSON quests:** Harmony postfix on
   `LuaMapQuestDefinitionLoader.LoadData` (or `MapManager.Init`) that
   inserts constructed `MapQuestDefinition` objects into the returned
   dict. No Lua file needed. `helper.AddQuest` is Lua-facing; C# can
   write the same dict.
2. **For real Lua files:** also inject the extra `TextAsset` into
   `IronhideScriptLoader.loadedScripts` **and** append the name onto
   `scriptsInPath["Balance/QuestsDefinitions"]` *before* `LoadData`
   runs, so the existing `DoFile` loop picks it up. Override-only
   `ResolvingScript` cannot do this.

Init order: quest Lua loads at metagame boot, long before
`MapQuestAssignerProvider.Create` (lazy, first access of
`GameManager.LoadedQuestAssigner`, which is map-scene start). A
LoadData postfix has already run by the time `Assign` looks up ids.
`AdventureManager.Init` runs *before* `LoadData` — identity injection
cannot see Lab quests and does not need to. Save Sanitize walks every
saved `questName` against `GetMapQuestDefinition` and **discards the
run** if any id is missing, so Lab definitions must be in the dict at
**every boot**, not only at first Assign.

Live map code calls `shouldRun` / `isBlocked` / `init` with **no null
check**. A C#-injected definition must ship `Helper.QuestDefinition()`
defaults, not leave predicates null. `consumesDay` is the exception:
null is treated as true.

**`MapQuestStatus`.** `Create(questName, nodeId)` mints a GUID
`questInstanceId`. `AddQuestStatus` binds `status.quest =
GetMapQuestDefinition(questName)` — null if the id was unknown.
Node-tied statuses have a `nodeId`; `globalQuests` pass `nodeId:
null` and never get a `NodeSlotComponent` (`InitializeNodes` skips
null node matches). `QuestsAssigned` then runs each definition's
`added` callback. Save/load is the status (visited/resolved/context/
encounters), not the definition.

**`possibleQuestIds`:** dead (Phase 1d row updated).

---

## Phase 1h — Emergent / interrupt quests

**Status:** done 2026-08-18, research only. **Verdict: v1 can omit.**

Interrupts fire only in `MapLogicComponentNew.ProcessNodeReach`, and
only when `currentNode.isIntermediate &&
runtime.questDefinition.canHaveInterrupt` (default `true` on
`MapQuestDefinition`). That is why forest forces
`rlDefaultNoInterrupt` onto the start/boss path intermediates — those
nodes are travel-curve stops, and a no-interrupt default keeps the
road quiet. A winning interrupt **replaces** the intermediate node's
live `questDefinition` / `questStatus.quest` / `questName` and
`Reset()`s the status (visited cleared) before `shouldRun`/`onReach`
run. Travel **aborts** (`GoToNode = null`); the player is left on the
curve and continues by clicking a neighboring terminal. The
destination terminal's quest is untouched. `QuestAssigned` bumps
instance caps; it does not create a new status.

Pool: node's `emergentQuestGroup` or `config.defaultEmergentQuestGroup`
(`allEmergents` on every shipped campaign). No node in the dump sets a
per-node `emergentQuestGroup`. `interruptFixed` is tried first (no
chance roll); if none wins, `emergentInterruptChance` is rolled and
`interruptByChance` is tried. `SelectInterrupt` drops over-cap
instances (`maxInstancesInAdventure` / `maxInstancesInGame`), drops
priority/slots ≤ 0, then weighted-picks among the highest-priority
survivors by `slots`. `AstralCultist` is the typical shape:
`interruptByChance = || helper.PriorityAndSlots(3, 5)` plus
`maxInstancesInAdventure = 1`.

`emergentInterruptChance = 0` skips the chance path entirely. Fixed
interrupts could still fire if any pooled quest sets `interruptFixed`;
shipped emergents use chance, not fixed. Tutorial uses chance 0.01.

**v1:** set `emergentInterruptChance` to 0, force
`rlDefaultNoInterrupt` (or a Lab equivalent with `canHaveInterrupt =
false`) on intermediate nodes, and point `defaultEmergentQuestGroup` at
an **empty named** `questGroups` entry. A missing group
`LogError`s `emergentgroup not defined` on every curve hop; an empty
named group is a silent omit. Chance 0 only skips `interruptByChance`
— `interruptFixed` still runs if a group with those Funcs exists
(shipped emergents use chance, not fixed). Feel-nicety for a later
phase, not required to start an adventure. No Harmony target.

A child that `parent`s a vanilla assigner **cannot zero** the parent's
`emergentInterruptChance` (`ApplyOverrides` copies only when `!= 0f`).
v1 additive new ids do not hit that. Destination **terminal** quests
are never replaced — only the intermediate underfoot is.

---

## Phase 1i — Quest-behavior authoring surface

**Status:** done 2026-08-18, research only. Turns Phase 1b's "JSON for
the enumerable 80%, Lua for the rest" into a field catalog plus a
real-file skeleton. Samples in the same catalog folder.

**Typical Lua skeleton** (every dumped file):

```lua
do
  local quest = helper.QuestDefinition()  -- fills default predicates
  quest.id = 'WolfRoad'
  quest.visual = "MidWolf"               -- scenario-bundle prefab name
  quest.kindFlag = "Combat"
  quest.encounters = {'combat_wolfRoad'}
  quest.tags = {"COMBAT","EASY","TERRAIN_WOODS"}
  quest.canAbandonCombat = || false
  quest.AddCinematic("onReach", cinematicMapHelper.Cinematic({ ... }))
  quest.results = { success = cinematicMapHelper.Result(|params| { ... }) }
  helper.AddQuest(quest)
end
```

`WolfRoad.onReach` is also how Encounter Creator Phase 25 variants get
chosen from the map: it writes `diffVariant` / `variant` onto
`CurrentQuestStatus().context` and copies `quest.encounters` onto the
status. A Lab combat node that skips this cinematic will not pick a
quest-variant.

`CloneQuestDefinition(id)` clones a previously-added definition and
sets `localizationIdOverride` — the vanilla "variant of an existing
quest" pattern. Unused by v1 unless we wrap vanilla quests.

**`MapQuestDefinition` fields** (defaults from
`Helper.QuestDefinition()` or the C# field initializer):

| Field | Type | Default | v1 | Notes |
|---|---|---|---|---|
| `id` | string | — | required | Lookup key |
| `encounters` | `List<string>` | empty | JSON | Room names; status copy happens in onReach Lua |
| `tags` | `List<string>` | empty | JSON | `COMBAT`/`NARRATIVE`/`STORE`/`TREASURE`/`RECRUIT` drive type-filter; also `BLOCKER`, terrain, difficulty |
| `visual` | string | null | JSON | `scenario`-bundle node icon prefab |
| `kindFlag` | string | null | JSON | `"Combat"` / `"Recruit"` / `"Challenge"` / … |
| `startRevealed` | bool | false | JSON | |
| `canHaveInterrupt` | bool | true | JSON | Set false on travel-path placeholders |
| `maxInstancesInGame` / `InAdventure` | int | 1 | JSON | Interrupts also consult these |
| `revealDistance` / `revealDistanceIntermediate` | float | 1 / 0.5 | JSON | |
| `useNewMapLogic` / `skipOnResolveSleep` / `skipEnterCombatCinematic` / `manualVisualState` / `autoResolve` | bool | true / false / false / false / true | omit | Leave defaults |
| `shouldRun` / `isBlocked` / `autoRevealWhenClose` / `canAbandonCombat` / `canReenter` / `consumesDay` | `Func<MapQuestStatus,bool>` | `!visited` / false / true / true / false / (null = **true**) | Lua or C# lambda | Must be non-null except `consumesDay` |
| `init` / `added` | `Action<MapQuestStatus>` | visual-state init / null | Lua or C# | `init` is called with no null check |
| `cinematics` | `dict<string,Cinematic>` | empty | Lua | Engine keys: `onReach` / `onWinCombat` / `onLeaveCombat` / `onResolve` / `onCustomTravel`. Lose-fight uses `devLoseQuest`, not this dict. |
| `results` | `dict<string,ResultProvider>` | null | Lua | Built by `cinematicMapHelper.Result` |
| `logicEvents` | `dict<string,MapEventHandler>` | empty | Lua | Global-quest territory |
| `interruptByChance` / `interruptFixed` | `Func<PriorityAndSlots>` | null | Lua | |
| `config` | MoonSharp `Table` | null | omit | Per-quest extra table |
| `localizationIdOverride` | string | null | omit | CloneQuest path |
| `type` | `MapQuestType` | default | omit | Unused in shipped Lua; assigner uses `tags` |

`rlDefault` (forest's `defaultQuest`) is a real Lua file: empty
encounters, `shouldRun = || false`, `autoResolve = false` — the
intentional no-op for unassigned / leftover nodes. `CloneQuestDefinition`
is how vanilla makes terrain skins (`Campgrounds` →
`CampgroundsMountains`); clones share cinematic/result references and
do **not** copy `logicEvents` or `canHaveInterrupt`.

Map runtime only reads cinematic keys `onReach` / `onWinCombat` /
`onLeaveCombat` / `onResolve` / `onCustomTravel`. Lose-fight loads
**`devLoseQuest`.cinematics["onLoseCombat"]**, not the fighting quest's
dict. Fight `OnStart`/`OnEnd`/`OnLose`/`OnEndTurn` live on
`EncounterLogic` (Encounter Creator Phase 27), a different file.

**Start path leftovers.** `AdventurePolaroid.adventureId` is serialized
on the atlas prefab — injecting an `AdventureDefinition` does not show
a new polaroid. `UIAdventureBrief.Show` also loads
`Asst_MapPreview_<id>` and loc keys `ADVENTURE_BRIEF_<id>_TITLE` /
`_DESCRIPTION`. `FullMetagameSessionData.AdventureStartNew(id)` is the
actual start (sets default assigner, `CreateNewAdventure`, transitions
to the map scene). **Recommended v1:** Lab Play calls that, same as
Encounter Sandbox — do not author atlas chrome.

**Recommended v1 quest-behavior scope (evidence, not a lock):**
reference **vanilla quest ids** from the assignment JSON. Authoring a
new `MapQuestDefinition` is almost never "just an encounters list" —
even the simplest combat (`WolfRoad`) has variant-roll + reward
cinematics. A later phase can construct a WolfRoad-shaped object in C#
(no Lua file) once Lab encounters need to appear on the map; full
dialog/interrupt/store quests stay Lua and belong with
custom-scripting-survey #4, not v1. **Superseded 2026-08-19 by
Phase 7:** that later phase now ports needed quest Lua to a C# API
and uses the C# path instead — same standing rule as Phase 6c, not
"stay Lua."

---

## Phase 1j — Atlas / adventure-select screen

**Status:** done 2026-08-18, research only. Raised at the user's
request: how does a player actually *reach* an adventure, and can a
new one (a) be added onto the vanilla atlas alongside forest/mountain/
wasteland/silveroak, or (b) live on a wholly separate, fully custom
atlas. Sources: `AdventurePolaroid`, `CameraAtlasController`,
`FullMetagameSessionData`, `UIAdventureBrief`, `LoadAtlasScene`,
`Ironhide.Legends.SceneDB`.

**Scene topology — corrects an imprecision in Phase 1a.** Three real
scenes are involved, not two: `SceneDB.ATLASGAME`, `.ADVENTUREMETAGAME`,
and `.FULLMETAGAME` all alias to the **same** literal scene,
`KRLegendsAtlasScreen` — the adventure-select ("atlas") screen. The
node-travel map board Phase 1a/1d already researched
(`NewMapManagerComponent`) is a **different** scene,
`SceneDB.MAP` = `KRLegendsMap_Roguelike` —
`FullMetagameSessionData.AdventureStartNew` transitions there, not
back into the atlas scene. Full flow: `LoadAtlasScene.StartGame()`
(splash/title) → `atlasGame` (`KRLegendsAtlasScreen`, polaroid select)
→ tap a polaroid → `UIAdventureBrief.Show(id)` (a panel opened *within*
the atlas scene, not a scene change) → confirm →
`FullMetagameSessionData.AdventureStartNew(id)` →
`AdventureManager.CreateNewAdventure` (sets `CurrentAdventure`) →
transition to `map` (`KRLegendsMap_Roguelike`). Ending a run returns to
`atlasGame` via `AdventureManager.GetReturnToMetagameScene()`.

**The atlas screen is scene-baked content, not data-driven — same
class of gap as the map's physical layer (Phase 1d), but structurally
simpler.** Each adventure has one hand-placed `AdventurePolaroid`
`MonoBehaviour` instance sitting on an art-directed "table" background
in the `KRLegendsAtlasScreen` scene, with a serialized `adventureId`
string, `lockedImage`/`enabledAdventureImage`/`inARunImage` sprites,
and an `Animator` (`Locked`/`Unlocking`/`Unlocked`/`InARun` states).
Nothing in the codebase enumerates `AdventuresConfig.adventures` to
*build* this list — nothing spawns a polaroid at runtime anywhere.
Nothing else reads it as a list either: `AdventurePolaroid.SelectAdventure`
itself calls `Object.FindObjectsOfType<AdventurePolaroid>()` ad hoc
(to reset other polaroids' "in a run" state) rather than consulting a
central registry — there is no "atlas controller" class managing a
polaroid collection to extend. Each polaroid is self-sufficient:
`IsLocked`/`IsUnseenUnlocked` read live `AdventureManager` state by
`adventureId` in its own `Start()`, so a polaroid honors unlock/save
state correctly the moment one exists in the scene — the missing piece
is only "does a polaroid GameObject exist," not any additional wiring.

**The atlas camera is the same reproducible pattern Phase 1d already
found for the map.** `CameraAtlasController.SetMaxMinOrthosizeCamera`
derives pan/zoom bounds purely from a `BoxCollider2D` (`collider2d`) —
one background image + one collider, no tilemap, no road/connectivity
system at all. This is a real structural difference from the map
layer: **the atlas has no equivalent of Phase 1d's hard problem.**
Nodes on the map need neighbor connections and hand-drawn spline roads
between them; polaroids on the atlas table are independent clickable
objects with no connectivity graph — closer to Encounter Creator's
flat prop placement than to anything spline-based. A custom atlas is
therefore **not** gated on solving a road-curve editor.

**What a new polaroid needs, concretely, beyond the `AdventureConfig`/
`AdventureDefinition` Phase 1e-1g already cover:**

- A polaroid GameObject with the new `adventureId` — cheapest path is
  cloning an existing vanilla `AdventurePolaroid` at runtime
  (`Object.Instantiate` one, reposition, overwrite `adventureId`) via a
  Harmony postfix once the atlas scene is live (candidate hook:
  `FullMetagameSessionData.Awake`/`Start`, or `LoadAtlasScene.Start` —
  not yet narrowed to one). `Start()` re-running on the clone rewires
  `UIElementEventsHandler.onSubmit`/`onSelect` correctly since they
  close over `this` (the instance), not a shared list — no separate
  event-wiring step expected, but unconfirmed against a live clone.
- `Asst_MapPreview_<id>` in the `images` bundle and
  `ADVENTURE_BRIEF_<id>_TITLE`/`_DESCRIPTION` localization keys —
  Phase 1i already flagged these as atlas chrome to skip for a
  Lab-Play-only v1; they become **required**, not skippable, the
  moment a polaroid is meant to be tapped for real (`UIAdventureBrief.Show`
  reads both directly, unconditionally).
- Table position and visual art. A clone inherits its source polaroid's
  photo sprite and table position verbatim — reusing an existing
  polaroid's *position* means visually stacking on top of it (needs an
  offset), and reusing its *art* means the new adventure looks like a
  reskinned forest/mountain/etc. until custom polaroid art is supplied.

**Not researched — genuine open items, not designed here:**

- Exact table layout / polaroid Transform positions. Not recoverable
  from C# alone (positions are serialized scene data, not code) — needs
  either an in-game runtime dump (log `FindObjectsOfType<AdventurePolaroid>()`
  positions once while the atlas scene is live) or a scene-asset export
  via `AssetStudioModCLI` (the same tool Phase 1e's catalog already
  uses for TextAssets — untested against scene/GameObject data).
- Whether `SetLockedState`/`SetUnlockingState`/`CenterCameraOnAdventureJustUnlocked`
  fire correctly on a runtime-cloned polaroid outside the specific
  unlock-reveal sequence (`FullMetagameSessionData.ShowUnlocks`) vanilla
  built them for — plausible but unconfirmed.
- `UIAdventureBrief.SetupParty` / the difficulty-selection popup for a
  custom adventure with non-default starting-hero constraints (forest's
  own `IntroForest` cinematic already overrides the JSON baseline per
  Phase 1e) — not traced.
- Whether a genuinely **separate** custom atlas (its own background +
  camera + polaroid set, vanilla's fully hidden) is better built as (a)
  the *same* `KRLegendsAtlasScreen` scene with vanilla polaroids
  suppressed and a Lab-defined set spawned instead — mirroring
  `EncounterHostSpawnSuppressPatch`'s "gate vanilla's own init off,
  supply ours" precedent, reusing the scene's camera/`UIAdventureBrief`/
  `FullMetagameSessionData` chrome for free — or (b) a genuinely new
  scene. Given the background-art pattern is identical to the map
  layer's already-**high**-feasibility finding (Phase 1d) and there is
  no connectivity system to reproduce at all, (a) looks clearly cheaper,
  but this is not designed here.

---

## Phase 1k — Switching between atlases (screen-anchored arrows)

**Status:** done 2026-08-18, research only — no code, no design gate.
Raised at the user's request: with multiple atlases possible (vanilla's
own, plus one or more Lab-authored custom ones per Phase 1j option B),
add a left and right arrow **fixed to the sides of the player's
screen** — screen space, not world space, so they stay put regardless
of where `CameraAtlasController` has panned the background — that
cycle to the next/previous atlas.

**No vanilla precedent exists for this — it is new Lab-side UI, not
something to reverse-engineer.** Checked every "arrow"/"next"/"page"
button in the decompiled source: `NodeSlotComponent.arrowButton` is a
**world-space** per-node mobile touch hint (Phase 1d), not a
screen-fixed control; `UIGameControllerSettingsDialog.nextPageButton`
and `UIProgressionHelpPopup.nextButton` flip pages *inside* one open
dialog, not between scene-level content sets. Nothing in vanilla swaps
an entire screen's content via a persistent edge control. This phase's
job is finding the right **existing pattern in this codebase** to
extend, not decompiling a vanilla feature that doesn't exist.

**Reusable precedent: `LokrModMenu`'s overlay.** `ModMenuOverlay` is
exactly this shape already, proven working: a persistent Unity
scene/canvas built once at first use, shown/hidden with `SetActive`
rather than reloaded, that survives underneath whatever gameplay scene
is currently active. `SceneManager.sceneLoaded` drives its own
"no-op on the wrong scene" logic (loading fade / `transition` /
`splashScreen`), and `ModMenuAPI.RegisterBlockingOverlay` already
solves "don't let two of these overlays fight for input" — Character
Lab and Ability Lab both register through it. The atlas-switch arrows
should be built the same way: a persistent screen-anchored overlay,
shown only while the active scene is `atlasGame`
(`KRLegendsAtlasScreen`, confirmed by Phase 1j) via the same
`SceneManager.sceneLoaded` check `LokrModMenu` already uses, hidden
everywhere else — not a per-scene prefab addition, and not tied to
`CameraAtlasController` at all.

**What "swap to the next atlas" actually does is Phase 1j's
not-yet-built operation, not a new mechanism.** Phase 1j found the
atlas has no runtime population system today — no code anywhere spawns
or clears a set of `AdventurePolaroid`s. Its own option B (a wholly
custom atlas: suppress vanilla's baked polaroids, spawn a Lab-defined
set instead, mirroring `EncounterHostSpawnSuppressPatch`) is exactly
the "populate this atlas's content" operation the arrows need to call,
parameterized by which atlas is now current — background sprite +
`BoxCollider2D`, camera reset, and the polaroid set. This phase does
not invent a second swap mechanism; it is the UI trigger for the one
Phase 1j already scoped, plus the ordering/cycling logic around it.

**Open design questions for Phase 2 (not decided here):**

- Does the cycle include the vanilla atlas as one stop, or is this
  purely for cycling among Lab-authored custom atlases (with vanilla
  reached some other way, e.g. always first/pinned)? The user's
  phrasing ("switching between different atlases") reads as the former
  — cycle through however many exist, vanilla included — but this
  isn't locked.
- Wrap-around at the ends, or clamp and disable/hide the arrow past the
  last atlas?
- Does switching reset `CameraAtlasController`'s pan/zoom position (a
  fresh view of the new atlas) or try to preserve some equivalent
  framing?
- Atlas identity and order is itself new authored data — a small list
  (id, display order, maybe a name/thumbnail) — separate from, but
  likely stored alongside, whatever schema Phase 2 designs for Phase
  1j's per-atlas content (background + polaroid set).
- Arrow visibility/interactivity while `UIAdventureBrief` (the
  adventure-confirm panel) or an unlock-reveal sequence
  (`FullMetagameSessionData.ShowUnlocks`) is playing — likely the same
  `RegisterBlockingOverlay` coordination `LokrModMenu` already provides,
  not a new blocking mechanism.

---

## Phase 2 — Design gate

**Status:** locked 2026-08-18. Implement from this section. Phase 3 may
start. Do not build a visual map/node/road editor or any atlas
integration in v1.

Same shape as Encounter Creator's own Phase 2: pick the schema, the v1
scope line, and the answers Phase 1's research left as decisions
rather than evidence gaps.

**Phase 1 verdict (one line):** assignment-layer authoring is **high**
feasibility and needs no new engine hooks (JSON → C# object, Harmony
postfix, same shape as Encounter Creator's campaign override); the
physical map (Phase 1d) and atlas (Phase 1j/1k) layers are real,
scoped future work, not v1.

### Locked decisions

| Piece | Lock |
|---|---|
| Type id | `adventure` (`LokrLabApi.AdventureTypeId`) |
| Shape | Many-projects (`IsSingleton = false`), same as Encounter |
| Folder | `Mods/LokrLab/LokrAdventureLab/<slug_token>/` |
| `ScanCategory` | `LokrAdventureLab` |
| Code | `LokrLab/Adventure/`, namespace `LokrLab.Adventure` |
| `ReferenceableProjectTypes` | none for v1. Quest content is vanilla-id-only (below); revisit once Lab encounters can sit on a node (custom-scripting-survey #4 territory). |
| Workspaces | **Setup** (priority 0, default; summary + node table, not a visual board — Phase 1d's editor is later) and **Play** (priority 10). Play is a **real launch**, not an embedded hole: it calls `FullMetagameSessionData.AdventureStartNew(id)` and leaves the Lab, since an adventure spans atlas→map→fight scene transitions that can't be embedded the way a single fight can. No return-to-Lab flow in v1 — same "don't build campaign chrome first" call as skipping the atlas entirely. |
| Bottom panels | none |
| Create sheet | Name / Slug / Alias via `LabSlugCreateFields` (`hoverPrefix` `adventure.create`); `mapPrefab` picker defaults to the Phase 1e-confirmed list (`MapContentZogMapWIP`, `MapTrollTavern`, `MapContentWasteland`, `MapSilveroak`, `MapTutorial`) |
| Node Tree | `Adventure` root → `Nodes` folder (one row per physical node id found on the chosen `mapPrefab`, including hyphenated intermediates — auto-scaffolded, see Data below) → `QuestGroups` folder (named pools) → `Aliases` |
| Node discovery | On `mapPrefab` selection/change, instantiate it once **inactive** (`AssetBundleManager.LoadAsset<GameObject>("scenario", name)` → `Object.Instantiate` disabled), read `MapContentData.nodes[].nodeId`, destroy it. Read-only enumeration, not an interactive board — resolves Phase 1a/1e's "no keep-vanilla path" finding by guaranteeing every node gets a row instead of silently falling to `defaultQuest`. |
| Quest content | **Vanilla `MapQuestDefinition` ids only** in v1 (Phase 1i's own recommendation — even the simplest quest needs real cinematic/reward logic). No Lab-authored quest definitions in v1; the injection hook (`LuaMapQuestDefinitionLoader.LoadData` postfix, Phase 1g) is confirmed but unused until **Phase 7** (raised 2026-08-19, not designed). |
| Adventure identity | **Additive only** — new adventure ids alongside vanilla, never a `Locked`-style claim on an existing one (`forest`, `mountain`, …). Overriding is a separate, later decision closer to `vanilla-encounter-edit.md` Phase 5's shape, not attempted here. |
| Atlas integration | **Explicitly out of Phase 2/v1**, not merely low-priority. Phase 1j left a real blocker (exact polaroid table positions aren't recoverable from decompiled code, need a runtime dump or scene export) and Phase 1k depends on ≥2 atlases existing to switch between — neither is a schema question Phase 2 can resolve today. Revisit as its own design gate once that data exists. v1 Play never touches the atlas. |
| `newMapGenerationConfig` | Not in the v1 schema at all (omitted, not emptied) — Phase 1f confirmed it only assigns type tokens for pool filtering, and v1's node table already lets an author hand-pick `forcedQuest`/homogeneous pools without it. |
| Emergent interrupts | Schema carries `emergentInterruptChance` for forward-compat but Setup v1 doesn't expose it — always written `0` (Phase 1h's recommendation), no per-node `emergentQuestGroup` UI. |
| Save | `AdventureSession.IsDirty`; File → Save / Ctrl+S writes `adventure.json`. Wire `LabSaveUx.TrySaveCurrent` (today: Character / Ability / Encounter). |
| Injection | Harmony postfix on `MapQuestAssignerProvider.Create` (append a built `AdventureConfig` to the composed `Config.adventures` list) + `AdventureManager.Init` (append a matching `AdventureDefinition`) — both confirmed in Phase 1c, additive only, no changes to `GameManager.Assigner`. |
| schema v1 | `mapPrefab` + `nodes[]` + `questGroups[]` + `defaultQuest`/`defaultQuestGroup`/`defaultEmergentQuestGroup` + optional `guild`/`inventory`. No atlas fields, no `newMapGenerationConfig`, no quest-behavior authoring. |

### Data

`project.json` holds identity (same marker as every other Lab type):

```json
{
  "projectType": "adventure",
  "schemaVersion": 1,
  "displayName": "My Custom Adventure"
}
```

`adventure.json` is the assignment payload — the real per-adventure
content, per Phase 1a/1e. `displayName` lives only on `project.json`.

```json
{
  "schemaVersion": 1,
  "mapPrefab": "MapContentZogMapWIP",
  "defaultQuest": "rlDefault",
  "defaultQuestGroup": "empty",
  "defaultEmergentQuestGroup": "empty",
  "emergentInterruptChance": 0,
  "guild": { "food": 20, "loot": 10 },
  "inventory": [],
  "questGroups": [
    { "name": "myWoodsPool", "quests": ["WolfRoad", "BoulderBlock"] }
  ],
  "nodes": [
    { "nodeId": "start", "quests": ["IntroForest"] },
    { "nodeId": "woods1", "questGroup": "myWoodsPool" },
    { "nodeId": "start-woods1", "forcedQuest": "rlDefaultNoInterrupt" },
    { "nodeId": "boss", "forcedQuest": "KrumThrone" }
  ]
}
```

| Field | Rule |
|---|---|
| `schemaVersion` | Required, starts at 1 — no legacy versions to migrate. |
| `mapPrefab` | Vanilla prefab name from the Phase 1e-confirmed list. Picking one (re-)populates `Nodes` via the node-discovery step above. |
| `nodes[].nodeId` | Required, must match a name the discovery step found. One row auto-created per discovered id (terminals and hyphenated intermediates) — deleting a row is not offered in v1; author edits `questGroup`/`forcedQuest`/`quests` in place. |
| `nodes[].questGroup` | Optional. Falls back to `defaultQuestGroup` when unset, matching `RoadQuestAssigner.Assign` (Phase 1a). |
| `nodes[].forcedQuest` | Optional. Vanilla quest id, skips pooling entirely (matches vanilla `ConfigNode.forcedQuest`). |
| `nodes[].quests` | Optional extra list unioned into the resolved pool for this node only (matches vanilla `ConfigNode.quests`). Vanilla quest ids only, per the locked "Quest content" decision. |
| `questGroups[].name` / `.quests` | Named pools of vanilla quest ids, referenced by `nodes[].questGroup`. |
| `defaultQuest` | Required. Vanilla quest id used when a node's pool is empty after filtering. Create sheet pre-fills `rlDefault` (vanilla's own no-op quest). |
| `defaultQuestGroup` / `defaultEmergentQuestGroup` | Required, may be an empty named group (Phase 1h: an empty group is a silent no-op; a missing name logs an error every curve hop). |
| `emergentInterruptChance` | Always `0` in v1 (locked above); field exists for forward-compat with a later phase. |
| `guild` / `inventory` | Optional starting baseline. Author should expect a quest's own `onReach` cinematic (Phase 1e: `IntroForest`) to override these if the reused `mapPrefab`'s vanilla start quest is referenced verbatim — not a Lab bug if so. |

Not in schema v1: `newMapGenerationConfig`, any atlas/polaroid field, any
quest-*behavior* authoring (Lab-built `MapQuestDefinition`s), `Config.party`
(vanilla itself never uses it — Phase 1e).

### Hover keys (later phase)

Not designed in this gate — Encounter Creator deferred its own hover
copy to Phase 8, after Setup/Play existed to hang keys on. Same call
here: `adventure.create.*` / `adventure.node.*` / `adventure.play.*`
keys get written once Setup's actual fields are built, not guessed now.

### Setup vs Play

| Workspace | v1 | Later |
|---|---|---|
| **Setup** | Summary (name, `mapPrefab` picker) + `Nodes` table (auto-scaffolded rows, inline `questGroup`/`forcedQuest`/`quests` editing) + `QuestGroups` editor. No board, no click-to-place — Phase 1d's visual editor is a later phase. | Map viewport (Phase 1d background/node/pathing work), then click-to-assign on nodes directly. |
| **Play** | ~~`FullMetagameSessionData.AdventureStartNew(id)` — a real launch out of the Lab, no embed, no atlas.~~ **Superseded 2026-08-18 — see Phase 4.** Confirmed in-game to also run inside, and mutate, the player's real active save slot; the user wants Play embedded instead of a full launch. | Return-to-Lab flow; atlas entry (Phase 1j/1k) once that gate is run. Embedded Play + save isolation is Phase 4, not "later" — reopened same day as v1's own first Play test. |

---

## Phase 3 — Project type + save

**Status:** Done. Confirmed in-game 2026-08-18 (LokrLab 0.12.144),
mirroring Encounter Creator's own Phase 3 exactly (same scope line:
registration + save, no Play yet).

- `LokrLabApi.AdventureTypeId = "adventure"` (`LokrLabApi.cs`, `LokrLabApi/docs/classes.md` updated).
- `AdventureProjectType.Register()` (`LokrLab/Adventure/`), called from `LokrLabPlugin.Awake()` right after `EncounterProjectType.Register()`.
- `AdventureLabPaths` (`Mods/LokrLab/LokrAdventureLab/<slug_token>/`), `AdventureMapPrefabRules` (the five Phase 1e-confirmed vanilla prefabs — `mapPrefab` picker lives in the root inspector, matching Encounter's `Template` field precedent, not the create sheet).
- `AdventureFileModel` — schema v1 exactly as locked (`mapPrefab`, `nodes[]`, `questGroups[]`, defaults, `guild`, `inventory`). Hand-rolled regex parsing (bracket-matching + field regex), not `SimpleJSON` — deliberately matches `EncounterFileModel`'s convention so it compiles and runs inside the Unity-free xUnit project (`SimpleJSON` is only reachable through a game-assembly reference the test project doesn't have).
- `AdventureSession` (`IsDirty`, `TrySave` writing `project.json` + `adventure.json`); `AdventureCreateSheet` (Name/Slug/Alias, same shape as Encounter's).
- `AdventureNodes` — Node Tree (`Adventure` root → `Nodes` folder → `QuestGroups` folder → `Aliases`, reusing `LokrLab.LabAliasesInspector`) and inspector drawers. Root inspector shows display name, the `mapPrefab` dropdown, and node/quest-group counts; `Nodes`/`QuestGroups` folders are summary-only in this pass — per-row inline editing and the `mapPrefab`-selection auto-scaffold step (instantiate the prefab inactive, read `MapContentData.nodes[].nodeId`, destroy it) are the next increment, not built here.
- `AdventureSetupViewport` — bare summary placeholder (no board). Editing happens through the Node Tree / Inspector, the same surface every other project type uses for non-visual fields.
- `LabSaveUx.TrySaveCurrent()` — new `AdventureSession` branch, mirroring the `EncounterSession` one.
- xUnit: `AdventureFileModelTests` — empty/nodes/questGroups/guild/inventory round-trip, `emergentInterruptChance` always writes 0, malformed-array error path, unrecognized-text-falls-back-to-defaults (documents the parser's lenient, non-validating shape). 302/302 suite passing.

**No Play workspace yet** — deliberately, same reasoning Encounter's
Phase 3 used. Launching a real adventure needs the campaign-injection
Harmony patches on `MapQuestAssignerProvider.Create`/`AdventureManager.Init`
(Phase 1c) converting an `AdventureFileModel` into vanilla's
`MapQuestAssignerPerNodeList.AdventureConfig`/`AdventureDefinition`
shapes — a separate, not-yet-built increment, not part of "register the
project type."

**Not built in this pass, left for the next increment(s):**
- The `mapPrefab`-selection auto-scaffold (instantiate inactive, read node ids, populate `Nodes` rows) — `Nodes`/`QuestGroups` folders currently only show counts.
- Per-node inline editing (`questGroup`/`forcedQuest`/`quests` fields) and quest-group row editing/add/remove.
- The Play workspace and the two campaign-injection Harmony patches.

---

## Phase 3a — Node auto-scaffold + inline editing

**Status:** Confirmed in-game 2026-08-18 — picking a map prefab in
Setup produces real node rows. The user asked whether every new row's
`questGroup`/`forcedQuest`/`quests` coming back **blank** was intended;
it is — see "Blank fields are intentional" below.

- `AdventureNodeDiscovery.DiscoverNodeIds(mapPrefab, out error)` —
  instantiates the prefab from the `scenario` bundle and runs vanilla's
  own `MapNodesHelper.PrepareNodes` on it, then destroys the instance.
  **Deliberately reuses `PrepareNodes` rather than a plain
  `GetComponentsInChildren` scan** — hyphenated intermediate node ids
  (Phase 1e's `start-woods1` style curve stops) do not exist on the raw
  prefab at all; `PrepareNodes` synthesizes them from each road's
  spline (instantiating new intermediate node/connection components and
  destroying the originals), the same bootstrap a real map scene runs
  itself. A bare child scan would have silently produced only the
  terminal ids, missing all the intermediates Phase 1e's forest dump
  found (23 terminal + 30 intermediate = 53 total).
- `AdventureFileModel.MergeDiscoveredNodes(ids)` — adds a blank row for
  every newly discovered id, never touches or removes an existing row
  (Phase 2's "no delete in v1" lock). Idempotent — rerunning discovery
  on an unchanged prefab adds nothing. Pure C#, xUnit-tested
  (`MergeDiscoveredNodes_AddsMissingRowsOnly`/`_RunTwice_IsIdempotent`/
  `_IgnoresNullAndEmptyIds`).
- `AdventureNodes.ScaffoldNodes(file)` wires discovery + merge together
  and reports the result via `LokrLab.Lab.SetStatus`. Called from the
  `mapPrefab` dropdown's `OnValueChanged`, from a new **Rescan** button
  on the Nodes folder (manual re-trigger without changing the prefab),
  and once during `AdventureProjectType.CreateNew()` so a fresh
  adventure already has real node rows for the default Forest prefab
  instead of an empty tree.
- Node Tree now lists one real child per node under `Nodes` and one per
  named pool under `QuestGroups`, with inline inspectors:
  `DrawNode` (`questGroup`/`forcedQuest`/`quests` — quest lists are a
  single comma-separated text field, split/joined on edit, not a
  list-add-remove widget); `DrawQuestGroup` (name, quest list, Remove
  button — renaming a group does **not** cascade to nodes that already
  reference the old name, called out in the field's own hover copy).
- **Add Quest Group** (`File` menu + a button on the `QuestGroups`
  folder) mints `group_1`, `group_2`, … and focuses the new row,
  mirroring Encounter's `Add Combatant` pattern. Node rows are still
  add-only via discovery — no manual "Add Node," matching the lock
  that every row must correspond to a real physical id.
- xUnit: full suite 305/305 passing.

**Blank fields are intentional, confirmed with the user 2026-08-18.**
`AdventureNodeDiscovery` only reads which physical node ids exist — it
does not read what vanilla actually assigned to them. Per the locked
"Quest content" decision, v1 is an **authoring** tool (write a new
assignment on a reused physical map), not an **import** tool (copy
vanilla's own assignment onto that map) — those are deliberately
different jobs, the same distinction Encounter Creator draws between
its own base authoring flow and `VanillaEncounterImporter`. A freshly
scaffolded, still-blank node is not broken: `RoadQuestAssigner.Assign`
(Phase 1a) falls through an unset `questGroup` to `defaultQuestGroup`,
and an empty/undefined group to `defaultQuest` (`rlDefault`, vanilla's
own no-op) — so an all-blank adventure is a safe, playable "does
nothing anywhere yet" starting state, not an error state. Filling in
real content is the author's job via `DrawNode`/`DrawQuestGroup`
(built), or a possible future **vanilla-assignment import** feature
(not built, not decided) that would pre-fill fields by reading a real
adventure's own `Balance/QuestsAssigners` data the way Phase 1e's
catalog already dumped forest's — raised as an open option for
whoever picks up the next increment, not committed to here.

**Known gap, closed 2026-08-19 (LokrLab 0.12.169):** Forced quest /
Default quest / Add-to-pool are dropdowns over a vanilla quest catalog
(live `MapManager` ids plus a curated fallback). Extra quests on a node
can still be typed as a comma-separated list. A typo'd id in that one
field still saves silently and only surfaces at `RoadQuestAssigner.Assign`.

---

## Phase 3b — Play workspace + campaign-injection patches

**Status:** Code complete 2026-08-18 (LokrLab 0.12.148 after two
same-day fixes, see below), 305/305 xUnit tests passing (no new pure-C#
domain code — this pass is entirely Unity/Harmony-facing, so nothing
new to unit-test). **Not yet confirmed in-game** — the first real Play
attempt surfaced two real bugs (both fixed, see below); still needs a
clean end-to-end run before this line moves to confirmed.

**Same-day fix, LokrLab 0.12.146 → 0.12.147.** The first build
(0.12.146) shipped `[HarmonyPatch(typeof(MapQuestAssignerPerNodeList),
MethodType.Constructor)]` with no explicit parameter-types array on
`AdventureQuestAssignerInjectPatch`, following the one existing
constructor-patch precedent in this codebase
(`MetagameManagerInstanciatingPatch`). That precedent's target has only
one constructor and resolves fine with a bare `MethodType.Constructor`;
`MapQuestAssignerPerNodeList`'s constructor did not, and Harmony threw
`HarmonyException: Undefined target method` out of `harmony.PatchAll()`
in `LokrLabPlugin.Awake()` — confirmed from `BepInEx/LogOutput.log`.
Because that exception was never caught, **the entire LokrLab plugin
failed to initialize**, including `ModMenuRegistration.Register()`,
which is why the user saw an empty mod menu with no Lab entries at all,
not just a missing Adventure Play button. Fixed by passing the
constructor's parameter types explicitly:
`MethodType.Constructor, new[] { typeof(string), typeof(Func<string,
string>) }`. Lesson for any future constructor patch in this codebase:
always pass the explicit `Type[]` overload, even when the target
appears to have only one constructor — don't rely on the bare
`MethodType.Constructor` precedent holding for a different type.

- `AdventureCampaignRegistry.ScanAll()` (`LokrLab/Adventure/`) — scans
  `AdventureLabPaths.Category` fresh from disk (same deliberately-
  uncached choice as `EncounterCampaignOverrideRegistry`, and for the
  same reason: both injection sites below fire once per game session,
  not per frame). Skips any project with a blank `mapPrefab` — Setup
  always defaults one, so this only excludes a hand-edited/corrupt
  `adventure.json`.
- `Patches/AdventureQuestAssignerInjectPatch.cs` — Harmony postfix on
  `MapQuestAssignerPerNodeList`'s constructor (the point where vanilla's
  own `parent`/`includedAdventures` chain has already resolved into the
  final flat `Config` — `LoadedConfig` exposes the same object this
  postfix mutates in place). Converts every scanned `AdventureFileModel`
  into a vanilla `MapQuestAssignerPerNodeList.AdventureConfig` and
  appends it to `Config.adventures`, skipping any id already present so
  a Lab folder can never shadow a real campaign adventure. Mints a
  non-null `newMapGenerationConfig` with empty (not null) `roads`/
  `rules`/`refineRules` lists — confirmed by reading `RoadAssignerHelper.Assign`
  directly that an empty `roads` list is a true no-op, but a **null**
  `NewMapGeneration` object NREs, since `AssignQuests` calls
  `RoadAssignerHelper.Assign(adventureConfig.newMapGenerationConfig)`
  unconditionally regardless of `enabled` (Phase 1f's own finding).
  Maps `AdventureNodeModel.Quests` (`List<string>`) onto vanilla's
  `ConfigNode.quests` (`List<ConfigQuest>`, each just a `name` field) —
  the real schema shape mismatch Phase 1e flagged.
- `Patches/AdventureDefinitionInjectPatch.cs` — Harmony postfix on
  `AdventureManager.Init()`. Appends a thin `AdventureDefinition` (id,
  `unlockAchievement = null`, `isTutorial = false`) for every scanned
  adventure into **both** `adventuresConfig.adventures` and
  `.adventuresById` — the dictionary matters as much as the list here,
  since `AdventureManager.IsUnlocked` reads the id straight out of
  `adventuresById` with no null guard on the lookup result. A null/blank
  `unlockAchievement` reads as always-unlocked on a non-demo build
  (confirmed from `IsUnlocked`'s own body), matching v1's "no
  achievement-gating system for Lab content" scope. Never touches the
  required `tutorial` key — appends only, same as the other patch.
- `AdventurePlayLauncher.Start(session)` (`LokrLab/Adventure/`) — the
  Play workspace's `EnterViaSceneTransition` callback. Saves the current
  adventure, then replicates `FullMetagameSessionData.AdventureStartNew`'s
  essential logic directly (default `QuestAssignmentStrategy` when
  unset, `MetagameManager.instance.Player.AdventureManager.CreateNewAdventure(id, true)`)
  rather than depending on finding a live `FullMetagameSessionData`
  instance — the Lab can be opened from the title screen, which has
  none. The scene exit itself goes through `CharacterLabScene.CloseTo(SceneDB.GetScene(SceneDB.MAP))`,
  not a direct `TransitionSceneComponent` call — `CloseTo` is the only
  path that quiesces the Lab's own state (flush, `LabClosing`, session
  clear) and sets `IsOpen` false first; `EmbeddedFightEndTransitionPatch`
  already prefixes `TransitionSceneComponent.TransitionToNextScene` and
  silently swallows it while the Lab is open, so skipping `CloseTo`
  would no-op the transition instead of leaving the Lab.

**Second same-day fix, LokrLab 0.12.147 → 0.12.148.** With the constructor-patch
fix above, Play actually reached the map scene (confirmed via `LogOutput.log`:
`LokrLab CloseTo 'KRLegendsMap_Roguelike'` → `Scene loaded: krlegendsmap_roguelike`)
but then crashed inside `NewMapManagerComponent.Start()`:
`Exception: Could not find definition for quest group  in node zog3-zog5`, thrown
from `RoadQuestAssigner.Assign`. That exception being uncaught left the map
manager half-initialized, and `UIMapNavProxy.Update()` NREd every single frame
from then on — confirmed from the log, hundreds of repeated
`NullReferenceException`s until the game eventually self-recovered back to the
title screen. Root cause: `RoadQuestAssigner.Assign`'s fallback-to-default only
fires when a node's `questGroup` is exactly `null`
(`if (questGroup == null) questGroup = config.defaultQuestGroup;`) — but
`AdventureNodeModel.QuestGroup` defaults to `""`, never `null`, so every blank
Lab node (the overwhelming majority, per Phase 3a's "blank fields are
intentional" design) was looking up a quest group literally named `""` instead
of falling through, and `defaultQuestGroup` was *also* blank by default
(`AdventureFileModel.CreateEmpty()`), so even the fallback path would have hit
the same missing-group error. This would have broken nearly every Lab-authored
adventure's Play button, not an edge case. Fixed in
`AdventureQuestAssignerInjectPatch`: blank `questGroup`/`forcedQuest` strings on
a node are normalized to `null` before building the vanilla `ConfigNode`, and a
reserved, always-present, always-empty quest group (`__lokrEmpty`) is injected
into every adventure's `questGroups` and used for `defaultQuestGroup`/
`defaultEmergentQuestGroup` whenever the file leaves those blank — matching
Phase 2's own schema note that these fields are "required, may be an empty
named group," which the Lab had never actually been creating.

- `AdventureProjectType.Register()` — added a **Play** workspace
  (priority 10, `IconKey = "Sandbox"` matching the tab icon every other
  project type's own Play/Sandbox tab uses) with `RequiresSceneTransition`
  always true and `EnterViaSceneTransition = AdventurePlayLauncher.Start`.
  `LabShell.ActivateWorkspace` already has this exact branch built in
  (unused by any project type until now) — selecting the Play tab calls
  the launcher and returns immediately, no in-shell viewport is built,
  matching the Phase 2 lock ("leaves the Lab entirely... no return-to-
  Lab flow in v1") exactly.

**Not addressed here, left for whoever confirms/iterates on this pass:**
- No in-game confirmation yet (see Status above) — the highest-priority
  next step, not further feature work.
- `Config.limits`/`globalQuests`/`mapOrientation`/`Config.party` are not
  in schema v1 (per the Phase 2 lock) and are written as empty/null on
  every injected `AdventureConfig` — an author cannot set limits or
  global quests on a Lab adventure yet.
- If the Lab is opened while a live `FullMetagameSessionData` exists
  (mid-run, from the atlas scene), `AdventurePlayLauncher` still uses
  its own replicated logic rather than calling that instance's real
  `AdventureStartNew` — functionally equivalent by design, but not
  proven identical in every edge case (e.g. `HideStuffForTransition`'s
  UI-canvas cleanup) since that path hasn't been exercised in-game yet.
- **Superseded by Phase 4, raised the same day as the first real Play
  test**: Play runs inside, and mutates, the player's real active save
  slot, and the user wants it embedded rather than a full scene-leave
  launch. Both are real, not stylistic — see Phase 4 below.

---

## Phase 4 — Embedded Play + dedicated Lab-test slot

**Status:** Confirmed in-game 2026-08-18, LokrLab 0.12.149. Isolation path
locked by the user to a dedicated Lab-test slot (`SetActiveSlot(99)`),
not `disableFileAccess`. Play is an in-shell workspace (Start / Stop +
hole), not a `CloseTo` launch.

The user's first real Play test (Phase 3b, same day) surfaced two
problems with the "real launch" approach Phase 2 locked, both reported
directly by the user: (1) Play runs inside whatever save slot is
currently active (confirmed "save 1") and **mutates it** — not merely
a UI inconvenience, a real, already-happened side effect on the user's
actual save data (see "Confirmed data-loss mechanism" below); (2) the
user wants Play embedded in the Lab (like Character/Encounter Sandbox),
not a full scene-transition launch that leaves the Lab entirely. This
reopened Phase 2's own "Setup vs Play" lock rather than extending it —
both changes are more than a tweak to the old `AdventurePlayLauncher`
(removed this pass).

### Confirmed data-loss mechanism (not hypothetical)

Phase 3b's `AdventurePlayLauncher.Start` called `AdventureManager.CreateNewAdventure(id,
triggerSave: true)`. That method unconditionally calls
`SaveGameManager.DeleteRun(triggerSave)`, which resets the **current run**
(active heroes on the map, map/quest progress, guild/inventory state,
`GameManager.CurrentAdventure`, run-scoped achievement counters — not the
hero roster, meta-achievements, or account-level progression, which live
in a separate part of the save `DeleteRun` never touches) and, because
`triggerSave` is `true`, immediately calls `SaveGameManager.Save()`,
serializing that now-emptied run to disk over whatever slot is currently
active (a plain static `SaveGameManager.SLOTIDX`, defaulting to 1 — there
is no per-session slot binding, `MetagameManager.instance` just *is*
"whichever slot is loaded"). **Any in-progress real run on that slot at
the moment Play is clicked is gone once this fires, replaced on disk by
the Lab's test adventure.** `disableFileHistory` is `true` at boot (per
this project's own `LogOutput.log`), so there is no automatic save-history
rotation to recover from — this is not undoable by the mod after the
fact. The user hit this once running Phase 3b's Play button. Phase 4's
slot-99 switch runs *before* `CreateNewAdventure`, so that write lands
only on the test slot.

### Part 1 — Save isolation (locked: dedicated slot 99)

Implemented in `AdventureSaveIsolation` / `AdventurePlayRules.TestSlotIndex`
(99). Each Play:

1. Snapshots the current metagame with `ISaveGameManager.CreateSaveGame`
   while still on the player's slot.
2. `SetActiveSlot(99)`, `DeleteSlot(99)` (fresh default each Play),
   `MetagameManager.Reset()`, then first `.instance` access loads the
   empty test slot (`LoadDefaultSaveGame` → vanilla trio party).
3. `CreateNewAdventure` then writes only slot 99.
4. Stop / Play-tab leave / Lab close / plugin unload: `SetActiveSlot`
   back to the captured player slot, `Reset()`, `Load(snapshot)` so
   unsaved in-session run progress is restored and the original slot
   file is never written.

`disableFileAccess` was the rejected alternative (stops the disk write
but still resets the live run, and is globally blunt). If capture already
points at 99 (a crashed previous Play), restore falls back to slot 1.
A leftover slot-99 file after Stop is harmless — it is never a
player-facing slot, and the next Play deletes it first.

### Part 2 — Embedding a full adventure, why it's harder than the existing fight embed

`EmbeddedSceneHost` (the mechanism Character/Encounter Sandbox already
use) is built for exactly **one** additive scene at a time — a second
`Start()` tears the first down, and it does not itself intercept a
`LoadSceneMode.Single` load triggered from inside the embedded scene.
The existing embed's self-containment instead comes from
`EmbeddedFightEndTransitionPatch`, a Harmony prefix that unconditionally
blocks **every** `TransitionSceneComponent.TransitionToNextScene` call
game-wide while `CharacterLabScene.IsOpen`, because a single embedded
fight has no legitimate reason to transition anywhere on its own — Sandbox
drives fight-end cleanup directly off the `FightEnded` event instead of
letting vanilla's own win/lose scene-transition logic run.

**That trick does not carry over to an adventure.** A real adventure
*needs* internal Single-mode transitions to function — map → fight on
reaching a combat node, fight → map on returning — every one of which
goes through the same `TransitionSceneComponent.TransitionToNextScene`
call the existing patch blocks unconditionally. Blocking all of them
breaks the adventure; blocking none of them breaks the embed (a Single
load unloads every scene that isn't `DontDestroyOnLoad`, lab included).
Phase 4 solves that by classifying the destination (`AdventurePlayRules`)
and redirecting Internal / ReturnToMap calls to `EmbeddedSceneHost.Start`
(one additive scene at a time — map unloads when fight loads, and the
reverse) instead of keeping the map scene loaded underneath. Leave
destinations stop Play. `EmbeddedSceneHost.Stop` now also nulls
`NewMapManagerComponent` so the next map load does not bind a leftover.
No vanilla code path loads the map additively; this is the first.

### Phase 4 lock (2026-08-18)

- **Isolation:** dedicated slot 99. Each Play deletes that slot first
  (clean default, not a persisted test-run). Player slot is snapshotted
  in memory and reloaded on exit.
- **Embed scope:** the map ↔ fight loop stays inside one Lab hole.
  Atlas / title / other leave destinations stop Play and stay in the Lab.
  Victory / defeat skip those screens and reload the map embed
  (`AdventurePlayRules.Classify`).
- **Transition handling:** `EmbeddedFightEndTransitionPatch` still
  blocks every Single load while the Lab is open, except Adventure Play
  redirects classified destinations to `EmbeddedSceneHost.Start`.
  `FightEndedHandler` is allowed while Play is active so
  `RegisterFightResult` / next-encounter still run; the following
  `TransitionToNextScene` is what gets redirected.
- **Workspace:** Play is in-shell (`AdventurePlayViewport`, Start / Stop
  + hole). Selecting the tab no longer leaves the Lab.

---

## Phase 5 — From-scratch map editor (replaces reused-`mapPrefab` as the goal)

**Status:** Code complete 2026-08-18, LokrLab 0.12.150; custom
background PNG in 0.12.152; Setup path-node markers switched to the
real shared in-game node-slot sprite (`mapnodeslotnew`, found by
dumping the `scenario` bundle's own asset catalog rather than guessing
a name) at Play-accurate world scale in 0.12.160. **Confirmed in-game
2026-08-18** — an authored map played end to end through embedded Play
(Phase 4): nodes reachable, roads walkable, boss node reached.
Direction was locked the same day: from-scratch authoring **replaces**
reused-vanilla-`mapPrefab` as the destination, rather than sitting
alongside it. Phase 1d's order still applies — background/nodes/pathing
first, curve editor last.

**What carries over from Phases 3/3a/3b, unchanged in shape:** the
`adventure` project type, save/dirty wiring, node/quest-group authoring
model, both campaign-injection Harmony patches, and Phase 4's embedded
Play / slot 99. Those still operate on *a* node graph plus quest-group
data. Phase 5 changes where the node graph comes from.

**Locked 2026-08-18 (schema v2 + host-art synthesis):**

| Decision | Lock |
|---|---|
| Schema | v2. `authoredMap` bool; `nodes[]` gain `x`/`y`; `roads[]` (`from`/`to`, optional `points[]` curve knots as of 0.12.163); `bounds` `{minX,minY,maxX,maxY}`; optional `background` (project-relative PNG, 0.12.152). Assignment fields unchanged. |
| New projects | `authoredMap: true`, one `start` node at the origin, empty roads, default bounds `-16,-10`..`16,10`. |
| Existing v1 projects | Parse with `authoredMap` false and still play the reused prefab. Inspector offers **Switch to authored map** (drops hyphenated intermediates, grids terminals, clears roads). |
| `mapPrefab` | Host art only on an authored map (connection prefab, intermediate prefab, backdrop). Still required for Play. |
| Setup | In-shell 2D board (not a map-scene embed): Select / Place Node / Connect. Clicking a node selects it in the Node Tree (0.12.165). Select authors road curves (click a road to add a handle, drag to bend, right-click to remove). Camera bounds editable on the Adventure inspector. |
| Runtime load | `NewMapManagerComponent` still `LoadAsset`s the host prefab. `AdventureMapPreparePatch` prefixes `MapNodesHelper.PrepareNodes` and `AdventureMapHost.ReplaceGraph` swaps in Lab nodes + sampled `cachedPath` roads (five-point lerp when `points` is empty, Hermite otherwise). Embedded Play prefers the open session; a real atlas polaroid start (no Lab session) uses the on-disk project for `GameManager.CurrentAdventure` — without that, Forest host art loaded with Lab node ids that do not exist there ([`atlas-polaroid-starts-empty-forest.md`](../../issues/resolved/atlas-polaroid-starts-empty-forest.md), LokrLab 0.12.228). The rewrite runs only when `NewMapManagerComponent.map` is this instance, so Lab node discovery still reads the untouched host prefab. `GetPathTo` and `MoveToNode` each drop the first vertex, so a hop needs three points. The connection's private `intermediateInfo` field is bound to an empty list (Awake-cached null invents a 0.5 `start-node_2` stop; a 3-point split then empties the second hop). Then vanilla `PrepareNodes` / `PrecalcPaths` run as usual. |
| Play check | Authored maps need `start` and `boss` (vanilla `RecalcDijkstras` NREs if `boss` is missing), host art, and valid roads. v1 still only needs `mapPrefab`. |

**Phase 1d sub-pieces in this ship:**

1. **Background art + camera bounds** — authored `BoxCollider2D` size/offset
   on the host `backgroundTransform`. Optional project-local `background.png`
   (0.12.152) is contain-fit at its own aspect (0.12.153). Authored Play
   deletes host backdrop/props/decor first. Setup pans (right/middle/empty
   drag) and zooms (scroll).
2. **Node placement + visuals** — author positions on the Setup board;
   Play clones a host `MapNodeDataComponent` per row. Per-node visual/kind
   art is a leftover (host node template + vanilla quest visuals).
3. **Node graph / pathing** — Lab-spawned connections, then vanilla
   `PrepareNodes` / `PrecalcPaths`.
4. **Road / connection curves** — **done, LokrLab 0.12.163, confirmed in-game 2026-08-19.** Interior
   world-space knots on `roads[].points`; Setup Select tool inserts /
   drags / right-click-deletes handles; Play samples a curvature-0.5
   Hermite into `cachedPath` and `Spline2DComponent` (empty `points` still
   uses the five-point lerp). Intermediates stay empty — handles bend the
   road, they are not extra quest nodes.

**Leftover (still Phase 5's own follow-ups, not a new track):**
per-node visual/kind picker **done, LokrLab 0.12.162, confirmed
in-game 2026-08-18** — `AdventureNodeKindRules` (`None`/`Combat`/`Recruit`/
`Challenge`/`Store`/`Enigma`, confirmed live via 0.12.161's diagnostic
logging: the shared `mapnodeslotnew` prefab's `flagIcons` really does
carry all 6, `Visited` excluded as a runtime state not an author
choice), a new `AdventureNodeModel.Kind` schema field (schema v2,
Setup-board-only — does not affect runtime quest assignment, since v1/v2
only reference vanilla quest ids and the real flag a player sees comes
from the *assigned quest's own* `kindFlag`), a Kind dropdown on the node
inspector, and a small flag-icon overlay on the Setup board's node
marker via `AdventureNodeMarker.KindSprite`. 9 new xUnit tests
(`AdventureNodeKindRulesTests` + a `NodesRoundTrip` extension),
355/355 passing; spline control-point editor **done, LokrLab 0.12.163**
(10 new `AdventureRoadCurveTests`, 394/394 xUnit); importing a vanilla
prefab's live positions onto an authored board (Convert keeps
assignment rows, not world positions). Quest-id dropdown pickers for the node inspector (`AdventureQuestCatalog`/`AdventureQuestCatalogLive`/`AdventureQuestAssignmentRules` — curated + live-loaded vanilla ids, per-kind filtering, a "what will Play actually do" description line) done and **confirmed in-game 2026-08-19**. Custom background image shipped in LokrLab 0.12.152
(`background` on `adventure.json`, copied PNG). Setup path-node markers
switched from the host map's own (sprite-less) content to the real
shared node-slot prefab's `selectableSprite` at Play world size
(0.12.158, corrected to the right prefab in 0.12.160 -- see below).

**Node marker sprite fix, LokrLab 0.12.158 → 0.12.160.** The first
attempt (0.12.158) read `MapContentData.intermediateNodePrefab` and
every `MapNodeDataComponent` off the authored map's own host `mapPrefab`
(`MapContentZogMapWIP`) looking for a `SpriteRenderer` -- confirmed by
added diagnostic logging to render as a plain colored box every time,
because none of that map's 24 nodes carry a sprite at all. The real
in-game node icon is `NodeSlotComponent`, one shared prefab
`NewMapManagerComponent` instantiates per node at runtime
(`nodeSlotPrefab`) -- not part of any map's own baked content, so no
`mapPrefab` scan could ever find it. Rather than load the whole map
scene just to read that one field, the `scenario` bundle's own asset
catalog was dumped directly (`AssetStudioModCLI -m dump
--export-asset-list xml`, the same tool
`docs/character-reference/_extracted/base-game/scenario/catalog/`
already uses) to find it as a standalone loadable asset instead:
container `mapnodeslotnew`, root GameObject `MapNodeSlotNew` carrying a
real `NodeSlotComponent` with children matching its fields exactly. One
prefab, shared by every adventure (the overworld scene is reused for
all of them), so `AdventureNodeMarker`'s lookup no longer depends on
`AdventureFileModel.MapPrefab` at all. Confirmed in-game 2026-08-18.

---

## Phase 6 — Tavern / recruit-node hero pools

**Status:** Raised 2026-08-18 at the user's request, research done, **not
designed — no schema, no code.** The user remembered that the old
pre-BepInEx mod added heroes to tavern nodes by hand-editing Lua, and
asked (a) how vanilla's tavern/recruit system actually works and (b)
for an easier way to extend it, tied to the `Recruit` node kind
(one of the 6 real `kindFlag` icons confirmed live in-game this session
— `Challenge`/`Combat`/`Enigma`/`Recruit`/`Store`/`Visited` — see Phase
5's node-marker work above) that the per-node kind picker (in progress)
will let an author assign.

**This is a concrete instance of a gap [custom-scripting-survey.md](../not-started/custom-scripting-survey.md)
already flagged but left unresearched**: that doc's own "Not researched
here" list asks *"whether an additive (not override-only)
`ResolvingScript`-style hook is feasible to build, and for which
loading shape first"* — this phase answers that question for one real,
high-value case instead of leaving it abstract. Ownership already
pointed here: the survey's "Suggested ownership" table already assigns
survey area #3 (`CinematicMapHelper`, which owns `AddHero`/hero
recruitment) to this track.

### How vanilla's tavern system actually works

**`kindFlag` is cosmetic only** — `MapQuestDefinition.kindFlag` just
selects which flag icon `NodeSlotComponent.Reveal` shows
(`flagIcons.GetSpriteByName("Asst_Flag" + kindFlagId)`); it has no
other runtime effect. The real tavern behavior is 100% authored in the
quest's own Lua script (`TavernNew`/`SilveroakTavern`/`WastelandTavern`
are the shipped ones) — there is no dedicated `UIRecruit`/`TavernQuest`
C# class. It opens the same generic `UITeamManage` panel the hero bar
uses, via a Lua-callable bridge:
`CinematicMapHelper.ShowTeamManage(titleFunc, candidatesListFunc, afterFunc)`.

**The recruitable-hero list is not a config file or a `MapQuestDefinition`
field — it's hand-written, twice, per hero, inside each tavern's Lua:**

1. An **availability scan** builds the dialog's offered options:
   ```lua
   local heroesAvailable = {}
   if( cinematicMapHelper.HeroByTag("Knight") == nil ) then table.insert(heroesAvailable, "Knight") end
   -- one such line per hireable hero
   d.data.options = cinematicMapHelper.RandomItemN(heroesAvailable, 3)
   ```
   `HeroByTag(tag)` filters out heroes the player already owns; three
   are randomly offered as dialog choices.
2. Picking one sets `context.SetObject("option", "recruit<Tag>")`, which
   a matching **`ConditionalIf` branch** turns into the actual hire:
   ```lua
   cinematicMapHelper.ConditionalIf(|| ... == "recruitKnight",
       cinematicMapHelper.ShowTeamManage(||"Team Manage", || {"MinionFemaleKnight"}, checkRecruited))
   ```
   One such branch per hero (16 in the real `TavernNew.lua`), each
   naming a hero *archetype* id fed straight to `HeroManager.CreateHero`.

No gold/item cost gates recruitment itself in the dialog flow (only the
separate "Rest" branch costs gold, for healing). A second, apparently
legacy mechanism exists in `AdventureMetagameManager.GenerateRecruits()`
(a `LootTable` named `"adventure-recruit-<adventureId>"`, via
`InventoryManager.GetLootTable`) — real and config-driven, but belongs
to what looks like an older, non-map adventure-mode screen, not the
current roguelike map's tavern quests; noted for completeness, not the
mechanism to build against.

**Confirmed unrelated to `CharacterAPI.BuildingHeroRoster`.**
`LokrCharacterLoader/CharacterAPI.cs`'s `BuildingHeroRoster` event (and
the old mod's equivalent `HeroRosterManager.AddToRoster` splice) governs
*which heroes exist / are constructible at all* — it does **not** put a
newly-added hero at any tavern. A hero added only through
`BuildingHeroRoster` is usable everywhere except a vanilla tavern's
dialog, unless that tavern's own Lua also names its tag. These are two
separate, unrelated systems — confirms the user's own recollection.

### How the old mod did it

`IronhideScriptLoader`'s override hook (the ancestor of today's
`CharacterAPI.ResolvingScript`) is **first-match-wins, whole-file
replacement**, not a merge. Real evidence survives in this repo: the
"Official Pack"'s `new_heroes_lib/Lua/TavernNew.lua` (and matching
Silveroak/Wasteland files) are complete, hand-copied duplicates of the
~1110-line vanilla script, each extended with the exact double-edit
pattern above (one `table.insert` line in the availability scan, one
matching dialog `Response` node, one matching `ConditionalIf`/
`ShowTeamManage` branch) — repeated per added hero, scattered across
hundreds of lines, per tavern file. **Structural downside worth
carrying forward:** because the override is first-match-wins with only
a warning on collision, two independent mods both wanting to add a
hero to the same tavern can't compose — whichever mod's folder is
scanned first wins outright and the other's edits are silently
dropped. Any Lab-side answer should not repeat this.

### A candidate mechanism (not designed, not locked)

Full-file override (what `CharacterAPI.ResolvingScript` already
provides, matching the old mod exactly) works but inherits the same
non-composable, hand-duplicate-everything downside. The research above
suggests a more surgical alternative worth designing next: a small,
declarative registration —
*"add hero `(tag, archetypeId)` to tavern quest `(questId)"* — resolved
by a **targeted text-splice** into the vanilla tavern script's source at
load time (inserting a `table.insert(...)` line and a matching
`ConditionalIf`/`ShowTeamManage` branch at known anchor points) rather
than requiring a full duplicate of the file. Done through
`CharacterAPI.ResolvingScript` (or a new, more surgical loading hook),
multiple registrations from different mods/Lab projects could layer
additively instead of first-match-wins. This is a real, scoped design
direction — not decided or built here.

### User-directed design, 2026-08-18 — fields live on the character

The user gave a concrete structural spec for the authoring side,
answering one of the open questions above directly: **this is a
`LokrCharacterLoader`/`CharacterAPI` surface** (recruit fields live on
the character, not the tavern), not something that lives on a tavern
or an Adventure project.

- **Availability mode, per character:**
  - **All** — recruitable at every tavern; the character defines
    **one** shared set of recruit properties.
  - **Whitelist** — an explicit list of taverns; each list entry is a
    dropdown (pick a tavern) that, once a tavern is chosen, reveals
    that tavern's own property fields — so a character can define
    **different** properties per tavern, not one shared set, when
    using this mode.
  - **Blacklist** — "all but": recruitable everywhere except the
    listed taverns (same per-entry dropdown shape as the whitelist, it
    just inverts which taverns are excluded rather than included).
- **Tavern identity — the user's own open question, now answered.**
  "I am not sure if taverns have ids" — confirmed this session: there
  is no separate tavern-id registry. **A tavern's identity is its own
  vanilla Lua `quest.id`.** Re-scanning the Official Pack override
  targets found a fourth one beyond the three already read in full:
  `SecondWind` (`quest.kindFlag = "Recruit"`, plus apparent sequel
  quests `SecondWind2`/`SecondWind3`, not yet read) alongside
  `TavernNew`/`SilveroakTavern`/`WastelandTavern`. This is not
  necessarily the complete list — `Balance/QuestsDefinitions` was not
  fully scanned for every `kindFlag = "Recruit"` quest this session —
  but confirms the id space a whitelist/blacklist dropdown would need
  to enumerate is just "known recruit-kind quest ids," nothing more
  exotic.

### A design finding: one generic template could also answer "custom taverns for adventures"

The user's second open question — "how do we plan to do custom
taverns for adventures... this should be supported" — has a promising
answer that falls out of the character-side design above, not
something separately invented. Vanilla's own tavern Lua is
hero-specific *because* the recruit list is hardcoded per script (one
`ConditionalIf`/`ShowTeamManage` branch per hero, Part 1 above) — that
hardcoding is the entire reason extending a tavern requires touching
Lua at all, in both the old mod's approach and this doc's earlier
"targeted text-splice" idea. But once eligibility is fully character-side
and driven by tavern id (as the user is proposing), the quest-side Lua
no longer needs to know about individual heroes — **one shared,
generic "recruit quest" Lua template, parameterized only by "which
tavern id am I,"** could:

1. Look up every character registered for this tavern id (all-mode
   characters, plus whitelist entries naming it, minus blacklist
   entries naming it).
2. Run the same `HeroByTag` availability scan + `ShowTeamManage` flow
   already researched in Part 1, generically, off that computed list
   instead of a hardcoded per-hero branch.

If that generic template replaces each of the four (or more) known
vanilla tavern scripts via `CharacterAPI.ResolvingScript`, extending an
*existing* tavern stops needing any Lua edit at all — purely a
character-side registration. And the same template, pointed at a
Lab-authored `Recruit`-kind node's own `NodeId` as its tavern id, would
give a from-scratch Adventure Creator tavern (Phase 5's node-kind
picker) real, working recruit behavior with **no Lab-authored Lua at
all** — directly answering the user's "not sure how we'd support
custom taverns" concern. This reframes Phase 6 from "per-tavern
text-splicing" (the earlier candidate mechanism above) to "one generic
template + a character-side registry" — a smaller, more elegant
surface if it holds up. Genuinely not verified or built — flagged as
the leading direction, not a lock.

### Schema locked 2026-08-18 — recruit-property schema

The user asked for "whatever can be manipulated for taverns... and
other useful properties, like recruit cost" — not just the one or two
obvious fields. `TavernNew.lua` was read in full (all 1110 lines, not
grepped) plus `CinematicMapHelper.ShowTeamManage`, `HeroManager.CreateHero`/
`AfterRecruit`, `UITeamManage`, and the hero-roster/store cost plumbing,
specifically to catalog every real, manipulable piece of per-hero data
in the vanilla flow before proposing fields — every entry below is
sourced from something vanilla already does or a mechanism that already
exists elsewhere in the codebase, not invented.

**Per-character (the "one set" in All mode, or per-entry in
Whitelist/Blacklist mode):**

| Property | Source / precedent | Notes |
|---|---|---|
| `archetypeId` | `HeroManager.CreateHero(archetype)` — the id every `ConditionalIf`/`ShowTeamManage` branch already names | Required. |
| `dialogText` | Every one of `TavernNew.lua`'s 17 hero blocks has distinct greeting/flavor text before the recruit choice | Optional flavor line shown when talking to this recruit. |
| `recruitCost` (gold) | **Real but dead vanilla data**: `TavernNew.lua`'s own `quest.results` defines `recruitKnight`/`recruitRanger`/`recruitMage` at `-50` loot and `recruitBarbarian`/`recruitBombardier`/`recruitDarkKnight` at `-100` — a tiered cost schedule that exists in the shipped script but is never actually wired into the recruit flow (confirmed: no `ExecuteResult`/`rewards =` call references it). Real plumbing to spend it already exists and is proven in `UIStorePanel.BuyItem`: check `GuildManager.GetLoot() >= price`, then `GuildManager.AddLoot(-price)` — the same `IGuildManager` primitive, not new currency code. | Optional, default 0 (free, matching vanilla's actual current behavior). The dead 50/100 tiering is a real, sourced suggestion for a default value scale (cheap vs. premium archetypes), not a guess. |
| `gemCost` | Same `IGuildManager` shape, `AddGems`/`GetGems` instead of loot | Optional alternate/second currency, same pattern. |
| `unlockAchievement` | `HeroRosterConfig.HeroConfig.unlockAchievement` + `HeroRosterManager.IsUnlocked` already gate the *meta roster* this way | Optional. Not reused code (that system is unrelated to tavern availability, confirmed in Phase 6's Part 1 research) but a proven, existing authoring convention worth mirroring instead of inventing a new gate shape. |
| `requiresHeroTag` | Real vanilla precedent: `WastelandTavern.lua`'s Dark-faction recruit is only offered when `HeroByTag("VeznanFaction") != nil` — i.e. "already recruited hero with tag X" gates recruit Y | Optional. Composes with the Whitelist/Blacklist-per-tavern shape the user already specified. |
| `weight` | Not present in vanilla's own `RandomItemN` (uniform pick) but mirrors Encounter Creator's own shipped weighted-variant-pool precedent (Phase 25, schema v21) | Optional, default equal weight — likelihood of being one of the randomly-offered options at a visit. |

**Tavern-level, not per-character** (a property of the tavern / the
generic template's config for that tavern id, not something a
character registers):

| Property | Source / precedent | Notes |
|---|---|---|
| `offerCount` | Vanilla itself already varies this: `TavernNew`/`SilveroakTavern`/`WastelandTavern` offer 3 (`RandomItemN(heroesAvailable, 3)`); `SecondWind` offers 1 | How many recruits are presented per visit. |

**Explicitly not proposed — researched and found no real hook to build
on, would be inventing a new mechanic rather than exposing an existing
one:**
- Starting hero level / equipment / XP at recruit time —
  `HeroManager.CreateHero` always creates a fresh level-1 hero straight
  from the archetype's base `UnitDefinition`; no existing override
  point in the recruit path.
- In-panel cost *display* — `UITeamManage`/`UIHeroManageLeftPanel`/
  `UIHeroManageRightPanel` have no price UI element at all today
  (checked their full field lists). A `recruitCost` value would need
  either new UI or to be communicated narratively in `dialogText`
  (matching vanilla's own reward-text convention) until a UI addition
  is separately scoped.
- A separately-authored recruit `tag` — not a new field at all:
  `Hero.MatchesTag`/`HeroByTag` already read `unitDefinition.cinematicTags`
  off the archetype itself, so the availability-exclusion check can use
  the character's own existing tag rather than a redundant new one.

**Locked 2026-08-18** by the user ("Lock the schema, start building
it") — the tables above are the real schema now, not a candidate list.
`LokrCharacterLoader/CharacterAPI` is confirmed the right home (see
Phase 6a below — built there, not Adventure Creator's own project
type). Exact on-disk JSON shape, locked:

```json
{
  "id": "MinionFemaleKnight",
  "recruit": {
    "mode": "all",
    "archetypeId": "",
    "properties": {
      "dialogText": "Care to join me?",
      "goldCost": 50,
      "gemCost": 0,
      "unlockAchievement": "",
      "requiresHeroTag": "",
      "weight": 1
    }
  }
}
```
`"archetypeId"` (added in the Phase 6b same-day fix below) is optional
and empty by default, falling back to the roster `"id"` above it —
correct by construction for a brand-new custom hero, where a modder
naturally uses one consistent id everywhere. Only needs setting when
the roster id and the `HeroManager.CreateHero`/`ShowTeamManage`
archetype id genuinely differ, which is real and confirmed for at
least one existing vanilla hero (roster id `"OrcCleaver"` vs. archetype
id `"MinionOrcCleaver"` — see Phase 6b). Whitelist mode replaces
`"properties"` with `"taverns": [{ "tavernId":
"TavernNew", "properties": { ... } }, ...]`, each entry with its own
property set. Blacklist mode keeps the shared `"properties"` (same
shape as All) and adds `"excludedTavernIds": ["WastelandTavern", ...]`.
This block rides on the *existing* `legend_*.json`/`companion_*.json`
roster-contribution convention (`CharacterAPI.RosterBuilder.AddLegend`/
`AddCompanion`) — no new authoring file, no new `CharacterAPI` event.
Vanilla's own `HeroRosterConfig` (`JsonUtility.FromJson`) silently
ignores the unrecognized `"recruit"` key, so this is purely additive.

### Phase 6a — Character-side data layer

**Status:** Code complete 2026-08-18, `LokrCharacterLoader` 1.1.19.
366/366 xUnit tests passing (11 new). **This slice has no observable
in-game effect yet** — it's the data foundation only. Nothing reads
`RecruitPoolRegistry` during an actual tavern visit; that's Phase 6b
(below), not built.

- `RecruitPoolModel.cs` (`LokrCharacterLoader`, Unity-free, hand-rolled
  JSON parse matching `AdventureFileModel`'s established convention) —
  `RecruitMode` (`All`/`Whitelist`/`Blacklist`), `RecruitPropertySet`
  (`DialogText`/`GoldCost`/`GemCost`/`UnlockAchievement`/
  `RequiresHeroTag`/`Weight`), `RecruitTavernEntry`
  (`TavernId`+`Properties`), `RecruitConfig`
  (`Mode`/`Properties`/`Taverns`/`ExcludedTavernIds`) with
  `Parse`/`ToJson`.
- `RecruitPoolRegistry.cs` — a plain static registry (`Register`/`Get`/
  `Clear`), keyed by hero id, plus the actual mode-resolution logic:
  `GetEligibleRecruits(tavernId)` / `ResolveForTavern(config, tavernId)`
  implement the All/Whitelist/Blacklist semantics locked above (All =
  eligible everywhere with the shared set; Whitelist = eligible only at
  listed taverns, each with its own set; Blacklist = eligible
  everywhere except the excluded ids, with the shared set). Last
  `Register` for a given hero id wins, matching the roster merge's own
  same-id-replaces rule.
- `HeroRosterManagerPatches.ApplyRosterContributions` (already the
  patch that splices `AddLegend`/`AddCompanion` JSON fragments into the
  vanilla roster text) now also calls `RecruitPoolRegistry.Clear()`
  once per roster (re)load, then `RegisterRecruitConfigs` on the
  merged legends/companions array text — extracts each entry's `id` +
  optional `"recruit"` block (a second, independent read of the same
  merged JSON text; does not touch what `HeroRosterConfig.Parse` itself
  parses) and registers it. This method itself is Unity/Harmony-coupled
  and not unit tested, same as every other Harmony patch in this
  codebase — only `RecruitPoolModel`/`RecruitPoolRegistry`'s pure-C#
  logic is.

- No Lab UI for authoring a character's `recruit` block yet — today
  it's hand-written JSON only, matching the existing
  `legend_*.json`/`companion_*.json` convention.

### Phase 6b — Tavern injection

**Superseded same-day by Phase 6c below** — the user asked for
recruits to appear directly in vanilla's own "Ask for recruits." flow
rather than a separate option, then asked why not go further and
build the whole system as a C#-vs-Lua port; Phase 6c does both.
`RecruitTavernSpliceRules.cs`/`Patches/RecruitTavernScriptPatches.cs`
(described below) are retired/deleted, not kept as a fallback — this
section stays as a record of the approach and why it was replaced.

**Status:** `LokrCharacterLoader` 1.1.24 (after two same-day fixes, see
below). 379/379 xUnit tests passing. **Confirmed in-game 2026-08-18**
— the "Any travelers passing through?" option appears at TavernNew
(Forest) and offers the registered custom recruit. First two real test
attempts each surfaced one real bug (a roster-id vs. archetype-id
mismatch; a wrong `Resources.Load` pattern for the original vanilla
script), both fixed and re-verified before this confirmation. A third,
non-functional pass (1.1.23 → 1.1.24) trimmed the diagnostic logging
added to chase the two bugs down to what a shipped feature should
actually log: an unmodified game (no registered recruit config) now
logs nothing from this feature at all; only a real registration, a
real splice, or a real failure produces a log line.

**Same-day fix, 1.1.20 → 1.1.21.** The first real in-game test (a
`companion_test.txt` registering vanilla's `"MinionOrcCleaver"` as the
recruit) crashed the main menu every frame:
`HeroRosterManager.HasNewRankUp()` → `GetHeroMaxLevel(heroId)` →
`UnityDefinitionsParser.instance.DefinitionsByUnique[heroId]` threw
`KeyNotFoundException`, for every roster entry, once per frame (called
from `PartyButton.NeedsAlert`). Root cause, confirmed by reading
`HeroRosterConfig`/`UnityDefinitionsParser` directly: vanilla has **two
different id spaces for the same hero**, not one. The roster's own
`"id"` (e.g. `"OrcCleaver"`) must match `UnitDefinition.uniqueId`,
which is what `DefinitionsByUnique` (and `HeroRosterManager`'s own
level/rank lookups) key off. The *archetype* id
`HeroManager.CreateHero`/`ShowTeamManage` actually need (e.g.
`"MinionOrcCleaver"`) is a separate `Balance/UnitDefinitions` KV key,
looked up through `GetDefinition` (which has a safe fallback, unlike
the roster-side raw indexer). The test file used the archetype-style
name as the roster `"id"`, which isn't a valid `uniqueId` at all,
hence the crash. Phase 6a's schema had implicitly assumed these were
always the same string — true by construction for a brand-new custom
hero (a modder naturally uses one id everywhere for their own new
content) but false for the vanilla hero used in the first test. Fixed
by adding `RecruitConfig.ArchetypeId` (optional, falls back to the
roster id when unset) and using it — not the roster id — as the
`ShowTeamManage` candidate argument. 4 new tests cover both the
fallback and the override case.

**Second same-day fix, 1.1.22 → 1.1.23.** With the id fix in place, the
recruit config registered correctly (confirmed via added diagnostic
logging: `RecruitPoolRegistry has 1 id(s) registered: OrcCleaver`, `1
eligible recruit(s) for 'TavernNew'`) but the new dialog option still
never appeared in-game. Root cause: `ResolveTavernScript` loaded the
original vanilla script via a direct per-file
`Resources.Load("Balance/QuestsDefinitions/" + scriptName)`, which
silently returns null for these assets — confirmed by the same
diagnostic logging (`could not load the original ... TextAsset`) for
all three supported taverns, consistently.
`IronhideScriptLoaderPatches` itself never does a per-file `Load` for
this folder, only a folder-wide `LoadAll` — matching that already-proven
pattern fixed it: `FindVanillaAsset` now bulk-loads
`Balance/QuestsDefinitions` via `ResourcesWrapper.LoadAll<TextAsset>`
and matches by name.

**User-directed design (2026-08-18), chosen over full per-hero
parity:** one new dialog option, "Any travelers passing through?",
opens a single shared `ShowTeamManage` screen listing every currently
eligible custom recruit together — not a separate greeting dialog per
recruit. This needs only **two** text-insertion points per tavern
script instead of three, meaningfully less surface area for hand-written
splicing into ~1000-line real files to get wrong.

**Real anchors, verified against the real files, not guessed:**
`TavernNew.lua`/`SilveroakTavern.lua`/`WastelandTavern.lua` (Official
Pack's preserved copies) were checked with the actual regex/bracket-
matching logic that ships, not eyeballed — both anchors matched cleanly
in all three, at the expected text locations, confirmed by printing the
surrounding context around each computed insertion point.
`SecondWind` (the fourth recruit-kind quest) correctly does **not**
match either anchor — confirmed structurally different (a one-shot
single recruit, not the repeatable dialog loop the other three share)
and is deliberately excluded, not silently mishandled.

- `RecruitTavernSpliceRules.cs` (`LokrCharacterLoader`, Unity-free,
  regex + string-aware bracket-matching, same convention as every other
  hand-rolled parser in this codebase) — `SupportedTavernIds`
  (`TavernNew`/`SilveroakTavern`/`WastelandTavern`), `TrySplice(vanillaText,
  archetypeIds, out result)`. **Fail-safe by construction**: every
  anchor requires an exact, specific text match before anything is
  mutated; a missing anchor aborts the whole splice and returns the
  input completely unchanged. Chosen deliberately over a looser match —
  a skipped injection is an invisible missing feature; a
  successful-but-wrong one could corrupt the one shared MoonSharp
  `Script` every quest in the game loads into. The new response reuses
  vanilla's own global `checkRecruited` function and the existing
  `context.GetInt("recruited")` flag the "Ask for recruits." response
  already uses — no new quest-context key, and picking a custom recruit
  correctly hides both options together, matching how a vanilla recruit
  already behaves.
- `Patches/RecruitTavernScriptPatches.cs` — registers as a
  `CharacterAPI.ResolvingScript` contributor, added to
  `DefaultContentSources.RegisterAll` right after
  `IronhideScriptLoaderPatches.RegisterDefaults()` so a full
  user-authored `Mods/*/Lua/<TavernId>.lua` override (first non-null
  wins) still takes priority over this additive splice. Only fires for
  a supported tavern id **and** only when
  `RecruitPoolRegistry.GetEligibleRecruits(tavernId)` is non-empty — an
  unmodified game with no registered recruit config never has its
  tavern scripts touched at all. Loads the real vanilla text via
  `ResourcesWrapper.Load<TextAsset>("Balance/QuestsDefinitions/" + scriptName)`
  (a second, independent read — same pattern already established for
  the `"recruit"` JSON block in Phase 6a) since `ResolvingScript`
  handlers receive only the script name, not vanilla's own source text.

**Confirmed boot-order finding that shaped this design:**
`MetagameManager`'s own init list calls `heroRosterManager.Init()`
*before* `mapManager.Init()` (which is what actually `DoFile`s every
quest script, including taverns) — so `RecruitPoolRegistry` is fully
populated by the time a tavern script is ever resolved. An earlier,
wrong assumption this session (that quest scripts load before the
roster) would have blocked this whole approach; re-reading
`MetagameManager.cs`'s real init order corrected it before any code was
written against the wrong assumption.

**Deliberately not built in this slice (all already known, honestly
scoped, not oversights):**
- `weight`-based selection, `unlockAchievement`/`requiresHeroTag`
  gating, and `goldCost`/`gemCost` charging are stored by Phase 6a and
  returned by `RecruitPoolRegistry.ResolveForTavern`, but **not read by
  the injection at all** — every eligible recruit for a tavern is
  offered unconditionally. `unlockAchievement`/`requiresHeroTag` are
  properly *dynamic, per-save* facts, while `ResolvingScript` bakes a
  static list once at boot — enforcing them correctly needs either a
  live Lua-to-C# query bridge (would need new MoonSharp type
  registration, a bigger and riskier change not attempted here) or
  reloading scripts more than once per session (not how vanilla's own
  loader works). Flagged as a real, known gap, not silently dropped.
- `dialogText` has nowhere to render — confirmed in the schema-lock
  research that `UITeamManage` has no price/description UI element at
  all. The shared screen's title is a fixed `"Newcomers"` string for
  now.
- `SecondWind`/`SecondWind2`/`SecondWind3` are not supported — different
  script shape, would need its own anchor analysis.
- Any Lab-authored custom-tavern support (a `Recruit`-kind Adventure
  Creator node actually offering recruits) — this slice only touches
  the four-ish known vanilla tavern scripts by name; a Lab-authored
  node has no backing Lua script to splice into at all yet.
- No Lab UI for authoring a character's `recruit` block — still
  hand-written JSON (Phase 6a's own gap, unchanged).

### Phase 6c — C# port, full "Ask for recruits." integration

**Status:** `LokrCharacterLoader` 1.1.26 (after one same-day fix, see
below). 384/384 xUnit tests passing. **Confirmed in-game 2026-08-18**
— recruits appear directly in "Ask for recruits." at TavernNew,
correct per-hero talk/flavor/recruit text, after the same-day fix
below and one follow-up: the `companion_test.txt` override for
`OrcCleaver` predates `talkLabel`/`recruitLabel` and left them unset,
so it showed the generic "Talk to this traveler."/"Recruit them."
fallback until those two keys were added to the test file (no code
change — confirms overriding a vanilla hero id's labels works exactly
as designed).

**Same-day fix, 1.1.25 → 1.1.26.** The first real in-game test crashed
immediately on entering TavernNew: `KeyNotFoundException` on
`node.data["loot"]`, inside vanilla's own untouched `CreateRequiredLootDialog`
enabled-check for the "Rest." response — a node this phase never
touches. Diagnosed with a temporary Harmony postfix/prefix on
`DialogNode.Enter`/`CheckEnabled` logging `data` keys for every
`root:start:*` node (removed once the cause was found): it showed
"Rest."'s own `Enter()` running but leaving `data` empty, meaning its
`onEnter` had been silently replaced. Root cause: the "find the Ask
for recruits' node" search did an unbounded, cycle-aware DFS for any
node reachable with `id == "recruits"` — but `Dialog.Preprocess`
resolves "Rest."'s own `jumpTo = "return"` into a real child
reference, and "return" (`inheritFrom = "start"`) shares "start"'s own
children by reference, including the real "Ask for recruits." node —
so "Rest." is *also* structurally reachable to a `"recruits"`-id node,
and being first in `start.children`, matched before the real target
did, silently overwriting "Rest."'s `onEnter` instead. Fixed by
checking only the candidate's **direct children** for `id == "recruits"`
(`HasDirectChildWithId`, not an unbounded search) — correct because
"recruits" is always literally the "Ask for recruits." node's own
direct child in all three supported scripts, and a one-level check
can't cross the `return`-node cycle. `TavernRecruitDialogBuilder.cs`
is Ironhide-coupled (not unit tested per established precedent); this
class of bug is exactly why the splice logic stays intentionally
narrow (structural checks, not text matching) and why in-game
confirmation is the real test for this file.

**Raised same-day.** The user asked for recruits to be added to
vanilla's own "Ask for recruits." flow rather than a separate option,
with cost/dialogue actually functional. Investigating that led to a
broader architectural question, answered and acted on the same day:
*why not port the vanilla Lua itself to C#, given the game is
abandoned and its assets are frozen forever* — no future vanilla
patch to drift out of sync with, so a port made today stays correct
indefinitely. Recorded as a standing long-term principle in
[custom-scripting-survey.md](../not-started/custom-scripting-survey.md#long-term-direction-port-vanilla-lua-to-c-on-touch-not-upfront):
port a vanilla Lua system to C# when building real extension work on
top of it, not upfront. This tavern/recruit system is the first
instance.

**What changed vs. Phase 6b:** no more Lua text at all for the
injected content. `DialogNode`/`Dialog` (confirmed by reading
`DialogNode.cs`/`Dialog.cs`/`DialogLuaHelperLoader.cs` in full) are
plain C# classes with `Func`/`Action` delegate fields — nothing
MoonSharp-specific about them once built. `CinematicMapHelper`
(confirmed `: CinematicHelperBase`) exposes `HeroByTag`, `Guild()`
(→ `IGuildManager.AddLoot`/`AddGems`/`GetLoot`/`GetGems`),
`RandomItemN`, `InList`, `ShowTeamManage`, `ConditionalIf`,
`CurrentQuestStatus` as ordinary public C# methods — Lua scripts call
them, but nothing requires Lua to call them. New recruit content is
now built directly as C# objects and spliced into vanilla's
already-parsed dialog/cinematic trees, in place of generating Lua text
for `CharacterAPI.ResolvingScript` to hand back to the loader.

**Two splice seams, verified against the real decompiled source, not
guessed:**
1. **Dialog tree.** `Dialog.Preprocess` (runs synchronously inside the
   `Dialog` constructor, called from `DialogLuaHelperLoader.Helper.CreateDialog`)
   resolves every `jumpTo`/`inheritFrom` string into a real child
   `DialogNode` reference *before* `CreateDialog` returns — a
   Harmony postfix on `CreateDialog` therefore sees the fully-resolved
   tree, and any `jumpTo` string set from C# now would silently do
   nothing (`FixJumpNodes` already ran). `TavernRecruitDialogBuilder`
   works around this by reusing real node object references directly
   (e.g. "Look for other recruits." points straight at the already-
   resolved "recruits" `DialogNode`, not a new `jumpTo` string) rather
   than rebuilding the whole subtree from scratch. The "Ask for
   recruits." node itself is found structurally — the `start` node's
   child whose descendant tree contains a node with `id == "recruits"`
   — not by matching localized text, which would require invoking
   lambdas the same way the running game does and risk side effects.
   Only that node's `onEnter` (which heroes are on offer) and the
   "recruits" node's per-hero response children are replaced; the
   node's own `condition`, intro text, and "Not right now." exit are
   left exactly as vanilla built them.
2. **Cinematic tree.** Vanilla's own 12 confirmed heroes reuse
   vanilla's own `context.SetObject("option", "recruitKnight")`-style
   strings, so vanilla's untouched cinematic `ConditionalIf` branches
   already fire for them — no cinematic-tree change needed. New,
   Lab-registered heroes need a **new** branch, since nothing in
   vanilla's tree checks for an arbitrary custom option string. A
   Harmony postfix on `MapQuestDefinition.AddCinematic("onReach", ...)`
   reaches into the already-built `Cinematic.items` (public) to find
   the single `CinematicWhile` (the quest's recruit loop), then its
   private `action` field and that `CinematicItemSequence`'s own
   private `items` field — both read via Harmony's `Traverse` since
   neither is public — and appends one new
   `ConditionalIf(optionKey, ShowTeamManage(...))` branch per custom
   offer, built with `CinematicMapHelper`'s own public methods.

**A third seam makes the first two possible:** `DialogLuaHelperLoader.Helper.CreateDialog`
has no idea which quest script called it. `LuaMapQuestDefinitionLoader.LoadData`'s
single `foreach` over `Balance/QuestsDefinitions` script names calls
`script.DoFile(scriptName, ...)` one at a time, synchronously, on a
`MoonSharp.Interpreter.Script` — a real, patchable third-party method.
A Harmony prefix on `Script.DoFile` records the filename into a shared
static field; since MoonSharp is ILMerged directly into
`Ironhide.Legends.dll` (no separate `MoonSharp.Interpreter.dll` on
disk — confirmed via `strings` on the game assembly), this needed no
new project reference, just `using MoonSharp.Interpreter;` against the
already-referenced game assembly.

**Vanilla catalog scope, honestly cut, not guessed:** all three
taverns' Lua (`TavernNew`/`SilveroakTavern`/`WastelandTavern`) check
the same 17 hero tags, but only 12 have a confirmed real roster id —
cross-checked against `docs/character-reference/_extracted/base-game/resources/HeroRoster/HeroRoster.txt`,
the authoritative extracted vanilla roster.
`Enchantress`/`Necromancer`/`Cleric`/`Assassin`/`Musketeer` do not
appear in that extraction (later-DLC heroes) and are deliberately
excluded rather than guessed — this session already hit one real
in-game bug from a guessed roster-vs-archetype id in Phase 6b. `VanillaTavernRecruitCatalog`
reuses TavernNew's exact wording for SilveroakTavern too (near-
identical in the real files); WastelandTavern's own bandit-flavored
wording is **not** preserved (a documented scope cut, flavor text
only) but its distinct pre-leveled `Lvl2` archetype ids are (a real
gameplay difference, not flavor). Recruiting is unconditionally free
in untouched vanilla — `quest.results.recruitX` entries exist but
nothing in the cinematic tree ever reads them (dead code, confirmed by
direct read; `WastelandTavern.lua` even has a comment noting this was
meant to be wired up and never was) — so the catalog defaults cost to
0 to avoid a live-game regression; cost becomes real the moment a Lab
project registers an override for that hero id.

**Both previously-known gaps closed:** cost (`goldCost`/`gemCost`,
gated via a `Response.enabled` check mirroring vanilla's own
`CreateRequiredLootDialog` pattern, charged via `IGuildManager.AddLoot`/`AddGems`
in `onChoose`) and `requiresHeroTag` (checked in the rebuilt `onEnter`
via `HeroByTag`, same call vanilla's own eligibility check uses) are
now both live, because building this in C# means the "static bake at
boot vs. dynamic per-save state" problem that blocked them in Phase 6b
doesn't apply — the delegates run at real dialog time, not once at
load time. `dialogText` renders as the per-hero flavor line shown
after "Talk to the X." (vanilla's own dialogue is stored the same way
for its own 12 heroes). `weight` and `unlockAchievement` are still
unenforced — `weight` because `CinematicMapHelper.RandomItemN` has no
weighted overload (deliberately reused as-is to keep drawing from the
same RNG source the rest of the game uses, rather than a separate
`System.Random` that wouldn't match), `unlockAchievement` because no
achievement-query API was confirmed reachable from here yet.

**New API surface for future plugins** (the point of doing this as a
port rather than a one-off): `TavernRecruitOffer` is a plain data
record — hero id, archetype id, recruit-check tag, talk/flavor/recruit
text, gold/gem cost, hero-tag gate, and whether it needs a new
cinematic branch. `TavernRecruitResolver.GetOffers(tavernId)` merges
`VanillaTavernRecruitCatalog`'s built-ins with `RecruitPoolRegistry`'s
Lab registrations into one list — a Lab project overriding a vanilla
hero id (e.g. registering its own `"recruit"` block under
`"OrcCleaver"`) replaces that built-in default outright and reuses
vanilla's own cinematic branch, no new authoring surface needed to
reskin a vanilla hero's cost or dialogue. Any later system wanting to
inject its own tavern content in C# only needs to produce
`TavernRecruitOffer`s; the splice mechanics are already generic across
all three supported taverns.

**Files:** `TavernRecruitOffer.cs`, `VanillaTavernRecruitCatalog.cs`,
`TavernRecruitResolver.cs` (all Unity-free, linked into
`LokrModding.Tests`), `TavernRecruitDialogBuilder.cs` (Ironhide-coupled,
not unit tested, matches established precedent), `Patches/TavernRecruitInjectionPatches.cs`
(the three Harmony patches above). `RecruitPropertySet` gained
`TalkLabel`/`RecruitLabel`; `RecruitConfig` gained `RecruitCheckTag`
(falls back to archetype id, matching how `ArchetypeId` itself falls
back to the roster id).

**Not built:** `SecondWind`/`SecondWind2`/`SecondWind3` (still
structurally different, not attempted); a Lab-authored custom tavern
node (no backing Lua/quest to splice into yet); a Lab UI for authoring
`recruit` blocks (still hand-written JSON).

### Open questions for whoever picks this up next (not decided here)

- Whether `weight`-based selection and `unlockAchievement` gating are
  worth a further pass now that the C# path removes the bake-at-boot
  blocker that stopped `requiresHeroTag`/cost in Phase 6b.
- `SecondWind` support, and whether the full `Balance/QuestsDefinitions`
  catalog holds other recruit-kind quests beyond the four found this
  session.
- Custom Adventure Creator taverns — depends on Lab-authored quest
  behavior existing at all (now Phase 7, still not started), not just
  this injection mechanism.

---

## Phase 7 — Custom / Lab-authored quests

**Status:** Raised 2026-08-19 at the user's request. **Direction locked
same day** — quests follow the standing C# port-on-touch rule (Phase 6c
/ [extensions.md](../not-started/extensions.md) / [custom-scripting-survey.md](../not-started/custom-scripting-survey.md#long-term-direction-port-vanilla-lua-to-c-on-touch-not-upfront)):
do not work around the Lua; build a C# API that does what the quest
scripts do, and port the vanilla quests this phase needs onto it. One
time, because the game is abandoned and the assets are frozen.
**Research pass done same day** (quest/loot Lua + C# loaders,
AssetStudio dumps — section below), **re-verified against the real
decompiled source and dumped Lua same day** (three fixes: a dead
`ShowRewards` overload footgun, an underspecified item-reward
quantity-gate, `consumesDay` null-safety confirmed). **7a schema
locked same day** — see below. Phase 2's v1 lock stays: assignment
still references ids. This phase is what *mints* new ids and what
*implements* those ids in C#.

**Why this is its own phase, not a Setup leftover.** Assignment
(0.12.169) only chooses an existing `MapQuestDefinition` id. A quest
is not "an encounter name plus a loot number." Vanilla `WolfRoad` is
the simplest combat, and it still has `onReach` (variant roll + copy
`encounters` onto the live status), `onWinCombat` / `onLeaveCombat`
reward screens, and a `results` table (`guild.attribute`, `giveXP`,
`item` from a loot table, `checkInjuries`, `darkness`). Skipping
`onReach` means a Lab room never actually loads. See Phase 1i and
[custom-scripting-survey.md](../not-started/custom-scripting-survey.md)
#4 / #7.

**Locked build rule (same as Phase 6c, not a one-off for combat):**
`MapQuestDefinition` / `Cinematic` / `ResultProvider` are already
plain C# types with `Func`/`Action` fields — Lua fills them today,
nothing requires Lua to fill them. Phase 7 builds a C# construction
API for those objects (Lab-authored quests and ported vanilla quests
share one shape), injects the results into the `LoadData` dict, and
uses that C# path **instead of** the Lua file for every quest this
phase touches. Do not author a new Lua file under
`Balance/QuestsDefinitions`. Do not extend `IronhideScriptLoader` with
extra names. Do not add an embedded-Lua field (Phase 1b's
"enumerable 80% / Lua 20%" conclusion is superseded). If a later
slice needs a cinematic the first API pass cannot express, extend the
C# API — do not fall back to MoonSharp.

**On-touch, not upfront (same scope rule as the survey):** 7a ports
`WolfRoad` (the combat shape we need to put a Lab encounter on a
node). Later 7b+ slices port the next vanilla kind when that kind is
the feature — dialog/event, store, recruit/tavern — not the whole
`Balance/QuestsDefinitions` catalog on day one. Vanilla Lua files stay
on disk (frozen); once a quest is ported, `GetMapQuestDefinition` is
expected to return the C# object.

### Research pass 2026-08-19 — how quest Lua and loot actually run

Sources: `LuaMapQuestDefinitionLoader` / `MapQuestDefinition` /
`LootTableLuaLoader` / `ResultLuaHelper` / `CinematicMapHelper` /
`CinematicHelperBase` in
`~/dev/lokr-modding/lokr-modding/ih-original/`, plus AssetStudioModCLI
exports from `legends_Data/resources.assets` (TextAsset containers are
empty — filter by name). Dumps stayed in `/tmp/lokr-quest-research/`;
not checked into git (same rule as the Phase 1e catalog). Sampled:
`WolfRoad`, `VillagePeril`, `KrumThrone`, `IntroForest`, `RLDefault`,
`HiddenChest`, `Campgrounds`, `BoulderBlock`, `Pitfall`, `BanditBlock`,
`PreBossSalesman`, `AstralCultist`, `TavernNew` / `SilveroakTavern` /
`WastelandTavern` / `SecondWind`, `Config`, `LootTables`,
`AdventureMetagameLootTables`, `questAssigner-forest`.

**What the Lua is doing.** `LoadData` is one MoonSharp script. It
`DoFile`s `Config`, then every `Balance/LootTables` file (each file
returns an array of `{id, items}` tables), then every
`Balance/QuestsDefinitions` file. Each quest file calls
`helper.QuestDefinition()` (fills the non-null predicates / `init`),
sets fields, `AddCinematic` / `results` / maybe `dialogs.CreateDialog`,
then `helper.AddQuest`. Filename ≠ quest id: `RLDefault` registers
both `rlDefault` and `rlDefaultNoInterrupt`; `HiddenChest` also
`CloneQuestDefinition`s `HiddenChestMountains` /
`HiddenChestWasteland`. After Init the dict is closed (Phase 1g).

The objects being filled are already C#. The Lua-only seams that a
C# API has to replace (not wrap) are:

| Lua call | C# type it builds | C# replacement |
|---|---|---|
| `helper.QuestDefinition()` | `MapQuestDefinition` + default lambdas | Port the factory (`shouldRun = !visited`, `init` visual-state, etc.) |
| `cinematicMapHelper.Cinematic({...})` | `Cinematic` + `List<CinematicItem>` | Already a C# ctor (`CinematicHelperBase.Cinematic`) |
| `cinematicMapHelper.Instant(function)` | `CinematicItemLuaInstant` (`Closure`) | **No Action overload.** Use `CinematicItemWithDelegate` and set `isDone = true` (same class `ShowRewards` already uses). `WaitUntil` already has a C# `Func<bool>` type. |
| `cinematicMapHelper.Result(\|params\| { ... })` | `ResultLuaHelper.LuaResultProvider` (`Closure` → MoonSharp `Table`) | Implement `ResultProvider.Get` in C# and construct `GuildAttributeResult` / `UnitGainXPResult` / `ItemResult` / … directly |
| `cinematicMapHelper.ShowRewards(title, provider, params)` | `CinematicItemWithDelegate` → `UIRewardsPanel` | Callable from C# as-is (`Func<ResultProvider>`) |
| `StoreContentFromLootTable(table)` | Parses a MoonSharp `Table` through `LootTableLuaLoader` | For 7a: `InventoryManager.GetLootTable(id).Get()` then `ItemResult`. Do not build a MoonSharp table. |
| `ShowStoreNew(\|\| { lootTable = {...} })` | `Func<Table>` | Later store slice: `IStoreContentProvider` / `PersistentStoreContentProvider` (already C#) |
| `dialogs.CreateDialog` / `ShowDialogInstance` | `Dialog` / `DialogNode` | Already C# (Phase 6c). Needed for event/treasure/blocker, not WolfRoad. |
| `config.rewards.*.*()` | Lua closures on `MapManager.Config` | Already loaded at boot. C# can `GetConfig<Func<int>>("rewards.loot.mid")` (same pattern as `stores.reRollPrice`). Port the formulas only if Lab needs to author new curves. |

**Quest shapes (from the real files, not the field catalog):**

| Shape | Sample | `kindFlag` / tags | What the Lua actually does |
|---|---|---|---|
| Travel no-op | `rlDefault`, `rlDefaultNoInterrupt` (one file) | none / empty encounters | `shouldRun = false`, `autoResolve = false`; no-interrupt also sets `canHaveInterrupt = false` |
| Pooled combat | `WolfRoad`, `VillagePeril` | `Combat` / `COMBAT` | `onReach` Instant: write `diffVariant` from `PartyStars() >= config.starLimit.normal()`, write `variant`, copy encounters onto the status. `VillagePeril` picks one of four room names instead of a single room + variant. `onWinCombat` / `onLeaveCombat` = `ShowRewards`. Results: loot + `giveXP` + `checkInjuries` + optional `itemList` (quantity 0/1 from `config.rewards.itemChance`); leave = darkness 20 + injuries. `canAbandonCombat = false`. |
| Boss | `KrumThrone` | `Combat` / `COMBAT`,`FIXED`,`HARD` | Dialog on reach ("To battle!" copies encounters; "Not yet." leaves). `shouldRun`/`canReenter` always true, `consumesDay` false, `startRevealed`. `onWinCombat` = `GoToNextAdventure()` — the `success` result table is unused on the win path. |
| Intro | `IntroForest` | none / `NOREPLACE` | Instant overrides inventory + guild loot from difficulty, then comic + dialog. Sets a pile of guild context floats (loot/xp/darkness bonuses, morality, arena level). |
| Treasure / rest | `HiddenChest`, `Campgrounds` | `Challenge` / `TREASURE`+`NARRATIVE`; `Enigma` / `STORE` | No encounters. `onReach` = dialog (+ `SetVisualState("shown")`). Rewards fire from dialog `subtype = "rewards"`, not `ShowRewards`. Chest uses dice challenges + optional consume `crowbar`. Campgrounds is rest / craft / scavenge (`unit.attribute`, heal, `itemList`). Terrain skins via `CloneQuestDefinition` (shares cinematics/results; does not copy `canHaveInterrupt`). |
| Blocker | `BoulderBlock`, `Pitfall` | `Challenge` / `NARRATIVE`+`BLOCKER` | Dialog + dice + item consume (`pick` / `rope`). `BoulderBlock.shouldRun` is stateful (`context.GetInt("solved") == 0`). `canHaveInterrupt = false`. |
| Store | `PreBossSalesman` | `Store` / `STORE` | `ShowStoreNew` with an **inline** loot table (not a named `LootTables` id). `consumesDay` false. No `results` dict. |
| Recruit | `TavernNew` and siblings | `Recruit` / `RECRUIT` | Dialog tree + `ShowTeamManage`. Already a C# port (Phase 6c). |
| Emergent | `AstralCultist` | none / `ISOLATED` | Dialog + dice; `interruptByChance = PriorityAndSlots(3, 5)`; `maxInstancesInAdventure = 1`. No encounters, no `kindFlag`. |

Forest's assigner names **102 unique quest ids** across its pools (combat, dialog, sanctuary, blocker, store, recruit) plus 16 live emergents in `allEmergents`. 7a does not port that catalog.

**Loot (needed for combat rewards).** Two TextAssets, loaded in the same `LoadData` script before any quest file runs:

- `LootTables` — named generators: `low`/`mid`/`high` × `Healing` / `Loot` / `Potion` / `Items`, plus `buffItem`, `arenaHealing`, `arenaUpgrade`, `maskTable`. Combat quests only reference `lowHealing` / `midHealing` / `highHealing` (and treasure uses `lowLoot`).
- `AdventureMetagameLootTables` — `adventure-store-metagame-2/3` and `adventure-recruit-metagame-2/3` (the recruit tables roll **minion item ids**, not heroes — a different system from Phase 6c taverns).

DSL (C# parser, confirmed): `item` / `allOf` / `oneOf` / `anyOf` / `itemList`. `itemList` is a sublist lookup (`GetLootTable(id).ItemGenerator`). `quantity` is a `Func<int>` (Lua `|| n`), so a WolfRoad `itemChance.mid() and 1 or 0` is a roll at reward time, not a baked 0/1.

**`chanceSlots` vs `slots` (runtime vs author intent).** Shipped `LootTables` rows write `chanceSlots = 5` (and metagame tables write `slot`). `LootItemGeneratorOneOf` only reads `slots`, default **1**. Those authored weights do not reach the roller. A C# loot port that wants *what the game does today* treats every `oneOf` row as weight 1; a port that wants *what the Lua author wrote* must accept `chanceSlots`/`slot` as aliases. Do not silently "fix" this in 7a — combat 7a should call `GetLootTable` and inherit whatever vanilla already rolls.

`guild.attribute` kinds that `Execute` actually handles: `food`, `fame`, `loot`, `gems`. `item` is either a fixed `itemId`+`amount` (negative = consume) or a rolled `loot` `StoreContent`. `checkInjuries` walks the party and turns `deaths_in_fights` into `-1 health_max`. `giveXP` is party XP; `gainXP` is per-target and unused by the combat samples.

**`kindFlag` vs tags.** `kindFlag` only picks the board flag sprite (`Asst_Flag` + value). Assigner type-filter reads `tags` (`COMBAT` / `NARRATIVE` / `STORE` / `TREASURE` / `RECRUIT` / `BLOCKER`). Campgrounds is `kindFlag = "Enigma"` and `tags` include `STORE`. A Lab combat quest needs both `kindFlag = "Combat"` and a `COMBAT` tag if it will sit in a typed pool.

**`Config` (shared, already in memory).** `starLimit.normal` = `2 + IsDifficultyEasyF()` (the WolfRoad / VillagePeril variant gate). Reward amounts add `Guild().context` bonuses (`lootBonus`, `xpBonus`, `darknessBonus`) and an easy-mode bump. Darkness leave = 20. `itemChance.mid` = 50%. 7a should call these through `MapManager.Config` so a Lab combat quest pays the same as WolfRoad; do not hardcode 30 loot / 500 XP unless the schema lock says the author is replacing the curve.

**`QuestsCustomFunctions`.** Still unread as a folder (survey leftover). None of the sampled combat / loot / chest / blocker / store files referenced a `custom.` global.

**7a C# API, restated from this pass (still not a schema lock):**

1. `QuestDefinition()` factory (port `Helper.QuestDefinition`).
2. `Instant(Action)` via `CinematicItemWithDelegate`.
3. Combat `onReach`: write `diffVariant` / `variant`, assign `encounters` (one Lab room or one vanilla room name).
4. `ResultProvider` that emits `guild.attribute(loot)`, `giveXP`, `checkInjuries`, `item` from a vanilla loot-table id, `darkness` on leave.
5. `ShowRewards` for `onWinCombat` / `onLeaveCombat`.
6. Inject into the `LoadData` dict. New Lab ids are additive; a port of `WolfRoad` itself *replaces* that key (C# used instead). Unported vanilla ids stay Lua-loaded.

Out of 7a is unchanged: dialog trees, dice, stores, recruit, new loot-table authoring, Config curves, emergents, `CloneQuestDefinition`.

**Confirmed injection (Phase 1g, unused until this phase):** postfix
`LuaMapQuestDefinitionLoader.LoadData` (or `MapManager.Init`) and
insert constructed `MapQuestDefinition` objects into the returned
dict. No Lua file needed. For a ported vanilla id, replace the
Lua-loaded entry (used instead). For a new Lab id, add. Do not
claim an unported vanilla key.

**`ReferenceableProjectTypes`:** Phase 2 left this empty because quest
content was vanilla-id-only. Phase 7 reopens it so a Lab quest can
point at a Lab Encounter project (and later a Lab Ability / Character
if a result needs one). Vanilla encounter names stay valid too
(`combat_wolfRoad`).

### Recommended first slice (7a) — port WolfRoad; Lab combat quests share that API

The smallest quest that is actually a custom adventure beat, and the
first vanilla transcription onto the C# quest API:

| Piece | 7a lock (proposed, not signed) |
|---|---|
| Kind | `Combat` only |
| Encounters | One room: a Lab Encounter project id **or** a vanilla room name |
| `onReach` | C# port of WolfRoad's Instant: write `diffVariant` / `variant` onto `CurrentQuestStatus().context` (so Encounter Phase 25 gates fire), copy `quest.encounters` onto the status |
| `onWinCombat` / `onLeaveCombat` | `ShowRewards` against authored `results.success` / `results.leaveCombat` |
| Rewards | A short, enumerable subset of survey #7: `guild.attribute` (loot / food), `giveXP`, `item` (existing vanilla loot-table id), `checkInjuries`, `darkness`. No new loot-table editor in 7a |
| Tags / `kindFlag` | Author-set; `kindFlag = "Combat"` default |
| Identity | New quest id, listed in the Forced-quest / pool pickers next to vanilla ids |
| Play check | Assign the new id on a node and walk it in embedded Play |

**Out of 7a (later 7b+ slices, not dropped):**

- Dialog / narrative / "event" quests (survey #3 / #10 — branching
  trees, dice challenges). Same `MapQuestDefinition`, different
  cinematic keys, no `encounters`.
- Store / treasure quests.
- Recruit / custom-tavern quests (Phase 6 leftover: a Lab `Recruit`
  node has no backing definition to splice into until this exists).
- New loot tables, map modifiers, items (survey #6 / #8 / #9).
- A general cinematic timeline editor.
- Overriding a vanilla quest id.
- Encounter-room scripting (Encounter Creator Phase 27), which is the
  fight's `OnStart` / `OnEnd`, not the map quest.

### Research verification pass 2026-08-19

Re-checked the research above directly against
`/tmp/lokr-quest-research/targeted/WolfRoad.txt`/`Config.txt`/`LootTables.txt`
and the real decompiled `ResultLuaHelper.cs`/`LootTableLuaLoader.cs`/
`LootItemGeneratorOneOf.cs`/`ConfigContainer.cs`/`CinematicMapHelper.cs`
(not just re-reading the prose above). Everything in the "Lua call → C#
type → C# replacement" table and the quest-shape table held up exactly
— `Result` subclass names, the loot DSL keywords, `Config`'s dotted-key
`GetConfig<T>` accessor (already exists, not aspirational — flattens
nested Lua tables, confirmed `rewards.itemChance`/`starLimit`/
`rewards.darkness` are real keys), and the `chanceSlots`-vs-`slots`
dead-weight claim (confirmed both sides: `LootItemGeneratorOneOf` reads
`TableValue("slots", 1)`; every shipped `LootTables` row authors
`chanceSlots` instead, so those weights never reach the roller). Three
things to fold into the 7a lock:

1. **`ShowRewards` decoy overload.** `CinematicMapHelper` has *two*
   methods named `ShowRewards`: `ShowRewards(Func<bool> win, ...)`,
   which is dead code (`throw new NotImplementedException()`), and
   `ShowRewards(string titleKey, Func<ResultProvider> providerFunc,
   Func<Dictionary<string, object>> paramFunc)`, the real one
   `WolfRoad` calls (confirmed: builds a `CinematicItemWithDelegate`
   that opens `UIRewardsPanel`). Same name, similar shape — call out
   the real signature explicitly in the 7a API so nobody wires against
   the throwing one.
2. **Item-reward quantity gate was underspecified.** The "7a C# API"
   table's `item` row said `InventoryManager.GetLootTable(id).Get()`
   then `ItemResult` — true but incomplete. `WolfRoad`'s actual reward
   wraps the named table in an `itemList` entry with its own
   `quantity = || config.rewards.itemChance.mid() and 1 or 0` — the
   potion is a coin-flip (traced through `StoreContentFromLootTable` →
   `LootTableLuaLoader.ItemListParser` → `LootItemGeneratorSublist`).
   7a's `item` result needs the same quantity-gate roll, not an
   unconditional draw, or every ported combat quest hands out loot
   100% of the time — a real behavior regression from vanilla, not a
   simplification.
3. **`consumesDay` stays unset in `WolfRoad`** (unlike the tavern
   scripts, which explicitly set it) — `MapQuestDefinition.consumesDay`
   has no field initializer and `Helper.QuestDefinition()`'s factory
   doesn't touch it either, so it's genuinely `null` for this quest
   under vanilla today. Resolved: `MapLogicComponentNew.cs` reads it as
   `questDefinition.consumesDay == null || questDefinition.consumesDay(questStatus)`
   — null-safe, and `null` means "consumes a day" (the permissive
   default). The 7a factory port should leave the field `null` when
   unset rather than inventing a default lambda, matching vanilla
   exactly. Not a blocker; confirmed, not just assumed.

### Open questions for the design gate (not decided here)

- Schema home: rows on the Adventure project (`adventure.json`
  `quests[]`) vs a new `quest` project type under
  `Mods/LokrLab/LokrQuestLab/`. A dedicated type matches Encounter /
  Ability and is referenceable from many adventures; in-adventure rows
  are faster to ship for 7a.
- How 7a picks a Lab Encounter: project reference (needs
  `ReferenceableProjectTypes`) vs raw room / template name.
- Whether 7a ships the vanilla `WolfRoad` replacement in the same
  slice as the first Lab combat id, or Lab-only ids first until Play
  confirms the port. Direction is replace-the-key; sequencing is
  still open. Do not `CloneQuestDefinition` from the Lua-loaded
  object. Build from the C# API.
- Reward preview: Setup-only summary vs a Play-hole dry run. Play on
  slot 99 is already the confirmation path.

**7a schema locked 2026-08-19** (research + verification above). Not
built — see "Next step" at the end of the lock below.

### 7a — Schema lock (2026-08-19)

| Decision | Lock |
|---|---|
| Schema home | **Inline on the adventure project** — a new `quests[]` array on `adventure.json`, not a dedicated `quest` project type. On-touch scope: build the C# quest-construction API first and prove it once before investing in a whole new Lab project type (Setup workspace, Node Tree branch, save/dirty wiring) that Encounter/Ability/Character each needed. Revisit as a dedicated type only if cross-adventure quest reuse turns out to matter — nothing here blocks that later. |
| Encounter reference | **A plain string field**, validated against the union of a small curated vanilla combat-room list and live Lab Encounter project ids scanned from `EncounterLabPaths.Category` — the exact same "curated + live" dropdown shape `AdventureQuestCatalog`/`AdventureQuestCatalogLive`/`AdventureQuestAssignmentRules` just shipped and were confirmed in-game for quest-id pickers (2026-08-19). No new `ReferenceableProjectTypes` picker infrastructure for 7a; that reopens only if a later slice needs richer cross-type references (e.g. a result granting a specific Lab Ability/Character). |
| Sequencing | **Lab-only quest id first (7a-i), confirmed in embedded Play. The `WolfRoad` C# replacement is a separate follow-up (7a-ii), only after 7a-i is confirmed.** A new Lab id is strictly additive (same fail-safe-by-construction shape as every other injection this track has shipped); replacing a real vanilla id's `LoadData` entry is higher blast radius and earns its own checkpoint rather than betting both on one Play run. |
| Kind | `Combat` only, matching the research pass's scope. |
| `canAbandonCombat` | Fixed `false` for 7a (not authorable) — both real samples (`WolfRoad`, `VillagePeril`) hardcode it; no evidence yet that an author needs the other value. |
| Difficulty split | **Preserved, not simplified away.** `WolfRoad`/`VillagePeril` both branch their entire reward (loot tier, XP tier, item-table id) on one runtime bool — `PartyStars() >= config.starLimit.normal()` (the same check `onReach` already makes to set `diffVariant`). 7a's reward schema keeps two tiers (simple/complex), not one, or a "port" of `WolfRoad` would silently flatten its own difficulty scaling. |
| `consumesDay` | Left unset (`null`) by the 7a factory, matching `WolfRoad` exactly — confirmed null-safe at the only call site (`MapLogicComponentNew.cs`), where `null` means "consumes a day." |
| `revealDistance` | Author field, default `1` (matches the `MapQuestDefinition` class default and what both samples explicitly set). |
| `ShowRewards` | Call the real 3-arg `(string titleKey, Func<ResultProvider>, Func<Dictionary<string,object>>)` overload only — the `Func<bool> win` overload is dead code (throws) and must not be used or exposed. |
| Rewards (`success`) | `guild.attribute(loot)` tiered by the difficulty split; `giveXP` tiered the same way; `checkInjuries` (always); `item` — an existing vanilla `LootTables` id (author picks by name, no new loot-table authoring in 7a) drawn through the *same* quantity-gate `WolfRoad` uses (a `Config` key resolving to a `Func<int>` returning 0 or 1, default `rewards.itemChance.mid`) — not an unconditional draw. |
| Rewards (`leaveCombat`) | `darkness` via a `Config` key (default `rewards.darkness.leave`); `checkInjuries` (always). |
| Tags / `kindFlag` | Author-set list; `kindFlag` defaults to `"Combat"`. |
| Identity | New quest id, additive-only (same rule as adventure ids in Phase 2) — never claims an unported vanilla id. Appears in the Forced-quest/pool pickers next to vanilla ids automatically, since those already union curated + live ids. |

**Illustrative schema** (field names not final, shape is):

```json
"quests": [
  {
    "id": "LabWolfPack",
    "kind": "Combat",
    "tags": ["COMBAT", "EASY"],
    "encounter": "combat_wolfRoad",
    "revealDistance": 1,
    "rewards": {
      "success": {
        "simple":  { "lootTier": "low", "xpTier": "low",  "itemLootTableId": "lowHealing" },
        "complex": { "lootTier": "mid", "xpTier": "mid",  "itemLootTableId": "midHealing" },
        "itemChanceKey": "rewards.itemChance.mid"
      },
      "leaveCombat": { "darknessKey": "rewards.darkness.leave" }
    }
  }
]
```

**Build/verify sequence (7a-i, Lab-only, before touching `WolfRoad`):**

1. C# quest-construction API: `QuestDefinition()` factory port, `Instant(Action)` via `CinematicItemWithDelegate`, the two-tier `ResultProvider`, `ShowRewards` wiring (the real overload).
2. Harmony postfix on `LuaMapQuestDefinitionLoader.LoadData` adding one new Lab-authored entry (`LabWolfPack` or similar) to the returned dict — additive only, no existing key touched.
3. Assign the new id to a node in an authored adventure (the quest-id picker already supports this — it unions curated + live ids, and a Lab-added id becomes "live" the moment step 2 runs).
4. Walk it in embedded Play: encounter loads, win/leave rewards fire, both difficulty tiers are reachable (verify with a strong and a weak party).
5. Only once 4 is clean: 7a-ii replaces `WolfRoad`'s own `LoadData` entry with the C# port and re-confirms the *existing* vanilla id still plays correctly end to end.

**7a-i code complete 2026-08-19, LokrLab 0.12.170.** 411/411 xUnit.

- `AdventureQuestModel` (in `AdventureFileModel.cs`, Unity-free): id, kind, tags, encounter, revealDistance, and the two-tier reward (simple/complex loot/XP tier, per-tier loot-table id, item-chance key, leave-darkness key). Top-level JSON key is `labQuests` (not `quests`) -- the existing `"quests"` array shape is already used for node/group id-list fields, and an unscoped regex search over the whole file would have matched the wrong one.
- `AdventureQuestBuilder`/`AdventureQuestResultProvider` (Ironhide-coupled): builds a real `MapQuestDefinition` matching `WolfRoad`'s verified shape -- fixed `canAbandonCombat = false`, `consumesDay` left unset, `onReach` writes `diffVariant` and copies `quest.encounters` onto the live status via a raw `CinematicItemWithDelegate` (no Lua `Instant` closure), `onWinCombat`/`onLeaveCombat` call the real 3-arg `ShowRewards(string, ...)` overload (not the throwing decoy). The `ResultProvider` builds `GuildAttributeResult`/`UnitGainXPResult`/`ItemResult`/`DarknessModifiedResult`/`UnitAttributeResult` directly -- no MoonSharp table anywhere -- including the quantity-gated item roll via `InventoryManager.GetLootTable(id).Get()`, not an unconditional draw.
- `AdventureQuestInjectPatch`: postfixes `LuaMapQuestDefinitionLoader.LoadData`, additive-only (skips and warns on any id collision, vanilla or Lab).
- `AdventureEncounterCatalog`: curated (`combat_wolfRoad`) + live Lab Encounter project ids, reusing the exact dropdown shape already shipped for quest-id pickers -- no new `ReferenceableProjectTypes` work needed.
- Setup UI: a new **Quests** folder (File → Add Quest, mirrors Quest Groups exactly) with a per-quest inspector for every field above.

**Same-day fix, 0.12.170 → 0.12.171.** First real in-game test picked a
Lab Encounter project id (its own folder id, e.g. `test_ageb8x`) from
the Encounter dropdown -- the picker offered it. Result: infinite
loading screen on reaching the node, `NullReferenceException` in
`LevelRoom.CreateEncounterTemplateDef`. Root cause, confirmed by
reading `LevelRoom.cs` directly: `encounters` entries resolve through
`AssetBundleManager.LoadAsset<GameObject>("templates", templateTypeName)`
-- an exact-name lookup into the real `templates` asset bundle. A Lab
Encounter project's own folder id was never a valid value there; only
real vanilla room names are. The "Encounter reference" decision in the
7a lock above was wrong to offer Lab project ids as an interchangeable
option -- `AdventureEncounterCatalog` now only lists curated vanilla
room names. Putting a Lab Encounter project's own content into a
quest's fight still works, just not through this field: lock the
Encounter project onto an existing vanilla room name (`Template` +
`Locked`, vanilla-encounter-edit.md's own campaign-override mechanism)
and point the quest's `encounter` at that same vanilla name -- the
quest loads the vanilla room, the locked project substitutes its own
combatants once `EncounterCampaignOverridePatch` fires. A from-scratch
room with no vanilla "host" name is not supported by any existing
mechanism and stays out of scope. Setup's Encounter field now shows
this in-line. 411/411 xUnit (no domain-logic test coverage for this
fix specifically -- the bug was in what a Unity-coupled picker
offered, not in Unity-free logic).

**Reward-tier checkpoint confirmed in-game 2026-08-22** (LokrLab
0.12.212), as Stage 0 of the "Finish Adventure Creator" plan. First
attempt crashed instead: winning the fight threw
`ScriptRuntimeException: cannot convert a boolean to a clr type
System.Int32` out of `AdventureQuestResultProvider.AddItemReward`,
aborting `RunCinematicCoroutine` before rewards were granted or the
quest/node was marked complete (no rewards + adventure-map soft-lock).
Root cause: `rewards.itemChance.mid` is a vanilla `Config` closure that
returns a real Lua `bool` (confirmed against the dumped
`sample-WolfRoad.lua.txt`'s own `and 1 or 0` conversion at the call
site, not inside the closure); `ResolveIntConfig` requested
`Func<int>` against it, and MoonSharp's `ToObject<T>()` throws
converting `bool` to `int` instead of implicitly converting. Fixed
with a new `AdventureQuestBuilder.ResolveBoolConfig` and switched the
item-chance gate to it. Also added a dev-only `RewardTier` SRDebugger
cheat (`AdventureCheats` category, Ctrl+Shift+F3) so both the simple
and complex branches can be exercised without leveling a real party
past `starLimit.normal`. Re-tested with the cheat: user confirmed the
complex tier paid more XP and gold than the simple tier, with no crash
or soft-lock either time -- full write-up in
[`docs/issues/resolved/adventure-quest-item-chance-config-bool-int-crash.md`](../../issues/resolved/adventure-quest-item-chance-config-bool-int-crash.md).
469/469 xUnit passing. 7a-ii (replacing `WolfRoad`'s own `LoadData`
entry with this C# port) is next.

**7a-ii code complete 2026-08-22, LokrLab 0.12.213.** Reused the exact
`AdventureQuestBuilder`/`AdventureQuestModel` pipeline 7a-i already
proved via Stage 0 -- a real vanilla quest gets no separate code path
from a Lab-authored one. New `VanillaQuestPorts.WolfRoad()` (Unity-free,
`LokrLab/Adventure/VanillaQuestPorts.cs`) is a hand-verified field-for-field
port of `sample-WolfRoad.lua.txt`: id, tags
(`COMBAT`/`EASY`/`TERRAIN_PLAINS`/`TERRAIN_WOODS`), `combat_wolfRoad` as
the real vanilla room (no `LabEncounterId`, so no Phase 7b substitution
applies -- this loads vanilla's own room directly), `revealDistance = 1`,
and the exact reward tiers (`low`/`lowHealing` simple,
`mid`/`midHealing` complex, same `itemChanceKey`/`leaveDarknessKey`).
Two of the Lua's own fields were checked rather than assumed:
`visual = "MidWolf"` *is* carried over (new
`AdventureQuestModel.Visual` -&gt; `MapQuestDefinition.visual`, the
map node's own graphic -- real and user-visible, unlike the 7a schema's
Lab-authoring fields, so intentionally not exposed to Setup UI). The
`onReach` cinematic's `context.SetObject("variant", RandomItem(...))`
write was originally omitted after a Lua-catalog scan found no reader
for a single-room quest -- that scan missed
`EncounterDefinition.CheckCanSpawn`'s `variant-quest-context` match, so
`combat_wolfRoad`'s cinematic wolves never spawned and skip-fade stuck
on black ([`wolfroad-intro-cinematic-black-screen.md`](../../issues/resolved/wolfroad-intro-cinematic-black-screen.md)).
Restored on every Lab-built combat quest via
`AdventureQuestOnReachRules` (LokrLab 0.12.230). New `WolfRoadPortPatch`
(`LokrLab/Adventure/Patches/WolfRoadPortPatch.cs`) postfixes the same
`LuaMapQuestDefinitionLoader.LoadData` `AdventureQuestInjectPatch`
already hooks, but does the opposite of that patch's additive-only rule
on purpose for this one already-verified id: it overwrites
`__result["WolfRoad"]` outright rather than skip on collision. 2 new
xUnit tests (`VanillaQuestPortsTests`, Unity-free -- `AdventureQuestBuilder`
itself stays untestable since it is Ironhide-coupled); 471/471 xUnit
passing; deployed DLL confirmed fresh post-build.

**Confirmed in-game 2026-08-22, LokrLab 0.12.215.** First in-game pass
used the test adventure's existing combat node, but that node's
`questGroups` entry actually referenced `lab_quest_1` (a Lab-authored
quest injected additively by `AdventureQuestInjectPatch`, reusing the
same `combat_wolfRoad` room) rather than the literal vanilla id
`WolfRoad` -- both the fight and rewards worked (confirming
`AdventureQuestBuilder`'s shared pipeline, Stage 0), but the map node
kept showing the generic `Combat` flag instead of `MidWolf` since
`lab_quest_1` was never authored with a `visual`. Root-caused via a
temporary `WolfRoadVisualDiagnosticPatch` (postfixing
`NewMapManagerComponent.InitializeNodes`/`MapNodeDataComponent.RevealNode`)
plus the decompiled source for `MapManager.GetMapQuestDefinition`
(a plain, uncloned dictionary lookup by id) -- confirmed `WolfRoadPortPatch`
itself fired correctly and produced a `MidWolf`-visual object every time,
it just was never bound to any node in this test adventure. Not a code
bug: fixed by pointing the test adventure's `questGroups[0].quests` at
the literal id `WolfRoad` instead of `lab_quest_1` (and clearing the
now-unused `labQuests` entry) directly in
`Mods/LokrLab/LokrAdventureLab/test_cwykzd/adventure.json`. Re-tested:
the diagnostic log showed `node.visual=MidWolf(Clone) active=True` at
both `InitializeNodes` and `RevealNode`, and the user confirmed the wolf
graphic now renders on the node. Diagnostic patch removed post-confirmation.
Phase 7a (both 7a-i and 7a-ii) is now fully confirmed in-game end to end.

**Polaroid campaign, 2026-08-24.** The same `WolfRoad` assignment on
`test_cwykzd`'s reserved `boss` node, started from a modded Owner atlas
(not Lab Play), paid map rewards and stayed on the map: vanilla
adventure-end is quest-authored (`KrumThrone` → `GoToNextAdventure`),
and WolfRoad only `ShowRewards`. Lab maps can put any combat on `boss`.
`AdventureQuestBuilder` now `GoToVictoryScreen` after rewards when
`IsNodeBossI()` (`LastNodeVisited == boss`); Done returns to
`atlasGame`. Confirmed in-game (LokrLab 0.12.231). See
[`lab-boss-win-returns-to-map.md`](../../issues/resolved/lab-boss-win-returns-to-map.md).

### Phase 7b — Lab-authored encounters for Lab-authored quests

**Status:** Raised and code complete 2026-08-19, LokrLab 0.12.172, at
the user's request right after the 7a-i encounter-picker fix above.
413/413 xUnit. Not yet confirmed in-game.

**The gap this closes.** 7a-i's fix restricted a quest's `Encounter`
field to real vanilla room names -- correct, but it left "author a
truly custom fight for a Lab-authored quest" unsolved. The only
existing mechanism for a Lab Encounter project to reach a real
campaign fight was vanilla-encounter-edit.md's own `Locked`+`Template`
claim, which is 1:1 by exact vanilla room name -- built for "override
one specific existing vanilla room," not "let many different
Lab-authored quests each bring their own encounter."

**Why it's cheap, not a new invention.** Two already-proven pieces
compose directly:
- `fighttesterempty` -- a real, shipped, confirmed-empty (zero baked
  heroes/enemies/cinematic units), fully-walkable 16x20 arena template
  in the real `templates` asset bundle, already used by Sandbox/Play
  for standalone Lab Encounter testing (sandbox-workstation.md). A
  valid `encounters` value, unlike a Lab project's own folder id.
- `EncounterCampaignOverridePatch`'s substitution logic (place heroes
  onto a file's spawn slots, spawn its combatants/decorations) is
  already built and confirmed in-game for the name-claim case --
  extracted unchanged into a new shared `EncounterCampaignSubstitution`
  class so a second caller can reuse it instead of duplicating ~200
  lines of proven placement/spawn code.

**Design.** `AdventureQuestModel` gains `LabEncounterId` (optional).
When set: `AdventureQuestBuilder.Build` hosts the fight on
`fighttesterempty` instead of `Encounter`, and its `onReach` cinematic
stashes the id onto the live `MapQuestStatus.context` (key
`lokrLabEncounterId`) -- the same live-status read
`EncounterSpawnContext.Campaign()` already proves works from inside
this exact patch family
(docs/issues/unresolved/campaign-override-quest-gated-enemies-missing.md).
A new `AdventureQuestEncounterOverridePatch` (also on
`EncounterDefinition.InitializeEncounter`) reads that key back via
`EncounterManager.QuestStatus.context` and substitutes the named Lab
Encounter project's content, direct-by-id -- no vanilla room name
claimed, no collision between two different Lab-authored quests each
wanting their own fresh encounter.

**Ordering risk, handled.** Harmony does not short-circuit sibling
prefixes on a false return -- both `EncounterCampaignOverridePatch`
and the new patch run on every `InitializeEncounter` call regardless
of either one's own return value. `EncounterCampaignOverridePatch`'s
own prefix unconditionally clears its `PendingFile` claim signal at
its own start (guarding against a *previous* fight's stale claim);
without explicit ordering, that clear could run *after* the new
patch's own claim and wipe it out, silently reintroducing the
per-frame InitiativeBar-portrait crash `EncounterCampaignSpawnPatch`
was built to fix (docs' own `EncounterCampaignOverridePatch` remarks).
Fixed with `[HarmonyPriority(300)]` on the new patch (below Normal),
guaranteeing the existing patch's `ClearPending()` always runs first;
the new patch also skips outright if `PendingFile` is already
non-null, a cheap guard against the (currently unlikely) edge case of
some other Lab project separately locking itself onto `fighttesterempty`
by name too.

**Files:** `AdventureQuestModel.LabEncounterId` (`AdventureFileModel.cs`,
Unity-free, `labEncounterId` in JSON); `AdventureQuestBuilder`'s
`EmptyArenaTemplate`/`LabEncounterContextKey` constants and updated
`Build`; new `EncounterCampaignSubstitution.cs` (pure mechanical
extraction, no logic changed, from `EncounterCampaignOverridePatch.cs`);
new `Patches/AdventureQuestEncounterOverridePatch.cs`; a "Lab
Encounter" dropdown on the quest inspector (`AdventureEncounterCatalog.LabEncounterOptions`
-- live-scanned Lab Encounter project ids, deliberately kept separate
from `Encounter`'s vanilla-room-only `Options`).

**Same-day fix, 0.12.172 → 0.12.173.** First real in-game test (3-hero
party, an Encounter project with only one hero-spawn slot) produced an
infinite loading screen with no error logged. Log showed
`AdventureQuestEncounterOverridePatch` firing correctly and two
"could not find spawn position" warnings, then nothing further -- the
fight never finished loading. Root cause, confirmed by reading
`EncounterDefinition.InitializeMetaGameUnits`/`InitializeMetaGameUnit`
directly: vanilla's own overflow handling (more heroes than spawn
slots) just logs an error and skips the hero entirely, never touching
`Stage.instance`. `EncounterCampaignSubstitution.PlaceHeroes`
(inherited unchanged from Phase 5's original `PlaceHeroes`) instead
called `InitializeMetaGameUnit(unit, ..., setSpawnPos: false)` for the
overflow case -- which still runs `Stage.instance.AddUnit(unit)`,
adding a hero to the board with no valid position at all. This bug
predates Phase 7b (it's Phase 5's own code, extracted unchanged) but
was never reached in-game before: no prior Lab Encounter project ever
supplied fewer hero-spawn slots than the live party. Fixed to skip the
overflow hero entirely, matching vanilla exactly. Also means: an
Encounter project with fewer hero-spawn slots than the party will now
correctly *omit* the extra heroes from the fight rather than hang --
authors should give a Lab Encounter enough hero-spawn slots for
whatever party size they expect to test with.

**Second same-day fix, 0.12.173 → 0.12.174.** With the spawn-overflow
bug fixed, combat still hung with no error. Root cause, found by the
user: `AdventurePlay`'s own doc comment already said it "always
swallows the Single load" -- `EmbeddedFightEndTransitionPatch`
(LokrCharacterLab) fully replaces `TransitionSceneComponent.TransitionToNextScene`
while `AdventurePlay.IsActive`, and that vanilla method is what calls
`FadeScreen.ShowFadeIn()` to dismiss the loading overlay -- never
runs, so whatever showed the overlay never gets dismissed. Same family
of bug as the already-resolved `campaign-fight-loading-stuck.md` and
`lab-reopen-loading-screen-stuck.md`. Fixed with an explicit
`ShowFadeIn()` call gated on `Stage.StartFight` being reached (the
same proven-safe "combat is ready" signal `EncounterCampaignSpawnPatch`
already uses), plus temporary diagnostic logging to confirm whether
`Stage.StartFight` is reached at all.

**Third same-day fix, 0.12.174 → 0.12.175.** Combat now loads and the
overlay dismisses, but: no tilemap/props, and hexes were not
clickable. Root cause: `EncounterCampaignSubstitution` (this quest's
combatant/decoration spawn path) deliberately runs before
`Stage.instance.CreateBoard` exists, using raw world positions instead
of hex/board lookups (see that class's own remarks) -- so it never
calls `EncounterEdit.ApplyAuthoredBoard`/`EncounterTiles.ApplyAuthoredTiles`/
`EncounterProps.Apply`, all of which require a live `stage.board`.
Sandbox's own, independently-implemented spawn path
(`EncounterRoster.Spawn`) already calls all three, later in the
lifecycle, after its own board exists -- confirmed by reading it
directly, at the user's suggestion to compare against what Sandbox
loads. Fixed with a second postfix, on `LevelManager.CreateLevelFromFile`
(runs after `CreateBoard`), applying board sizing/terrain/props once
the board actually exists -- deliberately not calling
`EncounterDecorations.Apply` there too, since decorations were already
spawned by `EncounterCampaignSubstitution` and calling both would
double-spawn.

**Real unification flagged, not attempted here.** The user pointed out
these two independently-maintained spawn sequences (Sandbox's
board-aware `EncounterRoster.Spawn` vs. this quest's pre-board
`EncounterCampaignSubstitution`) are exactly why this bug existed --
one had terrain/props, the other didn't, and nothing kept them in
sync. A shared "apply a Lab Encounter file onto a live stage" API
composing both timing cases is the right longer-term fix. Not
attempted in this pass -- the two call sites have a genuinely
different constraint (board exists yet or not), so unifying them
needs its own design pass, not a mid-bugfix refactor. Worth raising as
its own phase before Phase 7b sees much more use.

Raised for real 2026-08-19, after the fix chain below repeated this
exact shape (a Sandbox-only gate silently missing Adventure Play)
eleven times: full research and a proposed phased plan now live in
[shared-encounter-runtime-api.md](../not-started/shared-encounter-runtime-api.md),
not duplicated here.

**Fourth same-day fix, 0.12.175 → 0.12.176.** User retest of the third
fix: props now rendered, but the tilemap still did not, and hexes
were still unclickable (keyboard ability hotkeys worked, ruling out a
global input block). User asked to look harder at Sandbox's own
Encounter API and apply whatever else it does that this path was
missing. Read `EncounterRoster.Spawn`, `EncounterEdit.ApplyAuthoredBoard`,
and `EmbeddedFightHost.TrySpawnRosterBeforeFight` end to end: the
*call list* (`ApplyAuthoredBoard`/`ApplyAuthoredTiles`/`EncounterProps.Apply`)
already matched Sandbox's exactly -- the bug was the *timing*.
Sandbox's own call happens from `EmbeddedFightStartFightSpawnPatch`, a
priority-600 prefix on `Stage.StartFight` -- the very last step of the
whole load sequence, after camera setup, `EncounterManager.LoadEncounterLogic`,
`SetUnitsObstacleStatus`, and the entire `StartEncounterFight`
coroutine (cinematics included). This quest's own application ran on
`LevelManager.CreateLevelFromFile`'s postfix instead -- much earlier,
before all of that -- so whatever board-view/click wiring happens in
that window ran *after* the tile/walkability stamp and silently
overwrote or never picked it up. Confirmed `EncounterGrowRules`'
board-size math was not the cause first (the effective live size for
`fighttesterempty` computes to 24x24, matching what vanilla's own
`CreateBoard` already creates for it, so `ApplyAuthoredBoard`'s resize
branch was never actually triggering a rebuild here). Fixed by moving
`ApplyTerrainAfterBoardExistsPatch` off `LevelManager.CreateLevelFromFile`
onto the exact same hook Sandbox uses -- `[HarmonyPatch(typeof(Stage),
nameof(Stage.StartFight))]`, `[HarmonyPriority(600)]`, prefix
returning `true` -- so this quest's terrain/tiles/props apply at the
identical point in the lifecycle as the confirmed-working reference
implementation.

The fourth fix alone did not resolve it -- user retest with their
actual encounter (deliberately grown to the 64x64 board cap) still
showed no tilemap and unreliable clicks, and pushed back explicitly:
"the sandbox works... are you sure everything is covered and the same
as the sandbox?" That was fair -- the "matches Sandbox's hook" claim
covered *when* board/terrain/props apply, not *how* combatants get
associated with the board.

**Fifth same-day fix, 0.12.176 → 0.12.177 (structural gap, confirmed by
reading `SandboxRoster.SpawnAt` directly).** Sandbox's own spawn always
assigns `Unit.HexGridItem = hex` directly, at spawn time, against an
already-final board -- it never depends on anything else for that
association. This substitution path can't do that: heroes have to
spawn through vanilla's own `EncounterDefinition.InitializeEncounter`,
which only runs *before* `Stage.CreateBoard` exists at all, so it was
relying entirely on vanilla's own `LevelManager.SetUnitsObstacleStatus`
to backfill `HexGridItem` afterward via `PointToHexItem(unit.position)`.
That backfill always runs *before* this patch's own board application
(regardless of which hook applies it), so when the user's encounter's
authored walkable hexes grow the board to the 64x64 cap,
`ApplyAuthoredBoard`'s `Stage.CreateBoard` call allocates an entirely
new `HexBoard` -- every already-backfilled `HexGridItem` was left
pointing at the discarded one. Fixed by adding
`EncounterCampaignSubstitution.ResyncHexGridItems`: after the board
resize, directly reassign `HexGridItem` from each placed unit's
authored col/row against the final board -- the same kind of direct,
authoritative assignment Sandbox has always had.

**Not yet confirmed in-game either.** User retest: still no tilemap;
also a new symptom -- the base template's Paralax foreground layer
(leaves/vines) was visible when it should be hidden.

**Sixth same-day fix, 0.12.177 → 0.12.178 (two more confirmed gaps,
both found by reading decompiled vanilla source directly rather than
re-guessing).**

1. *Tilemap, root cause confirmed via the diagnostic logging added in
   the fourth fix*: the log line read `tilemap found=False`. Read
   `TileTestController.cs` (the debug component `fighttesterempty`
   carries, which `EncounterTiles.FindTilemap` checks for first) --
   its `Awake()` always calls `ConstrainMap(Application.isPlaying)`,
   and when playing (always true) with
   `SROptions.Current.DefaultContainer.TilemapHack` true (confirmed
   `= true` in `SROptionsDefaultContainer`'s own default, and nothing
   in this suite -- Sandbox included -- ever sets it), that method
   bakes the live Tilemap into a static "TileMesh" GameObject and
   calls `SetActive(false)` on its own GameObject -- the exact
   GameObject `EncounterTiles.HasTilemap` depends on being *active* to
   find. Fixed by disabling `TilemapHack` in this patch's own prefix,
   before `CreateLevelFromFile` ever instantiates the template.
   Left disabled for the rest of the process deliberately: Sandbox's
   own "confirmed working" status was resting on whatever this
   SRDebugger-persisted toggle happened to be, not on anything
   actually guaranteeing it.
2. *Foreground*: `EncounterForeground.Hide()` -- the method Setup/Sandbox
   already call to hide the stale Paralax layers baked into
   `fighttesterempty` -- was gated on `EmbeddedFightHost.IsActive`
   alone, which is never true for Adventure Play (a real vanilla
   combat load, not an `EmbeddedFightHost` request). Widened the gate
   to also fire when `AdventurePlay.IsActive`, and now call it from
   this patch's own terrain-application step.

User retest of the fifth/sixth fixes (0.12.178): Paralax foreground
fix confirmed working. Tilemap and clicks both still broken.

**Seventh same-day fix, 0.12.178 → 0.12.179 (the sixth fix's own
ordering bug).** Re-read `LevelManager.CreateLevelFromFile`'s actual
body line by line instead of trusting the earlier summary of vanilla
load order: it calls `LoadLevelTemplates` (which `Instantiate`s the
template prefab -- firing `TileTestController.Awake()`, and with it
the `TilemapHack` bake-and-hide, synchronously) several lines *before*
it calls `InitializeEncounter`. The sixth fix disabled `TilemapHack`
from this class's own `InitializeEncounter` prefix -- too late; the
GameObject had already deactivated itself by the time that code ran
(confirmed: the log showed "disabled SROptions.TilemapHack" firing
successfully, immediately followed by `tilemap found=False` regardless).
Fixed by also calling the same disable from a new
`DisableTilemapHackEarlyPatch`, a prefix on `LevelManager.Start()` --
whose first statement is the `CreateLevelFromFile()` call itself, so
this is guaranteed to run before any template gets instantiated.
Unconditional, not gated on a Lab Encounter substitution being active,
since real vanilla rooms never carry `TileTestController` and this is
a no-op for them.

Also added, at the user's request, more diagnostic logging for the
still-unexplained click issue specifically: per-placement
`HexGridItem`/walkability sanity after `ResyncHexGridItems`, plus
`HexBoardViewComponent` pool state, `Stage.CanHandleInputOrAI`,
`EventSystem.current`, and `Camera.main` -- so if clicks are still
broken after the tilemap fix, the next log has enough to isolate
which of those is the actual gap without another guess-and-redeploy
round trip.

User retest of the seventh fix (0.12.179): **tilemap finally renders
correctly.** Camera pan/zoom and all hex/fight-UI clicks still did not
respond; keyboard (ability hotkeys) still worked. User's own read: "these
might be an issue with mouse buttons not going through."

**Eighth same-day fix, 0.12.179 → 0.12.180 (root cause confirmed by the
diagnostic logging added for exactly this).** The `Stage.StartFight`
diagnostic postfix logs `EventSystem.current`'s name on every fight --
it read `"LabEventSystem"`, not the fight scene's own. Root cause:
`EmbeddedSceneHost.FitScene`'s `DisableExtraCameras` block (default
true on every `EmbeddedSceneRequest`, including Adventure Play's own)
disables every EventSystem in the newly-loaded scene and force-enables
`"LabEventSystem"` instead -- correct for Sandbox/Setup/Character Lab,
which never route hex or fight-UI interaction through Unity's
EventSystem at all (`EncounterEdit.TickPointer` hand-polls
`Input.mousePosition` directly), so which EventSystem was "current"
never mattered there. Wrong for Adventure Play's own fight scene, a
real, live vanilla combat that *does* depend on `EventSystem.current`
for its own click/raycast handling and camera drag/zoom -- this was
never exercised before since earlier Adventure Play testing (Phases
4-5) only needed map-node Canvas clicks, which route through *any*
active EventSystem generically; hex/world-space interaction does not.

Fixed with a `keepSceneEventSystem` branch in `FitScene`, gated on
`AdventurePlay.IsActive` and the loaded scene's name containing
"fight" (so Adventure Play's own *map* scene, and every Sandbox/Setup/
Character Lab embed, keep the existing, proven-working behavior
untouched): leaves the fight scene's own EventSystem enabled instead
of disabling it, and calls a new `DisableLabEventSystem` instead of
`EnableLabEventSystem` -- two active EventSystems at once is worse,
not better (undefined which one Unity treats as current). Also added
an unconditional `EnableLabEventSystem()` call to `Stop()`: the fight
scene's own EventSystem is destroyed with it on unload either way, so
without this the lab's own dock chrome would stop responding to clicks
the moment any such embed ends.

User retest of the eighth fix: the `EventSystem` fix worked (raycasts
now reach the fight scene, and the click diagnostics prove it) but
clicks still did nothing. New data from the diagnostics: hex clicks
report no game object hit at all; UI clicks (Skill icons) *do* get
raycast-hit but the click itself still does nothing. The user also
independently tested Sandbox and found the mirror image -- hexes and
ability confirmations work there (Setup's own hand-polled
`EncounterEdit.TickPointer` never used EventSystem), but UI clicks
don't, pointing at one shared root cause rather than something new to
Adventure Play.

**Ninth same-day fix, 0.12.180 → 0.12.181 (root cause confirmed via
the raycast diagnostics plus decompiled source).** Every click's
raycast hit list had `ScreenHUD/Curtain` as the frontmost result --
ahead of the Skill icon underneath it, and the *only* result at all
over the hex board. Traced `Curtain` to `CinematicHelper.SetCurtain(bool
up)`: `MonoSingleton<CinematicManagerComponent>.Instance.curtain.SetActive(!up)`,
a Lua-callable helper real vanilla room cinematics use to lower a
full-screen input-blocking curtain once their opening beat finishes.
Nothing else in the base game ever touches that field. Every
Lab-embedded fight -- Sandbox's `fighttesterempty` and this quest's
Lab Encounter substitution alike -- has no authored cinematic at all,
so `SetCurtain(true)` never gets called and the curtain (active by
default in the template prefab) stays up, sitting in front of
everything. Unity's EventSystem only delivers a click to the topmost
hit's own handlers, so nothing under the curtain -- Skill buttons,
EndTurn, or the hex board itself -- ever received one, in either
Sandbox or Adventure Play.

Fixed with a new shared patch, `CinematicCurtainStartFightPatch`
(`LokrLab/Encounter/Patches/`, not Adventure-specific, since the
underlying gap is the same for Sandbox): a postfix on `Stage.StartFight`,
gated on `EmbeddedFightHost.IsActive || AdventurePlay.IsActive`, that
lowers the curtain directly once combat is confirmed ready --
compensating for the scripted cinematic step neither embed context
ever runs.

Confirmed in-game (ninth fix, both Sandbox and Adventure Play): clicks
work. User then reported one more gap: hexes with a unit on them don't
register as occupied for pathing -- another unit can walk straight
through until the occupant is moved once. Targeting works fine.

**Tenth same-day fix, 0.12.181 → 0.12.182.** Traced to
`EncounterEdit.ApplyAuthoredBoard` -> `ApplyWalkability` ->
`StampOccupiedWalkable`, which unconditionally stamps every
authored/occupied hex `isPassable = true` -- correct for Setup's own
frozen, non-interactive preview, wrong for a live fight, which real
vanilla combat normally blocks itself via
`LevelManager.SetUnitsObstacleStatus` (never combined with
`ApplyAuthoredBoard` in real combat, so it never hits this). Both Lab
spawn paths call `ApplyAuthoredBoard` around unit spawning with nothing
afterward to re-block. Fixed in both
`EncounterCampaignSubstitution.ResyncHexGridItems` (Adventure Play) and
`EncounterRoster.Spawn`'s own combatant loop (Sandbox's live fight,
gated on `!EncounterEdit.IsArmed` so Setup's frozen preview is
untouched), both now calling
`DynamicGridObstacle2D.UpdateUnitObstacleStatus(unit, false)` directly
after spawn -- the same mechanism vanilla's own
`SetUnitsObstacleStatus` uses. Not yet confirmed in-game -- see
[`lab-encounter-spawned-units-dont-block-hex-for-pathing.md`](../../issues/unresolved/lab-encounter-spawned-units-dont-block-hex-for-pathing.md).

Also removed the temporary diagnostic logging added across this fix
chain (`AdventureFightLoadDiagnostic.cs`'s `LevelManagerStartDiagnostic`/
`RunCinematicCoroutineDiagnostic`, the click-raycast diagnostic
component, and the verbose per-placement/board-size logging in
`AdventureQuestEncounterOverridePatch`) once each root cause was
confirmed and fixed, keeping only the real fixes (renamed
`AdventureFightLoadDiagnostic.cs` to `AdventureFightLoadingOverlayFix.cs`
to match what it actually does now).

This whole fix chain -- ten same-day fixes across the encounter
picker, hero spawn-overflow, FadeScreen, board/terrain/props timing,
stale HexGridItem after a board resize, TilemapHack, Paralax
foreground, EventSystem ownership, the cinematic curtain, and unit
pathing-blocking -- was filed as ten separate issues in `docs/issues/`
per the user's explicit request. See each issue file for the full
citation trail; this doc keeps the narrative, the issue files are the
tracked status.

Confirmed in-game: pathing fixed (tenth fix). User then reported one
more gap: a quest's substituted Encounter authoring
`exploration: true` with trigger-gated pockets still starts every
enemy in initiative -- nothing parks, nothing waits for a trigger.

**Eleventh same-day fix (two independent gaps, both confirmed by
reading the source directly).** (1) `EncounterRoster.Spawn` (Sandbox's
own combatant spawn) is the only caller of `BeginExploration`, gated
on `file.Exploration && EncounterSandbox.IsArmed` -- a Sandbox-only
flag, never true for Adventure Play; `EncounterCampaignSubstitution`
had no exploration handling of its own at all, so no unit was ever
parked. (2) Even parked, nothing would wake them: `EncounterExploration.Tick`
is only called from `EmbeddedFightStagePatch.UpdatePatch`, a *prefix*
on `Stage.Update` that fully replaces vanilla's body with a hand-rolled
reimplementation needed for Sandbox's own ephemeral-embed quirks --
gated on `EmbeddedFightHost.IsActive`, again Sandbox-only. Adventure
Play runs vanilla's real `Stage.Update` unmodified, which never calls
`Tick`.

Fixed by making `EncounterRoster.BeginExploration` take the
spawned-units map as a parameter (instead of reading `EncounterRoster`'s
own private `lastSpawned`) so `EncounterCampaignSubstitution` can reuse
it; `AdventureQuestEncounterOverridePatch` now tracks spawned
combatants by id and calls `BeginExploration` from its own
`Stage.StartFight` hook when `file.Exploration` is true. Added a new,
narrow *postfix* on `Stage.Update` (not a prefix/replacement like
Sandbox's own patch -- Adventure Play's `Stage.Update` needs no
workaround) that calls `EncounterExploration.Tick` when
`AdventurePlay.IsActive`. `AdventurePlay.HandleTransition` now also
calls `EncounterExploration.Reset()` on every transition, so stale
pocket data from one fight can't leak into the next (mirroring
`EncounterSandbox.Disarm()`'s own reset).

User retest of the eleventh fix: entering combat instantly declared
victory even with initiative-capable enemies still alive.

**Twelfth same-day fix, 0.12.183 → 0.12.184.** Root cause: vanilla
`Stage.CheckFightEnd` excludes `NOT_IN_INITIATIVE_BAR` units from its
living-BadSide count -- correct for one parked unit that hasn't
aggroed yet, but parking *every* enemy at spawn (exactly what the
eleventh fix now does) reads as BadSide == 0 and declares an instant
win. A patch already existed for exactly this --
`EncounterExplorationFightEndPatch`, a `Stage.CheckFightEnd` prefix
overriding the false end while a parked pocket is still alive -- but
it was gated on `EmbeddedFightHost.IsActive`, the same Sandbox-only
flag behind the eleventh fix's first two gaps, so it never applied to
Adventure Play either. Widened its gate to also check
`AdventurePlay.IsActive`.

**Not yet confirmed in-game** (twelfth fix, LokrLab 0.12.184). Both
filed together as
[`adventure-quest-lab-encounter-exploration-never-starts.md`](../../issues/unresolved/adventure-quest-lab-encounter-exploration-never-starts.md).

**Regression spot-check confirmed, 2026-08-19**: the *existing*
vanilla-room-name-claim mechanism (a locked Encounter project
overriding a real campaign quest) still works in-game. User: "The
overriding works." Closes the last open risk from the
`EncounterCampaignSubstitution` extraction and the spawn-overflow fix,
both of which touch code that mechanism also calls.

**`shared-encounter-runtime-api.md` Phase 1 confirmed in-game,
2026-08-19.** User retested the widened `EncounterHexaTileSpritePatch`/
`EncounterTileConstrainPatch` gates (LokrLab 0.12.185, shipped as part
of the cleanup pass below): "The tile sprite fix worked."

**`shared-encounter-runtime-api.md` Phase 4, 0.12.186 → 0.12.187 (not
yet confirmed in-game).** With the tile-sprite fix confirmed, the user
asked for Phase 4: deferring this quest-substitution path's hero/enemy
spawn timing to match Sandbox's own (`Stage.StartFight`, after the
board exists) instead of vanilla's `EncounterDefinition.InitializeEncounter`
(before the board exists). Verified safe specifically for Lab-authored
quests -- see `shared-encounter-runtime-api.md`'s "What can't unify"
section for the full verification -- since they carry no authored
`OnStart` cinematic that could reference a hero/enemy by id before this
point; the vanilla-room-name-claim path (`EncounterCampaignOverridePatch`)
keeps its original immediate-spawn timing untouched, since a real
locked room's own authored cinematic can do exactly that.
`AdventureQuestEncounterOverridePatch`'s `InitializeEncounter` prefix
now only stashes the live `EncounterDefinition`, the real hero list,
and the substituted Lab Encounter id; its own `ApplyTerrainAfterBoardExistsPatch`
(`Stage.StartFight` hook, priority raised 600 → 700 to guarantee it
completes its spawn before `EncounterCampaignSpawnPatch`'s
InitiativeBar-portrait fix reads `stage.units` -- same-priority Harmony
ordering isn't guaranteed, and this patch now needed for spawning is
too, not just terrain/props) calls
`EncounterCampaignSubstitution.PlaceHeroes`/`SpawnEnemiesAndDecorations`
itself, right after `EncounterEnvironment.Apply`, then
`ResyncHexGridItems` as before. Net effect: the whole
stale-`HexGridItem`-after-board-resize bug class
(`docs/issues/resolved/adventure-quest-lab-encounter-stale-hexgriditem-after-board-resize.md`)
is now structurally impossible for this path, not just patched around
-- the board can no longer resize between spawn and resync, since both
now happen in the same hook, after `ApplyAuthoredBoard` has already
run. 413/413 xUnit.

**Phase 4 reverted same day, 0.12.187 → 0.12.188.** User retest:
"Something broke. Errors in logs and infinite loading screen. This
happened when going into the test adventure play mode, going to the
combat node." `LogOutput.log` showed `Stage.Update` NRE-ing every
frame, forever -- the same infinite-loading symptom this fix chain had
already seen twice before for unrelated causes. Root cause traced
directly from the log's own line ordering (not guessed): several lines
before the repeating block, one fully-detailed exception --
`InitiativeBar.HighlightActiveUnit` → `NewInitiativeHandler.FightStartedHandler`
→ `Events.Raise` → `LokrPatch.Patches.FightStartedActiveUnitPatch.StartFightPatch.Prefix`
→ `Stage.StartFight`. Cross-referenced against the decompiled source
(`InitiativeBar.cs`): `HighlightActiveUnit` dereferences
`initiativePositions[0].portrait` with no null check. Under Phase 4's
new timing, a hero/enemy spawned from inside the same `Stage.StartFight`
call doesn't have a ready portrait yet when `FightStartedEvent` fires
synchronously moments later in that same frame -- unlike the
pre-Phase-4 timing (spawn during `InitializeEncounter`, at least one
full frame earlier), which always gave Unity time to initialize the
unit's view first. Because `Events.Raise` has no per-listener
try/catch (confirmed by reading `FightStartedActiveUnitPatch`'s own
source), that one NRE aborted `StartFightPatch.Prefix` before it
reached its own `unitController = Object.FindObjectOfType<UnitController>();`
line -- leaving `stage.unitController` permanently null, which is
exactly what makes vanilla's own unpatched `Stage.Update()` NRE every
frame after (`this.unitController.IsProcessingLogic` on a null
reference). `EncounterCampaignSpawnPatch`'s own retry coroutine
(`EnsureInitiativePortraitsLater`) does not cover this case -- it only
backfills portraits missed entirely, not this one synchronous call
inside `FightStartedEvent` itself.

This is a second, independent reason early spawn is required for this
track, distinct from the cinematic-timing reason
`EncounterCampaignOverridePatch` was already verified against. Phase
4's own verification pass (see `shared-encounter-runtime-api.md`)
checked the first reason but not this one. Reverted
`AdventureQuestEncounterOverridePatch` back to the exact pre-Phase-4
design -- `pendingPlacements`/`pendingSpawnedById` restored, spawn
calls back in the `InitializeEncounter` prefix,
`ApplyTerrainAfterBoardExistsPatch` priority back to 600 -- keeping
Phase 2's terrain/props/resync/exploration deferral to `Stage.StartFight`
unchanged, since that part was never implicated. 413/413 xUnit. Full
writeup, including what would need to be true before attempting
deferred spawn again, is in `shared-encounter-runtime-api.md`'s own
Phase 4 section.

**Revert confirmed in-game, 2026-08-21.** User: "The fight works now."
Entering the test Adventure quest's combat node no longer produces the
infinite loading screen. Issue moved to
`docs/issues/resolved/adventure-quest-deferred-spawn-initiativebar-highlight-nre.md`.

---

## What v1 is (locked by Phase 2)

- A Lab project type (`adventure`, `LokrAdventureLab/`, schema v1)
  authoring an `AdventureConfig`-shaped assignment: node id → quest
  group / `forcedQuest` mapping (including hyphenated intermediate
  nodes on the reused prefab, auto-scaffolded by instantiating the
  chosen `mapPrefab` once, inactive, to read its node list), named
  quest pools, a default quest fallback, optional guild/inventory
  baseline.
- References a **reused vanilla `mapPrefab`** (host-art strategy, same
  as Encounter Creator Phase 3). No new physical map layout.
- References **vanilla `MapQuestDefinition`s by id**. Lab-authored
  quest definitions are a later phase (**Phase 7**: C# API + one-time
  port of the vanilla Lua this phase needs — no new Lua files). Even
  the simplest combat quest is not "just an encounters list"
  (Phase 1i).
- Injected via Harmony postfix (Phase 1c), additive alongside vanilla
  adventures, not overriding one. Played from Lab via embedded Play
  (Phase 4: slot 99 + additive map/fight hole), not an atlas polaroid.

## What v1 is not (locked by Phase 2)

- A from-scratch visual map/road/node editor. Real, scoped future work
  (Phase 1d) — background art, node placement, and path precompute are
  all researched as **high** feasibility; road-curve authoring is
  **medium**, genuinely new UI work with no in-codebase precedent.
  Deferred past v1 for sequencing, not because it's out of reach —
  same relationship Encounter Creator's drawn-board editor has to its
  own v1.
- Author of new quest *behavior* (dialogs, cinematics, results,
  interrupts). vanilla-id references only in v1; that later phase is
  now **Phase 7** (raised 2026-08-19; C# API + one-time vanilla port,
  not a new Lua file). The LoadData postfix is already identified
  (Phase 1g).
- Required use of `newMapGenerationConfig`. Live on vanilla campaigns
  (Phase 1f) but omit-able when nodes are `forcedQuest` or pools are
  type-homogeneous. Not a dead feature — just not v1-blocking.
- Required emergent/interrupt quests. v1 sets chance 0 and uses
  no-interrupt placeholders on intermediates (Phase 1h).
- An atlas polaroid / `Asst_MapPreview_*` / loc-key brief, whether
  added to the vanilla atlas or on a wholly custom one, or the
  screen-anchored arrows to switch between multiple atlases. Real,
  scoped future work (Phase 1j / 1k) — the atlas has no
  road/connectivity problem (simpler than Phase 1d's map layer), and
  the arrows reuse `LokrModMenu`'s already-proven overlay pattern, but
  exact table positions and the swap-operation itself are unresearched/
  undesigned. Lab Play (`AdventureStartNew`) is the v1 start path.
- Overriding an *existing* vanilla adventure id (that's closer to
  `vanilla-encounter-edit.md`'s "claim and override" shape, a later,
  separate decision from "add a new one").

---

## Related docs

- [custom-scripting-survey.md](../not-started/custom-scripting-survey.md) — quest-behavior Lua surfaces (#3–#11); Phase 1i is the field catalog that survey #4 needed. Phase 7 is the authoring track for #4 / #7 (custom `MapQuestDefinition` + rewards).
- [encounter-creator.md](encounter-creator.md) — Phase 3 host-art precedent; Phase 25 variant context is written by quest `onReach` Lua (`WolfRoad`); Phase 27 is the sibling track for the encounter half of the stack.
- [vanilla-encounter-edit.md](vanilla-encounter-edit.md) — Phase 5's `Locked`/claim-and-override mechanism is the precedent if Phase 2 ever decides adventures need the same.
- [extensions.md](../not-started/extensions.md) — names this track and its dependency order.
- `LokrModMenu/docs/architecture.md` — the persistent-overlay pattern (`ModMenuOverlay`, `RegisterBlockingOverlay`, `SceneManager.sceneLoaded` scene-gating) Phase 1k's atlas-switch arrows are meant to reuse.
- Assigner/quest dump catalog: [`docs/character-reference/_extracted/base-game/quests-assigners/catalog/`](../../character-reference/_extracted/base-game/quests-assigners/catalog/README.md).
