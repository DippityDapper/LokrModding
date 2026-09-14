# Atlas File → Save does not write placed nodes

Area: `LabSaveUx` / `AtlasSession` (LokrLab).
Status: resolved

As of 2026-08-23 (LokrLab 0.12.221): the user created a new Atlas
project, placed a node on the Setup board, saved the project, and
reopened it. The node was gone. On-disk `atlas.json` still had
`"nodes": []` -- the empty payload `AtlasProjectType.CreateNew` wrote
at create time.

**Root cause**: `LabSaveUx.TrySaveCurrent` (File → Save / Ctrl+S / the
unsaved-changes prompt) has a per-session-type write branch for
Character, Ability, Encounter, and Adventure, then falls through to
`ClearDirty()` + `return true` for everything else. Atlas was never
added to that switch when the project type landed, so Save cleared the
dirty `*` without calling `AtlasSession.TrySave`. Reopen then
`LoadOrEmpty`'d the still-empty create-time file. Placement itself was
fine -- `AtlasMapRules.AddNode` mutated the in-memory
`AtlasFileModel.Nodes` list, and `AtlasSession.TrySave` already
serializes it; the router just never called it.

**Fix applied** (LokrLab 0.12.222): `TrySaveCurrent` now has an
`AtlasSession` branch mirroring Adventure's, calling
`AtlasSession.TrySave` before clearing dirty.

Resolved: 2026-08-25

Resolution: Confirmed in-game. File → Save writes Atlas nodes;
reopening the project keeps them.

See [atlas-creator.md](../../roadmaps/started/atlas-creator.md) Phase 3.
