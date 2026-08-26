# Save Layout

[English](README.md) | **한국어**

Unity용 프로필 세이브 레이아웃이에요. **슬롯당 Main 파일 1개**, 공유 **Meta**, 슬롯 단위 실패 격리를 `Application.persistentDataPath` 아래 Plain JSON으로 다뤄요.

**포함**

- **Runtime** — Meta + Profile0..2 저장/로드, 쿨다운·pending, AtomicWrite, 손상·빈 파일 시 슬롯 백업, `ClearProfileSlot`(의도적 삭제 — 실패 백업 경로 없음)
- **Editor** — Runtime API만 호출하는 창·메뉴
- **Demo** (선택) — 호스트 부트, Title → 슬롯 선택 uGUI, F1 시나리오 주입 (놀이터, 출시 세이브 스키마 아님)

게임에 넣을 패키지는 **`Assets/SaveLayout`**만 복사해요. `Assets/Demo`는 참고용이에요.

## 설치

`unity-save-layout/Assets/SaveLayout`를 프로젝트 `Assets/`로 통째 복사해요 (Runtime/Editor asmdef가 있으면 유지).

이 저장소 Unity 프로젝트에는 `Assets/SaveLayout`과 놀이터 `Assets/Demo`를 둬요. **Demo는 설치 대상이 아니에요.**

직렬화는 **Newtonsoft.Json**을 사용해요.

## 불변조건

- **슬롯당 Main 1** — `{Product}_Profile{N}`. 이 패키지에 `runs/` · `run_N` 정본 없음. 런 vs 영구 진행 분리는 **게임**이 Profile JSON 필드 또는 소유 짝 파일로 확장해요.
- **공유 Meta** — `{Product}_Meta`에 `SelectedProfileIndex`(및 Meta 시퀀스). 세이브 세트와 함께 가려면 마지막 슬롯을 `PlayerPrefs`에만 두지 마세요.
- **디스크 정본은 프로필 파일** — 런타임 허브는 Meta + Profile 조립 결과예요.
- **저장은 선택 슬롯** — 그 호출에서 다른 슬롯 Main을 다시 쓰지 않아요.
- **슬롯 격리** — Profile N 손상·빈 파일 → N만 백업(로컬) 후 null. 다른 Main 유지.
- **pending은 틱 필요** — `Save`가 pending만 켤 수 있어요. 호스트 업데이트에서 `ProcessPendingSave`를 호출하세요.
- **세이브 Json ≠ 밸런스 Json** — 테이블/Facade 파이프라인이 아니에요.
- **Backup / temp는 로컬** — `Backup/`이나 기록 중 temp를 클라우드 정본으로 등록하지 마세요.

## 이 패키지가 아닌 것

- 게임플레이·전투·스테이지
- **런 파일 분리** (`runs/`, 런만 삭제 API)
- 레거시·타 포맷 세이브 **이관/마이그레이션**
- 자동 저장 전용 슬롯(레인) — 필요하면 게임이 별도 인덱스로 확장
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
  {Product}_Profile1[_Dev].json
  {Product}_Profile2[_Dev].json
  Backup/                    # 로컬 복구 전용
    {timestamp}_Profile{N}...
```

| 축 | 선택 |
|----|------|
| 디스크 | Meta + Profile0..2 — **슬롯당 Main 1** |
| 저장 | 쿨다운 + pending → 선택 Profile Main → Meta |
| 로드 | Meta + Profile0..2 → 허브 조립 (없으면 기본 허브) |
| 실패 | 해당 프로필만 타임스탬프 백업 후 null |
| 관측 | Title UI / F1 / 에디터: 슬롯 선택, 진단, 시나리오 주입 |

```text
Save:   Selected Profile → Profile Main → Meta
Load:   Meta + Profile0..2 → Assemble hub
        (no layout files → default hub)
Fail:   bad Profile N → backup N → slot N = null
```

## 실패 시나리오

우선 재현하세요 (Demo F1 / Dev 툴):

1. **프로필 비어 있음 / JSON 손상** — 해당 슬롯만 null, 나머지 유지
2. **Meta만 있음** — 선택 인덱스 보정 후 빈/부분 프로필로 기동
3. **전부 없음** — 기본 허브 생성

빈 Profile과 JSON 손상의 백업 정책은 **하나로** 두세요 (권장: 둘 다 타임스탬프 백업 후 null).

## Demo (선택)

놀이터 전용이에요. 타이틀 `GameData` / 프로필 스키마 전체가 아니에요. `Assets/Demo`에 두며 `Assets/SaveLayout`에는 넣지 않아요.

**Play Mode**

1. Play 진입 — `DemoHost` 부트(`LoadWithRecovery`), Title uGUI 런타임 생성
2. **Title** — 게임 시작 / 게임 종료 (키보드·패드·마우스)
3. **프로필 선택** — 슬롯 카드 3개 (빈 슬롯 = 새 게임, 점유 = stub 요약); 삭제 확인 후 `ClearProfileSlot`
4. **Entered stub** — 선택 슬롯 인덱스 표시; 타이틀로 복귀 (게임플레이 씬 로드 없음)
5. **F1** — 저장/로드, 시나리오 1–3 주입, 슬롯 진단 (사이드 패널; F1 토글)
6. 에디터: **Tools → Save Layout** — Meta·Profile 경로 열기/삭제 (Release vs Dev)

Title 스크립트: `Assets/Demo/Title/` (`TitleFlow`, 뷰, `TitleUiBuilder`). 슬롯 페이로드 stub: `DemoProfileStub` (`displayName`, `playCount`). UI 문구: `SaveLayoutStrings`의 `title.*` (en/ko).

## 관련

- [Save Layout (사이트)](https://monet5379.github.io/projects/save-layout/) — 포트폴리오 케이스 스터디
- [왜 만들었는지](docs/motivation.md)

## 라이선스

[MIT](LICENSE)
