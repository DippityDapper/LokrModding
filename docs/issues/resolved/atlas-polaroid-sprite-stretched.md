# Atlas polaroid map sprite is stretched in real gameplay

Area: `AtlasRuntimePopulator.ApplyBoundMapSprite` (LokrLab)
Status: resolved

As of 2026-08-24: a Lab atlas node's authored PNG looks correct in
Atlas Setup (`AtlasMapBoard` sets `Image.preserveAspect = true`) but
is stretched to the Forest polaroid's frame on the real atlas
screen. Aspect ratio is lost.

Resolved: 2026-08-25

Resolution: LokrLab 0.12.249. `ApplyBoundMapSprite` sets
`preserveAspect = true` on every photo `Image` after assigning the
sprite. Lock / in-run / gold-arrow overlays are still skipped
(`IsKeptHudImage`). Confirmed in-game 2026-08-25.
