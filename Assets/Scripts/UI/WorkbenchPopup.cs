using UnityEngine;
using UnityEngine.UI;

namespace LastBullet.UI
{
    // 작업대 창 (미술관의 작업대에서 E로 연다, 2026-12-02 사용자 요청: 종이 만들기와 강화를 한곳에서).
    // 단추 두 개 [종이 만들기] [강화]. 누르면 이 창을 닫고 그 창을 연다.
    // 붙일 곳: Canvas/WorkbenchPopup (평소에는 꺼져 있다. 메뉴 LastBullet > Phase 106 작업대에 강화 넣기)
    public class WorkbenchPopup : PopupBase
    {
        [SerializeField] Button paperButton;
        [SerializeField] Button upgradeButton;
        [SerializeField] PopupBase paperPopup;
        [SerializeField] PopupBase upgradePopup;

        protected override void OnFirstOpen()
        {
            paperButton.onClick.AddListener(() => Switch(paperPopup));
            upgradeButton.onClick.AddListener(() => Switch(upgradePopup));
        }

        // 다음 창을 먼저 열고 이 창을 닫는다 (사이에 열린 창이 하나도 없으면 플레이어 조작이 잠깐 풀린다)
        void Switch(PopupBase next)
        {
            next.Open();
            Close();
        }
    }
}
