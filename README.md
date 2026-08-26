# Save Layout

**English** | [한국어](README.ko.md)

A Unity profile save layout: **one Main file per slot**, optional **Side** companion per slot, shared **Meta**, and per-slot failure isolation as plain JSON under `Application.persistentDataPath`.

**Includes**

- **Runtime** — Meta + Profile0..N save/load, per-slot **Side** lane (path, atomic write, invalidate/clear), cooldown·pending for Main, AtomicWrite, slot backup on corrupt/empty files, `ClearProfileSlot` (intentional delete — clears Side too; no failure-backup path)
- **Editor** — window and menus that only call the Runtime API
- **Demo** (optional) — host boot, Title → slot-select uGUI, F1 scenario inject including Side (playground, not a shipping save schema)

Copy only **`Assets/SaveLayout`** into a game. `Assets/Demo` is reference-only.

![Layout — Main · Side · Meta](docs/images/layout.png)

Source: [`docs/diagrams/layout.mmd`](docs/diagrams/layout.mmd)

![Side lane ≠ Backup/](docs/images/side-lane.png)

Source: [`docs/diagrams/side-lane.mmd`](docs/diagrams/side-lane.mmd)

## Install

Copy `unity-save-layout/Assets/SaveLayout` into your project `Assets/` (keep Runtime/Editor asmdefs if present).

This repo’s Unity project keeps `Assets/SaveLayout` and playground `Assets/Demo`. **Demo is not part of the install.**

Serialization uses **Newtonsoft.Json**.

## Invariants

- **One Main per slot** — `{Product}_Profile{N}`. This package has no canonical `runs/` folder. Run vs permanent progress can use **Side** or title-owned fields/files.
- **Main ≠ Side** — `Save` / flush write **Profile Main + Meta only**. Side uses `SaveSide` / `InvalidateSide` / `ClearSide`. One call never rewrites both.
- **Side is slot-bound** — `{Product}_Profile{N}_Side`. `ClearProfileSlot(N)` deletes Main and Side for N.
- **valid is a layout hint** — `InvalidateSide` keeps the file but marks `valid=false`. Crash/quit policy is title-owned.
- **Shared Meta** — `{Product}_Meta` holds `SelectedProfileIndex` (and Meta sequence). If the last slot must travel with the save set, do not keep it in `PlayerPrefs` alone.
- **Disk truth for the hub is Meta + Profile** — `LoadWithRecovery` assembles Main only. Read Side via `TryGetSide`.
- **Save writes the selected slot Main** — that call does not rewrite other slot Mains.
- **Slot isolation** — corrupt/empty Profile N or Side N → backup that file (local) then treat as missing/null. Other slots stay.
- **Pending needs a tick** — Main `Save` may only set pending. Call `ProcessPendingSave` from the host update. Side writes are immediate (no Main cooldown).
- **Save JSON ≠ balance JSON** — not a table/Facade pipeline.
- **Backup / temp are local** — do not register `Backup/` or write-time temps as cloud truth. Whether Side joins cloud sync is title-owned (default advice: Main first).

## Out of scope

- Gameplay, combat, or stages
- **Separate `runs/` tree** or delete-run-only product API beyond Side
- Legacy / other-format save **migration**
- Timer autosave, Continue UI, or genre rules (session invalidate vs keep-valid autosave) — title-owned; see Side lane recipes below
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
  {Product}_Profile0_Side[_Dev].json
  {Product}_Profile1[_Dev].json
  {Product}_Profile1_Side[_Dev].json
  {Product}_Profile2[_Dev].json
  {Product}_Profile2_Side[_Dev].json
  Backup/                    # local recovery only
    {timestamp}_Profile{N}...
    {timestamp}_Profile{N}_Side...
```

| Axis | Choice |
|----|------|
| Disk | Meta + Profile0..N Main + optional Side per slot |
| Save Main | cooldown + pending → selected Profile Main → Meta |
| Save Side | immediate `SaveSide` / `InvalidateSide` / `ClearSide` |
| Load | Meta + Profile0..N → assemble hub (default hub if no Meta/Profile). Side via `TryGetSide` |
| Fail | timestamp backup for that Main or Side only |
| Observe | Title UI / F1 / editor: slot select, Side diagnostics, scenario inject |

```text
Save Main:  Selected Profile → Profile Main → Meta
Save Side:  SaveSide(N) → Profile N Side (valid=true)
Load:       Meta + Profile0..N → Assemble hub
            (no Meta/Profile → default hub; Side alone does not count)
