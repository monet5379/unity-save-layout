# Save Layout

Unity용 프로필 세이브 레이아웃이에요. **슬롯당 Main 파일 1개**, 슬롯당 선택적 **Side** 레인, 공유 **Meta**, 슬롯 단위 실패 격리를 `Application.persistentDataPath` 아래 Plain JSON으로 다뤄요.

**포함**

- **Runtime** — Meta + Profile0..N 저장/로드, 슬롯당 **Side** 레인(경로·원자 기록·Invalidate/Clear), Main 쿨다운·pending, AtomicWrite, 손상·빈 파일 시 슬롯 백업, `ClearProfileSlot`(의도적 삭제 — Side도 함께 삭제, 실패 백업 경로 없음)
- **Editor** — Runtime API만 호출하는 창·메뉴
- **Demo** (선택) — 호스트 부트, Title → 슬롯 선택 uGUI, Side 포함 F1 시나리오 주입 (놀이터, 출시 세이브 스키마 아님)

게임에 넣을 단위는 UPM 패키지 **`com.monet5379.save-layout`**이에요. `Assets/Demo`는 참고용 놀이터로, 설치 대상이 아니에요.

![레이아웃 — Main · Side · Meta](docs/images/layout.ko.png)

정본: [`docs/diagrams/layout.ko.mmd`](docs/diagrams/layout.ko.mmd)

![Side 레인 ≠ Backup/](docs/images/side-lane.ko.png)

정본: [`docs/diagrams/side-lane.ko.mmd`](docs/diagrams/side-lane.ko.mmd)

## 왜 만들었나

출시 타이틀을 만들면서 세이브가 한 파일에 몰리거나, 슬롯 하나의 실패가 전체를 오염시키는 구조를 여러 번 겪었어요. 그래서 게임플레이가 아니라 **디스크 레이아웃 계약**만 작게 떼어 냈어요.

- **슬롯당 Main 하나** — 저장 · 실패 · 삭제의 단위가 분명해요.
- **공유 Meta** — 선택 슬롯 같은 값이 세이브 세트와 함께 움직여요.
- **실패는 그 슬롯만** — 손상 · 빈 파일은 로컬 `Backup/`으로 치우고 해당 슬롯만 비워요.
- **Payload는 껍데기** — 타이틀 전용 필드는 JSON 객체로 게임이 소유해요.
- **Main을 덮지 않는 옆 레인(Side)** — 런 이어하기 · 주기 스냅샷의 의미는 타이틀이 정하고, 패키지는 경로 · 원자 기록 · `valid` · 슬롯 연동 삭제만 고정해요.

레거시 세이브 변환, payload 스키마 마이그레이션, 타이머 · Continue 같은 제품 규칙은 의도적으로 넣지 않았어요.

## 설치

### Git URL (권장)

Package Manager → **+ → Install package from git URL**:

```text
https://github.com/monet5379/unity-save-layout.git?path=/Packages/com.monet5379.save-layout#main
```

`#v0.1.0` 같은 태그 pin은 GitHub에 해당 태그를 push한 뒤에만 동작해요. 릴리스 전에는 `#main` 또는 커밋 SHA를 쓰세요. 태그가 생기면 예:

```text
https://github.com/monet5379/unity-save-layout.git?path=/Packages/com.monet5379.save-layout#v0.1.0
```

### 로컬 임베디드

`Packages/com.monet5379.save-layout` 폴더를 소비 프로젝트 `Packages/` 아래에 두면 Package Manager **In Project**에 **Save Layout**으로 표시돼요.

패키지 README·CHANGELOG: [`Packages/com.monet5379.save-layout/README.md`](Packages/com.monet5379.save-layout/README.md).

> [!NOTE]
> **이 repo에서 확인 (선택)**
>
> - 개발용 repo는 `Packages/manifest.json`의 `file:com.monet5379.save-layout`로 패키지를 임베디드하고, 놀이터는 **`Assets/Demo`만** 둬요. Package Manager **Samples Import**는 없어요.
> - Unity **6000.3**으로 repo 루트를 연다 → `Assets/Scenes/SampleScene` Play → Title / **F1** / **Tools → Save Layout**으로 동작을 확인해요.
> - 게임 코드가 **자체 asmdef** 안에 있으면 **`SaveLayout.Runtime`**을 참조해야 해요 (Demo는 패키지 Runtime asmdef GUID 참조).

직렬화는 **Newtonsoft.Json**을 사용해요. `package.json`이 `com.unity.nuget.newtonsoft-json` **3.2.2**를 의존하므로 Package Manager가 자동으로 가져와요.

