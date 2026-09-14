# Later extension plugins

Custom scripting stays a later plugin. Encounter Creator and Custom
Adventures are later **project types in the LokrLab suite**, not new
BepInEx plugins — see [lab-suite-merge.md](../completed/lab-suite-merge.md).
Each still layers on something that already stands on its own.

One-runtime research (Lab vs vanilla encounters, adventures, atlases):
[shared-content-runtime.md](shared-content-runtime.md).

**Full inventory:** [custom-scripting-survey.md](custom-scripting-survey.md)
(2026-08-18) catalogs every Lua scripting surface in the base game, not
just abilities and encounters — 12 distinct areas (fight/map cinematics,
quests, loot, results, map modifiers, items, dialogs, dice challenges,
on top of the two rows below), and one shared infrastructure finding
that applies to all of them: `CharacterAPI.ResolvingScript` already lets
any named vanilla Lua script be **overridden**, uniformly, right now —
the real gap is that nothing lets Lab-authored content **add** a
brand-new script name. Read that doc before scoping a new row here.

**Standing rule (decided 2026-08-18 with Adventure Creator Phase 6c,
applied to quests 2026-08-19 as Phase 7):** the game is abandoned, so
the Lua assets are frozen. Do not work around those scripts (no
text-splices, no new Lua files, no embedded-Lua authoring field).
When a phase needs to extend a Lua system, build a C# API that does
what those scripts do, port the vanilla content that phase needs onto
it (one time), and use the C# path instead. Full write-up:
[custom-scripting-survey.md](custom-scripting-survey.md#long-term-direction-port-vanilla-lua-to-c-on-touch-not-upfront).
First instance: tavern/recruit (Phase 6c). Second: quests (Phase 7 —
WolfRoad first, other quest kinds on-touch).

| Extension | Builds on | What it adds |
|---|---|---|
| **Custom scripting for abilities** | Ability Lab overhaul Lua card ([ability-lab-overhaul.md](../completed/ability-lab-overhaul.md) Phase 7, shipped) | A later plugin for fully custom ability logic beyond the in-lab Lua card and `AbilityLabAPI.RegisterActionCard`. In-engine `Lua` actions and `CallFunction` already exist; Ability Lab now authors Lua as a real Advanced card. This plugin is extra surface, not a second VM. `LokrAbilityLab`'s own data shape stays the "80% case, no code" path. |
| **Custom scripting for encounters** | [encounter-creator.md](../started/encounter-creator.md) Phase 27 (raised 2026-08-18, research-first, no code yet) | Same shape as ability scripting one row up: vanilla's own `EncounterHelper`/`EncounterLogic` (MoonSharp, `OnStart`/`OnEnd`/`OnLose`/`OnEndTurn`, dialogs) is a real, already-used mechanism — Phase 27 is the in-Lab authoring surface for **Lab-authored** encounters, not a rewrite. Does not touch a locked vanilla room's own script, which [vanilla-encounter-edit.md](../started/vanilla-encounter-edit.md) Phase 5/18 already decided stays untouched. |
| **Encounter Creator** | Sandbox Encounter v1 (as a **loader**, not the editor) | **Own roadmap:** [encounter-creator.md](../started/encounter-creator.md). Separate project type. Phase 13 terrain catalog in 0.12.64. |
| **Custom Adventures** | Encounter Creator | [adventure-creator.md](../started/adventure-creator.md). Phase 1a–1k research done 2026-08-18; Phase 2 design gate locked same day — `adventure` project type, schema v1, reused vanilla `mapPrefab`, vanilla quest ids only, additive-only adventure ids, no atlas integration (Phase 1j/1k explicitly excluded, not deferred by priority — real research gap in exact polaroid positions). **Phase 3 done** same day (LokrLab 0.12.144): type registered, save/dirty wiring, Node Tree, bare Setup summary; confirmed in-game. **Phase 3a done, confirmed in-game** same day (LokrLab 0.12.145): real node/quest-group rows via `MapNodesHelper.PrepareNodes`-based discovery, inline editing. New nodes' fields start blank by design (authoring, not a vanilla-assignment import) — safely fall through to `defaultQuest`. **Phase 3b code complete** same day (LokrLab 0.12.148, after two same-day fixes to a Harmony constructor-patch attribute and a blank-quest-group crash found on the first real Play attempt): a real-launch Play workspace plus the two additive campaign-injection Harmony patches (`MapQuestAssignerPerNodeList` constructor, `AdventureManager.Init`) that make a Lab-authored adventure actually selectable and playable. **Phase 4 raised same day**: that first Play attempt also confirmed Play mutates the player's real active save slot, and the user wants Play embedded instead of a full launch — both reopen Phase 2's "Setup vs Play" lock; research done, not designed. **Phase 5 confirmed in-game 2026-08-18** (LokrLab 0.12.161): the from-scratch map editor (Encounter Creator's board, one layer up) that **replaces** reused-vanilla-`mapPrefab` — authored map played end to end through embedded Play, boss node reached; real shared in-game node sprite at Play scale; per-node kind icons and curved roads still open. **Phase 6 raised same day, refined with a user spec**: tavern/recruit-node hero pools — recruit fields live on the character (`CharacterAPI`), All/Whitelist/Blacklist per tavern, tavern id = vanilla quest id (`TavernNew`/`SilveroakTavern`/`WastelandTavern`/`SecondWind`); reframed toward one generic Lua template + character-side registry, which would also give Lab-authored custom taverns real recruit behavior with no authored Lua. **Schema locked, Phase 6a + 6b shipped same day** (`LokrCharacterLoader` 1.1.24): `RecruitConfig`/`RecruitPropertySet`/`RecruitPoolRegistry` (dialog text, gold/gem cost, achievement gate, cross-hero-tag gate, weight, per-tavern properties) plus a verified two-anchor text-splice adding a shared "meet some travelers" recruit option via `CharacterAPI.ResolvingScript`, fail-safe by construction, `SecondWind` correctly excluded (different script shape). **Confirmed in-game**, then **superseded same day by Phase 6c** (`LokrCharacterLoader` 1.1.25, 384/384 xUnit): a full C# port of the tavern/recruit system — `DialogNode`/`Dialog`/`CinematicMapHelper` are plain C# classes once built, so the injected content (and vanilla's own 12 confirmed-roster-id heroes, ported once) is now built directly as C# objects and spliced into vanilla's already-parsed dialog/cinematic trees, folded straight into "Ask for recruits." itself rather than a separate option, with cost/hero-tag gating now actually functional. Retires the Lua-text-splice files entirely. First instance of a new standing principle: port a vanilla Lua system to C# when building real extension work on top of it, not upfront (game is abandoned, assets frozen, so a port never drifts) — see [custom-scripting-survey.md](custom-scripting-survey.md#long-term-direction-port-vanilla-lua-to-c-on-touch-not-upfront). **Confirmed in-game 2026-08-18** (`LokrCharacterLoader` 1.1.26) after one same-day fix — an unbounded reachability search for the "Ask for recruits." node was also matching "Rest." (reachable via `jumpTo`/`inheritFrom` node-sharing), silently overwriting its `onEnter` and crashing vanilla's own loot-cost check; fixed by checking only direct children. **Phase 7 (custom / Lab-authored quests) raised 2026-08-19** at the user's request — research already in Phase 1i/1g; **direction locked same day** to the standing C# port-on-touch rule above (not a Lua-file or embedded-Lua authoring path); schema not designed; recommended first slice ports `WolfRoad` onto a C# quest API and lets Lab combat quests share that API (Lab encounter + win/leave rewards + LoadData inject). |

The dependency order matters: Custom Adventures depends on Encounter
Creator (v1 done) **and** on vanilla encounter import being solid
enough to remix a room. **One-room campaign override** (guarded load
hook when a Lab project claims `combat_banditambush`) lives on
[vanilla-encounter-edit.md](../started/vanilla-encounter-edit.md), not here.
Adventures is quest chains / maps. Custom Scripting can start now that
the [Ability Lab overhaul](../completed/ability-lab-overhaul.md) is
complete (Lua card + `RegisterActionCard`). It is a later plugin on
top of that card, not a rewrite of Ability Lab.

Before Adventures, research vanilla edit for all three labs:
[vanilla-character-edit.md](../completed/vanilla-character-edit.md),
[vanilla-ability-edit.md](../completed/vanilla-ability-edit.md),
[vanilla-encounter-edit.md](../started/vanilla-encounter-edit.md).

