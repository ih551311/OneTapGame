using LastBullet.Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LastBullet.UI
{
    // 강화 창 (미술관의 강화대에서 E로 연다, 2026-12-02 사용자 결정. 규칙은 Inventory/Upgrades.cs).
    // 줄 3개(총 피해 / 최대 체력 / 물감 폭탄 쿨다운)마다 단계, 효과(지금 → 다음), 값(색마다), [강화] 단추가 있다.
    // 물감 3색 중 하나라도 모자라거나 최대 단계면 단추가 잠긴다.
    // 배열은 UpgradeKind 순서(총 피해, 최대 체력, 폭탄 쿨다운)다.
    // 붙일 곳: Canvas/UpgradePopup (평소에는 꺼져 있다. 메뉴 LastBullet > Phase 106 강화대 만들기)
    public class UpgradePopup : PopupBase
    {
        [SerializeField] TMP_Text[] levelTexts;   // "2 / 5"
        [SerializeField] TMP_Text[] effectTexts;  // "100 → 110"
        [SerializeField] TMP_Text[] costTexts;    // "각 180"
        [SerializeField] Button[] buyButtons;
        [SerializeField] TMP_Text[] buttonLabels; // "강화" / "최대"

        protected override void OnFirstOpen()
        {
            for (int i = 0; i < buyButtons.Length; i++)
            {
                var kind = (UpgradeKind)i;
                buyButtons[i].onClick.AddListener(() => Upgrades.TryBuy(kind));
            }
            InventoryManager.Instance.Changed += Refresh;
        }

        protected override void OnOpened()
        {
            Refresh();
        }

        void OnDestroy()
        {
            if (InventoryManager.Exists)
                InventoryManager.Instance.Changed -= Refresh;
        }

        void Refresh()
        {
            for (int i = 0; i < buyButtons.Length; i++)
            {
                var kind = (UpgradeKind)i;
                int level = Upgrades.Level(kind);
                bool max = level >= Upgrades.MaxLevel;
                levelTexts[i].text = $"{level} / {Upgrades.MaxLevel}";
                effectTexts[i].text = max ? Effect(kind, level) : $"{Effect(kind, level)} → {Effect(kind, level + 1)}";
                costTexts[i].text = max ? "" : $"각 {Upgrades.Cost(kind)}";
                buttonLabels[i].text = max ? "최대" : "강화";
                buyButtons[i].interactable = Upgrades.CanBuy(kind);
            }
        }

        // 그 단계의 효과를 화면 글자로
        static string Effect(UpgradeKind kind, int level)
        {
            switch (kind)
            {
                case UpgradeKind.GunDamage: return $"x{Upgrades.DamageMultiplierAt(level):0.0}";
                case UpgradeKind.MaxHealth: return $"{Upgrades.MaxHpAt(level)}";
                default: return $"{Upgrades.BombCooldownAt(level):0}초";
            }
        }
    }
}
