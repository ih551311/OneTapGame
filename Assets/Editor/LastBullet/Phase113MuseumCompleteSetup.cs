using LastBullet.Stage;
using LastBullet.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LastBullet.EditorTools
{
    // 결말을 "미술관 완성"으로 바꾼다 (2026-12-02 사용자: "미술관 완성이라고 뜨고 내가 그린 그림들 뜨게").
    //   - 결말 이야기 창(EndingPopup)을 지우고, 책상의 EndingDevice가 그림 모음 창(EndingGalleryPopup)을 바로 열게 한다.
    //   - 그림 모음 창 제목: "미술관 완성!". 책상 안내: "[F] 내 그림 보기".
    //   - 9칸을 채운 순간 저절로 열리는 것은 EndingDevice 코드가 한다.
    // 먼저 Phase 94·95가 있어야 한다. 다시 눌러도 같은 결과. 메뉴: LastBullet > Phase 113 미술관 완성 창
    public static class Phase113MuseumCompleteSetup
    {
        [MenuItem("LastBullet/Phase 113 미술관 완성 창")]
        static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/1_Museum.unity");
            var canvas = ArtSlots.FindCanvas().transform;
            var gallery = Object.FindFirstObjectByType<EndingGalleryPopup>(FindObjectsInactive.Include);
            var device = Object.FindFirstObjectByType<EndingDevice>(FindObjectsInactive.Include);
            if (gallery == null || device == null)
            {
                Debug.LogWarning("[LastBullet] 1_Museum: 그림 모음 창(EndingGalleryPopup) 또는 결말 장치(EndingDevice)가 없어 건너뜀 (먼저 Phase 94·95).");
                return;
            }

            gallery.transform.Find("Panel/Title").GetComponent<TMP_Text>().text = "미술관 완성!";
            var so = new SerializedObject(device);
            so.FindProperty("popup").objectReferenceValue = gallery;
            so.FindProperty("otherPopup").objectReferenceValue = null;
            var prompt = so.FindProperty("prompt").objectReferenceValue as GameObject;
            if (prompt != null)
                prompt.GetComponent<TMP_Text>().text = "[F] 내 그림 보기";
            so.ApplyModifiedPropertiesWithoutUndo();

            var story = canvas.Find("EndingPopup");
            if (story != null)
                Object.DestroyImmediate(story.gameObject);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[LastBullet] Phase 113: 9칸을 채우면 '미술관 완성' 창(내 그림 전부)이 뜨게 했어요.");
        }
    }
}
