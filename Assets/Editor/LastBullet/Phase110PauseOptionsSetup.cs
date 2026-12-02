using LastBullet.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace LastBullet.EditorTools
{
    // 모든 씬의 ESC 일시정지 창에 [설정] 단추를 넣는다 (2026-12-02 사용자 요청).
    // 설정 창은 타이틀의 OptionsPopup·CreditsPopup을 그대로 복사해 각 씬 Canvas에 둔다 (닉네임·소리·감도·화면·크레딧·게임 나가기).
    // 다시 실행하면 복사본을 지우고 새로 만든다. 타이틀의 옵션 창을 고친 뒤 다시 누르면 같이 맞춰진다.
    // 메뉴: LastBullet > Phase 110 일시정지에 설정 넣기
    public static class Phase110PauseOptionsSetup
    {
        static readonly string[] Scenes = { "1_Museum", "2_Forest", "3_CastleVillage", "4_Desert" };
        const string TitlePath = "Assets/Scenes/0_Title.unity";

        [MenuItem("LastBullet/Phase 110 일시정지에 설정 넣기")]
        static void Create()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            foreach (var sceneName in Scenes)
            {
                var scene = EditorSceneManager.OpenScene($"Assets/Scenes/{sceneName}.unity", OpenSceneMode.Single);
                var title = EditorSceneManager.OpenScene(TitlePath, OpenSceneMode.Additive);
                var titleCanvas = FindCanvas(title);
                var canvas = FindCanvas(scene);

                foreach (var name in new[] { "OptionsPopup", "CreditsPopup" })
                {
                    var old = canvas.Find(name);
                    if (old != null)
                        Object.DestroyImmediate(old.gameObject);
                }
                var options = Copy(titleCanvas.Find("OptionsPopup"), canvas);
                var credits = Copy(titleCanvas.Find("CreditsPopup"), canvas);
                EditorSceneManager.CloseScene(title, true);

                var optionsSo = new SerializedObject(options.GetComponent<OptionsPopup>());
                optionsSo.FindProperty("creditsPopup").objectReferenceValue = credits.GetComponent<CreditsPopup>();
                optionsSo.ApplyModifiedPropertiesWithoutUndo();

                var pause = canvas.GetComponentInChildren<PauseMenu>(true);
                var panel = pause.transform.Find("Window/Panel");
                var button = AddButton(panel);
                var pauseSo = new SerializedObject(pause);
                pauseSo.FindProperty("optionsButton").objectReferenceValue = button;
                pauseSo.FindProperty("optionsPopup").objectReferenceValue = options.GetComponent<OptionsPopup>();
                pauseSo.ApplyModifiedPropertiesWithoutUndo();
                Layout(panel);

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log($"[LastBullet] {sceneName}: 일시정지 창에 [설정]을 넣었어요.");
            }
            EditorSceneManager.OpenScene(TitlePath);
        }

        static Transform FindCanvas(UnityEngine.SceneManagement.Scene scene)
        {
            foreach (var root in scene.GetRootGameObjects())
                if (root.name == "Canvas")
                    return root.transform;
            return null;
        }

        static GameObject Copy(Transform source, Transform canvas)
        {
            var copy = Object.Instantiate(source.gameObject, canvas);
            copy.name = source.name;
            copy.transform.SetAsLastSibling(); // 일시정지 창 위에 그려지게
            copy.SetActive(false);
            return copy;
        }

        static Button AddButton(Transform panel)
        {
            var old = panel.Find("OptionsButton");
            if (old != null)
                Object.DestroyImmediate(old.gameObject);
            var resume = panel.Find("ResumeButton");
            var go = Object.Instantiate(resume.gameObject, panel);
            go.name = "OptionsButton";
            go.transform.Find("Label").GetComponent<TMP_Text>().text = "설정";
            var button = go.GetComponent<Button>();
            button.onClick.RemoveAllListeners();
            return button;
        }

        // 단추를 위에서부터 계속하기 → (미술관으로 귀환) → 설정 → 타이틀로 나가기 순서로, 140 간격
        static void Layout(Transform panel)
        {
            var home = panel.Find("HomeButton");
            var order = home != null
                ? new[] { "ResumeButton", "HomeButton", "OptionsButton", "TitleButton" }
                : new[] { "ResumeButton", "OptionsButton", "TitleButton" };
            float top = home != null ? 130f : 60f;
            for (int i = 0; i < order.Length; i++)
                ((RectTransform)panel.Find(order[i])).anchoredPosition = new Vector2(0f, top - i * 140f);
            ((RectTransform)panel).sizeDelta = new Vector2(800f, home != null ? 840f : 700f);
            // "타이틀로 나가면 이번 판 재료가 사라져요" 안내는 지운다 (2026-12-02 사용자 요청)
            var warning = panel.Find("LossWarning");
            if (warning != null)
                Object.DestroyImmediate(warning.gameObject);
            var tape = panel.Find("Tape");
            if (tape != null)
                tape.SetAsLastSibling();
        }
    }
}
