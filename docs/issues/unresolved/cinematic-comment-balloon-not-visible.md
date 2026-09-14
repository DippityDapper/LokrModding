# Cinematic `comment` step never shows a visible speech balloon

Area: `EncounterCinematic.CompileComment`, `CommentViewManager.ShowComment`
(vanilla), `DialogBalloonComponentCameraPatch`
Status: unresolved, paused -- everything else in Phase 27 cinematics
(triggers, relative move, curtain, camera pan/zoom block, camera follow,
ability-bar restore, `startFight` gating) is confirmed working in-game;
the user is deferring this one issue and returning to it later.

## 2026-08-24: works in real campaign, still missing in Lab embed

The user confirmed comment balloons **do appear in real gameplay**
(polaroid-started campaign fight) and **do not** in Sandbox or
Adventure Play. That matches the earlier Lab-embed camera / hole
hypotheses and rules out "Lab never tags a speaker" as the whole
story — the same compile path is visible once the fight is a real
fullscreen campaign room.

Broader research (one runtime for Lab and vanilla encounters,
adventures, and atlases) is
[shared-content-runtime.md](../../roadmaps/not-started/shared-content-runtime.md),
not this balloon bug. The encounter-only inventory already started
as
[shared-encounter-runtime-api.md](../../roadmaps/not-started/shared-encounter-runtime-api.md).

As of 2026-08-21: across every in-game **Lab-embed** test run (including with an
imported base-game character in place of a custom rig, which rules out a
custom-rig data gap), the user has never seen a comment balloon appear
during either the `OnStart` or trigger-fired test cinematic, despite both
`comment` steps in `test_ageb8x/encounter.json` having an authored
`actor` (`hero:1`) and `text`.

## What's confirmed working

- `EncounterCinematicActors.Resolve("hero:1")` resolves to a live `Unit`
  (confirmed via `[CinematicDebug]` logs elsewhere in the same runs).
- `CinematicHelper.AddCinematicIds` tags the resolved unit's `GameObject`
  before `ShowComment` is compiled, so `CommentViewManager` has an actor
  to anchor to.
- `LogCommentContainerState()` shows `CommentViewManager.commentContainer`
  fully active, with no inactive ancestor -- ruling out the same
  "inactive-ancestor swallows Lab-embedded UI" pattern that explained the
  ability-bar bug.
- `CommentViewManagerDebugPatch`'s postfix on `ShowComment` confirms a
  live balloon instance actually gets instantiated
  (`DialogCommentBaloonComicNew(Clone)(Clone)`), is `activeSelf=true` /
  `activeInHierarchy=true`, has `CanvasGroup` alpha `1`, and sits at a
  plausible world position. By these numbers alone it should render.

## Two candidates found in the 2026-08-21 sixth pass (not yet confirmed fixed)

1. **Possibly-stale `worldCamera` on the balloon's own nested `Canvas`.**
   The balloon prefab has its own `Canvas` independent of the container's
   canvas (`sortingOrder=2`, `renderMode=ScreenSpaceCamera`). The dumped
   `worldCamera` only matched *by name* ("WorldCamera") -- not confirmed
   identity against the camera actually driving the visible embed hole.
   This is the same class of bug `EmbeddedSceneCameraBasePatch` already
   works around for `Camera.main`: a Lab-embedded fight scene can hold
   more than one GameObject with that name, and whichever one a
   component's serialized/cached reference points at may not be the one
   actually rendering to the screen. `CommentViewManagerDebugPatch` now
   compares instance ids against `EncounterCamera.ResolveHoleCamera()`
   (the camera drag/zoom/follow already use) and force-reassigns
   `canvas.worldCamera` onto it whenever they differ, logging the
   identity check either way.
