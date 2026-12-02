# Save Layout — Agent Guide

```text
profile: personal
```

공개 패키지·실험용이다. Cursor는 **이 repo + unity-studio-kit** 멀티 루트로 연다.

| Kit | 경로 |
|-----|------|
| 공통 | `unity-studio-kit/docs/common/` · `.cursor/rules/common/` |
| 글쓰기 | `unity-studio-kit/docs/common/WritingGuide.md` |
| 프로필 | `unity-studio-kit/docs/personal/` · `.cursor/rules/personal/` |

## 프로젝트 개요

- **목적:** 프로필 슬롯 Main/Side/Meta Plain JSON 세이브 레이아웃 (`SaveLayoutApi`, 에디터 **Tools → Save Layout**)
- **Git 루트:** 이 저장소 최상단
- **Unity:** `./` (에셋은 repo 루트 `Assets/`)

## 레이아웃

```text
unity-save-layout/
├── AGENTS.md
├── README.md
├── docs/                                    ← README 그림과 Mermaid 원본
├── Packages/com.monet5379.save-layout/      ← UPM 패키지 (Runtime · Editor)
└── Assets/Demo/                             ← 놀이터. 비설치
```

패키지 코드는 **`Packages/com.monet5379.save-layout/`** 이 정본이다. `Assets/SaveLayout`으로 되돌리지 않는다. studio-kit [`PackageLayout.md`](https://github.com/monet5379/unity-studio-kit/blob/main/docs/personal/PackageLayout.md)는 여전히 `Assets/<PackageName>` 복사를 말할 수 있으므로, **이 repo에서는 AGENTS.md·루트 README가 우선**이다.

## 에이전트가 지킬 것

- Kit **common** + **personal**.
- **문서는 README와 AGENTS.md만** 둔다 (패키지 README · CHANGELOG 포함). motivation·Architecture·Overview 문서는 만들지 않는다 (Kit personal 대비 override). 용어집·ADR은 사용자가 요청할 때만.
- 외부 사이트 링크와 회사·타이틀 이름을 문서에 쓰지 않는다.
- `.meta` 생성·수정·삭제 금지 (Unity가 만든 뒤 커밋만).
- 커밋은 사용자 **명시 요청** 시에만. Kit CommitMessages — `type(scope): 한글 제목` + **본문(why) 필수**
- Demo를 출시 스키마·필수 설치 경로로 취급하지 않음. **이 repo**에서는 `Assets/Demo`만 쓰고 UPM Samples Import는 하지 않는다 (루트 README NOTE).
- 계약·불변조건 변경 시 README 먼저. 레이아웃·Side·실패 격리 동작 변경 시 `docs/diagrams/`·이미지 정본과 맞출 것.

## 이 repo만의 메모

- 네임스페이스: `SaveLayout` · Demo `SaveLayout.Demo` (asmdef 이름은 `SaveLayout.Runtime` / `SaveLayout.Editor` 유지)
- 의존: `com.unity.nuget.newtonsoft-json` **3.2.2** (패키지 `package.json` + 개발 manifest)
- Demo asmdef는 패키지 Runtime을 **GUID**로 참조한다 (`SaveLayout.Demo.asmdef`)

### 커밋 (이 repo)

| 항목 | 값 |
|------|-----|
| 언어 | 한글 |
| scope (정본) | `package`, `demo`, `docs` |
