using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LastBullet.EditorTools
{
    // 미술관의 "어디로 갈까요?" 창을 다듬는다 (2026-12-02 사용자: "안 어색하게").
    // 버튼 사이에 떠 있던 "얻는 물감 ● ● ●" 줄을 그 맵 단추 안으로 옮겨, 한 줄에 [맵 이름 | 얻는 물감]이 보이게 한다.
    // 단추 세 개는 같은 간격으로 놓는다. 다시 눌러도 같은 결과.
    // 메뉴: LastBullet > Phase 111 맵 고르기 창 다듬기
    public static class Phase111StageSelectLayout
    {
        const float RowWidth = 760f, RowHeight = 130f, RowGap = 160f, FirstRowY = 110f;

        [MenuItem("LastBullet/Phase 111 맵 고르기 창 다듬기")]
        static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/1_Museum.unity", OpenSceneMode.Single);
            var popup = Object.FindFirstObjectByType<LastBullet.UI.StageSelectPopup>(FindObjectsInactive.Include);
            var panel = (RectTransform)popup.transform.Find("Panel");
            panel.sizeDelta = new Vector2(900f, 700f);
            var title = panel.Find("Title");
            ((RectTransform)title).anchoredPosition = new Vector2(0f, -85f);
            title.GetComponent<TMP_Text>().text = "이동하기"; // 2026-12-02 사용자 요청 ("어디로 갈까요?" → "이동하기")

            string[] maps = { "Forest", "Castle", "Desert" };
            for (int i = 0; i < maps.Length; i++)
            {
                var button = (RectTransform)panel.Find(maps[i] + "Button");
                button.sizeDelta = new Vector2(RowWidth, RowHeight);
                button.anchoredPosition = new Vector2(0f, FirstRowY - i * RowGap);

                // 맵 이름: 단추 왼쪽
                var label = (RectTransform)button.Find("Label");
                label.anchorMin = label.anchorMax = new Vector2(0f, 0.5f);
                label.pivot = new Vector2(0f, 0.5f);
                label.anchoredPosition = new Vector2(70f, 0f);
                label.sizeDelta = new Vector2(180f, 100f);
                var labelText = label.GetComponent<TMP_Text>();
                labelText.alignment = TextAlignmentOptions.MidlineLeft;
                labelText.fontSize = 54f;

                // 얻는 물감: 같은 단추의 오른쪽 (단추를 눌러도 글자가 클릭을 막지 않게)
                var colors = (RectTransform)(button.Find(maps[i] + "Colors") ?? panel.Find(maps[i] + "Colors"));
                colors.SetParent(button, false);
                colors.anchorMin = colors.anchorMax = new Vector2(1f, 0.5f);
                colors.pivot = new Vector2(1f, 0.5f);
                colors.anchoredPosition = new Vector2(-60f, 0f);
                colors.sizeDelta = new Vector2(480f, 60f);
                var colorsText = colors.GetComponent<TMP_Text>();
                colorsText.alignment = TextAlignmentOptions.MidlineRight;
                colorsText.fontSize = 30f;
                colorsText.raycastTarget = false;
            }

            panel.Find("CloseButton").SetAsLastSibling();
            panel.Find("Tape").SetAsLastSibling();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[LastBullet] Phase 111: 맵 고르기 창을 [맵 이름 | 얻는 물감] 한 줄씩으로 다듬었어요.");
        }
    }
}
