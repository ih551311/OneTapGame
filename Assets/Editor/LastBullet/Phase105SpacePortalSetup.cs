using UnityEditor;
using UnityEngine;

namespace LastBullet.EditorTools
{
    // 미술관 포털의 면을 블랙홀 대신 우주로 바꾼다 (2026-11-26 사용자 요청: 블랙홀 말고 우주로).
    //   - 머티리얼 Assets/Materials/PortalMirror.mat의 셰이더를 LastBullet/SpacePortal(Assets/Shaders)로 바꾼다.
    //   - 보랏빛·푸른빛 성운이 흐르고 별들이 가운데에서 바깥으로 다가온다.
    // 다시 실행해도 같은 결과다. 메뉴: LastBullet > Phase 105 포털을 우주로 바꾸기
    // 색·밝기·별 개수는 PortalMirror.mat 인스펙터에서 고친다 (Nebula Color, Brightness, Star Amount, Star Speed).
    public static class Phase105SpacePortalSetup
    {
        [MenuItem("LastBullet/Phase 105 포털을 우주로 바꾸기")]
        static void Create()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/PortalMirror.mat");
            var shader = Shader.Find("LastBullet/SpacePortal");
            if (material == null || shader == null)
            {
                Debug.LogError("[LastBullet] PortalMirror.mat 또는 SpacePortal 셰이더가 없어요 (먼저 Phase 53, 셰이더 컴파일 확인)");
                return;
            }

            material.shader = shader;
            material.SetColor("_NebulaA", new Color(0.42f, 0.16f, 0.85f, 1f));
            material.SetColor("_NebulaB", new Color(0.08f, 0.42f, 0.95f, 1f));
            material.SetFloat("_Aspect", 0.625f);
            material.SetFloat("_Speed", 0.8f);
            material.SetFloat("_StarAmount", 0.75f);
            material.SetFloat("_Brightness", 1.5f);
            material.SetFloat("_Saturation", 0f); // 2026-11-26 사용자 요청: 흑백 느낌 (색을 살리려면 1)
            EditorUtility.SetDirty(material);
            AssetDatabase.SaveAssets();
            Debug.Log("[LastBullet] 포털 면을 우주로 바꿨어요 (SpacePortal 셰이더).");
        }
    }
}
