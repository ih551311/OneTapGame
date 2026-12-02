using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace LastBullet.EditorTools
{
    // 타이틀 화면을 "큰 캔버스 한 장"처럼 바꾼다 (2026-12-02 사용자 요청: 지금은 촌스럽다).
    //   배경: 흰 밑칠을 한 아마천 캔버스 (Title_Canvas.png, 화면 전체).
    //   제목: 숯색 큰 글씨 TitleText(TMP) + 그 아래 물감 9색을 한 번씩 칠해 본 붓 자국 줄 (Logo 오브젝트의 그림을 Title_Swatches.png로).
    //   메뉴: 나무 단추 대신 숯색 글자만. 마우스를 올리면 글자 밑에 연한 붓질 (Title_Stroke_Normal·Hover·Pressed.png, 9-slice).
    //   프로필·최근 그림: 마스킹테이프로 붙인 흰 종이 (Title_Paper.png 9-slice + Title_Tape.png), 살짝 기울임.
    // 그림 PNG는 이미 있으면 사용자가 바꾼 것이라 그대로 둔다. 화면 배치는 다시 실행하면 다시 맞춘다.
    // 메뉴: LastBullet > Phase 108 타이틀을 캔버스처럼
    public static class Phase108TitleCanvasSetup
    {
        static readonly Color Ink = new Color32(0x2F, 0x2D, 0x2A, 0xFF);     // 숯색 글자
        static readonly Color InkSoft = new Color32(0x7A, 0x75, 0x6C, 0xFF); // 작은 안내 글자

        [MenuItem("LastBullet/Phase 108 타이틀을 캔버스처럼")]
        static void Create()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            MakePngs();
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.OpenScene("Assets/Scenes/0_Title.unity");
            var canvas = ArtSlots.FindCanvas().transform;

            // 배경
            var bg = canvas.Find("Background").GetComponent<Image>();
            bg.sprite = ArtSlots.LoadSprite("Assets/UI/Title_Canvas.png");
            bg.preserveAspect = false;

            // 제목 글씨 + 물감 줄
            var logo = canvas.Find("Logo").GetComponent<Image>();
            logo.sprite = ArtSlots.LoadSprite("Assets/UI/Title_Swatches.png");
            logo.preserveAspect = true;
            Place(logo.rectTransform, new Vector2(0f, 135f), new Vector2(1180f, 118f), 0f);
            var title = canvas.Find("TitleText")?.GetComponent<TextMeshProUGUI>();
            if (title == null)
            {
                var go = new GameObject("TitleText", typeof(RectTransform), typeof(TextMeshProUGUI));
                go.transform.SetParent(canvas, false);
                title = go.GetComponent<TextMeshProUGUI>();
            }
            title.transform.SetSiblingIndex(logo.transform.GetSiblingIndex() + 1);
            Text(title, "ReChroma", 230f, Ink, TextAlignmentOptions.Center);
            title.characterSpacing = -2f;
            Place(title.rectTransform, new Vector2(0f, 300f), new Vector2(1400f, 260f), 0f);

            // 메뉴: 가운데 한 줄로, 글자만
            var normal = ArtSlots.LoadSprite("Assets/UI/Title_Stroke_Normal.png", 40f);
            var hover = ArtSlots.LoadSprite("Assets/UI/Title_Stroke_Hover.png", 40f);
            var pressed = ArtSlots.LoadSprite("Assets/UI/Title_Stroke_Pressed.png", 40f);
            string[] names = { "StartButton", "GalleryButton", "HelpButton", "OptionsButton" };
            var menu = canvas.Find("Menu");
            for (int i = 0; i < names.Length; i++)
            {
                var button = menu.Find(names[i]).GetComponent<Button>();
                var image = button.GetComponent<Image>();
                image.sprite = normal;
                image.type = Image.Type.Sliced;
                image.color = Color.white;
                var states = button.spriteState;
                states.highlightedSprite = hover;
                states.pressedSprite = pressed;
                states.selectedSprite = normal; // 누른 뒤에 붓질이 남아 있지 않게
                states.disabledSprite = normal;
                button.spriteState = states;
                button.transition = Selectable.Transition.SpriteSwap;
                Place((RectTransform)button.transform, new Vector2(0f, -70f - i * 108f), new Vector2(360f, 92f), 0f);
                var label = button.transform.Find("Label").GetComponent<TextMeshProUGUI>();
                Text(label, label.text, 50f, Ink, TextAlignmentOptions.Center);
                Place(label.rectTransform, new Vector2(0f, 4f), new Vector2(340f, 84f), 0f);
            }

            // 종이 + 테이프
            var paper = ArtSlots.LoadSprite("Assets/UI/Title_Paper.png", 14f);
            var tape = ArtSlots.LoadSprite("Assets/UI/Title_Tape.png");

            var profile = canvas.Find("ProfileCard");
            Place((RectTransform)profile, new Vector2(-735f, 285f), new Vector2(230f, 230f), 2.5f);
            Paper(profile.Find("Frame"), paper, tape, 18f);
            var plate = profile.Find("NamePlate").GetComponent<Image>();
            plate.enabled = false; // 이름표 판 대신 손글씨처럼 글자만
            Place(plate.rectTransform, new Vector2(0f, -160f), new Vector2(320f, 64f), -2.5f);
            Text(plate.transform.Find("Nickname").GetComponent<TextMeshProUGUI>(), null, 42f, Ink, TextAlignmentOptions.Center);
            var hint = profile.Find("Hint").GetComponent<TextMeshProUGUI>();
            Text(hint, null, 24f, InkSoft, TextAlignmentOptions.Center);
            Place(hint.rectTransform, new Vector2(0f, -205f), new Vector2(320f, 36f), -2.5f);

            var frames = canvas.Find("TitleFrames");
            var left = frames.Find("FrameLeft");
            var right = frames.Find("FrameRight");
            Place((RectTransform)left, new Vector2(640f, -235f), new Vector2(250f, 250f), -4f);
            Place((RectTransform)right, new Vector2(805f, -330f), new Vector2(250f, 250f), 3.5f);
            Paper(left, paper, tape, 18f);
            Paper(right, paper, tape, 18f);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[LastBullet] 0_Title: 타이틀을 캔버스처럼 바꿨어요.");
        }

        // 흰 종이 액자로 바꾸고 위쪽 가운데에 테이프를 붙인다 (테이프는 그림 위에 보이게 마지막 자식)
        static void Paper(Transform frame, Sprite paper, Sprite tape, float inset)
        {
            var image = frame.GetComponent<Image>();
            image.sprite = paper;
            image.type = Image.Type.Sliced;
            image.color = Color.white;
            var picture = frame.Find("Picture") as RectTransform;
            if (picture != null)
            {
                picture.offsetMin = new Vector2(inset, inset);
                picture.offsetMax = new Vector2(-inset, -inset);
            }
            var empty = frame.Find("Empty") as RectTransform;
            if (empty != null)
            {
                empty.offsetMin = new Vector2(inset, inset);
                empty.offsetMax = new Vector2(-inset, -inset);
            }
            var old = frame.Find("Tape");
            if (old != null)
                Object.DestroyImmediate(old.gameObject);
            var go = new GameObject("Tape", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(frame, false);
            var tapeImage = go.GetComponent<Image>();
            tapeImage.sprite = tape;
            tapeImage.raycastTarget = false;
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0f, -2f);
            rect.sizeDelta = new Vector2(110f, 34f);
            rect.localRotation = Quaternion.Euler(0f, 0f, -3f);
        }

        static void Text(TextMeshProUGUI text, string value, float size, Color color, TextAlignmentOptions alignment)
        {
            if (value != null)
                text.text = value;
            if (text.font == null)
                text.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/UI/Fonts/font1 SDF.asset");
            text.fontSharedMaterial = text.font.material; // 예전 테두리 머티리얼 대신 기본 (숯색 글씨에 테두리가 없게)
            text.fontSize = size;
            text.enableAutoSizing = false;
            text.color = color;
            text.alignment = alignment;
            text.raycastTarget = false;
            text.textWrappingMode = TextWrappingModes.NoWrap;
        }

        static void Place(RectTransform rect, Vector2 position, Vector2 size, float angle)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            rect.localRotation = Quaternion.Euler(0f, 0f, angle);
        }

        // ── 임시 그림 (이미 있으면 그대로 둔다) ──
        static void MakePngs()
        {
            Make("Assets/UI/Title_Canvas.png", 1920, 1080, CanvasPixels);
            Make("Assets/UI/Title_Swatches.png", 1180, 118, SwatchPixels);
            Make("Assets/UI/Title_Stroke_Normal.png", 160, 92, (x, y, w, h) => Color.clear);
            Make("Assets/UI/Title_Stroke_Hover.png", 160, 92, (x, y, w, h) => Stroke(x, y, w, h, new Color32(0xD3, 0xCE, 0xC3, 0xFF)));
            Make("Assets/UI/Title_Stroke_Pressed.png", 160, 92, (x, y, w, h) => Stroke(x, y, w, h, new Color32(0xBF, 0xB8, 0xAB, 0xFF)));
            Make("Assets/UI/Title_Paper.png", 64, 64, PaperPixels);
            Make("Assets/UI/Title_Tape.png", 110, 34, TapePixels);
        }

        static void Make(string path, int width, int height, System.Func<int, int, int, int, Color> pixel)
        {
            if (File.Exists(path))
                return;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            var pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    pixels[y * width + x] = pixel(x, y, width, height);
            texture.SetPixels(pixels);
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
        }

        // 아마천 캔버스: 가로·세로 실 결 + 얼룩덜룩한 밑칠 + 가장자리로 갈수록 살짝 어둡게 (틀에 감긴 천)
        static Color CanvasPixels(int x, int y, int w, int h)
        {
            Color baseColor = new Color32(0xE6, 0xE3, 0xDC, 0xFF);
            float warpJitter = Mathf.PerlinNoise(y * 0.07f, x * 0.002f) * 2.2f;
            float weftJitter = Mathf.PerlinNoise(x * 0.07f, y * 0.002f + 40f) * 2.2f;
            float warp = Mathf.Sin((x + warpJitter) * Mathf.PI * 2f / 3.4f);
            float weft = Mathf.Sin((y + weftJitter) * Mathf.PI * 2f / 3.4f);
            float thread = (warp * 0.5f + weft * 0.5f) * 0.018f;
            float slub = (Mathf.PerlinNoise(x * 0.9f, y * 0.05f) - 0.5f) * 0.02f + (Mathf.PerlinNoise(x * 0.05f + 9f, y * 0.9f) - 0.5f) * 0.02f;
            float mottle = (Mathf.PerlinNoise(x * 0.004f + 3f, y * 0.004f + 7f) - 0.5f) * 0.05f
                         + (Mathf.PerlinNoise(x * 0.02f + 11f, y * 0.02f + 5f) - 0.5f) * 0.02f;
            float grain = (Hash(x, y) - 0.5f) * 0.03f;
            float ex = Mathf.Min(x, w - 1 - x) / (float)w;
            float ey = Mathf.Min(y, h - 1 - y) / (float)h;
            float edge = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Mathf.Min(ex * 9f, ey * 6f)));
            float shade = 1f + thread + slub + mottle + grain - (1f - edge) * 0.07f;
            return new Color(baseColor.r * shade, baseColor.g * shade * 0.998f, baseColor.b * shade * 0.992f, 1f);
        }

        // 물감 9색을 한 번씩 칠해 본 붓 자국 줄 (빨강 주황 노랑 초록 파랑 보라 핑크 하양 검정)
        static readonly Color[] Paints =
        {
            new Color32(0xD9, 0x3B, 0x2F, 0xFF), new Color32(0xEE, 0x84, 0x22, 0xFF), new Color32(0xF2, 0xC4, 0x1D, 0xFF),
            new Color32(0x3E, 0xA0, 0x4F, 0xFF), new Color32(0x2F, 0x6F, 0xD0, 0xFF), new Color32(0x86, 0x4B, 0xC4, 0xFF),
            new Color32(0xEB, 0x6F, 0xA8, 0xFF), new Color32(0xFB, 0xFA, 0xF5, 0xFF), new Color32(0x26, 0x24, 0x22, 0xFF),
        };

        static Color SwatchPixels(int x, int y, int w, int h)
        {
            float cell = w / 9f;
            int i = Mathf.Clamp((int)(x / cell), 0, 8);
            float left = i * cell + 10f;
            float right = (i + 1) * cell - 10f;
            float u = (x - left) / (right - left);          // 붓이 지나간 방향 0~1
            if (u < 0f || u > 1f)
                return Color.clear;
            float centerY = h * 0.5f + (Hash(i, 3) - 0.5f) * 14f + (u - 0.5f) * (Hash(i, 7) - 0.5f) * 22f;
            float half = h * (0.34f + Hash(i, 11) * 0.06f);
            // 시작은 둥글고 끝은 가늘게 갈라진다
            float start = Mathf.Sqrt(Mathf.Clamp01(u / 0.08f));
            float end = 1f - Mathf.Pow(Mathf.Clamp01((u - 0.7f) / 0.3f), 1.6f) * 0.55f;
            float edgeNoise = (Mathf.PerlinNoise(u * 6f + i * 10f, y > centerY ? 1f : 5f) - 0.5f) * 0.25f;
            float v = (y - centerY) / (half * start * end);
            if (Mathf.Abs(v) > 1f + edgeNoise)
                return Color.clear;
            // 붓털 결: 세로 위치마다 고정된 줄무늬, 끝으로 갈수록 물감이 말라 틈이 생긴다
            float bristle = Mathf.PerlinNoise(v * 9f + i * 3f, i * 2f);
            float dry = Mathf.Clamp01((u - 0.62f) / 0.38f);
            if (bristle < dry * 0.75f + Mathf.PerlinNoise(u * 25f, v * 4f + i) * dry * 0.35f)
                return Color.clear;
            var c = Paints[i];
            float light = 1f + (bristle - 0.5f) * (i == 8 ? 0.35f : 0.14f) + (Mathf.PerlinNoise(u * 3f + i, v * 2f) - 0.5f) * 0.08f;
            if (i == 7) // 하양은 캔버스 위에서 보이게 살짝 그늘진 결을 준다
                light = 0.93f + bristle * 0.07f;
            float alpha = Mathf.Clamp01((1f + edgeNoise - Mathf.Abs(v)) * 6f);
            return new Color(Mathf.Clamp01(c.r * light), Mathf.Clamp01(c.g * light), Mathf.Clamp01(c.b * light), alpha);
        }

        // 메뉴 밑 붓질: 가로로 길고 가장자리가 거친 띠 (가운데 9-slice로 늘어난다)
        static Color Stroke(int x, int y, int w, int h, Color color)
        {
            float u = x / (float)(w - 1);
            float v = (y - h * 0.42f) / (h * 0.3f);
            float ends = Mathf.Min(Mathf.Clamp01(u / 0.2f), Mathf.Clamp01((1f - u) / 0.2f));
            float rough = (Mathf.PerlinNoise(u * 8f, v > 0 ? 2f : 6f) - 0.5f) * 0.35f;
            float limit = Mathf.Sqrt(ends) * (1f + rough);
            if (Mathf.Abs(v) > limit)
                return Color.clear;
            float bristle = Mathf.PerlinNoise(v * 7f, 1f);
            float shade = 1f + (bristle - 0.5f) * 0.08f;
            return new Color(color.r * shade, color.g * shade, color.b * shade, Mathf.Clamp01((limit - Mathf.Abs(v)) * 5f));
        }

        // 흰 종이: 가장자리에 아주 옅은 그림자
        static Color PaperPixels(int x, int y, int w, int h)
        {
            int edge = Mathf.Min(Mathf.Min(x, w - 1 - x), Mathf.Min(y, h - 1 - y));
            if (edge < 3)
            {
                float a = edge == 0 ? 0.05f : edge == 1 ? 0.1f : 0.16f;
                if (y < h / 2 && x > 2) a *= 1.6f; // 아래쪽 그림자를 조금 더
                return new Color(0.2f, 0.18f, 0.15f, a);
            }
            float n = (Hash(x, y) - 0.5f) * 0.015f;
            return new Color(0.985f + n, 0.98f + n, 0.965f + n, 1f);
        }

        // 마스킹테이프: 반투명 베이지, 양 끝이 톱니처럼 찢김
        static Color TapePixels(int x, int y, int w, int h)
        {
            float tear = 3f + Hash(y / 2, 5) * 4f;
            if (x < tear || x > w - 1 - (3f + Hash(y / 2, 9) * 4f))
                return Color.clear;
            float n = (Mathf.PerlinNoise(x * 0.2f, y * 0.2f) - 0.5f) * 0.06f;
            return new Color(0.9f + n, 0.85f + n, 0.7f + n, 0.82f);
        }

        static float Hash(int x, int y)
        {
            uint h = (uint)(x * 374761393 + y * 668265263);
            h = (h ^ (h >> 13)) * 1274126177u;
            return (h ^ (h >> 16)) / 4294967295f;
        }
    }
}
