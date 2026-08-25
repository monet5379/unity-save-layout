# Save Layout

Profile save layout for Unity: **one Main file per slot**, shared **Meta**, slot-isolated failure, legacy hub migration. Plain JSON under `Application.persistentDataPath`.

**What's included (target)**

- **Runtime** — Meta + Profile0..2 save/load, cooldown + pending save, AtomicWrite, legacy hub → layout, slot backup on corrupt/empty
- **Editor** — window / menus that call Runtime APIs only
- **Demo** (optional) — host boot + F1 scenario inject (playground, not a shipping save schema)

Copy **`Assets/SaveLayout`** into your project. `Assets/Demo` is reference only.

> Code is not in the repo yet. This README is the contract; implement against the invariants below.

## Install

Copy `unity-save-layout/Assets/SaveLayout` into your project's `Assets/` (keep Runtime/Editor asmdefs when present).

This repo's Unity project will keep the package under `Assets/SaveLayout` and a playground under `Assets/Demo`.

Depends on **Newtonsoft.Json** for profile/meta serialization (same stack as the titles this was extracted from).

## Invariants

- **One Main per slot** — `{Product}_Profile{N}`. No `runs/` / `run_N` canonical files in this package. Run vs meta-progress split belongs in **your** game (field inside Profile JSON, or a sibling file you own).
- **Shared Meta** — `{Product}_Meta` holds `SelectedProfileIndex` (and meta sequence). Do **not** put last slot only in `PlayerPrefs` if you want it to travel with the save set.
- **Disk truth is the profile file** — the runtime hub is assembled from Meta + Profiles.
- **Save writes the selected slot** — other slots are not rewritten on that save call.
- **Slot isolation** — corrupt/empty Profile N → backup N (local) → slot N null; other Mains stay.
- **Legacy hubs are not v4** — `{Product}1..3.json` are old hub rotation files; migrate then move to `Backup/Legacy_hub_*`.
- **Pending needs a tick** — `Save` may only set pending; call `ProcessPendingSave` from the host update loop.
- **Save JSON ≠ balance JSON** — not a table/Facade pipeline.
- **Backup / temp stay local** — do not register `Backup/` or write temps as cloud canonical files.

## Layout

Default (Dev builds append `_Dev` before `.json`):

```text
{persistentDataPath}/
  {Product}_Meta[_Dev].json
  {Product}_Profile0[_Dev].json
  {Product}_Profile1[_Dev].json
  {Product}_Profile2[_Dev].json
  Backup/                    # local recovery only
    {timestamp}_Profile{N}...
    Legacy_hub_{...}
```

| Axis | Choice |
|------|--------|
| Disk | Meta + Profile0..2 — **1 Main per slot** |
| Save | Cooldown + pending → selected Profile Main → Meta |
| Load | Meta + Profile0..2 → assemble hub |
| Fail | That profile only → timestamp backup → null |
| Legacy | Newest hub `{Product}1..3` → write layout → move hub to Backup |
| Observe | F1 / Editor: diagnose, inject scenarios, manual restore |

```text
Save:   Selected Profile → Profile Main → Meta
Load:   Meta + Profile0..2 → Assemble hub
Legacy: Hub1~3 newest → write layout → move hub to Backup/
Fail:   bad Profile N → backup N → slot N = null
```

## Failure scenarios

Reproduce these first (Demo / Dev tools when present):

1. **Empty / corrupt Profile** — that slot null; others kept
2. **Meta only** — fix selection index; start with empty/partial profiles
3. **Legacy hub only** — convert newest hub → Profile/Meta; hub file → Backup
4. **Old hub schema** — migrate hub version, then layout convert
5. **Nothing on disk** — create default hub

Empty Profile and corrupt JSON should share **one** backup policy (recommended: both timestamp-backup then null).

## Out of scope

