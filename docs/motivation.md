# 왜 Save Layout인가

이 저장소는 **프로필 세이브의 디스크 레이아웃 계약**을 작게 남겨 둔 유틸이에요. 설치·불변조건은 [README](../README.md) / [README.ko.md](../README.ko.md)가 정본이고, 이 문서는 **왜 이렇게 쪼개 두었는지**만 적어요.

## 대상 / 대상이 아닌 것

| 대상 | 대상이 아닌 것 |
|------|----------------|
| Meta + 슬롯당 Profile Main 1 + (옵션) Side 1 | 타이틀 전체 `GameData`·밸런스 파이프라인 |
| 슬롯 실패 격리·AtomicWrite | 옛 세이브 포맷 이관 도구 |
| 복사 설치용 Runtime/Editor | 출시 타이틀 전용 도메인 스키마·Continue UI·타이머 |

## 남기고 싶었던 것

출시 타이틀을 만들며 세이브가 **한 파일 허브**에 몰리거나, 슬롯 실패가 전체를 오염시키기 쉬운 구조를 여러 번 만났어요. 그 경험에서 반복해서 쓰고 싶었던 건 게임플레이가 아니라 아래 계약이에요.

- **슬롯당 Main 하나** — 저장·실패·삭제의 단위가 분명해요.
- **공유 Meta** — 선택 슬롯 등이 세이브 세트와 함께 움직여요.
- **실패는 그 슬롯만** — 손상·빈 파일은 로컬 `Backup/`으로 치우고 해당 슬롯만 null로 둬요.
- **Payload는 껍데기** — 타이틀 전용 필드는 JSON 객체로 게임이 소유해요. Demo는 typed `DemoProfilePayload` / `DemoSidePayload` + `DemoPayloadCodec`으로 그 경계를 보여 줘요.
- **Main을 덮지 않는 옆 레인(Side)** — 런 이어하기·주기 스냅샷 등 타이틀이 의미를 부여하고, 패키지는 경로·원자 기록·`valid`·슬롯 연동 삭제만 고정해요.

이 패키지는 그 계약을 코드로 고정해요. 이전 타이틀의 단점을 “마이그레이션 코드로 증명”하지는 않아요.

## Side / Session 레인

장르 이름을 Runtime에 붙이지 않아요. 로그라이크 Temp·캠페인 오토는 **같은 레이아웃의 다른 사용법**이에요.

| 타이틀 정책 예 | Side 사용 |
|----------------|-----------|
| 런 이어하기 (정상 Quit만) | Side에 런 스냅샷, 비정상이면 `InvalidateSide` → Continue는 Main |
| 진행 보호 오토 | Side를 갱신하고 `valid` 유지, 복구 UI는 타이틀 |
| 쓰지 않음 | Side API를 호출하지 않으면 파일이 없어도 됨 |

API·레이아웃 정본은 [README.ko.md](../README.ko.md) Side 절이에요. Demo Title에는 Side를 슬롯 UI로 올리지 않아요.

## 의도적으로 두지 않은 것

- **레거시 허브 → 현 레이아웃 변환** — 이관은 타이틀·툴링 몫이에요. 레이아웃 패키지 범위 밖이에요.
- **Payload 스키마 마이그레이션** — 필드 rename·remap은 게임이 `schemaVersion` 등으로 처리해요.
- **타이머·Continue 분기·장르 if** — Side *레이아웃*은 제공하고, 제품 규칙은 타이틀이에요.

## 관련 링크

- [Save Layout (사이트)](https://monet5379.github.io/projects/save-layout/)
- [Blade Assault](https://monet5379.github.io/projects/blade-assault/) · [Dragon is Dead](https://monet5379.github.io/projects/dragon-is-dead/)
- [GameDataManager](https://github.com/monet5379/GameDataManager) — 같은 문제 의식의 선행 스케치