## 불변조건

- **슬롯당 Main 1** — `{Product}_Profile{N}`. 패키지에 `runs/` 폴더 정본은 없어요. 런 vs 영구는 **Side** 또는 게임 소유 필드·파일로 확장해요.
- **Main ≠ Side** — `Save` / flush는 **Profile Main + Meta만**. Side는 `SaveSide` / `InvalidateSide` / `ClearSide`. 한 호출이 둘을 같이 덮지 않아요.
- **Side는 슬롯에 종속** — `{Product}_Profile{N}_Side`. `ClearProfileSlot(N)`은 N의 Main과 Side를 함께 지워요.
- **valid는 레이아웃 힌트** — `InvalidateSide`는 파일을 남기고 `valid=false`. 강제 종료·Quit 정책은 타이틀 몫이에요.
- **공유 Meta** — `{Product}_Meta`에 `SelectedProfileIndex`(및 Meta 시퀀스). 세이브 세트와 함께 가려면 마지막 슬롯을 `PlayerPrefs`에만 두지 마세요.
- **허브 디스크 정본은 Meta + Profile** — `LoadWithRecovery`는 Main만 조립해요. Side는 `TryGetSide`로 읽어요.
- **저장은 선택 슬롯 Main** — 그 호출에서 다른 슬롯 Main을 다시 쓰지 않아요.
- **슬롯 격리** — Profile N 또는 Side N 손상·빈 파일 → 해당 파일만 백업(로컬) 후 없음/null. 다른 슬롯 유지.
- **pending은 틱 필요** — Main `Save`가 pending만 켤 수 있어요. 호스트에서 `ProcessPendingSave`를 호출하세요. Side 쓰기는 즉시(Main 쿨다운과 무관).
- **세이브 Json ≠ 밸런스 Json** — 테이블/Facade 파이프라인이 아니에요.
- **Backup / temp는 로컬** — `Backup/`이나 기록 중 temp를 클라우드 정본으로 등록하지 마세요. Side를 클라우드에 넣을지는 타이틀(권장: Main 우선).

## 이 패키지가 아닌 것

- 게임플레이·전투·스테이지
- **`runs/` 트리** 또는 Side를 넘는 런 전용 제품 API
- 레거시·타 포맷 세이브 **이관/마이그레이션**
- 타이머 오토세이브·Continue UI·장르 규칙(세션 Invalidate vs valid 유지 오토) — 타이틀 소유; 아래 Side 레시피 참고
- Excel/표 → Json·SO **고정 정의 Facade** (별도 OSS)
- Profile Rot, AES, Steam Cloud merge·충돌 UI (레이아웃은 Cloud에 올리기 쉽게; 동기화는 타이틀)
- 환경 설정 — `PlayerPrefs` 또는 게임 소유 settings 파일
- Payload(타이틀 스키마) **필드 마이그레이션** — 게임이 소유

## 레이아웃

기본 (Dev 빌드는 `.json` 앞 `_Dev`):

```text
{persistentDataPath}/
  {Product}_Meta[_Dev].json
  {Product}_Profile0[_Dev].json
  {Product}_Profile0_Side[_Dev].json
  {Product}_Profile1[_Dev].json
  {Product}_Profile1_Side[_Dev].json
  {Product}_Profile2[_Dev].json
  {Product}_Profile2_Side[_Dev].json
  Backup/                    # 로컬 복구 전용
    {timestamp}_Profile{N}...
    {timestamp}_Profile{N}_Side...
```

| 축 | 선택 |
|----|------|
| 디스크 | Meta + Profile0..N Main + 슬롯당 선택적 Side |
| Main 저장 | 쿨다운 + pending → 선택 Profile Main → Meta |
| Side 저장 | 즉시 `SaveSide` / `InvalidateSide` / `ClearSide` |
| 로드 | Meta + Profile0..N → 허브 조립 (Meta/Profile 없으면 기본 허브). Side는 `TryGetSide` |
| 실패 | 해당 Main 또는 Side만 타임스탬프 백업 |
| 관측 | Title UI / F1 / 에디터: 슬롯·Side 진단, 시나리오 주입 |

```text
Save Main:  Selected Profile → Profile Main → Meta
Save Side:  SaveSide(N) → Profile N Side (valid=true)
Load:       Meta + Profile0..N → Assemble hub
            (Meta/Profile 없음 → default hub; Side만으로는 레이아웃 존재로 보지 않음)
Fail:       bad Profile/Side N → backup N → 해당 파일 없음/null
```

## Side 레인

