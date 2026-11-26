using LastBullet.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LastBullet.EditorTools
{
    // 플레이어 캐릭터(3인칭 모델)를 지운다 (2026-11-26 사용자 요청: 3인칭 캐릭터가 못생겨서 1인칭 게임으로 만든다).
    //   미술관·숲·성 마을·사막의 Player에서:
    //   - 자식 Model(캐릭터 몸과 손 아래 3인칭 총·바주카)을 지운다.
    //   - 캐릭터 동작 컴포넌트(옛 PlayerAnimator)가 붙어 있으면 뗀다.
    //   카메라 자리(CameraTarget), 충돌(CharacterController), 1인칭 팔·총(Main Camera/FirstPersonGun)은 그대로 둔다.
    // 다시 실행해도 같은 결과다 (이미 지웠으면 아무 일도 하지 않는다). 메뉴: LastBullet > Phase 104 캐릭터 지우기 (1인칭 전용)
    public static class Phase104RemoveCharacterSetup
    {
        static readonly string[] Scenes =
        {
            "Assets/Scenes/1_Museum.unity",
            "Assets/Scenes/2_Forest.unity",
            "Assets/Scenes/3_CastleVillage.unity",
            "Assets/Scenes/4_Desert.unity",
        };

        [MenuItem("LastBullet/Phase 104 캐릭터 지우기 (1인칭 전용)")]
        static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            foreach (var path in Scenes)
            {
                var scene = EditorSceneManager.OpenScene(path);
                var health = Object.FindFirstObjectByType<PlayerHealth>(FindObjectsInactive.Include);
                if (health == null)
                {
                    Debug.LogWarning($"[LastBullet] {scene.name}: Player를 찾지 못해 건너뜀");
                    continue;
                }
                var player = health.gameObject;

                int removed = 0;
                var model = player.transform.Find("Model");
                if (model != null)
                {
                    Object.DestroyImmediate(model.gameObject);
                    removed++;
                }
                // 모델이 없어도 동작 컴포넌트가 남아 있으면 오류가 나므로 이름으로 찾아 뗀다 (스크립트를 지운 뒤에는 Missing 으로 남는다)
                removed += GameObjectUtility.RemoveMonoBehavioursWithMissingScript(player);

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log($"[LastBullet] {scene.name}: 캐릭터를 지웠어요 (지운 것 {removed}개).");
            }
        }
    }
}
