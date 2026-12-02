using LastBullet.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LastBullet.EditorTools
{
    // 미술관에서 Tab으로 "내 그림" 창(Canvas/GalleryPopup, 보기 전용)을 여닫게 한다 (2026-12-02 사용자 요청).
    // 씬 맨 위에 GalleryHotkey 오브젝트를 만든다. 다시 눌러도 같은 결과.
    // 메뉴: LastBullet > Phase 114 Tab으로 내 그림 보기
    public static class Phase114GalleryHotkeySetup
    {
        [MenuItem("LastBullet/Phase 114 Tab으로 내 그림 보기")]
        static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/1_Museum.unity");
            var popup = ArtSlots.FindCanvas().transform.Find("GalleryPopup");
            if (popup == null)
            {
                Debug.LogWarning("[LastBullet] 1_Museum: Canvas/GalleryPopup(내 그림 창)이 없어 건너뜀.");
                return;
            }
            var old = GameObject.Find("GalleryHotkey");
            if (old != null)
                Object.DestroyImmediate(old);
            var hotkey = new GameObject("GalleryHotkey").AddComponent<GalleryHotkey>();
            var so = new SerializedObject(hotkey);
            so.FindProperty("popup").objectReferenceValue = popup.GetComponent<PopupBase>();
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[LastBullet] Phase 114: 미술관에서 Tab으로 내 그림 창을 열고 닫아요.");
        }
    }
}
