using UnityEngine;

namespace LastBullet.Player
{
    // 1인칭 고정 (2026-11-26 사용자 요청: 3인칭을 아예 없애고 1인칭으로만 만든다. 캐릭터 모델도 지웠다).
    //  - 예전에는 마우스 휠로 3인칭 ↔ 1인칭을 바꿨지만, 이제 늘 1인칭이다. 휠 입력은 받지 않는다.
    //  - 숨길 캐릭터 모습이 없으므로 하는 일이 없다. Zoom(항상 1)과 IsFirstPerson(항상 true)을 AimController·FirstPersonGun·GunEffects가 읽으므로 남겨 둔다.
    // 붙일 곳: Player (메뉴 LastBullet > Phase 42 카메라 줌 넣기)
    public class CameraZoom : MonoBehaviour
    {
        public float Zoom => 1f;
        public bool IsFirstPerson => true;

        // 예전 거울 반사 코드(PlanarMirror)가 부르던 함수. 이제 거울은 블랙홀이라 아무 일도 하지 않는다.
        public void SetMirrorView(bool on)
        {
        }
    }
}
