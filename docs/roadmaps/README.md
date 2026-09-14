# Roadmaps

Planning docs for the Character Creator hub, companion plugins, live reload, and
full-port work. Tracks are grouped by status under `completed/`, `started/`, and
`not-started/`.

**Last updated:** 2026-08-19 (Encounter Creator Phase 25 confirmed in-game; Phases 26–27 raised, research only; [adventure-creator.md](started/adventure-creator.md) Phase 2–3a done; Phase 3b launch path superseded; **Phase 4 confirmed in-game** — LokrLab 0.12.149: dedicated save slot 99 + embedded Play; slot-99 cloud `REMOTE_CHANGED` lines are vanilla sync noise; **Phase 5 (from-scratch map editor) confirmed in-game** — LokrLab 0.12.161: authored map played end to end through embedded Play, boss node reached; node markers use the real shared in-game sprite at Play scale; per-node kind icons done and confirmed in-game LokrLab 0.12.162, **road-curve editor code complete LokrLab 0.12.163** (Hermite handles on Select, not yet confirmed in-game); **Phase 6 (tavern/recruit-node hero pools) raised same day, refined with a concrete user spec** — recruit fields live on the character (All/Whitelist/Blacklist per tavern), tavern id = vanilla quest id; reframed toward one generic Lua template + character-side registry, which would also cover Lab-authored custom taverns; **schema locked, Phase 6a + 6b shipped same day** (`LokrCharacterLoader` 1.1.24: `RecruitConfig`/`RecruitPropertySet`/`RecruitPoolRegistry` plus a verified two-anchor text-splice injecting a shared "meet some travelers" recruit option into `TavernNew`/`SilveroakTavern`/`WastelandTavern` via `CharacterAPI.ResolvingScript`, fail-safe by construction, 379/379 xUnit — confirmed in-game); **superseded same day by Phase 6c** — `LokrCharacterLoader` 1.1.26 (after one same-day fix), 384/384 xUnit: a full C# port (vanilla's 12 confirmed heroes plus Lab registrations, built as real `DialogNode`/`Cinematic` objects via three Harmony patches, folded directly into "Ask for recruits." with cost/hero-tag gating now functional), the first instance of a new standing principle — port a vanilla Lua system to C# on-touch, not upfront, since the game is abandoned and its assets are frozen forever (see [custom-scripting-survey.md](not-started/custom-scripting-survey.md#long-term-direction-port-vanilla-lua-to-c-on-touch-not-upfront)); **confirmed in-game 2026-08-18**; **Phase 7 (custom / Lab-authored quests) raised 2026-08-19** — direction locked to the standing C# port-on-touch rule (same as Phase 6c); research re-verified against the real decompiled source and dumped `WolfRoad` Lua (three fixes: a dead `ShowRewards` overload, an underspecified item-reward quantity-gate, `consumesDay` null-safety confirmed); **7a schema locked and 7a-i code complete same day** (LokrLab 0.12.170, 411/411 xUnit) — quest rows inline on the adventure project (`labQuests`), a real C# `MapQuestDefinition` builder matching `WolfRoad`'s verified shape, additive `LoadData` injection, curated+live encounter picker, new Quests Setup folder; **same-day fix (0.12.171)** — the Encounter picker wrongly offered Lab Encounter project ids, which crash the fight load (`LevelRoom` resolves `encounters` by exact name in the real `templates` asset bundle); now vanilla-room-names only. **Phase 7b (0.12.172)** closes the resulting gap properly — a quest's new `LabEncounterId` field hosts on the real empty `fighttesterempty` template and substitutes a Lab Encounter project's own content via a new patch, reusing `EncounterCampaignOverridePatch`'s proven substitution logic (extracted, not duplicated); not yet confirmed in-game)

---

## Folder layout

| Folder | Meaning |
|--------|---------|
| [completed/](completed/) | Shipped v1 scope (workstations, Ability Lab, full-port tooling gaps) |
| [started/](started/) | In progress — partial implementation, more phases planned |
| [not-started/](not-started/) | Next major tracks not yet begun |

Hub docs at this level: [phasing.md](phasing.md), [vision-and-extensibility.md](vision-and-extensibility.md), [open-questions.md](open-questions.md).

---

## Current status (short)

| Track | Status | Doc |
|-------|--------|-----|
| Animator near-term | **Complete** (v1) | [animator-workstation.md](completed/animator-workstation.md) — feel / `rootMotions` in [animator-feel.md](completed/animator-feel.md) |
| General / Properties / Load | **Complete (v1)** | [general-workstation.md](completed/general-workstation.md) |
| Stats / entity model | **Complete** | [full-port/gaps.md](completed/full-port/gaps.md) |
| LokrAbilityLab v1 | **Complete, verified in-game** | [ability-lab.md](completed/ability-lab.md) |
| Sandbox Encounter v1 | **Complete** (in-lab fight embed; lab stays open) | [sandbox-workstation.md](completed/sandbox-workstation.md) |
| Live reload | **Phase 1–2 done**; Phase 3+ next | [live-reload.md](started/live-reload.md) |
| **Ability Lab overhaul** | **Complete** (0.12.34) — Phases 1–10; Lua card confirmed in-game 2026-08-16 | [ability-lab-overhaul.md](completed/ability-lab-overhaul.md) |
| **Animator feel** | **Complete** (Phases 1–4 in 0.12.32; Copy/Override Rest Pose in 0.12.33; pose leak awaiting in-game confirm) | [animator-feel.md](completed/animator-feel.md) |
| **Lab save UX** | **Complete** — confirmed in-game 2026-08-15 (`IsDirty`, Ctrl+S, title `*`, close prompt) | [lab-save-ux.md](completed/lab-save-ux.md) |
| **Human-readable ids** | **Complete** — phases 1–6 in 0.12.9–0.12.24 / 1.1.9; leftover folders stay valid until Rename | [human-readable-ids.md](completed/human-readable-ids.md) |
| **Legacy pack port** | **Complete** — confirmed in-game 2026-08-15 | [legacy-pack-port.md](completed/legacy-pack-port.md) |
| **Lab hover coverage** | **Complete** (0.12.35) — Ability leftovers + Character / Animator / Sandbox bound; confirmed in-game 2026-08-16 | [lab-hover-coverage.md](completed/lab-hover-coverage.md) |
| **Base Game HTML docs** | **Complete** — all 1631 pages `verified` | [base-game-html-docs.md](completed/base-game-html-docs.md) |
| **Editor redesign** | **Phase 9 complete** — Ability Library project type; Phase 10 is [Encounter Creator](started/encounter-creator.md) | [editor-redesign.md](started/editor-redesign.md) |
| **Encounter Creator** | **Started** — Phases 1–18 confirmed in-game 2026-08-17 (LokrLab 0.12.104–0.12.127); Phase 19 closed (dead feature); Phases 20–21 done in 0.12.128–0.12.129; Phase 22 core mechanism done in 0.12.130 (Setup picker superseded by Phase 25; CanStart skips same-hex alternates in 0.12.132); Phases 23–24 done in 0.12.131 (variant-count measurement + camera mesh fallback; fidelity Setup UI); Phase 25 done in 0.12.133 (runtime variant rules, schema v20), confirmed in-game 2026-08-18; Phase 26 (trigger-driven WAV + vanilla MasterAudio music, schema v23) confirmed in-game 2026-08-21 (LokrLab 0.12.196; Setup, Sandbox, Adventure Play, locked campaign); Phase 27 (custom encounter scripting) raised 2026-08-18, research only; Phase 27's direction updated 2026-08-19 to a snapshot-based C#-native cinematic system (not raw Lua), also planned as a step toward [shared-encounter-runtime-api.md](not-started/shared-encounter-runtime-api.md)'s unification goal; **trigger-activated cinematics required 2026-08-21** — the cinematic player/runtime must hook Phase 16b's existing trigger fire moment so triggers activate cinematics (same site Phase 26 uses for music); same-day research lock: moves are **self-relative `OffsetCoord` deltas** off each actor's own current hex (not vanilla's baked `posId` markers), plus actor-id resolution, a `sequence`/`parallel` tree, and Krum/Stormcloud's ability-queued mid-fight `QueueCinematic` pattern as a later, non-v1 caller; **v1 code complete 2026-08-21** (schema v24, a compiler onto vanilla's own `Cinematic`/`CinematicItem` tree, the actor resolver, `Stage.StartFight` gating for `OnStart`, wiring across all three callers, a Setup step-tree editor, 433/433 xUnit) — not yet confirmed in-game | [encounter-creator.md](started/encounter-creator.md) |
| **Adventure Creator** | **Started** — Phase 1a–1k research done 2026-08-18; Phase 2–3a done, confirmed in-game; Phase 3b launch path superseded by Phase 4; Phase 4 confirmed in-game same day (LokrLab 0.12.149: dedicated save slot 99 + in-shell embedded Play); **Phase 5 (from-scratch map editor) confirmed in-game** same day (LokrLab 0.12.161: authored map played end to end, boss node reached; real node-slot sprite at Play scale); road-curve editor and quest-id dropdown pickers confirmed in-game 2026-08-19 (LokrLab 0.12.163); **Phase 6c (C# port, full "Ask for recruits." integration) confirmed in-game** same day (`LokrCharacterLoader` 1.1.26); **Phase 7 (custom / Lab-authored quests) raised 2026-08-19**, C# port-on-touch direction locked, research verified against real source, **Phase 7b (Lab-authored encounters for Lab-authored quests) code complete same day** (LokrLab 0.12.172, 413/413 xUnit); ten further same-day in-game bug fixes, all confirmed (spawn-overflow, FadeScreen dismiss, board/terrain/props timing, `HexGridItem` resync after a board resize, TilemapHack, Paralax foreground, `EmbeddedSceneHost` EventSystem ownership, a shared cinematic-curtain fix that also closed a parallel Sandbox HUD-click bug, and unit hex-blocking for pathing) — tilemap/camera/clicks/pathing all working in-game; two more fixes for exploration/trigger pockets (never starting, then a false instant-win once they did, LokrLab 0.12.186) shipped same day, not yet confirmed; all eleven filed as issues in `docs/issues/`; regression spot-check confirmed in-game ("The overriding works."); **[shared-encounter-runtime-api.md](not-started/shared-encounter-runtime-api.md) Phase 1 confirmed in-game** ("The tile sprite fix worked."); **Phase 4 attempted then reverted same day** (LokrLab 0.12.187 → 0.12.188) — deferring Lab-authored-quest hero/enemy spawn to `Stage.StartFight` caused a confirmed in-game infinite loading screen (`InitiativeBar.HighlightActiveUnit` NRE on a same-frame-spawned unit's missing portrait, aborting `stage.unitController`'s assignment and crashing `Stage.Update` every frame after); reverted to the original immediate-spawn-in-`InitializeEncounter` design, terrain/props/resync/exploration deferral (Phase 2) unaffected; **revert confirmed in-game 2026-08-21** ("The fight works now.") | [adventure-creator.md](started/adventure-creator.md) |
| **Vanilla Character Edit** | **Complete** — Phases 1–5 all confirmed in-game 2026-08-17 | [vanilla-character-edit.md](completed/vanilla-character-edit.md) |
| **Vanilla Ability Edit** | **Complete** — Phases 1–5 confirmed in-game 2026-08-17 | [vanilla-ability-edit.md](completed/vanilla-ability-edit.md) |
| **Vanilla Encounter Edit** | **Started** — Phases 1–5 confirmed in-game 2026-08-17 (import, host strategy, guarded campaign load hook) | [vanilla-encounter-edit.md](started/vanilla-encounter-edit.md) |
| **LokrLab suite merge** | **Complete** — confirmed in-game 2026-08-15 | [lab-suite-merge.md](completed/lab-suite-merge.md) |
| **Issue resolution tests** | **Started** — Pass 1–2 code done; in-game checklist partial (party stow / inventory confirmed; sanitize 4-hero and vanilla-trio steps not run) | [issue-resolution-in-game-tests.md](started/issue-resolution-in-game-tests.md) |
| **Automated test suite** | **Complete** (Layer 1) — 97 xUnit tests; 29 issues in `unresolved-tested/` | [test-suite.md](completed/test-suite.md) |
| **Custom Languages** | **Started** — Phases 1–6 code complete (`LokrCharacterLoader` 1.1.28, `LokrLab` 0.12.209), 469/469 xUnit; not yet confirmed in-game | [custom-languages.md](started/custom-languages.md) |
| **Atlas Creator** | **Started** — split out of [adventure-creator.md](started/adventure-creator.md) Phase 1j/1k; Phases 2–4 confirmed in-game 2026-08-23; **Phase 1 unlock is node-to-node** (`RequiredNodeId`, LokrLab 0.12.227), not yet confirmed in-game; **Phase 5 (atlas music) code complete 2026-09-14** (LokrLab 0.12.276), not yet confirmed in-game | [atlas-creator.md](started/atlas-creator.md) |
| **Lab UI localization** | **Started** — infra + a first bounded set of shell-menu/Settings-dialog strings code complete (`LokrLabApi` 1.5.5, `LokrLab` 0.12.275), 617/617 xUnit; not yet confirmed in-game | [lab-ui-localization.md](started/lab-ui-localization.md) |
| **Lab UI settings** | **Started** — font-size preset (live-updating via a Text-tree rescale sweep) + Lab UI language override code complete (`SimpleUI` 1.2.15, `LokrLab` 0.12.275), 617/617 xUnit; not yet confirmed in-game | [lab-ui-settings.md](started/lab-ui-settings.md) |

---

## Completed

| Doc | Contents |
|-----|----------|
| [general-workstation.md](completed/general-workstation.md) | Load / Home / Properties, readiness checklist, legacy import |
| [animator-workstation.md](completed/animator-workstation.md) | Rig editor v1; feel / `rootMotions` in [animator-feel.md](completed/animator-feel.md) |
| [animator-feel.md](completed/animator-feel.md) | Animator feel after v1 — rest seeds new clips, temp group pivot, `rootMotions`, Copy/Override Rest Pose; pose leak code complete |
| [human-readable-ids.md](completed/human-readable-ids.md) | Unique `slug_token` ids plus per-folder `aliases.json` / `$alias` |
| [ability-lab.md](completed/ability-lab.md) | Separate plugin rationale, v1 scope, per-ability folders |
| [sandbox-workstation.md](completed/sandbox-workstation.md) | Live combat test workstation |
| [lessons-learned.md](completed/lessons-learned.md) | Resolved historical notes |
| [full-port/](completed/full-port/README.md) | Old mod → Lab format port plan and gap audit |
| [lab-suite-merge.md](completed/lab-suite-merge.md) | Fold Character Lab and Ability Lab into LokrLab; `Mods/LokrLab/` write root |
| [legacy-pack-port.md](completed/legacy-pack-port.md) | Official Pack / DNSpy → Lab: selection sheet, vanilla exo + reskin |
| [lab-save-ux.md](completed/lab-save-ux.md) | Manual save: Ctrl+S, title `*`, close prompt, wire `IsDirty` (confirmed in-game 2026-08-15) |
| [ability-lab-overhaul.md](completed/ability-lab-overhaul.md) | Research-first Ability Lab overhaul — Phases 1–10 in LokrLab 0.12.34 (Lua card, context pickers, hover info) |
| [lab-hover-coverage.md](completed/lab-hover-coverage.md) | Hover-info strip coverage: Ability leftovers + Character Properties / Animator / Sandbox (0.12.35) |
| [test-suite.md](completed/test-suite.md) | xUnit suite, plugin-by-plugin coverage, `unresolved-tested/` issue folder |
| [base-game-html-docs.md](completed/base-game-html-docs.md) | Fill all 1631 Base Game Reference HTML pages (Pass A/B/C complete) |
| [vanilla-character-edit.md](completed/vanilla-character-edit.md) | Open / override shipped heroes; Phases 1–5 (Loader last-wins, extract, Lab UX, all in-game confirms) all done 2026-08-17 |
| [vanilla-ability-edit.md](completed/vanilla-ability-edit.md) | Open / override / fork shipped abilities; Phases 1–5 (browser, copy-into-library, fidelity audit, blast radius, in-game confirm) all done 2026-08-17 |
| [archive/](completed/archive/) | Historical implementation plans (shipped) |

---

## Started

| Doc | Contents |
|-----|----------|
| [live-reload.md](started/live-reload.md) | Hot-reload Lab edits without restarting the game |
| [character-lab-loader-pre-redesign-audit.md](started/character-lab-loader-pre-redesign-audit.md) | Pre-UI-redesign bug/architecture audit (Lab + Loader) |
| [editor-redesign.md](started/editor-redesign.md) | `LokrLab`: dockable Godot-style editor shell generalized into a project-type framework (Character, Ability Library, Encounter, …) — node tree, inspector/workspace/bottom-panel/menu registries, SimpleUI docking primitives. Phase 0–9 complete; Phase 10 is [encounter-creator.md](started/encounter-creator.md) |
| [encounter-creator.md](started/encounter-creator.md) | Own project type; target is a visual map editor. Phases 1–18 confirmed in-game (cinematic-id tagging shipped 0.12.127). Phase 19 (wall definitions) closed as a dead base-game feature. Phase 20 (per-spawn config fidelity) and Phase 21 (sub-decoration import; `spawnChance` closed as dead) done in 0.12.128–0.12.129. Phase 22 (quest-variant groups) core mechanism done in 0.12.130; its planned Setup picker is superseded by Phase 25; Sandbox `CanStart` now skips same-hex alternates (0.12.132). Phase 23 (610/610 rooms have one of each layout list; camera MeshFilter fallback) and Phase 24 (fidelity-field Setup UI) done in 0.12.131. Phase 25 (runtime variant rules, schema v20) done in 0.12.133. None of 20–25 confirmed in-game yet except 18. |
| [vanilla-encounter-edit.md](started/vanilla-encounter-edit.md) | Reconstruct shipped rooms; guarded campaign load override. Phases 1–5 confirmed in-game 2026-08-17 |
| [adventure-creator.md](started/adventure-creator.md) | Custom Adventures. Four-layer research: identity/unlock (JSON), node-assignment (JSON — the real authoring surface), physical map (baked Unity prefab, reuse vanilla art for v1), quest behavior (Lua). Phase 1d researches building the physical map from scratch (background/nodes/pathing high feasibility, road-curve authoring a real new UI problem). Phases 1e–1i close the remaining research gaps (real assigner JSON, type-token generation, MapManager registration, emergent interrupts, quest-field catalog). Phase 1j researches the atlas/adventure-select screen — adding a polaroid to the vanilla atlas, or a wholly custom one (no road/connectivity problem there, simpler than the map layer). Phase 1k researches screen-anchored left/right arrows to switch between atlases — no vanilla precedent, reuses `LokrModMenu`'s persistent-overlay pattern. **Phase 2 locked**: `adventure` project type, schema v1 (`mapPrefab` + `nodes[]` + `questGroups[]` + defaults), Setup summary/table (no visual board) + Play as a real launch (`AdventureStartNew`, no embed), additive-only adventure ids, vanilla quest ids only, atlas integration explicitly excluded pending Phase 1j's positions gap. **Phase 3 done** (LokrLab 0.12.144): type registered, `AdventureFileModel`/`AdventureSession`, Node Tree + bare Setup summary; confirmed in-game. **Phase 3a done, confirmed in-game**: real node/quest-group rows via `MapNodesHelper.PrepareNodes`-based discovery, inline editing, Add/Remove quest groups; 305/305 xUnit tests. Blank fields on newly discovered nodes are intentional (authoring, not importing vanilla's assignment — falls through to `defaultQuest` if left blank). **Phase 3b code complete** (LokrLab 0.12.148): Play workspace is a real scene-transition launch (`AdventurePlayLauncher`, routed through `CharacterLabScene.CloseTo`, not an embed); two additive Harmony postfixes (`MapQuestAssignerPerNodeList`'s constructor, `AdventureManager.Init`) inject every Lab-authored adventure into vanilla's own loading pipeline so it's actually selectable and playable. **Phase 4 code complete** (LokrLab 0.12.149): dedicated save slot 99 + in-shell embedded Play; 325/325 xUnit tests; not yet confirmed in-game. **Phase 5 raised same day**: the user confirmed the goal is now a full from-scratch map editor (Encounter Creator's board, one layer up the stack) that replaces reused-`mapPrefab` rather than sitting alongside it; Phase 1d's research (background/nodes/pathing high, road curves the one new-UI item) is now the direction, no schema/UI designed yet. |
| [issue-resolution-in-game-tests.md](started/issue-resolution-in-game-tests.md) | In-game test checklist for the 2026-08-15 unresolved-issue campaign |
| [custom-languages.md](started/custom-languages.md) | Register a language the base game doesn't ship (`LanguageCode` is a closed 16-value enum) via `CharacterAPI.RegisterLanguage`/`Mods/*/Languages/*.json`; Ukrainian is the test language. Engine-only scope: this repo ships the platform, translators ship their own `Mods/` folder. Phases 1–6 code complete (LokrCharacterLoader 1.1.28, LokrLab 0.12.209), not yet confirmed in-game |
| [atlas-creator.md](started/atlas-creator.md) | New Atlas Lab project type: atlas owns node placement (position + sprite + `AdventureId`), Owner atlases (real identity, own background/bounds) vs Extension atlases (contribute nodes onto vanilla or another Owner atlas, including onto the real vanilla atlas), collision rules for cross-mod merges, a Setup board, and live custom-atlas switching. Also adds adventure-to-adventure unlock progression without inventing achievement ids. Phases 1–4 code complete (2–4 confirmed in-game); Phase 5 (atlas music) raised 2026-08-24, not started |
| [lab-ui-localization.md](started/lab-ui-localization.md) | Localizes the Lab's own editor chrome (menus, dialogs) via a purely file-based `Mods/*/LabLocalization/lab_ui_<suffix>.txt` convention — distinct from `custom-languages.md`'s player-facing content localization. `LokrLabApi.RegisterMenu` gained a `displayName` separate from its identity `name`. First bounded set of strings (shell menus, About, the new Settings dialog) code complete; not yet confirmed in-game. |
| [lab-ui-settings.md](started/lab-ui-settings.md) | New Lab Settings dialog (Settings menu): font-size preset (`UiTheme.GlobalFontScale`, live-rescales already-open widgets via a Text-tree sweep) and a Lab UI language override, both BepInEx-`ConfigFile`-persisted. Shares its panel with `lab-ui-localization.md`'s language picker. Code complete; not yet confirmed in-game. |

---

## Not started

| Doc | Contents |
|-----|----------|
| [extensions.md](not-started/extensions.md) | Custom scripting (Lua card shipped; Encounter Creator Phase 27 cinematics v1 code complete, not yet confirmed in-game; full survey in `custom-scripting-survey.md`), Custom Adventures (**started**, see `adventure-creator.md`) |
| [encounter-fidelity-gaps.md](not-started/encounter-fidelity-gaps.md) | Inventory of vanilla combat-room mechanics the Encounter Lab can't reconstruct yet (cinematic Lua, wall definitions, quest-variant spawns, …), ranked by how much they break a locked campaign override — each item now maps to a Phase 18–25 on `encounter-creator.md` |
| [custom-scripting-survey.md](not-started/custom-scripting-survey.md) | Inventory of all 12 Lua scripting surfaces in the base game (fight/map cinematics, quests, loot, results, map modifiers, items, dialogs, dice challenges, abilities, encounters) and the shared `CharacterAPI.ResolvingScript` override-only infrastructure gap |
| [shared-encounter-runtime-api.md](not-started/shared-encounter-runtime-api.md) | Inventory of Sandbox / Adventure Play / real-vanilla-campaign encounter-loading code, raised after Adventure Creator Phase 7b's eleven-fix chain turned out to be almost entirely "a Sandbox-only gate missing Adventure Play" repeated — catalogs what's already shared, what's correctly context-specific; 5-phase plan, Phases 1–3 done (1 confirmed in-game — "The tile sprite fix worked."; 2, LokrLab 0.12.186, not yet confirmed — `EncounterEnvironment.Apply` consolidating the board/tiles/props call three sites shared independently; 3 is a doc-only cross-reference pass), Phase 4 attempted then reverted same day (LokrLab 0.12.187 → 0.12.188), revert confirmed in-game 2026-08-21 — deferring Lab-authored-quest hero/enemy spawn to `Stage.StartFight` confirmed a second, independent reason early spawn is required (an `InitiativeBar` portrait-timing NRE, distinct from the already-known cinematic-timing one), Phase 5 pointing at `encounter-creator.md` Phase 27's cinematics as the real long-term unifier. The vanilla-room-name-claim regression this whole chain put at risk is confirmed still working in-game. |
| [shared-content-runtime.md](not-started/shared-content-runtime.md) | Research only (raised 2026-08-24): whether Lab and vanilla encounters, adventures, and atlases can share one runtime so a feature is implemented once — including patching vanilla to grow a hook. Sibling of the encounter-load inventory above; prompted by comment balloons working in campaign but not Lab embed. |

---

## Hub docs (this level)

| Doc | Contents |
|-----|----------|
| [vision-and-extensibility.md](vision-and-extensibility.md) | Vision, guiding principles, extensibility model |
| [phasing.md](phasing.md) | Suggested build order and what's complete |
| [open-questions.md](open-questions.md) | Active risks and deferred work |

---

## Related docs (not roadmaps)

- [capabilities-and-gaps.md](../capabilities-and-gaps.md) — what works today vs gaps
- [mods-folder-structure.md](../mods-folder-structure.md) — on-disk layout
- [ARCHITECTURE.md](../ARCHITECTURE.md) — plugin architecture
- [base-game-documentation-checklist.md](../base-game-documentation-checklist.md) — curated spine for Base Game Reference HTML
