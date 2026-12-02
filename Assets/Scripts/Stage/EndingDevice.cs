using LastBullet.Drawing;
using LastBullet.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastBullet.Stage
{
    // 미술관 완성 (2026-11-11 결말 보기 → 2026-12-02 이야기를 빼고 "미술관 완성"으로): 미술관 액자 9칸을 서로 다른 그림으로 다 채우면
    //  - 그 순간 "미술관 완성" 창(EndingGalleryPopup, 내가 그린 그림 전부)이 저절로 한 번 열린다.
    //  - 그 뒤에는 책상(GrandpaDesk) 앞에서 "[F] 내 그림 보기"로 다시 연다.
    //  - 9칸을 다 채우지 못했으면 안내도 안 뜨고 F도 듣지 않는다. 그림을 내려서 9개가 안 되면 다시 사라진다.
    // 붙일 곳: 미술관 GrandpaDesk (메뉴 LastBullet > Phase 94 결말 보기 만들기)
    public class EndingDevice : MonoBehaviour
    {
        [Tooltip("이 거리 안에서 F로 열 수 있다 (일기장 [E]와 같은 거리)")]
        [SerializeField] float range = 2.5f;

        [Tooltip("결말 창 (Canvas/EndingPopup)")]
        [SerializeField] PopupBase popup;

        [Tooltip("가까이 가면 켜지는 안내 (Canvas/Prompt_Ending, \"[F] 결말 보기\")")]
        [SerializeField] GameObject prompt;

        [Tooltip("같은 책상의 다른 창(일기장)이 열려 있으면 안내를 숨긴다")]
        [SerializeField] PopupBase otherPopup;

        Transform player;
        bool wasUnlocked; // 들어올 때 이미 완성이었는지 (이번에 9칸을 채운 순간에만 저절로 연다)

        // 결말을 볼 수 있는가: 액자 9칸에 서로 다른 그림이 다 걸렸을 때
        public static bool Unlocked => GalleryStore.DistinctCount() >= GalleryStore.SlotCount;

        void Start()
        {
            var playerObject = GameObject.FindWithTag("Player");
            if (playerObject != null)
                player = playerObject.transform;
            if (prompt != null)
                prompt.SetActive(false);
            wasUnlocked = Unlocked;
        }

        void Update()
        {
            if (player == null || popup == null || prompt == null)
                return;
            // 9번째 액자를 채운 순간: 액자 고르는 창이 닫히면 "미술관 완성" 창을 저절로 연다 (2026-12-02 사용자 요청)
            if (!wasUnlocked && !PopupBase.AnyOpen && Unlocked)
            {
                wasUnlocked = true;
                popup.Open();
                return;
            }
            Vector3 offset = player.position - transform.position;
            offset.y = 0f;
            bool busy = popup.IsOpen || (otherPopup != null && otherPopup.IsOpen) || PopupBase.AnyOpen;
            bool near = offset.magnitude <= range && !busy && Unlocked;
            prompt.SetActive(near);

            // 일시정지 중(Time.timeScale 0)에는 열리지 않게 한다
            if (near && Time.timeScale > 0f && Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
                popup.Open();
        }
    }
}
