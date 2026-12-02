using System.Collections.Generic;
using LastBullet.Core;
using LastBullet.Stage;
using UnityEngine;

namespace LastBullet.Inventory
{
    // 물감 강화의 종류 (2026-12-02 사용자 결정, 설계: docs/PAINT_UPGRADE_DESIGN.md)
    public enum UpgradeKind { GunDamage, MaxHealth, BombCooldown }

    // 물감 강화의 규칙을 모아 둔 곳. 단계는 save.json에 저장된다 (SaveData.upgradeGun 등).
    //  - 강화 3종, 각 5단계. 0단계는 약하게 시작하고 2단계에서 예전 세기(피해 ×1.0, 체력 100, 쿨다운 15초)가 된다.
    //  - n단계로 올릴 때 그 강화의 물감 3색을 각각 60 × n씩 낸다 (60, 120, 180, 240, 300). 환불은 없다.
    //  - 총 피해 = 숲 물감, 최대 체력 = 성 마을 물감, 물감 폭탄 쿨다운 = 사막 물감.
    //  - 전투 맵은 들어갈 때 값을 한 번 읽는다 (강화는 미술관에서만 한다).
    // 숫자를 바꾸고 싶으면 이 파일의 숫자만 고치면 된다. (기본값)
    public static class Upgrades
    {
        public const int MaxLevel = 5;
        const int CostPerLevel = 60;

        public static int Level(UpgradeKind kind)
        {
            var save = SaveManager.Data;
            int level = kind == UpgradeKind.GunDamage ? save.upgradeGun
                : kind == UpgradeKind.MaxHealth ? save.upgradeHealth
                : save.upgradeBomb;
            return Mathf.Clamp(level, 0, MaxLevel);
        }

        // 소총·바주카 피해에 곱하는 배율: 0.8 → 1.3
        public static float DamageMultiplier => DamageMultiplierAt(Level(UpgradeKind.GunDamage));

        // 최대 체력: 80 → 130
        public static int MaxHp => MaxHpAt(Level(UpgradeKind.MaxHealth));

        // 물감 폭탄 쿨다운(초): 17 → 12
        public static float BombCooldown => BombCooldownAt(Level(UpgradeKind.BombCooldown));

        // 단계별 값 (강화 창이 "지금 → 다음"을 보여 줄 때도 쓴다)
        public static float DamageMultiplierAt(int level) => 0.8f + 0.1f * level;
        public static int MaxHpAt(int level) => 80 + 10 * level;
        public static float BombCooldownAt(int level) => 17f - level;

        // 다음 단계로 올리는 값 (색 하나당). 이미 최대 단계면 0
        public static int Cost(UpgradeKind kind)
        {
            int level = Level(kind);
            return level >= MaxLevel ? 0 : CostPerLevel * (level + 1);
        }

        // 이 강화에 쓰는 물감 3색 (그 맵에서 나오는 색)
        public static IReadOnlyList<PaintColor> Colors(UpgradeKind kind)
        {
            return StageColors.For(kind == UpgradeKind.GunDamage ? SceneNames.Forest
                : kind == UpgradeKind.MaxHealth ? SceneNames.CastleVillage
                : SceneNames.Desert);
        }

        public static bool CanBuy(UpgradeKind kind)
        {
            if (Level(kind) >= MaxLevel)
                return false;
            int cost = Cost(kind);
            foreach (var color in Colors(kind))
                if (InventoryManager.Instance.GetPaint(color) < cost)
                    return false;
            return true;
        }

        // 물감 3색을 쓰고 단계를 하나 올린 뒤 저장한다. 최대 단계이거나 물감이 모자라면 false.
        public static bool TryBuy(UpgradeKind kind)
        {
            if (!CanBuy(kind))
                return false;
            int cost = Cost(kind);

            // 단계를 먼저 올린다: SpendPaint가 부를 때마다 화면에 알리므로, 나중에 올리면 창이 옛 단계로 다시 그려진다
            var save = SaveManager.Data;
            if (kind == UpgradeKind.GunDamage) save.upgradeGun++;
            else if (kind == UpgradeKind.MaxHealth) save.upgradeHealth++;
            else save.upgradeBomb++;

            foreach (var color in Colors(kind))
                InventoryManager.Instance.SpendPaint(color, cost);
            InventoryManager.Instance.CommitToSave();
            Debug.Log($"[강화] {kind} {Level(kind)}단계 (색마다 물감 {cost} 사용)");
            LastBullet.Audio.GameSfx.Play(LastBullet.Audio.GameSfx.Kind.Upgrade);
            return true;
        }
    }
}
