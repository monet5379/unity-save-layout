# Changelog

이 파일은 [Semantic Versioning](https://semver.org/) 형식을 따른다.

## [Unreleased]

## [0.1.0] - 2026-10-30

### Added

- UPM 패키지 `com.monet5379.save-layout` — Runtime(`SaveLayout.Runtime`) + Editor(`SaveLayout.Editor`) asmdef.
- 프로필 슬롯 Main / Side / Meta Plain JSON 레이아웃, 복구·백업, 에디터 **Tools → Save Layout** 창.

### Changed

- **Breaking (레포 레이아웃):** 패키지 코드 경로가 `Assets/SaveLayout`에서 `Packages/com.monet5379.save-layout`로 옮겨졌다. 소비 프로젝트는 Git URL 또는 `Packages/` 임베디드로 설치한다.

### Notes

- Git URL pin (태그 push 후): `https://github.com/monet5379/unity-save-layout.git?path=/Packages/com.monet5379.save-layout#v0.1.0`
- 태그 전에는 `#main` 또는 커밋 SHA를 사용한다.
