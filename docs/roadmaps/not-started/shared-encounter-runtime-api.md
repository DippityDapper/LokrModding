# Shared Encounter Runtime API

**Status:** Research complete. Phases 1–3 done (1 confirmed in-game, 2 not yet, 3 is doc-only); Phase 4 attempted and reverted after a confirmed in-game regression, revert itself confirmed in-game 2026-08-21; Phase 5 not started.
**Raised:** 2026-08-19, at the user's explicit request, after Adventure
Creator Phase 7b's fix chain (`adventure-creator.md`, eleven same-day
fixes) turned out to be almost entirely one repeating shape: a Sandbox
patch already did the right thing, gated on a Sandbox-only flag that
never covered Adventure Play. The user asked: research the full
picture across Sandbox, Adventure Play, and real vanilla combat, and
find everything that *should* be one shared API before it causes a
twelfth.
**Last updated:** 2026-08-21 — the 0.12.188 revert confirmed in-game.
User: "The fight works now." Entering the test Adventure quest's combat
node no longer produces the infinite loading screen. Issue moved to
`docs/issues/resolved/adventure-quest-deferred-spawn-initiativebar-highlight-nre.md`.
2026-08-19 — Phase 4 attempted (LokrLab 0.12.187),
then reverted same day (LokrLab 0.12.188) after a confirmed in-game
regression: infinite loading screen entering the test Adventure quest's
combat node, `Stage.Update` NRE-ing every frame in `LogOutput.log`.
Root cause traced to the log's own line ordering plus the decompiled
source, not guessed: deferring `EncounterCampaignSubstitution.PlaceHeroes`/
`SpawnEnemiesAndDecorations` into the same `Stage.StartFight` prefix
that raises `FightStartedEvent` spawns units in the exact same frame
`InitiativeBar.FightStartedEventHandler` -&gt; `HighlightActiveUnit`
synchronously needs a portrait for the active unit -- confirmed via
`InitiativeBar.cs`: `HighlightActiveUnit` dereferences
`initiativePositions[0].portrait` with no null check, and a
unit spawned that same frame doesn't have one yet. Because
`Events.Raise` has no per-listener try/catch (documented on
`LokrPatch.Patches.FightStartedActiveUnitPatch`, confirmed by reading
its source), that one listener throwing aborted
`FightStartedActiveUnitPatch.StartFightPatch.Prefix` before it could
set `stage.unitController` -- leaving it permanently null and crashing
vanilla's own unpatched `Stage.Update()` every frame after. This is a
second, independent reason early spawn is required, distinct from the
cinematic-timing reason `EncounterCampaignOverridePatch` was already
verified against; Phase 4's verification pass checked the first reason
but not this one. `AdventureQuestEncounterOverridePatch` is back to
spawning immediately inside `InitializeEncounter` (matching
`EncounterCampaignOverridePatch` again), with terrain/props/resync/exploration
still deferred to `Stage.StartFight` (Phase 2's design, unaffected).
See Phase 4 below for the full writeup and what would need to be true
before attempting this again. Phase 1 done (LokrLab 0.12.185) and
confirmed in-game ("The tile sprite fix worked."); Phase 2 done
(LokrLab 0.12.186, not yet confirmed in-game; scope corrected to
exclude `EncounterForeground.Hide`); Phase 3 done (doc-only, no version
bump). Also a doc-comment cleanup pass (`//` comments moved to
`<remarks>` per `docs/code-documentation-standards.md`) and the first
`--sync-descriptions` regen of `docs/api` in this whole session's fix
chain.
**Owner:** LokrLab Encounter / Adventure

This is an inventory, not a build plan — matching
[encounter-fidelity-gaps.md](encounter-fidelity-gaps.md)'s own framing.
Every row is sourced from reading the actual patch/class in this repo
(cited by file), not speculation. It ends with a proposed phased plan;
no code changes are part of this doc.

---

## The three contexts

| Context | How a fight loads | Owns its own board when combatants spawn? |
|---|---|---|
| **Real vanilla campaign** | `LevelRoom`/`AssetBundleManager` loads a real `templates` room untouched. No Lab code runs unless a room is locked (see below). | N/A — vanilla's own `EncounterDefinition.InitializeEncounter`/`CreateUnit` is the only spawn path, always. |
| **Sandbox / Setup** (`EmbeddedFightHost.IsActive`) | `fighttesterempty` loaded via `EmbeddedSceneHost`, a small cropped "hole" camera inside the Lab's own scene. Test-only; a Lab operator drives it (Take Over AI, debug panel). | Yes — `EncounterRoster.Spawn` runs from a priority-600 `Stage.StartFight` prefix, well after `Stage.CreateBoard`. |
| **Adventure Play** (`AdventurePlay.IsActive`) | Two sub-cases (below), also via `EmbeddedSceneHost`, but full-screen and player-driven — a real playthrough, not a test. | Split — see below. |

Adventure Play itself has two sub-cases, both distinct from Sandbox:

1. **Vanilla-room-name-claim** (`EncounterCampaignOverridePatch`) — a
   locked Encounter project overrides a real campaign room by exact
   name (e.g. `combat_woodscrossroads`). Reuses the claimed room's own
   terrain/props unchanged — only combatants/decorations substitute.
   No board resize, ever.
2. **Direct Lab Encounter reference** (`AdventureQuestEncounterOverridePatch`,
   Phase 7b) — a Lab-authored quest names a Lab Encounter project
   directly, hosted on the generic empty `fighttesterempty` template.
   Needs full board/terrain/props/foreground/tilemap application, since
   the host has none of its own.

Both sub-cases share `EncounterCampaignSubstitution` (already
extracted this session) for combatant placement, and both hook
`EncounterDefinition.InitializeEncounter` — vanilla's own hero-onboarding
entry point — which runs **before** `Stage.CreateBoard` exists. That
timing constraint is real, not accidental (see "What can't unify"
below).

---

## How to read this

- **Already shared** — one implementation, called from every context that needs it. No action.
- **Correctly context-specific** — a real behavioral difference (Sandbox is a test harness with an operator; Adventure Play is a real playthrough), not a gap. No action.
- **Fixed this session** — was a Sandbox-only gate silently missing Adventure Play; already widened. Listed for completeness/citation.
- **Gap, not yet reported** — found while researching this doc, not yet confirmed broken in-game, not yet fixed. Candidate for the phased plan or a quick standalone fix.

---

## Already shared (no gap)

- `EncounterEnvironment.Apply` (`LokrLab/Encounter/EncounterEnvironment.cs`, Phase 2, done) — the actual single call site now, wrapping `EncounterEdit.ApplyAuthoredBoard`/`EncounterTiles.ApplyAuthoredTiles`/`EncounterProps.Apply`. Called by both `EncounterRoster.Spawn` (Sandbox) and `ApplyTerrainAfterBoardExistsPatch` (Adventure Play). `EncounterGrowRules`/`EncounterBoardRules` remain pure library classes underneath it, not gated on any embed flag.
- `EncounterCampaignSubstitution` (`LokrLab/Encounter/Patches/`) — `PlaceHeroes`/`SpawnEnemiesAndDecorations`/`ResyncHexGridItems`, shared between the name-claim and direct-reference Adventure Play sub-cases. Extracted from `EncounterCampaignOverridePatch` this session specifically so Phase 7b could reuse it instead of duplicating.
- `EncounterVariantRules.ResolveCombatantIds`/`ResolveDecorationIds`, `EncounterSpawnConfig.Apply`, `EncounterCinematicTags.Apply` — called identically from both `EncounterRoster.Spawn` and `EncounterCampaignSubstitution`.
- `EncounterRoster.BeginExploration` — made reusable this session (`Dictionary<string, Unit> spawnedById` parameter instead of a private field) specifically so `EncounterCampaignSubstitution`'s caller could call it too.

## Correctly context-specific (no gap, do not unify)

- `SandboxFightControls` (Take Over AI, debug panel, gameplay-camera unlock) — a Lab-operator test-harness control surface. Adventure Play is a real playthrough; there is no operator to hand control to.
- `EmbeddedFightCameraPatches`/`EmbeddedFightCameraClampPatch`/etc. (`LokrCharacterLab/Patches/EmbeddedFightCameraPatches.cs`) — replaces vanilla's edge-scroll pan with hole-drag + wheel zoom, because Sandbox's camera lives in a small cropped dock panel. Adventure Play's camera is close to full-screen and uses vanilla's own pan/clamp/zoom unmodified — confirmed working as of the EventSystem-ownership fix (`embeddedscenehost-eventsystem-blocks-adventure-play-clicks.md`).
- `EmbeddedFightHexInputPatch` (`LokrCharacterLab/Patches/`) — replaces vanilla `UnitController.OnFingerTap` with hole-camera-aware hit-testing, again a cropped-viewport-only problem. Adventure Play uses vanilla's own unpatched `OnFingerTap`, which works because its camera is not cropped the same way. **Worth documenting clearly** (not fixing): two structurally different code paths currently produce "click a hex" for the two contexts, which is exactly the kind of divergence that caused this session's whole fix chain — it works today, but nobody should assume it's the same code.
- `SkillsBarTurnMarkerPatch`/`SkillsBarSlotCap*` — workarounds for Sandbox-only scenarios (a turn-marker unit with no `skillPerUnits` entry, an ad-hoc test loadout with more than five skills equipped). Adventure Play uses real, validated hero rosters that can't produce these shapes.
- `EmbeddedFightConfirmButtonPatch`/`EmbeddedFightConfirmCanvasPatch`/`EmbeddedFightConfirmShowPatch` — rebind stale `ConfirmButton`/`TargetInteractionView` references left over from a *previous* Sandbox test fight in the *same* Lab session. Adventure Play's fight scene is fully unloaded/reloaded each time via `EmbeddedSceneHost`, not reused in place — worth a quick in-game sanity check (not a confirmed bug) since both paths do share `EmbeddedSceneHost`.
- `EncounterEditHudPatch` — explicitly gated on `EncounterEdit.IsArmed` (Setup preview only). Adventure Play never arms Setup.

## Fixed this session (Sandbox-only gate widened to cover Adventure Play)

Each already has its own issue file under `docs/issues/resolved/` or
`docs/issues/unresolved/` with the full citation — listed here only for
the pattern, not re-explained:

1. `EncounterForeground.Hide()` — Paralax foreground gate.
2. `EmbeddedSceneHost.FitScene` — EventSystem ownership (a `keepSceneEventSystem` branch, not a flag widen, since the correct behavior for Adventure Play is the *opposite* of Sandbox's).
3. `CinematicCurtainStartFightPatch` (new, shared file — not a widened Sandbox patch, since none existed) — cinematic input-blocking curtain.
4. `EncounterExplorationFightEndPatch` — false instant-win while a pocket is still parked.
5. `EncounterRoster.BeginExploration` / `EmbeddedFightStagePatch.UpdatePatch` — exploration parking + ticking (a widened *reuse*, not a gate widen, since the tick patch is a full `Stage.Update` replacement Adventure Play must not share — see `AdventureExplorationTickPatch`, a separate postfix instead).

## Gaps found researching this doc — closed same day (Phase 1)

1. **`EncounterHexaTileSpritePatch`** (`LokrLab/Encounter/Patches/`) —
   was gated on `EmbeddedFightHost.IsActive && EmbeddedFightHost.EncounterOwnsEmbed`.
   Substitutes a full hex floor sprite when vanilla's neighbor-mask
   lookup misses (`HexaTile.GetTileData` would otherwise show
   `errorSprite`, typically a red X icon) — for Setup, Sandbox Play,
   and Sandbox-loaded Encounter. Adventure Play's own painted terrain
   goes through the identical `EncounterTiles.ApplyAuthoredTiles`
   pipeline but never got this cosmetic correction, so a terrain
   transition that hit a neighbor-mask miss would show the error
   sprite in a real playthrough. Fixed, LokrLab 0.12.185.
2. **`EncounterTileConstrainPatch`** (`LokrLab/Encounter/Patches/`) —
   was gated the same way. Skips `TileTestController.ConstrainMap`'s
   crop (which nulls tilemap cells past its serialized width/height)
   so a grown board's painted tiles survive. Was harmless for Adventure
   Play only because `ConstrainMap` runs once, in `Awake()`, before
   `ApplyTerrainAfterBoardExistsPatch` ever paints anything — a timing
   accident, not a guarantee, that would have silently started eating
   tiles again if that ordering ever changed. Fixed, LokrLab 0.12.185.
3. **`EncounterParalaxPatch`** (`LokrLab/Encounter/Patches/`) — the
   *early*, `Generate()`-postfix foreground hide (avoids a one-frame
   flash) is still Sandbox-only gated; Adventure Play only gets
   `EncounterForeground.Hide()` later, from `ApplyTerrainAfterBoardExistsPatch`.
   Functionally fixed (foreground doesn't stay visible), but Adventure
   Play may show a one-frame flash Sandbox doesn't. Cosmetic, low
   priority.

---

## What can't unify (revised 2026-08-19 — softer than first thought)

Combatant *spawning* itself still has two genuinely different
implementations today, but the reason they can't merge turned out to
be narrower than originally written here:

- **Sandbox** (`EncounterRoster.Spawn` → `SandboxRoster.SpawnAt`): runs
  from a `Stage.StartFight` prefix, after `Stage.CreateBoard` exists.
  Spawns via `stage.board.GetHexItem(...)`, assigning `HexGridItem`
  directly at construction — always correct, never stale.
- **Adventure Play** (`EncounterCampaignSubstitution.PlaceHeroes`/
  `SpawnEnemiesAndDecorations`): the prefix that *suppresses* vanilla's
  own default spawn has to sit on `EncounterDefinition.InitializeEncounter`
  — that part is a real, fixed constraint (it is the only hook vanilla
  gives to intercept default hero placement at all). But
  `InitializeMetaGameUnit` (the real hero-onboarding call, vanilla's
  own API for correctly wiring a party `Unit`'s persisted stats/abilities
  into combat) is an ordinary instance method on the `EncounterDefinition`
  the prefix already holds a reference to — **nothing requires calling
  it from inside that same prefix.** The prefix could return `false` to
  suppress vanilla's own spawn, stash the `heroes`/`definition`
  reference, and defer the actual `InitializeMetaGameUnit` call to
  `Stage.StartFight` — the same moment Sandbox spawns — using real hex
  positions instead of raw world position. That would remove
  `ResyncHexGridItems` and the whole stale-reference bug class it
  exists to work around
  (`adventure-quest-lab-encounter-stale-hexgriditem-after-board-resize.md`)
  entirely, not just patch around it.

**The actual blocker, verified 2026-08-19, is a real one but narrower:**
whatever runs between `InitializeEncounter` and `Stage.StartFight` in
vanilla's own load order might reference a hero by id before it would
exist under deferred spawn. Checked each step directly against the
decompiled source and real shipped room Lua
(`docs/character-reference/_extracted/base-game/resources/filter-Skill/*.txt`):

- `LevelManager.SetupHexasBeingHiddenByProps`/`FadePropsHiddingUnit` —
  confirmed harmless. Purely hex-geometry-based, and the only thing
  that reads the map it builds (`FadePropsHiddingUnit`) is called from
  exactly one place in the whole decompiled source —
  `Stage.UnitEnteredNode`, a per-movement-step event, not a one-time
  fight-start call. A hero's starting hex gets no correction until it
  first moves, *today*, regardless of spawn timing.
- `encounterLogic.init()` — confirmed harmless. Every real room in
  this repo that defines `init` uses it for exactly one thing,
  `cinematicHelper.InstantiateDynamicSoundGroup(...)` (music preload);
  `EncounterHelper.CreateScript()`'s own Lua global list gives room
  scripts no direct "party"/"heroes" handle at all.
- **The room's own `OnStart` cinematic** — real risk, confirmed:
  `combat_woodscrossroads`'s `OnStart` cinematic looks up a specific
  spawned unit by id (the reason `LokrPatch.CinematicOverrideAnimationNullUnitPatch`
  exists at all). A locked vanilla room may have an authored `OnStart`
  that expects a hero to already exist; a Lab-authored quest, today,
  never does (confirmed `cinematic == null` via this session's own
  diagnostic logging on `AdventureQuestEncounterOverridePatch`).

**Conclusion:** deferred hero spawn is safe today specifically for the
**Lab-authored-quest path**, not for the **vanilla-room-name-claim
path** — both currently call the same shared `PlaceHeroes`, so this
would mean the two callers diverge on *when* they call it, not just
*what* they pass. See Phase 4 below for what would make this uniform
instead of a permanent split.

What *can* unify regardless is everything downstream of "a Unit now
exists": unit definition resolution
(`SandboxRoster.ResolveDefinitionAtLevel` + `UnityDefinitionsParser`
fallback is duplicated near-verbatim in both `EncounterRoster.Spawn`
and `EncounterCampaignSubstitution`), `EncounterSpawnConfig.Apply`,
`EncounterCinematicTags.Apply` — already shared — and everything in
"Already shared" above.

---

## Proposed phased plan

Not started. Ordered by risk/value, not by how the gaps were found.

### Phase 1 — Close the two confirmed-real gaps — done, confirmed in-game

Widened `EncounterHexaTileSpritePatch` and `EncounterTileConstrainPatch`
to also fire for Adventure Play, mirroring the exact pattern already
used for `EncounterExplorationFightEndPatch` this session — same
gate-widen shape (`(EmbeddedFightHost.IsActive && EncounterOwnsEmbed)
|| AdventurePlay.IsActive`), lowest risk in this whole doc. LokrLab
0.12.185, 413/413 xUnit. Not filed as a separate issue doc — neither
gap had a user-visible report. Confirmed in-game 2026-08-19 ("The tile
sprite fix worked.").

### Phase 2 — `EncounterEnvironment`: consolidate the post-board setup call — done

Extracted `EncounterEnvironment.Apply(Stage stage, EncounterFileModel
file)` (`LokrLab/Encounter/EncounterEnvironment.cs`) — covering
`ApplyAuthoredBoard`, `ApplyAuthoredTiles`, `EncounterProps.Apply`, in
that order — called from both `EncounterRoster.Spawn` and
`ApplyTerrainAfterBoardExistsPatch`. Pure refactor, no behavior change;
a future addition to this sequence now needs one edit, not one per
caller.

**Scope correction from how this phase was first written:**
`EncounterForeground.Hide` is *not* part of the shared method. Checking
the actual call sites (not just the earlier summary) found Sandbox
never calls it from `EncounterRoster.Spawn` at all — it hides its
foreground earlier, from `EncounterParalaxPatch`'s own postfix on
`Generate()`, specifically to avoid a one-frame flash. Folding it into
`EncounterEnvironment.Apply` would have either double-called it for
Sandbox (harmless but pointless) or moved Sandbox's own hide to this
later point (reintroducing the flash). Left as an explicit call at
each caller's own correct timing instead — Adventure Play still calls
it right after `EncounterEnvironment.Apply` in
`ApplyTerrainAfterBoardExistsPatch`.

Also cleaned up several `//` comments introduced across this session's
own fix chain (in `EncounterCampaignSubstitution`, `EncounterRoster`,
`AdventurePlay`) into proper `<remarks>`, per
`docs/code-documentation-standards.md`'s "no plain `//` comments"
rule — caught while touching these same files for the extraction.
Fixed one stale cross-reference along the way: `EncounterRoster.BeginExploration`'s
own remarks pointed at
`docs/issues/resolved/adventure-quest-lab-encounter-exploration-never-starts.md`;
that issue is still `unresolved/`, not `resolved/`.

LokrLab 0.12.186, 413/413 xUnit, API docs regenerated
(`docs/api/classes.json` gained `EncounterCampaignSubstitution` and
`EncounterEnvironment` entries, both previously undocumented on the
generated site).

### Phase 3 — Document (not code) the input-routing split — done

`EmbeddedFightHexInputPatch` vs. vanilla's own unpatched `OnFingerTap`
was already written up as a permanent, intentional divergence in this
doc's "Correctly context-specific" section. Added the two-way pointer:
`EmbeddedFightHexInputPatch`'s own remarks now note it is
Sandbox/Setup-only by design and cite this doc; `EmbeddedSceneHost.DisableLabEventSystem`'s
remarks (the actual reason Adventure Play's clicks reach vanilla's
unpatched `OnFingerTap` at all -- the EventSystem-ownership split) now
cross-reference `EmbeddedFightHexInputPatch` and this doc too, so
either starting point leads to the other. Pure doc-comment change, no
behavior difference -- no version bump, no redeploy needed.

### Phase 4 — Defer Adventure-quest hero spawn to `Stage.StartFight` (Lab-authored quests only) — attempted, reverted same day, revert confirmed in-game 2026-08-21

Verified 2026-08-19 (see "What can't unify" above) against the
cinematic-timing risk — safe for `AdventureQuestEncounterOverridePatch`
specifically (no authored cinematic), not for `EncounterCampaignOverridePatch`
(the vanilla-room-name-claim path, which keeps a real room's authored
`OnStart` cinematic timing). Implemented as planned (LokrLab 0.12.187):
`InitializeEncounter` prefix stashed `heroes`/`definition`/the
substituted Lab Encounter id instead of spawning; `ApplyTerrainAfterBoardExistsPatch`
(priority raised 600 → 700) called `PlaceHeroes`/`SpawnEnemiesAndDecorations`
itself from the `Stage.StartFight` hook, right after `EncounterEnvironment.Apply`,
then `ResyncHexGridItems`.

**Reverted same day (LokrLab 0.12.188)** after the user reported an
infinite loading screen entering the test Adventure quest's combat
node. `LogOutput.log` showed `Stage.Update` NRE-ing every frame.
Traced (not guessed) via the log's own line ordering plus the
decompiled source: the *real* first exception, several lines earlier
than the repeating block, was
`InitiativeBar.HighlightActiveUnit` → `NewInitiativeHandler.FightStartedHandler`
→ `Events.Raise` → `LokrPatch.Patches.FightStartedActiveUnitPatch.StartFightPatch.Prefix`
→ `Stage.StartFight`. `HighlightActiveUnit` (`InitiativeBar.cs`)
dereferences `initiativePositions[0].portrait` with no null check --
and under Phase 4's timing, a hero/enemy spawned in the very same call
as `Stage.StartFight` doesn't have a ready portrait yet when
`FightStartedEvent` fires synchronously, moments later, in that same
frame. `Events.Raise` has no per-listener try/catch (see
`FightStartedActiveUnitPatch`'s own remarks, confirmed by reading its
source), so that one throw aborted `StartFightPatch.Prefix` before it
reached its own `__instance.unitController = Object.FindObjectOfType<UnitController>();`
line, leaving `stage.unitController` permanently null -- which is what
crashes vanilla's own unpatched `Stage.Update()` forever after
(`this.unitController.IsProcessingLogic` on a null reference).
`EncounterCampaignSpawnPatch`'s `EnsureInitiativePortraitsLater` retry
coroutine does not cover this: it only backfills portraits that were
never added at all, not this one synchronous call inside
`FightStartedEvent` itself, which needs the portrait to already exist
*this* frame.

This is a second, independent reason early spawn (inside
`InitializeEncounter`, at least one full frame before `Stage.StartFight`
can ever run) is required — distinct from, and in addition to, the
cinematic-timing reason already documented for
`EncounterCampaignOverridePatch`. Phase 4's verification pass checked
the first reason but not this one, which is why it looked safe going
in. `AdventureQuestEncounterOverridePatch` is back to the exact
pre-Phase-4 design: `pendingPlacements`/`pendingSpawnedById` restored,
spawn calls back in the `InitializeEncounter` prefix,
`ApplyTerrainAfterBoardExistsPatch` priority back to 600, terrain/props/resync/exploration
still deferred to `Stage.StartFight` (Phase 2, unaffected by this).
413/413 xUnit both before and after the revert.

**Before attempting this again**, the same-frame spawn-before-`FightStartedEvent`
gap would need to actually close -- e.g. giving newly spawned units at
least one real frame (a coroutine yield, or moving the `Stage.StartFight`
call itself to a later frame) before `FightStartedEvent` fires, not
just before board/terrain apply. Not designed here; flagged for
whoever picks this up next.

### Phase 5 — Lab-native cinematics (bridges the divergence directly)

Tracked as its own phase, not here — see
[encounter-creator.md](../started/encounter-creator.md) Phase 27
("Direction update, 2026-08-19") and
[custom-scripting-survey.md](custom-scripting-survey.md)'s "Long-term
direction" section, Third instance. Once Lab-authored content has its
own cinematic concept, "does this fight have an authored opening
sequence" becomes a property of the content, not of which of the three
contexts loaded it — the same rule for a real vanilla room, a
name-claimed room, and a Lab-authored quest alike, instead of Phase 4's
per-path split. Sandbox is the planned first caller of the
snapshot-based player/runtime that phase describes; **trigger fire
during Play/exploration** is a required second caller (added 2026-08-21
— cinematics must also work with Phase 16b's trigger system, so
triggers activate cinematics, using the same fire moment Phase 26 uses
for music, not a second detection path); Adventure Play (quest
cinematics) is the later third caller. All three follow the same
"build the driver once, call it from wherever a live `Stage` exists"
pattern `EncounterCampaignSubstitution` already proved out this
session.

---

## Cross-references

- [adventure-creator.md](../started/adventure-creator.md) Phase 7b — the fix chain that prompted this doc.
- `docs/issues/resolved/` — nine of the eleven confirmed fixes from that chain, each citing the exact Sandbox-only gate that was missing Adventure Play.
- `docs/issues/unresolved/adventure-quest-lab-encounter-exploration-never-starts.md` — the tenth/eleventh, not yet confirmed.
- `docs/issues/resolved/adventure-quest-lab-encounter-stale-hexgriditem-after-board-resize.md` — the bug Phase 4 above would remove outright instead of working around.
- [encounter-creator.md](../started/encounter-creator.md) Phase 27 — the planned Lab-native cinematic system (Phase 5 above); direction updated 2026-08-19 in the same conversation that produced Phase 4's verified findings.
- [custom-scripting-survey.md](custom-scripting-survey.md) — "Long-term direction" section, Third instance — the cinematics port framed against the standing "port vanilla Lua to C# on-touch" rule.
- [encounter-fidelity-gaps.md](encounter-fidelity-gaps.md) — a sibling inventory doc (vanilla-room fidelity, not cross-context API sharing); same "inventory first, phases second" convention. Its own P0 #1 (cinematic/`EncounterLogic` Lua events) is the same gap Phase 27/5 closes.
- [shared-content-runtime.md](shared-content-runtime.md) — wider research (2026-08-24): one runtime for Lab and vanilla encounters, adventures, and atlases, including whether vanilla should grow the hook. This doc stays the encounter-load inventory.
