# Aliases editor still writes through immediately, unlike Properties now

Area: LokrLab Shared (`LabAliasesInspector`)
Status: resolved

As of 2026-08-17: Character Properties field edits were changed to mark
the session dirty (`LabSaveUx.MarkDirty`) instead of writing
`character.json` to disk on every change — see
[`CharacterProfileService.MarkDirtyAndRefresh`](../../../LokrLab/Character/Editor/General/CharacterProfileService.cs)
and [`lab-save-ux.md`](../../roadmaps/completed/lab-save-ux.md).
`LabAliasesInspector` (`LokrLab/Shared/LabAliasesInspector.cs`) had
the same pre-save-system write-through pattern for `aliases.json`.

Every field-change callback wrote immediately via `LabAliases.Save(folder, map)`:
- Add alias, id field `OnEndEdit`, row delete, key rename

Reached from Character / Ability / Encounter inspectors via the shared
`LabAliasesInspector.Draw`.

Resolved: 2026-08-25

Resolution: LokrLab 0.12.254. `LabAliasesDraft` holds a pending map
per folder after the first edit. File → Save / Ctrl+S flush;
Discard restores the last saved file. Confirmed in-game same day.
