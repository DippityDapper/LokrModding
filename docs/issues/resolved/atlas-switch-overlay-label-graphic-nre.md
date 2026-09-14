# Atlas switch overlay NRE: Image and Text on the same GameObject

Area: `AtlasSwitchOverlay` (LokrLab).
Status: resolved

As of 2026-08-23 (LokrLab 0.12.222): first in-game pass of the vanilla
atlas Extension plus a Lab-authored Owner atlas confirmed polaroid
placement and positions against the Lab board. `LogOutput.log` then
showed the same NRE on both atlas-scene loads:

```
Can't add 'Text' to Label because a 'Image' is already added to the game object!
A GameObject can only contain one 'Graphic' component.
NullReferenceException: Object reference not set to an instance of an object
  AtlasSwitchOverlay.BuildLabel
  AtlasSwitchOverlay.Build
  AtlasPolaroidInjector.OnSceneLoaded
```

**Root cause**: `BuildLabel` constructed one GameObject with both
`typeof(Image)` and `typeof(Text)`. UGUI allows only one `Graphic` per
object, so Unity refused the `Text`, `GetComponent<Text>()` returned
null, and the next line (`text.font = ...`) threw. `Build` had already
created the canvas and the left `<` arrow, then aborted before the
label, the right `>` arrow, and `RefreshLabel`. Population
(`AtlasRuntime.OnAtlasSceneLoaded`) runs before `Build`, which is why
polaroids and gameplay were unaffected.

**Fix applied** (LokrLab 0.12.223): `BuildLabel` now matches
`BuildArrowButton` (and `ModMenuOverlay`): `Image` on the parent,
`Text` on a child stretched to fill.

See [atlas-creator.md](../../roadmaps/started/atlas-creator.md) Phase 4.
The boot-time SRDebugger `NullReferenceException` in the same log is a
known pre-existing vanilla issue, not this one
([`srdebugger-mapcheats-lost-after-boot-crash.md`](srdebugger-mapcheats-lost-after-boot-crash.md)).

Resolved: 2026-08-23

Resolution: confirmed in-game. User reopened the atlas after the
0.12.223 deploy and reported the error is gone.
