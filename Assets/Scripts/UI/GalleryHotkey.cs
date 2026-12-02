using UnityEngine;
using UnityEngine.InputSystem;

namespace LastBullet.UI
{
    // Tab을 누르면 "내 그림" 창이 열리고, 한 번 더 누르면 닫힌다 (2026-12-02 사용자 요청: "탭에 내 그림들 뜨게").
    //  - 다른 창이 열려 있거나 일시정지 중이면 열지 않는다.
    // 붙일 곳: 미술관 씬의 GalleryHotkey 오브젝트 (popup = Canvas/GalleryPopup. 메뉴 LastBullet > Phase 114 Tab으로 내 그림 보기)
    public class GalleryHotkey : MonoBehaviour
    {
        [Tooltip("Tab으로 여닫을 창 (보기 전용 내 그림 창)")]
        [SerializeField] PopupBase popup;

        void Update()
        {
            if (popup == null || Keyboard.current == null || !Keyboard.current.tabKey.wasPressedThisFrame)
                return;
            if (popup.IsOpen)
                popup.Close();
            else if (!PopupBase.AnyOpen && Time.timeScale > 0f)
                popup.Open();
        }
    }
}
