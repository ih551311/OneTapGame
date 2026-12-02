using LastBullet.Stage;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LastBullet.EditorTools
{
    // 이야기를 뺀다 (2026-12-02 사용자 결정: "스토리 없이 체험 게임 느낌. 직접 물감을 모아서 그림 9개를 채우는 게임").
    //   지우는 것: 입구 우체통(Mailbox, 엄마의 편지 = 예전 이야기 안내판), 편지 창(StoryPopup)·안내(Prompt_Story),
    //              할아버지 일기장 읽기(책상의 InteractDevice, DiaryPopup, Prompt_Diary), 길 안내의 우체통·일기장 단계.
    //   남기는 것: 책상(GrandpaDesk)은 가구로 둔다. 결말 보기(액자 9칸을 채우면 F)는 그대로.
    // 다시 눌러도 같은 결과. 예전 메뉴 Phase 74·76·100을 다시 누르면 이야기가 돌아오니 누르지 않는다.
    // 메뉴: LastBullet > Phase 112 이야기 빼기
    public static class Phase112RemoveStorySetup
    {
        [MenuItem("LastBullet/Phase 112 이야기 빼기")]
        static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/1_Museum.unity");
            var canvas = ArtSlots.FindCanvas().transform;
            int removed = 0;

            foreach (var name in new[] { "Mailbox", "StorySign" })
            {
                var go = GameObject.Find(name);
                if (go != null) { Object.DestroyImmediate(go); removed++; }
            }
            foreach (var name in new[] { "StoryPopup", "Prompt_Story", "DiaryPopup", "Prompt_Diary" })
            {
                var t = canvas.Find(name);
                if (t != null) { Object.DestroyImmediate(t.gameObject); removed++; }
            }
            var desk = GameObject.Find("GrandpaDesk");
            if (desk != null)
            {
                // 일기장 읽기([E])만 뺀다. 결말 보기(EndingDevice)는 InteractDevice가 아니라 남는다
                foreach (var device in desk.GetComponents<InteractDevice>())
                {
                    Object.DestroyImmediate(device);
                    removed++;
                }
            }

            // 길 안내: 지운 창을 가리키던 단계(우체통·일기장)를 뺀다 → 지도 탁자부터 안내
            var guide = Object.FindFirstObjectByType<TutorialGuide>(FindObjectsInactive.Include);
            if (guide != null)
            {
                var steps = new SerializedObject(guide).FindProperty("steps");
                for (int i = steps.arraySize - 1; i >= 0; i--)
                {
                    string id = steps.GetArrayElementAtIndex(i).FindPropertyRelative("id").stringValue;
                    if (id == "mailbox" || id == "diary")
                    {
                        steps.DeleteArrayElementAtIndex(i);
                        removed++;
                    }
                }
                steps.serializedObject.ApplyModifiedPropertiesWithoutUndo();
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[LastBullet] Phase 112: 이야기(우체통 편지·일기장)를 뺐어요 ({removed}개 지움).");
        }
    }
}
