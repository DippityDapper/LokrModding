# Campaign Lab encounter music keeps playing on the atlas after forfeit

Area: `EncounterMusic` / `EncounterMusicFightEndPatch` (LokrLab)
Status: resolved

As of 2026-08-24: start a Lab encounter that uses custom music from a
real save, then forfeit the adventure from inside the fight. The
encounter cue keeps playing on the atlas and into the next adventure.
Only entering another encounter replaces the track.

`EncounterMusicFightEndPatch` called `Reset` only when
`Stage.CheckFightEnd` returned true. Forfeit never takes that path, so
watches stayed armed; atlas `StartPlaylist` then hit
`OnVanillaPlaylistStarted` and re-applied the fight cue.

Resolved: 2026-08-25

Resolution: LokrLab 0.12.249. Forfeit (`UIOptions.OnPressForfeit`) and
atlas scene load reset music / cinematic / exploration; atlas
`OnVanillaPlaylistStarted` stops leftover Lab WAV without
`StopPlaylist`. Confirmed in-game 2026-08-25.
