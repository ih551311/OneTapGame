# 물감 강화 설계 (Phase 106)

2026-12-02 사용자 결정. 모은 물감을 미술관의 강화대에서 써서 캐릭터를 영구히 강하게 한다.
기획서 1.2에서 뺀 것은 한 판 동안만 강해지는 일시 강화(로그라이트)이고, 이것은 저장되는 영구 강화다.

> **바뀐 점 (2026-12-02 사용자 요청)**: 강화대를 따로 두지 않는다. 종이 합성대의 이름을 **작업대**로 바꾸고, E를 누르면 단추 두 개 [종이 만들기] [강화]가 있는 선택 창(`WorkbenchPopup`)이 뜬다. 메뉴 이름은 `LastBullet > Phase 106 작업대에 강화 넣기`(`Phase106WorkbenchSetup.cs`). 아래 2장의 `UpgradeTable`·`Prompt_Upgrade`·`UpgradeTable.mat`는 만들지 않는다.

## 1. 규칙

강화는 3종, 각 5단계. 시작(0단계)은 지금보다 약하고 2단계에서 지금 세기가 된다. 숫자는 모두 **(기본값)**.

| 강화 | 쓰는 물감 (맵) | 0단계 | 단계마다 | 2단계 (= 지금) | 5단계 |
|---|---|---|---|---|---|
| 총 피해 | 빨강·주황·노랑 (숲) | ×0.8 | +0.1 | ×1.0 | ×1.3 |
| 최대 체력 | 초록·파랑·보라 (성 마을) | 80 | +10 | 100 | 130 |
| 물감 폭탄 쿨다운 | 핑크·하양·검정 (사막) | 17초 | -1초 | 15초 | 12초 |

- **총 피해는 배율**이다. 소총(한 발 10)은 8 → 13, 바주카(중심 90)는 72 → 117이 된다. 소총만 낮추면 바주카가 상대적으로 너무 세지기 때문에 둘 다 같은 배율을 쓴다. 물감 폭탄 피해는 그대로 둔다.
- **값**: n단계로 올릴 때 그 강화의 3색을 각각 `60 × n`씩 낸다 (60, 120, 180, 240, 300). 색마다 합계 900. 한 색 최대 보관량이 500이라 마지막 단계(300)도 낼 수 있다.
- 3색 중 하나라도 모자라면 [강화] 단추가 잠긴다. 환불은 없다.
- 강화는 미술관에서만 한다. 전투 맵은 들어갈 때 값을 한 번 읽는다 (전투 중에 바뀔 일이 없다).
- 결말의 "처음부터 다시"를 하면 0단계로 돌아간다.
- 이미 있는 저장 파일은 단계 칸이 없어서 0단계로 읽힌다 (전보다 약해진다. 출시 전이라 그대로 둔다).

참고 수치: 적 한 마리가 그 맵 3색 중 하나를 25 준다 (`EnemyDrop`, 머리로 처치하면 1.5배, 작은 분열체는 12). 보스는 3색을 각 150 준다. 한 강화를 끝까지 올리는 데 물감 2,700(몸으로만 잡으면 약 108마리)이 든다. 그림은 256×256 종이를 가장 굵은 펜으로 다 칠하면 약 650이 든다 (`PaintBoardPopup.PaintPerPixelArea` 0.01).

## 2. 코드

### 새 파일

**`Assets/Scripts/Inventory/Upgrades.cs`** — 규칙 전부를 한곳에 둔다 (static class, `LastBullet.Inventory`).

```csharp
public enum UpgradeKind { GunDamage, MaxHealth, BombCooldown }

public static class Upgrades
{
    public const int MaxLevel = 5;
    public static int Level(UpgradeKind kind);          // SaveManager.Data에서 읽는다
    public static int Cost(UpgradeKind kind);           // 다음 단계 값 (색 하나당). 최대 단계면 0
    public static IReadOnlyList<PaintColor> Colors(UpgradeKind kind); // StageColors.For(그 맵 씬 이름)
    public static bool CanBuy(UpgradeKind kind);
    public static bool TryBuy(UpgradeKind kind);        // 물감 3색을 쓰고 단계 +1, 저장

    public static float DamageMultiplier; // 0.8 + 0.1 × 단계
    public static int MaxHp;              // 80 + 10 × 단계
    public static float BombCooldown;     // 17 - 단계
}
```

