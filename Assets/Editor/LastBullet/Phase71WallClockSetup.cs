using LastBullet.Stage;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace LastBullet.EditorTools
{
    // 미술관 벽시계를 만든다 (2026-11-05 사용자 요청. 시계 똑딱·바닥 삐걱 소리는 2026-12-02 사용자 요청으로 없앴다).
    //   벽시계 WallClock: 북쪽 벽 가운데 액자 위 (0, 3.75, 15.0). 둥근 시계(황동 테두리 + 상아색 판 + 12개 눈금 + 시·분·초침).
    //     전용 머티리얼 Assets/Materials/WallClock_Face·Rim·Hands.mat. 모양을 바꿀 때는 WallClock 아래 부품을 바꾼다 (모델 교체 자리).
    // 이미 만들었으면 지우고 다시 만든다. 메뉴: LastBullet > Phase 71 벽시계 만들기
    public static class Phase71WallClockSetup
    {
        [MenuItem("LastBullet/Phase 71 벽시계 만들기")]
        static void Create()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/1_Museum.unity");
            foreach (var name in new[] { "WallClock", "MuseumAmbience" })
            {
                var old = GameObject.Find(name);
                if (old != null)
                    Object.DestroyImmediate(old);
            }

            var face = ArtSlots.GetOrCreateMaterial("WallClock_Face", new Color(0.93f, 0.9f, 0.8f));
            var rim = ArtSlots.GetOrCreateMaterial("WallClock_Rim", new Color(0.72f, 0.54f, 0.2f));
            rim.SetFloat("_Metallic", 0.7f);
            rim.SetFloat("_Smoothness", 0.6f);
            var hands = ArtSlots.GetOrCreateMaterial("WallClock_Hands", new Color(0.08f, 0.07f, 0.06f));

            // 시계: 로컬 -Z쪽이 보이는 앞면. 북쪽 벽(안쪽 면 z=15.0)에 붙이고 남쪽(방 안)을 본다.
            var clockGo = new GameObject("WallClock");
            clockGo.transform.position = new Vector3(0f, 3.75f, 15.0f - 0.04f);
            Part("Rim", clockGo.transform, PrimitiveType.Cylinder, new Vector3(0f, 0f, -0.02f), new Vector3(0.68f, 0.03f, 0.68f), rim);
            Part("Face", clockGo.transform, PrimitiveType.Cylinder, new Vector3(0f, 0f, -0.045f), new Vector3(0.58f, 0.02f, 0.58f), face);
            for (int i = 0; i < 12; i++)
            {
                float angle = i * 30f * Mathf.Deg2Rad;
                var tickMark = Part("Mark_" + i, clockGo.transform, PrimitiveType.Cube,
                    new Vector3(Mathf.Sin(angle) * 0.24f, Mathf.Cos(angle) * 0.24f, -0.062f),
                    new Vector3(i % 3 == 0 ? 0.03f : 0.015f, i % 3 == 0 ? 0.07f : 0.04f, 0.01f), hands);
                tickMark.transform.localRotation = Quaternion.Euler(0f, 0f, -i * 30f);
            }
            var hour = Pivot("HourPivot", clockGo.transform, -0.07f, 0.14f, 0.03f, hands);
            var minute = Pivot("MinutePivot", clockGo.transform, -0.078f, 0.21f, 0.02f, hands);
            var second = Pivot("SecondPivot", clockGo.transform, -0.086f, 0.23f, 0.008f, hands);
            // 앞면이 -Z로 보이게 원기둥을 눕혔으므로 (Y축 원기둥 → Z축), 부품 방향을 맞춘다
            foreach (var part in new[] { clockGo.transform.Find("Rim"), clockGo.transform.Find("Face") })
                part.localRotation = Quaternion.Euler(90f, 0f, 0f);

            var wallClock = clockGo.AddComponent<WallClock>();
            var clockSo = new SerializedObject(wallClock);
            clockSo.FindProperty("hourPivot").objectReferenceValue = hour;
            clockSo.FindProperty("minutePivot").objectReferenceValue = minute;
            clockSo.FindProperty("secondPivot").objectReferenceValue = second;
            clockSo.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[LastBullet] 1_Museum: 벽시계를 만들었어요.");
        }

        static GameObject Part(string name, Transform parent, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            var renderer = go.GetComponent<Renderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            return go;
        }

        // 바늘: 중심(피벗)에서 위(+Y)로 length만큼 뻗는 얇은 막대
        static Transform Pivot(string name, Transform parent, float z, float length, float width, Material material)
        {
            var pivot = new GameObject(name).transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = new Vector3(0f, 0f, z);
            var bar = Part("Hand", pivot, PrimitiveType.Cube, new Vector3(0f, length * 0.5f, 0f), new Vector3(width, length, 0.008f), material);
            return pivot;
        }
    }
}
