# Save Layout

Unity용 **프로필 세이브 레이아웃** UPM 패키지예요. 슬롯당 Main 파일 1개, 선택적 Side 레인, 공유 Meta를 `Application.persistentDataPath` 아래 Plain JSON으로 다뤄요.

## 요구 사항

- Unity **6000.3** 이상
- **Newtonsoft.Json** — `package.json`이 `com.unity.nuget.newtonsoft-json` **3.2.2**를 의존하므로 Package Manager가 자동으로 가져와요.

## 설치

### Git URL (권장)

1. **Window → Package Manager → + → Install package from git URL**
2. 아래 URL 입력:

```text
https://github.com/monet5379/unity-save-layout.git?path=/Packages/com.monet5379.save-layout#main
```

`#v0.1.0` 같은 태그 pin은 GitHub에 해당 태그를 push한 뒤에만 동작해요. 릴리스 전에는 `#main` 또는 커밋 SHA를 쓰세요.

### 로컬 임베디드

이 레포의 `Packages/com.monet5379.save-layout` 폴더를 Unity 프로젝트 `Packages/` 아래에 두면 Package Manager **In Project**에 **Save Layout**으로 표시돼요.

## asmdef 참조

게임 코드가 **자체 asmdef** 안에 있으면 그 asmdef가 **`SaveLayout.Runtime`**을 참조해야 해요 (Inspector **Assembly Definition References**에 추가). asmdef 없이 `Assets/` 기본 어셈블리만 쓰면 `autoReferenced`로 자동 참조돼요.

에디터 전용 툴은 **`SaveLayout.Editor`**를 참조할 수 있어요 (플레이어 빌드에는 포함되지 않음).

## 사용

- Runtime API: `SaveLayoutApi`, `SaveService`, `LoadWithRecovery` 등 — 네임스페이스 `SaveLayout`.
- 에디터: **Tools → Save Layout** — Meta·Profile·Side 경로 열기/삭제 (Dev vs Release).

직렬화는 Newtonsoft.Json을 사용해요. 슬롯 격리, Side 레인, pending 저장 등 계약·불변조건은 [GitHub 레포 README](https://github.com/monet5379/unity-save-layout) 및 `docs/`를 참고하세요.

## Demo

개발용 [GitHub 레포](https://github.com/monet5379/unity-save-layout)는 `Assets/Demo` 놀이터만 두고, Demo는 패키지 설치 대상이 아니에요.

## License

[MIT](https://github.com/monet5379/unity-save-layout/blob/main/LICENSE)