2. **The `comment` step likely does not block the compiled sequence for
   its authored `seconds`.** `cinematic_1`'s measured total runtime
   (~2.4s, via the `isCinematicRunning` watchdog) is too short for a
   sequence of [`comment` (`seconds: 2`, blocking) -> `parallel`(camera +
   move + face + animate) -> `wait: 0.5`] to add up, if `comment` truly
   held up the sequence for its full 2 seconds first. This suggests
   `CinematicHelper.ShowComment`'s `CinematicItem` reports done
   near-instantly and only the *balloon's own* destroy-after-`time`
   coroutine actually waits out `seconds` -- meaning the balloon's
   lifetime overlaps with the hero moving, animating, and the camera
   panning to follow it, any of which could draw the player's eye away
   from a small, screen-centered balloon before they register it. Added
   `Time.realtimeSinceStartup` to both the `comment` step's `idProvider`
   log and the `move` step's actor-resolve log so the next capture
   directly measures the real gap between them. Also bumped the test
   encounter's two `comment` steps from `seconds: 2` to `seconds: 5`
   (test-data change only) to remove "too quick to notice" as a variable
   for the next pass.

## Seventh in-game pass (2026-08-21, LokrLab 0.12.201 log) -- both original candidates ruled out

The `0.12.201` log directly answered both open questions from the sixth
pass, across four separate comment triggers in two sessions:

1. **Camera identity: never mismatched.** Every single
   `ShowComment postfix` dump showed the balloon's own nested canvas
   `worldCamera` id exactly equal to `EncounterCamera.ResolveHoleCamera()`'s
   id (`304546` in the first session, `310870` in the second, consistently
   on both sides of the comparison). The force-reassign code path never
   even fired. This rules out a stale/duplicate-camera reference as the
   cause -- the balloon was always rendering through the correct hole
   camera.
2. **`comment` confirmed non-blocking, definitively.** The new
   `t=` timestamps showed the `move` step's actor-resolve firing **0.01s**
   after the `comment` step's `idProvider` returned, every time (e.g.
   `t=18.43` then `t=18.44`), regardless of the comment's now-5-second
   authored duration. `CinematicHelper.ShowComment`'s `CinematicItem`
   reports done essentially instantly; only the balloon's own internal
   destroy-after-`time` coroutine actually waits. Confirmed, not just
   theorized.

So the balloon is confirmed: correctly parented, correctly active,
correct camera, and (per its own internal timer) should now persist on
screen for a full 5 seconds independent of how fast the rest of the
cinematic proceeds -- and the user still never saw it. That rules out
both leading theories and narrows things to either (a) something later
in the sequence (the `hud`/`bars`/`curtain` restore steps, or vanilla's
own fight-start UI) deactivating the balloon or an ancestor early despite
its own timer, or (b) the balloon's Unity **layer** being excluded from
the resolved hole camera's `cullingMask` -- i.e. it renders fine by every
canvas/camera check performed so far, but that specific camera's culling
settings simply never draw that layer, the same way a 3D object on an
excluded layer would be invisible despite an otherwise-correct camera
assignment. This would also fit the user's original "showing under the
embedded window" instinct if the layer instead renders to whatever the
*normal fullscreen* UI camera would show, not the cropped embed hole.

Added for the next pass (LokrLab 0.12.202, diagnostic-only):
- Logs the resolved hole camera's `cullingMask` (binary), `rect`, and
  clip planes, plus the live balloon's own Unity `layer` (name and
  index) and whether that layer is excluded from the camera's
  `cullingMask` -- a direct, conclusive test of candidate (b).
