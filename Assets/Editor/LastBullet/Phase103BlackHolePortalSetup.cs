using LastBullet.Stage;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LastBullet.EditorTools
{
    // 미술관 포털의 거울을 블랙홀로 바꾼다 (2026-11-26 사용자 요청: 거울은 블랙홀 느낌, 빨려 들어가는 느낌).
    //   - 거울 머티리얼 Assets/Materials/PortalMirror.mat의 셰이더를 LastBullet/BlackHole(Assets/Shaders)로 바꾼다.
    //   - 이제 반사 그림이 필요 없으므로 StageMap의 PlanarMirror(반사 카메라)는 떼어 낸다 (성능도 아낀다).
    // 다시 실행해도 같은 결과다. 메뉴: LastBullet > Phase 103 포털 거울을 블랙홀로 바꾸기
    public static class Phase103BlackHolePortalSetup
    {
        [MenuItem("LastBullet/Phase 103 포털 거울을 블랙홀로 바꾸기")]
        static void Create()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/1_Museum.unity");
            var stage = GameObject.Find("StageMap");
            var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/PortalMirror.mat");
            var shader = Shader.Find("LastBullet/BlackHole");
            if (stage == null || material == null || shader == null)
            {
                Debug.LogError("[LastBullet] StageMap, PortalMirror.mat, BlackHole 셰이더 중 없는 것이 있어요 (먼저 Phase 53)");
                return;
            }

            material.shader = shader;
            EditorUtility.SetDirty(material);

            var mirror = stage.GetComponent<PlanarMirror>();
            if (mirror != null)
                Object.DestroyImmediate(mirror);

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[LastBullet] 포털 거울을 블랙홀로 바꿨어요 (BlackHole 셰이더).");
        }
    }
}
