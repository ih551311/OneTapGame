using System.Collections.Generic;
using UnityEngine;

namespace LastBullet.Player
{
    // 1인칭 고정 (2026-11-26 사용자 요청: 3인칭을 아예 없애고 1인칭으로만 만든다).
    //  - 예전에는 마우스 휠로 3인칭 ↔ 1인칭을 바꿨지만, 이제 늘 1인칭이다. 휠 입력은 받지 않는다.
    //  - 내 캐릭터 모습(몸·옷·무기)은 늘 숨긴다 (그림자는 남는다). 카메라는 머리 높이에 놓인다.
    //  - 죽어도 1인칭을 유지한다.
    //  - Zoom 값(항상 1)과 IsFirstPerson(항상 true)은 AimController·FirstPersonGun·GunEffects가 읽으므로 그대로 둔다.
    // 붙일 곳: Player (메뉴 LastBullet > Phase 42 카메라 줌 넣기)
    public class CameraZoom : MonoBehaviour
    {
        // 항상 1인칭이라 1이다 (다른 스크립트가 읽는 값)
        public float Zoom => 1f;
        public bool IsFirstPerson => true;

        readonly List<Renderer> renderers = new List<Renderer>();
        readonly List<UnityEngine.Rendering.ShadowCastingMode> originalShadows = new List<UnityEngine.Rendering.ShadowCastingMode>();
        bool hidden;

        void Awake()
        {
            foreach (var r in GetComponentsInChildren<Renderer>(true))
            {
                if (r is ParticleSystemRenderer || r is TrailRenderer || r is LineRenderer)
                    continue; // 모습(몸·옷·무기)만 숨긴다. 총알 선 같은 효과는 그대로
                renderers.Add(r);
                originalShadows.Add(r.shadowCastingMode);
            }
        }

        // 켜질 때마다 숨긴다 (조작 잠금 등으로 꺼졌다 켜져도 내 모습이 다시 보이지 않게)
        void OnEnable()
        {
            SetHidden(true);
        }

        void OnDisable()
        {
            SetHidden(false);
        }

        // 거울(PlanarMirror)이 반사 그림을 찍는 동안만 내 모습을 다시 보이게 한다 (1인칭에서도 거울에는 내가 비쳐야 한다)
        public void SetMirrorView(bool on)
        {
            if (!hidden)
                return;
            for (int i = 0; i < renderers.Count; i++)
            {
                if (renderers[i] == null)
                    continue;
                renderers[i].shadowCastingMode = on ? originalShadows[i] : UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
            }
        }

        void SetHidden(bool hide)
        {
            if (hide == hidden)
                return;
            hidden = hide;
            for (int i = 0; i < renderers.Count; i++)
            {
                if (renderers[i] == null)
                    continue;
                renderers[i].shadowCastingMode = hide ? UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly : originalShadows[i];
            }
        }

    }
}
