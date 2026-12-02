using LastBullet.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LastBullet.EditorTools
{
    // 전투 맵 체력바 위에 숫자 "80 / 80"을 넣는다 (2026-12-02: 물감 강화로 최대 체력이 80~130으로 바뀌어서 숫자로도 보여 준다).
    //   HudProfile/HealthBar/HpText — 닉네임 글자(Nickname)를 복사해 글꼴을 맞추고, 체력바 가운데에 흰 글자로 놓는다.
    // 다시 실행하면 새로 만든다. 메뉴: LastBullet > Phase 107 체력 숫자 넣기
    public static class Phase107HealthNumberSetup
    {
        static readonly string[] Scenes =
        {
            "Assets/Scenes/2_Forest.unity",
            "Assets/Scenes/3_CastleVillage.unity",
            "Assets/Scenes/4_Desert.unity",
        };

        [MenuItem("LastBullet/Phase 107 체력 숫자 넣기")]
        static void Create()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            foreach (var path in Scenes)
            {
                var scene = EditorSceneManager.OpenScene(path);
                var ui = Object.FindFirstObjectByType<BattleUI>(FindObjectsInactive.Include);
                var so = ui != null ? new SerializedObject(ui) : null;
                var fill = so != null ? so.FindProperty("healthFill").objectReferenceValue as Component : null;
                var template = fill != null ? fill.transform.parent.parent.GetComponentInChildren<TMP_Text>(true) : null;
                if (template == null)
                {
                    Debug.LogWarning($"[LastBullet] {scene.name}: 체력바나 닉네임 글자를 찾지 못해 건너뜀");
                    continue;
                }
                var bar = fill.transform.parent;
                var old = bar.Find("HpText");
                if (old != null)
                    Object.DestroyImmediate(old.gameObject);

                var go = Object.Instantiate(template.gameObject, bar, false);
                go.name = "HpText";
                var rect = (RectTransform)go.transform;
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = rect.offsetMax = Vector2.zero;
                var text = go.GetComponent<TMP_Text>();
                text.text = "80 / 80";
                text.enableAutoSizing = false;
                text.fontSize = 20f;
                text.color = Color.white;
                text.alignment = TextAlignmentOptions.Center;
                text.raycastTarget = false;

                so.FindProperty("hpText").objectReferenceValue = text;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log($"[LastBullet] {scene.name}: 체력 숫자를 넣었어요.");
            }
        }
    }
}