- A coroutine that re-checks the balloon's `activeSelf`/
  `activeInHierarchy` at +1s and +3s after creation, to catch candidate
  (a) (an early deactivation the balloon's own 5-second internal timer
  wouldn't otherwise reveal).

## Eighth in-game pass (2026-08-22, LokrLab 0.12.202 log) -- both remaining candidates ruled out too

Both new checks from the seventh pass came back clean across four more
triggers (one session with a custom rig, one with an imported base-game
character):

- `cullingMask` was all-1s (`11111111111111111111111111111111`) on the
  resolved hole camera every time -- the balloon's Unity layer
  (`21`/`UITooltips`) was never excluded. Layer culling ruled out.
- The `+1s`/`+3s` watch coroutine showed `activeSelf`/`activeInHierarchy`
  staying `true` the entire time in every "normal" single-balloon case.
  (One capture incidentally caught a genuinely-broken *second*,
  short-lived instance with an exploded `anchoredPos` of
  `(86647.9, 47671.7)` that got destroyed within 1s -- likely a vanilla
  layout hiccup from two balloons coexisting when a trigger fires before
  the previous balloon's lifetime ends, not the primary bug since the
  single-balloon case shows it too.) Early deactivation ruled out.

So every property checkable from the balloon's own Canvas/CanvasGroup/
RectTransform was clean, every time, across both a custom rig and an
imported base-game character. That pointed at a component the earlier
checks never looked at.

## Root cause found: `DialogBalloonComponent.tracking` was always null

Read the vanilla `DialogBalloonComponent`/`DialogViewConfigComponent`/
`CommentViewManager` docs directly rather than adding more log points.
Confirmed:

- `DialogBalloonComponent.tracking` (a `DialogViewConfig`): **"Null means
  Hide (`LateUpdate` returns)."** -- if null, the balloon's own per-frame
  update (which positions it above the speaker and would log "Attach
  point name: Head not found" on a rig without that socket) never runs
  at all.
- `CommentViewManager.ShowComment` gets that tracking via an **unchecked**
  `CinematicIdsManagerComponent.Find(cinematicId).GetComponent<DialogViewConfig>()`
  -- no null check, no exception either way (`GetComponent` just returns
  null for a missing component).
- `DialogViewConfigComponent` (the only vanilla `DialogViewConfig`
  implementation) is **not** part of every unit's standard view --
  its own docs say to "put this on a unit/prop with cinematic ids...
  so in-game balloons land correctly," i.e. it is hand-authored per
  speaker in the Unity scene/prefab data for whichever units vanilla
  campaigns actually have talk.

Our own tagging (`CinematicHelper.AddCinematicIds`) only adds the id tag
(`CinematicIdsComponent`), never a `DialogViewConfigComponent` -- so
every Lab-spawned unit we ever tagged had `tracking == null`, matching
every single symptom observed with no exception anywhere: active,
alpha 1, correct camera, correct (non-excluded) layer, never
deactivated early, permanently sitting at the canvas's default (0,0)
anchored position (dead screen-center) rather than being moved above
the unit -- and no "Attach point name: Head not found" warning either,
since that lookup lives inside the same `LateUpdate` that the null
check short-circuits before ever reaching it.

**Fix (LokrLab 0.12.203, not yet confirmed in-game):**
`EncounterCinematic.CompileComment`'s tagging step now also adds a
`DialogViewConfigComponent` to the same GameObject when missing, with
`attachName = "Head"` (the socket every vanilla rig frame carries per
`CombatPlaybackRequirements`/`AnimationDataModel` docs) and a default
white `commentColor`. `DialogViewConfigComponent.Awake()` auto-fills its
`attachPointContainer` from `GetComponentInChildren<AttachPointContainer>()`
when left null, and `AddComponent` on an already-active GameObject runs
`Awake()` immediately, so this should be enough for `ShowComment` to get
a non-null, correctly-anchored tracking target on the very same call
that adds it.

## Ninth in-game pass (2026-08-22, LokrLab 0.12.203 log) -- the tracking fix worked, balloon still not visible

Confirmed the `DialogViewConfigComponent` fix actually took effect:
`tracking=DialogViewConfigComponent`, `initialized=True`,
`baloonImage.sprite=Asst_SpeechBalloonHeroes01`,
`color=RGBA(1.000, 1.000, 1.000, 1.000)`, `enabled=True`,
`baloonPoiner.activeSelf=True`, non-empty `text`. Every single property
of the balloon and its content is now confirmed correct, across a custom
rig and an imported base-game character both. No "Attach point name:
Head not found" warning either (the rig's "Head" socket resolved fine).
And the user still saw nothing at all.

At this point every property checkable from the outside (Canvas,
CanvasGroup, RectTransform, Image, TMP text, tracking, sprite, camera
identity for the Canvas's own `worldCamera`) had been confirmed correct
at least once, with the invisibility persisting regardless. The user
asked directly: "How does the base game do these? Are we doing the same
thing as the base game?" -- the right question, since guessing further
Lab-side causes had run out of untested surface area. Read the actual
decompiled vanilla source
(`CommentViewManager.cs`/`DialogBalloonComponent.cs`, not just their doc
summaries) instead of continuing to add log points to our own code.

## Root cause found (second bug, this one in vanilla itself): a private `Camera.main` cache in `DialogBalloonComponent.Awake`

```csharp
private void Awake()
{
    this.mainCamera = Camera.main;
}

private void LateUpdate()
{
    if (this.tracking == null) return;
    Vector3 worldPoint = this.tracking.DialogRootPosition + this.offset + this.offsetFromRoot;
    base.transform.position = RectTransformUtility.WorldToScreenPoint(this.mainCamera, worldPoint);
}
```

`DialogBalloonComponent` caches `Camera.main` **once**, at `Awake()`
(which fires immediately when `CommentViewManager.ShowComment`
instantiates a new balloon clone), and its `LateUpdate` uses only that
cached camera -- every frame -- to convert the speaker's world position
into a screen point and assign it directly to `transform.position`. This
is a **completely separate camera reference** from the balloon's own
`Canvas.worldCamera` (which every earlier check confirmed correctly
matches `EncounterCamera.ResolveHoleCamera()`).

`Camera.main` is a scene-wide "find the GameObject tagged `MainCamera`"
lookup -- the exact same class of duplicate-camera bug
`EmbeddedSceneCameraBasePatch` already works around elsewhere in this
codebase for other systems' own `Camera.main` calls. If a Lab-embedded
fight's additively-loaded scene has more than one GameObject tagged
`MainCamera`, this cache can silently resolve to the wrong one -- and
every frame after, the balloon's screen position gets computed from
that wrong camera's projection, landing it somewhere the visible embed
hole never shows, while every other property (active, alpha, sprite,
tracking, canvas render camera) stays completely correct. This explains
every symptom observed across all nine passes with no exception ever
logged.

**Fix (LokrLab 0.12.204, not yet confirmed in-game):** added
`DialogBalloonComponentCameraPatch`, a Harmony postfix on
`DialogBalloonComponent.Awake` (private, hence `AccessTools.Field` via
reflection for the private `mainCamera` field) that force-reassigns it
onto `EncounterCamera.ResolveHoleCamera()` whenever a Lab-embedded fight
is active, logging the before/after camera identity either way. Also
extended the existing `+1s`/`+3s` watch coroutine to log
`transform.position` (not just active state) so the next capture
directly shows whether the balloon's position is now landing inside the
visible hole viewport.

## Tenth pass (2026-08-22) -- the `Camera.main` fix did not resolve it either; paused

Tested `DialogBalloonComponentCameraPatch` (0.12.204) in-game across two
more runs (a modded and an imported base-game character). The user
still never saw a comment balloon. Every property checkable from the
outside -- Canvas, CanvasGroup, RectTransform, Image, TMP text,
`tracking`, sprite, both the Canvas's own `worldCamera` and
`DialogBalloonComponent`'s private `mainCamera` cache -- has now been
confirmed correct or force-corrected at least once, with the
invisibility persisting regardless. The user asked to stop
investigating this for now: remove the diagnostic `[CinematicDebug]`
logging that was added across `EncounterCinematic.cs` and the
cinematic-adjacent patches for this and the other Phase 27 bugs (all of
which are now confirmed fixed), delete the pure-diagnostic
`CommentViewManagerDebugPatch`, and revert the test encounter's
`comment` steps from `seconds: 5` back to their original `seconds: 2`.

`DialogViewConfigComponent` tagging (`EncounterCinematic.CompileComment`)
and the `DialogBalloonComponentCameraPatch` `mainCamera` reassignment are
both kept as real, low-risk, confirmed-harmless fixes for genuine bugs
found along the way -- just with their logging stripped -- since neither
one is wrong, they're just not sufficient on their own to explain full
invisibility. The next session picking this back up should treat those
two as already applied and look for a further cause beyond everything
ruled out above (all nine passes' worth of candidates), most likely by
re-adding targeted logging only for whatever the next hypothesis is,
rather than re-testing what's already been ruled out.

## What's needed to confirm

1. Run both test cinematics in **Sandbox and Adventure Play** and
   visually confirm a comment balloon appears, positioned near the
   speaking unit. Real campaign already shows balloons (2026-08-24).

Do not mark resolved until the user visually confirms seeing a comment
balloon during a Lab-embed `OnStart` or trigger-fired cinematic.
