# Sts2SilkenTressBackport

> ## ⚠️ 지원 종료 — 더 이상 필요 없음 (게임 `0.107` 부터)
> 슬레이 더 스파이어 2 stable 브랜치가 **`0.107` (Steam 빌드 `23811903`)** 에 도달하면서 **비단 머리칼이 stable 빌드에 네이티브로 포함**되었습니다. 따라서 이 백포트는 불필요해졌습니다. `0.107` 이상에서 설치돼 있어도 모드가 **바닐라 유물을 감지해 자동으로 비활성화**됩니다 (no-op — 유지/삭제 모두 안전). 추가 업데이트 계획은 없으며, 기록 보존 및 `0.107` 이전 빌드 사용자를 위해 저장소를 유지합니다.

베타 (`v0.105.x`) 에 추가된 **비단 머리칼 (Silken Tress)** 유물을 현재 stable 빌드로 백포트해, stable 플레이어가 Neow 에서 받을 수 있게 하는 Slay the Spire 2 모드.

🇺🇸 [English README](README.md)

## 동작

베타 `v0.105.x` 는 다음 카드 보상의 모든 카드에 **호화 (Glam)** 인챈트를 부착하는 Ancient 등급 신규 유물 **비단 머리칼** 을 도입했어요. `SilkenTress` 클래스는 베타 `sts2.dll` 에만 존재하므로 stable 플레이어는 절대 만날 수 없음.

이 모드는 stable 의 공개 API 만 써서 유물을 재구현 (`SilkenTressBackport`), reflection auto-discovery 로 `ModelDb` 에 등록, `EventRelicPool` 에 추가, 그리고 Neow 의 positive 옵션 풀에 한 줄 더 추가해 베타와 동일한 확률로 Neow 에서 등장하게 만듭니다.

`Glam` 인챈트 자체는 stable 에 이미 존재하므로 vanilla `Glam` 을 그대로 사용 — 재구현 없음.

## 호환성

| 빌드 | 동작 |
|---|---|
| Stable (`SilkenTress` 없음) | mod 가 backport 유물 + Neow 옵션 주입. |
| Beta (`SilkenTress` 존재) | `Type.GetType(...)` 으로 vanilla 타입 감지 → **모든 Harmony 패치 자동 skip**. no-op, 중복 옵션 없음. 채널 전환 시 그대로 설치된 채로 둬도 안전. |

## 실행 모드 (`MainFile.ForceTestMode`)

`Sts2SilkenTressBackportCode/MainFile.cs` 에 토글 한 개:

```csharp
public const bool ForceTestMode = false;
```

- **`false`** (기본, 자연 모드) — Neow 의 `PositiveOptions` 후보 풀에 추가. 게임이 평소처럼 셔플해서 15개 중 2개를 뽑으므로 베타의 자연 확률 (~ 2/15) 로 등장. 모드의 본래 의도 — 베타와 동일한 플레이를 stable 에서 재현.
- **`true`** (테스트 모드) — Neow 옵션에 **무조건 1개** 추가. Neow 를 매번 다시 안 굴려도 빠르게 검증할 때.

값 바꾸고 `dotnet build -c Debug` 재실행 → 다음 게임 부팅 시 적용.

## 설치

1. 최신 release zip 다운로드.
2. `Sts2SilkenTressBackport` 폴더를 `<Slay the Spire 2 설치 경로>/mods/` 에 복사.
3. **stable** 채널에서 게임 실행 → 새 런 → Neow 에서 "비단 머리칼을 받는다." 옵션이 확률에 따라 등장.

## 리포지토리 구조

```
Sts2SilkenTressBackport/
├── Sts2SilkenTressBackport.csproj       # DLL 빌드, dll+json+pck 를 <sts2>/mods/ 로 복사
├── Sts2SilkenTressBackport.json         # 모드 매니페스트 (has_pck: true, has_dll: true)
├── Sts2SilkenTressBackport.pck          # 사전 빌드된 PCK, 베타 추출 silken_tress 자원 포함
├── Sts2SilkenTressBackportCode/
│   ├── MainFile.cs                       # 초기화, ForceTestMode 토글, vanilla 감지
│   ├── Models/SilkenTressBackport.cs    # RelicModel 구현, Ancient 등급
│   └── Patches/
│       ├── NeowPositiveOptionsPatch.cs  # Neow.PositiveOptions getter postfix — 풀 확장
│       ├── NeowForceOptionPatch.cs      # Neow.GenerateInitialOptions postfix — 무조건 추가
│       └── LocPatch.cs                  # LocManager.SetLanguage postfix — ko/en 문자열 주입
├── extracted/                            # 베타 pck 에서 추출한 .ctex + .import (build_pck.py 입력)
└── scripts/
    ├── extract_pck.py                   # SlayTheSpire2.pck v3 순회 후 silken_tress 자원 덤프
    └── build_pck.py                     # 추출 자원을 모드 PCK 로 재패킹
```

