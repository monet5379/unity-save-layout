# Save Layout

**English** | [한국어](README.ko.md)

A Unity profile save layout: **one Main file per slot**, shared **Meta**, and per-slot failure isolation as plain JSON under `Application.persistentDataPath`.

**Includes**

- **Runtime** — Meta + Profile0..2 save/load, cooldown·pending, AtomicWrite, slot backup on corrupt/empty files, `ClearProfileSlot` (intentional delete — no failure-backup path)
- **Editor** — window and menus that only call the Runtime API
- **Demo** (optional) — host boot, Title → slot-select uGUI, F1 scenario inject (playground, not a shipping save schema)

Copy only **`Assets/SaveLayout`** into a game. `Assets/Demo` is reference-only.

## Install

Copy `unity-save-layout/Assets/SaveLayout` into your project `Assets/` (keep Runtime/Editor asmdefs if present).

This repo’s Unity project keeps `Assets/SaveLayout` and playground `Assets/Demo`. **Demo is not part of the install.**

Serialization uses **Newtonsoft.Json**.

## Invariants

- **One Main per slot** — `{Product}_Profile{N}`. This package has no canonical `runs/` / `run_N`. Run vs permanent progress is the **game’s** job via Profile JSON fields or owned companion files.
- **Shared Meta** — `{Product}_Meta` holds `SelectedProfileIndex` (and Meta sequence). If the last slot must travel with the save set, do not keep it in `PlayerPrefs` alone.
- **Disk truth is the profile files** — the runtime hub is Meta + Profile assembly.
- **Save writes the selected slot** — that call does not rewrite other slot Mains.
- **Slot isolation** — corrupt/empty Profile N → backup N (local) then null. Other Mains stay.
- **Pending needs a tick** — `Save` may only set pending. Call `ProcessPendingSave` from the host update.
- **Save JSON ≠ balance JSON** — not a table/Facade pipeline.
- **Backup / temp are local** — do not register `Backup/` or write-time temps as cloud truth.

## Out of scope

- Gameplay, combat, or stages
- **Separate run files** (`runs/`, delete-run-only API)
- Legacy / other-format save **migration**
- Auto-save-only slots (lanes) — extend with a separate index in the game if needed
- Excel/sheet → Json·SO **fixed-definition Facade** (separate OSS)
- Profile Rot, AES, Steam Cloud merge·conflict UI (layout is cloud-friendly; sync belongs to the title)
- Settings — `PlayerPrefs` or a game-owned settings file
- Payload (title schema) **field migration** — owned by the game

## Layout

Default (Dev builds insert `_Dev` before `.json`):

```text
{persistentDataPath}/
  {Product}_Meta[_Dev].json
  {Product}_Profile0[_Dev].json
  {Product}_Profile1[_Dev].json
  {Product}_Profile2[_Dev].json
  Backup/                    # local recovery only
    {timestamp}_Profile{N}...
```

| Axis | Choice |
|----|------|
| Disk | Meta + Profile0..2 — **one Main per slot** |
| Save | cooldown + pending → selected Profile Main → Meta |
| Load | Meta + Profile0..2 → assemble hub (default hub if missing) |
| Fail | timestamp backup for that profile only, then null |
| Observe | Title UI / F1 / editor: slot select, diagnostics, scenario inject |

```text
Save:   Selected Profile → Profile Main → Meta
Load:   Meta + Profile0..2 → Assemble hub
        (no layout files → default hub)
Fail:   bad Profile N → backup N → slot N = null
```

## Failure scenarios

Reproduce first (Demo F1 / Dev tools):

1. **Empty profile / corrupt JSON** — that slot only becomes null; others stay
2. **Meta only** — fix selected index, then boot with empty/partial profiles
3. **Nothing on disk** — create default hub

Keep one backup policy for empty Profile and corrupt JSON (recommended: timestamp backup then null for both).

## Demo (optional)

Playground only — not a full title `GameData` / profile schema. Lives under `Assets/Demo`, not inside `Assets/SaveLayout`.

**Play Mode**

1. Enter Play — `DemoHost` boots (`LoadWithRecovery`), Title uGUI is created at runtime
2. **Title** — start game / quit (keyboard, pad, mouse)
3. **Profile select** — three slot cards (empty = new game, occupied = stub summary); confirm delete then `ClearProfileSlot`
4. **Entered stub** — shows selected slot index; return to title (no gameplay scene load)
5. **F1** — save/load, inject scenarios 1–3, slot diagnostics (side panel; F1 toggles)
6. Editor: **Tools → Save Layout** — open/delete Meta·Profile paths (Release vs Dev)

Title scripts: `Assets/Demo/Title/` (`TitleFlow`, views, `TitleUiBuilder`). Slot payload stub: `DemoProfileStub` (`displayName`, `playCount`). UI copy: `SaveLayoutStrings` `title.*` (en/ko).

## Related

- [Save Layout (site)](https://monet5379.github.io/projects/save-layout/) — portfolio case study (Korean)
- [Why this exists](docs/motivation.md) (Korean)

## License

[MIT](LICENSE)

English prose may be AI-assisted. If wording conflicts, prefer the [Korean README](README.ko.md) or the code.