슬롯당 옆 파일이에요. Payload 스키마는 타이틀 소유 (`SideData`: `schemaVersion`, `valid`, `payload`).

```csharp
api.SaveSide(slotIndex, payload);          // valid=true
api.TryGetSide(slotIndex, out var side);   // OK JSON이면 true; side.Valid 확인
api.IsSideValid(slotIndex);
api.InvalidateSide(slotIndex);             // 파일 유지, valid=false
api.ClearSide(slotIndex);                  // 파일 삭제
```

**타이틀 레시피 (Runtime이 강제하지 않음)**

- **Session** — 안전 지점에서 `SaveSide`; Give Up·비정상 종료 시 `InvalidateSide`(또는 `ClearSide`); Continue는 `IsSideValid`일 때만 Side.
- **Autosave** — `valid=true` 유지; Continue 기본은 Main; 복구는 타이틀 선택. 크래시 때 자동 Invalidate는 타이틀이 원할 때만.
- Demo Title UI는 Side를 프로필 카드로 올리지 않아요. 레인은 F1로 확인해요.

## 실패 시나리오

우선 재현하세요 (Demo F1 / Dev 툴):

1. **프로필 비어 있음 / JSON 손상** — 해당 슬롯 Main만 null, 나머지 유지
2. **Meta만 있음** — 선택 인덱스 보정 후 빈/부분 프로필로 기동
3. **전부 없음** — 기본 허브 생성
4. **손상·빈 Side** — 해당 Side만 백업 후 제거, 슬롯 Main 유지
5. **Invalidate Side** — Main 유지, `IsSideValid` false

빈 파일과 JSON 손상의 백업 정책은 **하나로** 두세요 (권장: 둘 다 타임스탬프 백업 후 없음).

## Demo (선택)

놀이터 전용이에요. 타이틀 `GameData` / 프로필 스키마 전체가 아니에요. `Assets/Demo`에만 두며 UPM 패키지·설치 대상에는 넣지 않아요.

**Play Mode**

1. Play 진입 — `DemoHost` 부트(`LoadWithRecovery`), Title uGUI 런타임 생성
2. **Title** — 게임 시작 / 게임 종료 (키보드·패드·마우스)
3. **프로필 선택** — 슬롯 카드 3개 (빈 슬롯 = 새 게임, 점유 = stub 요약); 삭제 확인 후 `ClearProfileSlot` (Side도 삭제)
4. **Entered stub** — 선택 슬롯 인덱스 + Main 요약(이름, 레벨, 골드, 플레이, 최고 스테이지) + Side 한 줄; 타이틀로 복귀 (게임플레이 씬 로드 없음)
5. **F1** — 저장/로드, Side 저장·무효·삭제·손상 주입, 시나리오 1–3, 진단 (사이드 패널; F1 토글)
6. 에디터: **Tools → Save Layout** — Meta·Profile·Side 경로 열기/삭제 (Release vs Dev)

Title 스크립트: `Assets/Demo/Title/` (`TitleFlow`, 뷰, `TitleUiBuilder`). 데모 페이로드: `DemoSaveConfig` + typed `DemoProfilePayload`(Main) / `DemoSidePayload`(세션) + `DemoPayloadCodec`(셸 `JObject` 경계). UI 문구: `SaveLayoutStrings`(영어) + 선택 `SaveLayoutStrings.Ko.cs` — 불필요하면 해당 파일과 `Get`의 Korean 분기를 삭제.

## 데모 페이로드 (놀이터)

패키지 셸(`ProfileData` / `SideData`)은 `JObject` payload를 유지하고, Demo 코드는 typed 모델만 다룹니다. 키·기본값: `Assets/Demo/DemoSaveConfig.cs`.

| 디스크 | 데모 페이로드 |
|------|----------------|
| Meta | 패키지 필드만 (`selectedProfileIndex`, `metaSequence`) |
| Profile Main | 허브 진행: `displayName`, `character`, `currency`, `progress`, `stats`, `loadout`, … |
| Side | 세션/런: `runId`, `stage`, `runtime`, `timer` — 레이아웃 `valid`는 `SideData` |

팩토리: `DemoProfilePayload.CreateNew` / `CreateSample`, `DemoSidePayload.CreateSession` / `CreateSample`. 왕복: `DemoPayloadCodec`. Entered 세션 버튼(하데스식): Start Run → Loot +100 → Give Up / Die(둘 다 `goldInRun`을 Main gold에 합산 후 `ClearSide`; Die는 `deathCount`도 증가). 출시 `GameData` 스키마 아님.

## 라이선스

[MIT](LICENSE)