## 소스에서 빌드

모드 PCK 는 사전 빌드됨 (`Sts2SilkenTressBackport.pck` 가 리포 루트). 베타 게임 파일로부터 재빌드하려면:

```powershell
# 1. Steam → beta 채널로 전환. SlayTheSpire2.pck 에 silken_tress 자원이 있어야 함.
# 2. 추출:
python scripts/extract_pck.py
# extracted/ 에 .ctex 텍스처 + .import 메타데이터 저장.

# 3. 모드 PCK 재패킹:
python scripts/build_pck.py
# Sts2SilkenTressBackport.pck 갱신.

# 4. DLL 빌드 + <sts2>/mods/Sts2SilkenTressBackport/ 자동 배포:
dotnet build -c Debug

# 5. Steam → stable 으로 전환해 테스트.
```

코드/텍스트만 손보고 자산 재추출이 불필요하면 4단계만 실행.

### PCK 포맷 노트

Godot 4.5 PCK v3 는 디렉토리 인덱스를 **파일 끝**에 두고, 헤더 오프셋 `0x20` 에 그 절대 위치 `dir_offset` 을 저장. `scripts/extract_pck.py` / `scripts/build_pck.py` 둘 다 이 layout 구현 (게임 본체 PCK + Sts2IroncladFX 모드 PCK 와 동일 포맷).

## 자원 해석 방식

stable 의 relic atlas 에 `silken_tress.tres` 가 없어 작은 아이콘은 원래라면 missing. 그런데 `RelicModel.ResolvedBigIconPath` 가 이미 베타 fallback chain 을 가짐:

1. `relics/{IconBaseName}.png` (vanilla `BigIconPath`) — stable 에 없음.
2. `relics/beta/{IconBaseName}.png` (vanilla `BigBetaIconPath`) — **모드 PCK 에 동봉** (`images/relics/beta/silken_tress.png`).
3. `powers/missing_power.png` (마지막 fallback).

모드 PCK 는 부팅 시 `ProjectSettings.LoadResourcePack` 으로 마운트되어 베타 fallback 경로가 매칭됨 → Neow 옵션 아트와 보유 유물 상세 패널에 BigIcon 정상 표시. 보유 유물 트레이의 작은 atlas 썸네일은 빈 칸 — 베타 빌드도 atlas 항목이 아직 없어 동일 제약.

## 로컬라이제이션

| 키 | English | 한국어 |
|---|---|---|
| `SILKEN_TRESS_BACKPORT.title` | Silken Tress | 비단 머리칼 |
| `SILKEN_TRESS_BACKPORT.description` | `[gold]Enchant[/gold] your next card reward with [purple]Glam[/purple].` | `다음 카드 보상에 [purple]호화[/purple]를 [gold]인챈트[/gold]합니다.` |
| `SILKEN_TRESS_BACKPORT.flavor` | Combed at the bottom of the spire. | 탑의 가장 깊은 곳에서 빗질당한 머리칼. |
| `NEOW.pages.INITIAL.options.SILKEN_TRESS_BACKPORT` | Take the Silken Tress. | 비단 머리칼을 받는다. |

vanilla GLITTER 의 BBCode 패턴 (`[gold]...[/gold]`, `[purple]...[/purple]`) 차용. `LocManager.SetLanguage` Harmony postfix 로 주입 (인게임에서 언어 변경 시 자동 재적용).

다른 언어는 영어로 fallback.

## 제약

- **베타 v0.105.x 도 `silken_tress.tres` atlas 항목이 아직 없음** — stable 의 이 모드든, 베타 본체든 보유 유물 트레이 작은 아이콘은 빈 칸. 베타의 공식 atlas 업데이트가 풀리면 자동 해소.
- 베타의 `localization/{lang}/relics.json` 에 `SILKEN_TRESS.*` 키가 **아직 없어서** (베타 빌드도 텍스트 미확정) vanilla GLITTER 의 표현 패턴 차용. 공식 번역이 들어오면 키 동기화 필요.

## 라이선스

MIT — `LICENSE` 참조.

코드는 MegaCrit 의 공개 모딩 API (`AbstractModel`, `RelicModel`, `ModHelper`, Harmony) 만 대상으로 한 원본 작성. 동봉된 자산 (`silken_tress.ctex` 및 관련 import 파일) 은 베타 `SlayTheSpire2.pck` 에서 추출한 것으로 MegaCrit 의 IP — 베타 정식 출시 전 stable 플레이어가 미리 체험할 수 있게 하는 backport 다리 역할로만 포함. MegaCrit 이 이의를 제기하면 자산은 즉시 제거.