- Gameplay, combat, stage systems
- **Run file split** (`runs/`, clear-run-only APIs)
- Excel / sheet → Json·SO **definition Facade** (separate OSS)
- Profile Rot mirrors, AES, Steam Cloud merge / conflict UI (layout stays cloud-friendly; sync is the title's job)
- Settings (graphics, binds, language) — `PlayerPrefs` or a separate settings file owned by the game

## Demo (optional)

Playground only — not a full `GameData` / title profile schema.

When implemented:

1. Enter Play (host boots, `LoadWithRecovery`)
2. **F1** — save/load, inject scenarios 1–5, diagnose slots
3. Editor menu window — open/delete Meta & Profile paths (Release vs Dev)

## Related

- [Save Layout (site)](https://monet5379.github.io/projects/save-layout/) — portfolio case study
- [Blade Assault](https://monet5379.github.io/projects/blade-assault/) · [Dragon is Dead](https://monet5379.github.io/projects/dragon-is-dead/) — lineage
- Predecessor sketch: [GameDataManager](https://github.com/monet5379/GameDataManager) (same contract; this repo supersedes)

## License

[MIT](LICENSE)

---

# Save Layout

Unity용 프로필 세이브 레이아웃입니다. **슬롯당 Main 파일 1개**, 공유 **Meta**, 슬롯 단위 실패 격리, 레거시 허브 마이그레이션. `Application.persistentDataPath` 아래 Plain JSON입니다.

**포함 (목표)**

- **Runtime** — Meta + Profile0..2 저장/로드, 쿨다운·pending, AtomicWrite, 레거시 허브 → 레이아웃, 손상·빈 파일 시 슬롯 백업
- **Editor** — Runtime API만 호출하는 창·메뉴
- **Demo** (선택) — 호스트 부트 + F1 시나리오 주입 (놀이터, 출시 세이브 스키마 아님)

게임에 넣을 패키지는 **`Assets/SaveLayout`**만 복사합니다. `Assets/Demo`는 참고용입니다.

> 코드는 아직 저장소에 없습니다. 이 README가 계약입니다. 아래 불변조건에 맞춰 구현합니다.

## 설치

`unity-save-layout/Assets/SaveLayout`를 프로젝트 `Assets/`로 통째 복사합니다 (Runtime/Editor asmdef가 있으면 유지).

이 저장소 Unity 프로젝트에는 `Assets/SaveLayout`과 놀이터 `Assets/Demo`를 둡니다.

직렬화는 **Newtonsoft.Json**을 사용합니다 (추출 원본 타이틀과 동일 스택).

## 불변조건

- **슬롯당 Main 1** — `{Product}_Profile{N}`. 이 패키지에 `runs/` · `run_N` 정본 없음. 런 vs 영구 진행 분리는 **게임**이 Profile JSON 필드 또는 소유 짝 파일로 확장합니다.
- **공유 Meta** — `{Product}_Meta`에 `SelectedProfileIndex`(및 Meta 시퀀스). 세이브 세트와 함께 가려면 마지막 슬롯을 `PlayerPrefs`에만 두지 않습니다.
- **디스크 정본은 프로필 파일** — 런타임 허브는 Meta + Profile 조립 결과입니다.
- **저장은 선택 슬롯** — 그 호출에서 다른 슬롯 Main을 다시 쓰지 않습니다.
- **슬롯 격리** — Profile N 손상·빈 파일 → N만 백업(로컬) 후 null. 다른 Main 유지.
- **레거시 허브 ≠ 현행** — `{Product}1..3.json`은 옛 허브 순환본. 변환 후 `Backup/Legacy_hub_*`로 이동합니다.
- **pending은 틱 필요** — `Save`가 pending만 켤 수 있습니다. 호스트 업데이트에서 `ProcessPendingSave`를 호출합니다.
- **세이브 Json ≠ 밸런스 Json** — 테이블/Facade 파이프라인이 아닙니다.
- **Backup / temp는 로컬** — `Backup/`이나 기록 중 temp를 클라우드 정본으로 등록하지 않습니다.

## 레이아웃

기본 (Dev 빌드는 `.json` 앞 `_Dev`):

```text
{persistentDataPath}/
  {Product}_Meta[_Dev].json
  {Product}_Profile0[_Dev].json
  {Product}_Profile1[_Dev].json
  {Product}_Profile2[_Dev].json
  Backup/                    # 로컬 복구 전용
    {timestamp}_Profile{N}...
    Legacy_hub_{...}
```

| 축 | 선택 |
|----|------|
| 디스크 | Meta + Profile0..2 — **슬롯당 Main 1** |
| 저장 | 쿨다운 + pending → 선택 Profile Main → Meta |
| 로드 | Meta + Profile0..2 → 허브 조립 |
| 실패 | 해당 프로필만 타임스탬프 백업 후 null |
| 레거시 | 최신 허브 `{Product}1..3` → 레이아웃 기록 → 허브 Backup 이동 |
| 관측 | F1 / 에디터: 진단, 시나리오 주입, 수동 복구 |

```text
Save:   Selected Profile → Profile Main → Meta
Load:   Meta + Profile0..2 → Assemble hub
Legacy: Hub1~3 newest → write layout → move hub to Backup/
Fail:   bad Profile N → backup N → slot N = null
```

## 실패 시나리오

우선 재현합니다 (Demo / Dev 툴 구현 후):

1. **프로필 비어 있음 / JSON 손상** — 해당 슬롯만 null, 나머지 유지
2. **Meta만 있음** — 선택 인덱스 보정 후 빈/부분 프로필로 기동
3. **레거시 허브만 있음** — 최신 허브 → Profile/Meta, 허브 파일 → Backup
4. **구버전 허브 스키마** — 허브 마이그레이션 후 레이아웃 변환
5. **전부 없음** — 기본 허브 생성

빈 Profile과 JSON 손상의 백업 정책은 **하나로** 둡니다 (권장: 둘 다 타임스탬프 백업 후 null).

## 이 패키지가 아닌 것

- 게임플레이·전투·스테이지
- **런 파일 분리** (`runs/`, 런만 삭제 API)
- Excel/표 → Json·SO **고정 정의 Facade** (별도 OSS)
- Profile Rot, AES, Steam Cloud merge·충돌 UI (레이아웃은 Cloud에 올리기 쉽게; 동기화는 타이틀)
- 환경 설정 — `PlayerPrefs` 또는 게임 소유 settings 파일

## Demo (선택)

놀이터 전용 — 타이틀 `GameData` / 프로필 스키마 전체가 아닙니다.

구현 후:

1. Play 진입 (호스트 부트, `LoadWithRecovery`)
2. **F1** — 저장/로드, 시나리오 1–5 주입, 슬롯 진단
3. 에디터 창 — Meta·Profile 경로 열기/삭제 (Release vs Dev)

## 관련

- [Save Layout (사이트)](https://monet5379.github.io/projects/save-layout/) — 포트폴리오 케이스 스터디
- [Blade Assault](https://monet5379.github.io/projects/blade-assault/) · [Dragon is Dead](https://monet5379.github.io/projects/dragon-is-dead/) — 계보
- 선행: [GameDataManager](https://github.com/monet5379/GameDataManager) (동일 계약 · 이 저장소가 후계)

## 라이선스

[MIT](LICENSE)