Fail:       bad Profile/Side N → backup N → missing/null for that file
```

## Side lane

Per-slot companion file. Payload schema is title-owned (`SideData`: `schemaVersion`, `valid`, `payload`).

```csharp
api.SaveSide(slotIndex, payload);          // valid=true
api.TryGetSide(slotIndex, out var side);   // OK JSON → true; check side.Valid
api.IsSideValid(slotIndex);
api.InvalidateSide(slotIndex);             // keep file, valid=false
api.ClearSide(slotIndex);                  // delete file
```

**Title recipes (not enforced by Runtime)**

- **Session** — `SaveSide` at safe points; on Give Up / unclean exit `InvalidateSide` (or `ClearSide`); Continue uses Side only when `IsSideValid`.
- **Autosave** — keep `valid=true`; Continue defaults to Main; optional title recovery from Side. Do not auto-invalidate on crash unless the title chooses to.
- Demo Title UI does not list Side as a profile card; use F1 to exercise the lane.

## Failure scenarios

Reproduce first (Demo F1 / Dev tools):

1. **Empty profile / corrupt JSON** — that slot Main only becomes null; others stay
2. **Meta only** — fix selected index, then boot with empty/partial profiles
3. **Nothing on disk** — create default hub
4. **Corrupt / empty Side** — that Side backed up and cleared; Main for the slot stays
5. **Invalidate Side** — Main unchanged; `IsSideValid` false

Keep one backup policy for empty and corrupt (recommended: timestamp backup then missing for both).

## Demo (optional)

Playground only — not a full title `GameData` / profile schema. Lives under `Assets/Demo`, not inside `Assets/SaveLayout`.

**Play Mode**

1. Enter Play — `DemoHost` boots (`LoadWithRecovery`), Title uGUI is created at runtime
2. **Title** — start game / quit (keyboard, pad, mouse)
3. **Profile select** — three slot cards (empty = new game, occupied = stub summary); confirm delete then `ClearProfileSlot` (clears Side too)
4. **Entered stub** — selected slot index + Main payload summary (name, level, gold, plays, highest stage) + Side line if present; return to title (no gameplay scene load)
5. **F1** — save/load, Side save/invalidate/clear/corrupt inject, scenarios 1–3, diagnostics (side panel; F1 toggles)
6. Editor: **Tools → Save Layout** — open/delete Meta·Profile·Side paths (Release vs Dev)

Title scripts: `Assets/Demo/Title/` (`TitleFlow`, views, `TitleUiBuilder`). Demo payload: `DemoSaveConfig` + typed `DemoProfilePayload` (Main) / `DemoSidePayload` (session) + `DemoPayloadCodec` (shell `JObject` boundary). UI copy: `SaveLayoutStrings` (English) + optional `SaveLayoutStrings.Ko.cs` — delete that file and the Korean branch in `Get` if unused.

## Demo payload (playground)

Package shells (`ProfileData` / `SideData`) keep `JObject` payloads; Demo code uses typed models only. Keys/defaults: `Assets/Demo/DemoSaveConfig.cs`.

| Disk | Demo payload |
|------|----------------|
| Meta | Package fields only (`selectedProfileIndex`, `metaSequence`) |
| Profile Main | Hub progress: `displayName`, `character`, `currency`, `progress`, `stats`, `loadout`, … |
| Side | Session/run: `runId`, `stage`, `runtime`, `timer` — layout `valid` stays on `SideData` |

Factories: `DemoProfilePayload.CreateNew` / `CreateSample`, `DemoSidePayload.CreateSession` / `CreateSample`. Round-trip: `DemoPayloadCodec`. Entered session buttons (Hades-style): Start Run → Loot +100 → Give Up / Die (both bank `goldInRun` into Main gold and `ClearSide`; Die also bumps `deathCount`). Not a shipping `GameData` schema.

## Related

- [Save Layout (site)](https://monet5379.github.io/projects/save-layout/) — portfolio case study (Korean)
- [Why this exists](docs/motivation.md) (Korean)

## License

[MIT](LICENSE)

English prose may be AI-assisted. If wording conflicts, prefer the [Korean README](README.ko.md) or the code.