`TryBuy`는 먼저 `CanBuy`로 3색을 모두 확인하고(중간에 실패하지 않게), **단계를 먼저 올린 뒤** `InventoryManager.SpendPaint`를 3번 부르고 `CommitToSave()`로 한 번 저장한다. `SpendPaint`가 부를 때마다 `Changed`를 알리기 때문에, 단계를 나중에 올리면 창이 옛 단계로 다시 그려진다. 성공하면 `GameSfx.Kind.Craft` 소리를 낸다.

**`Assets/Scripts/UI/UpgradePopup.cs`** — `PopupBase`를 상속. 줄 3개, 줄마다 이름 / 단계 "2 / 5" / 효과 "100 → 110" / 값(물감 아이콘 3개 + 숫자) / [강화] 단추. `InventoryManager.Changed`를 듣고 다시 그린다 (`PaperCraftPopup`과 같은 방식).

**`Assets/Editor/LastBullet/Phase106UpgradeTableSetup.cs`** — 메뉴 `LastBullet > Phase 106 강화대 만들기`. 미술관 씬에 만든다. 본보기는 `Phase77WardrobeDoorsSetup`·`Phase74StorySignSetup`이다 (`Phase5CraftSetup`은 글자를 PNG로 넣던 옛 방식이고 그 그림들은 Phase 39에서 없어져서 쓰지 않는다). 이미 있으면 지우고 다시 만들어서, 다시 실행해도 같게 한다 (사용자가 옮긴 위치는 유지).
- `UpgradeTable` (`InteractDevice`) + 자식 `Model` (전용 머티리얼 `Assets/Materials/UpgradeTable.mat`). 위치는 종이 합성대 옆, 사용자가 Scene 창에서 옮긴다.
- `Canvas/Prompt_Upgrade` ("[E] 강화"): `Canvas/Prompt_Story`를 복사한 TMP 글자. `Canvas/UpgradePopup`.
- 글자는 모두 TMP, 창 배경·단추·물감 아이콘은 이미 있는 그림을 쓴다 (새 PNG 없음). `docs/ART_SLOTS.md`에 강화대 머티리얼을 추가한다.

### 고치는 파일

| 파일 | 바꾸는 것 |
|---|---|
| `Core/SaveManager.cs` | `SaveData`에 `upgradeGun`, `upgradeHealth`, `upgradeBomb` (int) 추가. `ResetProgress`는 새 `SaveData`를 만들므로 고치지 않아도 0이 된다 |
| `Combat/AutoGun.cs` | 맞힐 때 `damage * Upgrades.DamageMultiplier` |
| `Combat/BazookaWeapon.cs` | 범위 피해에 같은 배율 |
| `Player/PlayerHealth.cs` | `Awake`에서 `Hp = maxHp` 줄 앞에 `maxHp = Upgrades.MaxHp`. 주석의 "최대 100"도 고친다 |
| `Player/PaintBombSkill.cs` | `Awake`에서 `cooldown = Upgrades.BombCooldown`. 주석의 쿨다운 15초도 고친다 |

## 3. 순서 (하나 끝나면 확인하고 다음)

1. **규칙과 적용**: `Upgrades.cs`, 저장 칸, 위 4곳 적용. 확인: 숲에서 0단계일 때 체력 80, 소총 한 발 8, 폭탄 쿨다운 17초. 저장 파일의 단계를 손으로 2로 바꾸면 지금 값(100 / 10 / 15초). **사용자가 0단계로 숲을 보스까지 직접 해 보고** 너무 답답하지 않은지 본다 (오래 싸우면 `BattleDifficulty`로 적 체력이 최대 +40% 더 오른다).
2. **강화대와 창**: 메뉴 Phase 106. 로딩 팁(`LoadingScreen`의 목록)에 "미술관 강화대에서 물감으로 강해질 수 있다"는 한 줄을 넣는다 (처음에 약한 이유를 알 수 있게). 확인: 물감이 모자라면 단추가 잠김, 사면 3색이 줄고 단계가 오름, 게임을 껐다 켜도 유지, 5단계에서 단추가 "최대"로 잠김, "처음부터 다시" 뒤 0단계.
3. **문서**: `ART_SLOTS.md`, `PROGRESS_SUMMARY.md`, `SESSION_HANDOFF.md`, 기획서에 한 줄.

확인할 때 쓴 물감·단계는 저장 폴더를 백업했다가 되돌린다.

## 4. 하지 않는 것

- 환불, 단계 내리기
- 강화 종류 추가 (탄창, 이동 속도 등)
- 길 안내(`TutorialGuide`)에 강화대 단계 추가 — 써 보고 필요하면 그때 넣는다
- 강화대 전용 3D 모델 (임시 상자. 사용자가 3ds Max 모델로 바꿀 자리만 둔다)
