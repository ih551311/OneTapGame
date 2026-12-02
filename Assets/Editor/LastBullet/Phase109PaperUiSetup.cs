using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace LastBullet.EditorTools
{
    // 모든 창·단추를 타이틀과 같은 "캔버스 위 종이와 붓질" 풍으로 바꾼다 (2026-12-02 사용자 요청).
    //   창·판: 흰 종이 (가장자리에 옅은 그림자). 큰 창 위쪽에는 마스킹테이프(자식 Tape).
    //   단추: 연한 회색 붓질 띠, 마우스를 올리면·누르면 진해진다. 닫기 단추는 숯색 붓 X.
    //   글자: 갈색·크림색 글자를 숯색으로.
    // 공용 PNG(Popup_Panel, Button_* 등)를 같은 크기로 다시 그린다. 9-slice 테두리 값은 그대로 둔다.
    // 예전 그림은 git 기록에 있다. 메뉴: LastBullet > Phase 109 창과 단추를 종이 풍으로
    public static class Phase109PaperUiSetup
    {
        static readonly Color Ink = new Color32(0x2F, 0x2D, 0x2A, 0xFF);
        static readonly string[] Scenes = { "0_Title", "1_Museum", "2_Forest", "3_CastleVillage", "4_Desert" };

        // 숯색으로 바꿀 예전 글자색 (갈색 계열, 단추 위 크림색, 입력칸 흰색)
        static readonly string[] OldInk = { "332112", "4A311E", "3E2818", "404060", "4F4A55" };

        [MenuItem("LastBullet/Phase 109 창과 단추를 종이 풍으로")]
        static void Create()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            // 종이 색 (2026-12-02 사용자: "너무 하얗다, 맵이랑 따로 논다"):
            //   창 = 살짝 누런 미색 종이, 화면에 늘 떠 있는 판(HUD) = 더 누렇고 어두운 오래된 종이 (어두운 미술관·숲 위에서 튀지 않게)
            //   (이어서 사용자: "배경 톤을 맞춰" → 창과 HUD 판을 같은 종이 색으로. HUD만 살짝 비친다)
            var sheet = new Color(0.9f, 0.85f, 0.755f, 1f);
            var hud = new Color(0.9f, 0.85f, 0.755f, 0.95f);
            //   (이어서 사용자: "그냥 패널 같다, 그림 그리는 종이 재질로, 과하지 않게" → 도화지 결(Tooth). 큰 판은 384px로 그려 결이 늘어나 흐려지지 않게)
            foreach (var name in new[] { "Popup_Panel", "Loading_Frame" })
                Redraw(name, (x, y, w, h) => Paper(x, y, w, h) * sheet, 384);
            foreach (var name in new[] { "Gallery_Frame", "TitleFrame", "Profile_NamePlate", "Paint_Toolbar", "Input_Background" })
                Redraw(name, (x, y, w, h) => Paper(x, y, w, h) * sheet);
            foreach (var name in new[] { "BagPanel", "FrameProgress_Panel", "Hud_Panel" })
                Redraw(name, (x, y, w, h) => Paper(x, y, w, h) * hud, 384);
            foreach (var name in new[] { "Hud_Name", "Hud_Photo", "Slot_Back" })
                Redraw(name, (x, y, w, h) => Paper(x, y, w, h) * hud);
            Redraw("Slot_Selected", (x, y, w, h) => Outline(x, y, w, h, Paper(x, y, w, h) * hud, 3.5f, Ink));
            Redraw("Hud_Panel_L", (x, y, w, h) => HudPanelL(x, y, w, h) * hud);
            // 그림판 판은 조금 더 진한 종이, 그리는 칸은 흰 종이 + 연한 선 (그림 종이가 판과 구별되게)
            Redraw("Paint_Panel", (x, y, w, h) => Paper(x, y, w, h) * new Color(0.9f, 0.86f, 0.78f, 1f), 384);
            Redraw("Paint_CanvasFrame", (x, y, w, h) => Outline(x, y, w, h, Paper(x, y, w, h), 3f, new Color32(0xC9, 0xC1, 0xB2, 0xFF)));
            Redraw("Gallery_Selected", (x, y, w, h) => Outline(x, y, w, h, Color.clear, 5f, Ink));
            Redraw("Paint_Tool_Selected", (x, y, w, h) => Outline(x, y, w, h, Color.clear, 4f, Ink));

            Color normal = new Color32(0xC7, 0xB8, 0x9C, 0xFF), over = new Color32(0xB4, 0xA3, 0x84, 0xFF), down = new Color32(0x9E, 0x8C, 0x6D, 0xFF);
            var off = new Color(0.9f, 0.87f, 0.8f, 0.55f);
            Redraw("Button_Normal", (x, y, w, h) => Stroke(x, y, w, h, normal));
            Redraw("Button_Highlighted", (x, y, w, h) => Stroke(x, y, w, h, over));
            Redraw("Button_Pressed", (x, y, w, h) => Stroke(x, y, w, h, down));
            Redraw("Button_Disabled", (x, y, w, h) => Stroke(x, y, w, h, off));
            foreach (var kind in new[] { "Done", "Cancel" })
            {
                Redraw($"Paint_Button_{kind}_Normal", (x, y, w, h) => Stroke(x, y, w, h, normal));
                Redraw($"Paint_Button_{kind}_Highlighted", (x, y, w, h) => Stroke(x, y, w, h, over));
                Redraw($"Paint_Button_{kind}_Pressed", (x, y, w, h) => Stroke(x, y, w, h, down));
            }
            Redraw("Paint_Button_Done_Disabled", (x, y, w, h) => Stroke(x, y, w, h, off));
            Redraw("Button_Close", CloseX);
            Redraw("Profile_Empty", ProfileEmpty);
            Redraw("Skill_PaintBomb", SkillIcon);
            Redraw("Title_Paper", EdgedPaper);

            Redraw("Slider_Background", (x, y, w, h) => Band(x, y, w, h, normal, 0.28f));
            Redraw("Slider_Fill", (x, y, w, h) => Band(x, y, w, h, Ink, 0.28f));
            Redraw("Slider_Handle", Dot);
            Redraw("Scrollbar_Track", (x, y, w, h) => Band(x, y, w, h, new Color32(0xE6, 0xDD, 0xCC, 0xFF), 0.42f));
            Redraw("Scrollbar_Handle", (x, y, w, h) => Band(x, y, w, h, down, 0.42f));
            // 타이틀·로딩 바탕도 창과 같은 베이지 도화지 (사용자: "타이틀도 저런 색", 로딩 글자가 흰 바탕에 안 보임)
            Redraw("Title_Canvas", (x, y, w, h) => Backdrop(x, y, w, h) * sheet);
            File.Copy("Assets/UI/Title_Canvas.png", "Assets/UI/Loading_Bg.png", true);
            AssetDatabase.Refresh();

            var tape = ArtSlots.LoadSprite("Assets/UI/Title_Tape.png");
            foreach (var sceneName in Scenes)
            {
                var scene = EditorSceneManager.OpenScene($"Assets/Scenes/{sceneName}.unity");
                int texts = 0, tapes = 0;
                foreach (var root in scene.GetRootGameObjects())
                {
                    foreach (var text in root.GetComponentsInChildren<TMP_Text>(true))
                        if (Recolor(text))
                            texts++;
                    foreach (var image in root.GetComponentsInChildren<Image>(true))
                    {
                        if (image == null || image.sprite == null) // 앞에서 지운 옛 테이프는 건너뛴다
                            continue;
                        if (image.name == "Badge" && image.sprite.name == "Skill_Cooldown")
                            image.color = Ink; // 물감 폭탄 칸의 [E] 동그라미: 갈색 → 숯색
                        else if (image.sprite.name == "Popup_Panel" && AddTape(image, tape))
                            tapes++;
                        else if (System.Array.IndexOf(HudSprites, image.sprite.name) >= 0 && ParentSprite(image.transform) == null)
                        {
                            PinHud(image, tape);
                            tapes++;
                        }
                    }
                }
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log($"[LastBullet] {sceneName}: 글자 {texts}개 숯색, 테이프 {tapes}개");
            }
            EditorSceneManager.OpenScene("Assets/Scenes/0_Title.unity");
        }

        static bool Recolor(TMP_Text text)
        {
            // "얻는 물감 ● 하양"의 흰 점은 흰 종이 위에서 안 보이니 연한 회색으로
            text.text = text.text.Replace("<color=#FFFFFF>●", "<color=#CFC8BA>●");
            string hex = ColorUtility.ToHtmlStringRGB(text.color);
            string parent = ParentSprite(text.transform);
            bool onButton = parent != null && (parent.StartsWith("Button_") || parent.StartsWith("Paint_Button_"));
            bool onInput = parent == "Input_Background";
            // 로딩 화면의 밝은 글자(맵 이름, 준비 끝, 얻는 물감)는 베이지 바탕에서 안 보이니 숯색으로 (투명도는 그대로)
            bool loadingLight = text.GetComponentInParent<LastBullet.UI.LoadingScreen>(true) != null
                                && text.color.r + text.color.g + text.color.b > 1.8f;
            if (!onButton && !onInput && !loadingLight && System.Array.IndexOf(OldInk, hex) < 0)
                return false;
            float alpha = text.color.a;
            text.color = new Color(Ink.r, Ink.g, Ink.b, onInput && text.name.Contains("Placeholder") ? 0.45f : alpha);
            if (text.font != null && text.fontSharedMaterial != text.font.material)
                text.fontSharedMaterial = text.font.material; // 밝은 글자용 테두리·그림자를 뺀다
            return true;
        }

        static string ParentSprite(Transform t)
        {
            for (var p = t.parent; p != null; p = p.parent)
            {
                var image = p.GetComponent<Image>();
                if (image != null && image.sprite != null)
                    return image.sprite.name;
            }
            return null;
        }

        // 화면에 늘 떠 있는 판 (재료, 액자 진행도, 프로필): 테이프로 붙이고 판마다 살짝 다르게 기울인다 (2026-12-02 사용자: "너무 심심함")
        static readonly string[] HudSprites = { "BagPanel", "FrameProgress_Panel", "Hud_Panel", "Hud_Panel_L" };

        static void PinHud(Image panel, Sprite tape)
        {
            foreach (var name in new[] { "Tape", "Tape2" })
            {
                var old = panel.transform.Find(name);
                if (old != null)
                    Object.DestroyImmediate(old.gameObject);
            }
            int i = System.Array.IndexOf(HudSprites, panel.sprite.name);
            float[] angles = { 1.2f, -2f, -1f, -1f };
            float[] tapeX = { -0.3f, 0f, 0.25f, -0.3f }; // 판 가로 길이에 대한 테이프 위치 (L자 판은 높은 왼쪽 칸 위)
            panel.transform.localRotation = Quaternion.Euler(0f, 0f, angles[i]);
            AddHudTape(panel, tape, "Tape", tapeX[i], i % 2 == 0 ? 4f : -3f);
            if (i == 0 && panel.gameObject.scene.name == "1_Museum") // 미술관의 넓은 재료 판만 오른쪽에도 한 장 (전투의 좁은 판은 한 장)
                AddHudTape(panel, tape, "Tape2", 0.3f, -5f);
        }

        static void AddHudTape(Image panel, Sprite tape, string name, float x, float angle)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(panel.transform, false);
            go.transform.SetAsLastSibling();
            var image = go.GetComponent<Image>();
            image.sprite = tape;
            image.raycastTarget = false;
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f + x, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0f, 2f);
            rect.sizeDelta = new Vector2(96f, 30f);
            rect.localRotation = Quaternion.Euler(0f, 0f, angle);
        }

        // 큰 창(가로 400 이상) 위쪽 가운데에 테이프 한 장
        static bool AddTape(Image panel, Sprite tape)
        {
            var old = panel.transform.Find("Tape");
            if (old != null)
                Object.DestroyImmediate(old.gameObject);
            if (((RectTransform)panel.transform).rect.width < 400f)
                return false;
            var go = new GameObject("Tape", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(panel.transform, false);
            go.transform.SetAsLastSibling();
            var image = go.GetComponent<Image>();
            image.sprite = tape;
            image.raycastTarget = false;
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0f, 4f);
            rect.sizeDelta = new Vector2(160f, 46f);
            rect.localRotation = Quaternion.Euler(0f, 0f, -2f);
            return true;
        }

        // 그림을 같은 크기로 다시 그린다 (가져오기 설정·테두리 값은 손대지 않는다)
        static void Redraw(string name, System.Func<int, int, int, int, Color> pixel, int size = 0)
        {
            string path = $"Assets/UI/{name}.png";
            var old = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (old == null)
            {
                Debug.LogWarning($"[LastBullet] {path} 없음, 건너뜀");
                return;
            }
            int width = size > 0 ? size : old.width, height = size > 0 ? size : old.height;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            var pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    pixels[y * width + x] = pixel(x, y, width, height);
            texture.SetPixels(pixels);
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
        }

        // 흰 종이: 바깥 4px은 옅은 그림자 (아래쪽이 조금 더 진함)
        static Color Paper(int x, int y, int w, int h) => PaperAt(x, y, Mathf.Min(Mathf.Min(x, w - 1 - x), Mathf.Min(y, h - 1 - y)), y < h / 2);

        static Color PaperAt(int x, int y, float edge, bool lower)
        {
            if (edge < 0f)
                return Color.clear;
            if (edge < 4f)
            {
                float a = 0.04f + edge * 0.045f;
                if (lower) a *= 1.5f;
                return new Color(0.2f, 0.18f, 0.15f, a);
            }
            // 타이틀 바탕(Backdrop)과 같은 밝기·결 (2026-12-02 사용자: "메인 씬 느낌으로 통일")
            float v = Tooth(x, y) + 0.06f;
            return new Color(v, v * 0.995f, v * 0.985f, 1f);
        }

        // 도화지 결: 잔 요철(왼쪽 위에서 빛이 비친 듯한 밝고 어두운 점) + 가는 섬유 + 아주 옅은 얼룩. 1 근처 값
        static float Tooth(int x, int y)
        {
            float bump(float px, float py) => Mathf.PerlinNoise(px * 0.42f + 17f, py * 0.42f + 29f);
            float relief = (bump(x, y) - bump(x - 1.2f, y + 1.2f)) * 0.14f;   // 요철 그늘
            float coarse = (bump(x, y) - 0.5f) * 0.025f;
            float fiber = (Mathf.PerlinNoise(x * 0.9f + 3f, y * 0.06f) - 0.5f) * 0.012f
                        + (Mathf.PerlinNoise(x * 0.06f + 7f, y * 0.9f) - 0.5f) * 0.012f;
            float mottle = (Mathf.PerlinNoise(x * 0.012f + 3f, y * 0.012f + 8f) - 0.5f) * 0.035f;
            float grain = (Hash(x, y) - 0.5f) * 0.012f;
            return 1f + relief + coarse + fiber + mottle + grain;
        }

        // 타이틀·로딩 화면 전체 바탕: 도화지 결 + 가장자리로 갈수록 살짝 어둡게
        static Color Backdrop(int x, int y, int w, int h)
        {
            float ex = Mathf.Min(x, w - 1 - x) / (float)w;
            float ey = Mathf.Min(y, h - 1 - y) / (float)h;
            float edge = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Mathf.Min(ex * 7f, ey * 5f)));
            float v = Tooth(x, y) - (1f - edge) * 0.06f + 0.06f; // 창 종이보다 한 단계 밝게
            return new Color(v, v * 0.995f, v * 0.985f, 1f);
        }

        // 프로필 사진이 없을 때: 연한 종이 바탕 + 갈색 사람 모양 (머리 동그라미, 둥근 몸)
        static Color ProfileEmpty(int x, int y, int w, int h)
        {
            float s = w / 256f;
            float head = Vector2.Distance(new Vector2(x, y), new Vector2(128f * s, 150f * s)) - 38f * s;
            float bx = Mathf.Max(Mathf.Abs(x - 128f * s) - 46f * s, 0f);
            float by = Mathf.Max(Mathf.Abs(y - 55f * s) - 20f * s, 0f);
            float body = Mathf.Sqrt(bx * bx + by * by) - 30f * s;
            float inside = Mathf.Clamp01(0.5f - Mathf.Min(head, body));
            float n = (Mathf.PerlinNoise(x * 0.05f, y * 0.05f) - 0.5f) * 0.05f + (Hash(x, y) - 0.5f) * 0.02f;
            var bg = new Color(0.92f + n, 0.885f + n, 0.81f + n, 1f);
            var figure = new Color(0.58f + n, 0.46f + n, 0.33f + n, 1f);
            return Color.Lerp(bg, figure, inside);
        }

        // 물감 폭탄 아이콘: 베이지 종이 동그라미 + 갈색 테두리 + 빨강·노랑·파랑 물감 방울
        static Color SkillIcon(int x, int y, int w, int h)
        {
            var c = new Vector2((w - 1) * 0.5f, (h - 1) * 0.5f);
            var p = new Vector2(x, y);
            float r = Vector2.Distance(p, c);
            float outer = w * 0.47f;
            if (r > outer + 0.5f)
                return Color.clear;
            float edgeA = Mathf.Clamp01(outer + 0.5f - r);
            if (r > outer - 3f)
                return new Color(0.5f, 0.42f, 0.32f, edgeA);
            float n = (Hash(x, y) - 0.5f) * 0.02f + (Mathf.PerlinNoise(x * 0.08f, y * 0.08f) - 0.5f) * 0.04f;
            var color = new Color(0.88f + n, 0.82f + n, 0.71f + n, 1f);
            // 방울: (중심 비율, 반지름 비율, 색) — 나중에 그린 것이 위
            Blob(ref color, p, w, new Vector2(0.4f, 0.6f), 0.2f, new Color32(0xD9, 0x3B, 0x2F, 0xFF));
            Blob(ref color, p, w, new Vector2(0.62f, 0.57f), 0.17f, new Color32(0xF2, 0xC4, 0x1D, 0xFF));
            Blob(ref color, p, w, new Vector2(0.5f, 0.37f), 0.2f, new Color32(0x2F, 0x6F, 0xD0, 0xFF));
            return color;
        }

        static void Blob(ref Color color, Vector2 p, int w, Vector2 center, float radius, Color paint)
        {
            var c = center * w;
            float wobble = 1f + (Mathf.PerlinNoise(p.x * 0.12f + center.x * 9f, p.y * 0.12f) - 0.5f) * 0.25f;
            float d = Vector2.Distance(p, c) - radius * w * wobble;
            if (d > 0.5f)
                return;
            float a = Mathf.Clamp01(0.5f - d);
            // 왼쪽 위에 작은 반사광
            float shine = Mathf.Clamp01(1f - Vector2.Distance(p, c + new Vector2(-0.35f, 0.35f) * radius * w) / (radius * w * 0.35f)) * 0.35f;
            var lit = Color.Lerp(paint, Color.white, shine);
            color = Color.Lerp(color, lit, a);
        }

        // 타이틀 프로필·액자 종이: 가장자리 선을 조금 진하게
        static Color EdgedPaper(int x, int y, int w, int h)
        {
            int edge = Mathf.Min(Mathf.Min(x, w - 1 - x), Mathf.Min(y, h - 1 - y));
            if (edge == 0) return new Color(0.2f, 0.18f, 0.15f, 0.18f);
            if (edge <= 2) return new Color(0.62f, 0.57f, 0.49f, 1f);
            float n = (Hash(x, y) - 0.5f) * 0.015f;
            return new Color(0.975f + n, 0.965f + n, 0.94f + n, 1f);
        }

        // 숯색 손그림 테두리 (선 굵기가 조금씩 흔들림)
        static Color Outline(int x, int y, int w, int h, Color inside, float width, Color line)
        {
            float edge = Mathf.Min(Mathf.Min(x, w - 1 - x), Mathf.Min(y, h - 1 - y));
            float wobble = width * (0.85f + Mathf.PerlinNoise(x * 0.15f, y * 0.15f) * 0.3f);
            if (edge >= wobble)
                return inside;
            return new Color(line.r, line.g, line.b, Mathf.Clamp01((wobble - edge) * 1.5f));
        }

        // L자 판 (전투 화면 왼쪽 아래 정보 판): 왼쪽 높은 칸 + 아래 넓은 칸
        static Color HudPanelL(int x, int y, int w, int h)
        {
            float tall = Mathf.Min(Mathf.Min(x, 180 - x), Mathf.Min(y, h - 1 - y));
            float wide = Mathf.Min(Mathf.Min(x, w - 1 - x), Mathf.Min(y, 112 - y));
            return PaperAt(x, y, Mathf.Max(tall, wide), y < 60);
        }

        // 가로 붓질 띠: 양 끝은 둥글게 가늘어지고 위아래 가장자리가 거칠다
        static Color Stroke(int x, int y, int w, int h, Color color)
        {
            float u = x / (float)(w - 1);
            float v = (y - h * 0.48f) / (h * 0.38f);
            float ends = Mathf.Min(Mathf.Clamp01(u / 0.22f), Mathf.Clamp01((1f - u) / 0.22f));
            float rough = (Mathf.PerlinNoise(u * 6f, v > 0 ? 2f : 6f) - 0.5f) * 0.22f;
            float limit = Mathf.Sqrt(ends) * (1f + rough);
            if (Mathf.Abs(v) > limit)
                return Color.clear;
            float shade = 1f + (Mathf.PerlinNoise(v * 7f, 1f) - 0.5f) * 0.06f;
            return new Color(color.r * shade, color.g * shade, color.b * shade, color.a * Mathf.Clamp01((limit - Mathf.Abs(v)) * 6f));
        }

        // 슬라이더·스크롤 막대: 가운데 가로 띠
        static Color Band(int x, int y, int w, int h, Color color, float halfHeight)
        {
            float v = Mathf.Abs(y - (h - 1) * 0.5f) / (h * halfHeight);
            float rough = (Mathf.PerlinNoise(x * 0.2f, y > h / 2 ? 2f : 6f) - 0.5f) * 0.2f;
            float limit = 1f + rough;
            if (v > limit)
                return Color.clear;
            return new Color(color.r, color.g, color.b, color.a * Mathf.Clamp01((limit - v) * 4f));
        }

        // 슬라이더 손잡이: 숯색 동그라미
        static Color Dot(int x, int y, int w, int h)
        {
            float r = Vector2.Distance(new Vector2(x, y), new Vector2((w - 1) * 0.5f, (h - 1) * 0.5f));
            float radius = w * 0.3f;
            return new Color(Ink.r, Ink.g, Ink.b, Mathf.Clamp01(radius - r + 0.5f));
        }

        // 닫기: 숯색 붓으로 그은 X
        static Color CloseX(int x, int y, int w, int h)
        {
            var p = new Vector2(x - (w - 1) * 0.5f, y - (h - 1) * 0.5f);
            float reach = w * 0.3f;
            float d1 = Mathf.Abs(p.x - p.y) / 1.414f;
            float d2 = Mathf.Abs(p.x + p.y) / 1.414f;
            float along1 = Mathf.Abs(p.x + p.y) / 1.414f;
            float along2 = Mathf.Abs(p.x - p.y) / 1.414f;
            float a1 = along1 < reach ? Mathf.Clamp01(3.6f - along1 / reach * 1.2f - d1 + 0.5f) : 0f;
            float a2 = along2 < reach ? Mathf.Clamp01(3.6f - along2 / reach * 1.2f - d2 + 0.5f) : 0f;
            float a = Mathf.Max(a1, a2);
            return new Color(Ink.r, Ink.g, Ink.b, a);
        }

        static float Hash(int x, int y)
        {
            uint h = (uint)(x * 374761393 + y * 668265263);
            h = (h ^ (h >> 13)) * 1274126177u;
            return (h ^ (h >> 16)) / 4294967295f;
        }
    }
}
