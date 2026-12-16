# AI Work Guide

작업을 시작하기 전에 이 문서와 저장소 루트의 `README.md`, `CHANGELOG.txt`를 읽는다. RimWorld 공통 빌드·버전·경로 규칙은 [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)를 따른다.

## 프로젝트
- 모드명: Lilly - Fully Automatic Defaults
- PackageId: `Lilly.FullyAutomaticDefaults`
- 대상: RimWorld 1.7
- 어셈블리: `Lilly.FullyAutomaticDefaults.dll`
- Harmony ID: `Lilly.FullyAutomaticDefaults`
- 원본 모드: `Jeremie.Fully.Automatic.GrowingZone`, `Jeremie.Fully.Automatic.Hydroponics`

## 기능
모드 옵션에 6개 독립 체크박스를 제공하며 전부 기본값은 켜짐(true)이다.
- FullyAutomaticGrowingZone: 자동 파종, 자동 수확, 자동 저장
- FullyAutomaticHydroponics: 자동 파종, 자동 수확, 자동 저장
- Sync Sow는 변경하지 않는다.

옵션은 신규 개체의 기본값이다. 기존 저장 파일의 구역별/건물별 사용자가 조정한 설정은 덮어쓰지 않는다.

## 구현 위치
- `Source/Mod.cs`: 모드 초기화 및 옵션 창.
- `Source/FullyAutomaticDefaultsSettings.cs`: 6개 옵션의 저장과 UI.
- `Source/Patches.cs`: Harmony 패치 등록 및 원본 타입 탐색.
- `Source/Patch_GrowingZoneDefaults.cs`: `Zone_Growing.AddCell(IntVec3)` 후 신규 구역의 자동화 HashSet을 구성하고 초기 파종 셀을 큐에 넣는다. 원본 매니저는 문자열 타입명 `FullyAutomaticGrowingZone.FullyAutomaticGrowingZoneManager`으로 찾아 리플렉션으로 접근한다.
- `Source/Patch_HydroponicsDefaults.cs`: 원본 컴포넌트의 `PostPostMake` 후 신규 인스턴스의 세 필드를 설정한다. 원본 타입은 문자열 타입명 `FullyAutoHydroponicsThingComp.ThingComp_FullyAutoHydroponics`으로 찾아 리플렉션으로 접근한다.
- 원본 모드 DLL은 빌드 참조로 요구하지 않는다. About.xml에는 원본 패키지 의존성이 선언되어 있다.

## 주의사항과 테스트
- RimWorld 1.7만 대상으로 한다.
- 경로 하드코딩 금지. Build.bat은 모드 루트 기준 상대경로만 사용하고, csproj는 `$(MSBuildProjectDirectory)\..\..\..`에서 게임 루트를 계산한다.
- 빌드 출력은 `Assemblies/Lilly.FullyAutomaticDefaults.dll`.
- 새 재배 구역을 만들고 각 옵션 조합별로 토글이 반영되는지 확인한다.
- 새 수경재배기를 건설해 세 설정이 각각 반영되는지 확인한다.
- 기존 저장 구역/수경재배기의 수동 설정이 로드 후 보존되는지 확인한다.
- 옵션을 끈 상태로 새 개체를 만들었을 때 해당 기능이 꺼져 있는지 확인한다.
- 실제 게임 테스트 전까지 런타임 호환성을 확정했다고 보고하지 않는다.
- 커밋마다 CHANGELOG.txt를 갱신하고, About.xml의 patch 버전은 기본 브랜치 전체 커밋 수와 맞춘다. 기능 추가/제거 시 minor 버전도 올린다.
