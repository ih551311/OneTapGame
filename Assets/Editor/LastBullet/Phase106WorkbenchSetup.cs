using LastBullet.Inventory;
using LastBullet.Stage;
using LastBullet.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace LastBullet.EditorTools
{
    // 미술관의 종이 합성대를 "작업대"로 바꾸고, 거기서 종이 만들기와 강화를 둘 다 하게 한다 (2026-12-02 사용자 요청, 설계: docs/PAINT_UPGRADE_DESIGN.md).
    //   - PaperCraftTable에서 E → Canvas/WorkbenchPopup (단추 [종이 만들기] [강화]) → 고른 창이 열린다
    //   - Canvas/UpgradePopup: 종이 만들기 창(PaperCraftPopup)을 복사해 창·단추·글꼴 모양을 그대로 쓰고, 줄 3개를 만든다
    //   - 안내 글자 Prompt_PaperCraft 는 "[E] 작업대"로 바꾼다
    // 다시 실행하면 새로 만든다. 메뉴: LastBullet > Phase 106 작업대에 강화 넣기
    public static class Phase106WorkbenchSetup
    {
        static readonly string[] RowNames = { "총 피해", "최대 체력", "폭탄 쿨다운" };
        static readonly string[] IconNames = { "Red", "Orange", "Yellow", "Green", "Blue", "Purple", "Pink", "White", "Black" };

        [MenuItem("LastBullet/Phase 106 작업대에 강화 넣기")]
        static void Create()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/1_Museum.unity");
            var canvas = ArtSlots.FindCanvas();
            var craftPopup = canvas != null ? canvas.transform.Find("PaperCraftPopup") : null;
            var craftPrompt = canvas != null ? canvas.transform.Find("Prompt_PaperCraft") : null;
            var table = GameObject.Find("PaperCraftTable");
            if (craftPopup == null || craftPrompt == null || table == null)
            {
                Debug.LogWarning("[LastBullet] 1_Museum: PaperCraftTable, Canvas/PaperCraftPopup 또는 Canvas/Prompt_PaperCraft 가 없어 건너뜀.");
                return;
            }
            var device = table.GetComponent<InteractDevice>();

            // 예전에 따로 만들었던 강화대는 지운다
            var oldTable = GameObject.Find("UpgradeTable");
            if (oldTable != null)
                Object.DestroyImmediate(oldTable);
            Remove(canvas.transform, "Prompt_Upgrade");
            craftPrompt.GetComponent<TMP_Text>().text = "[E] 작업대";

            // 3. 강화 창
            Remove(canvas.transform, "UpgradePopup");
            var popup = Object.Instantiate(craftPopup.gameObject, canvas.transform, false);
            popup.name = "UpgradePopup";
            popup.transform.SetSiblingIndex(craftPopup.GetSiblingIndex() + 1);
            Object.DestroyImmediate(popup.GetComponent<PaperCraftPopup>());
            var panel = popup.transform.Find("Panel");
            ((RectTransform)panel).sizeDelta = new Vector2(1240f, 700f);
            panel.Find("Title").GetComponent<TMP_Text>().text = "강화";
            var textTemplate = panel.Find("Owned_ScrapCount").gameObject;   // 갈색 글자
            var buttonTemplate = panel.Find("CraftButton").gameObject;      // 단추 + 흰 글자
            var iconTemplate = panel.Find("Owned_Scrap").gameObject;

            int rows = RowNames.Length;
            var levels = new TMP_Text[rows];
            var effects = new TMP_Text[rows];
            var costs = new TMP_Text[rows];
            var buttons = new Button[rows];
            var labels = new TMP_Text[rows];
            for (int i = 0; i < rows; i++)
            {
                var kind = (UpgradeKind)i;
                float y = 110f - 150f * i;
                var row = new GameObject($"Row_{kind}", typeof(RectTransform)).transform;
                row.SetParent(panel, false);
                ((RectTransform)row).anchoredPosition = new Vector2(0f, y);

                Text(textTemplate, row, "Name", RowNames[i], -470f, 250f, 40f, TextAlignmentOptions.Left);
                levels[i] = Text(textTemplate, row, "Level", "0 / 5", -270f, 130f, 36f, TextAlignmentOptions.Center);
                effects[i] = Text(textTemplate, row, "Effect", "", -70f, 260f, 36f, TextAlignmentOptions.Center);

                var colors = Upgrades.Colors(kind);
                for (int c = 0; c < colors.Count; c++)
                {
                    var icon = Object.Instantiate(iconTemplate, row, false);
                    icon.name = $"Cost_{colors[c]}";
                    icon.GetComponent<Image>().sprite = ArtSlots.LoadSprite($"Assets/UI/Icon_Paint_{IconNames[(int)colors[c]]}.png");
                    var rect = (RectTransform)icon.transform;
                    rect.anchoredPosition = new Vector2(110f + 52f * c, 0f);
                    rect.sizeDelta = new Vector2(48f, 48f);
                }
                costs[i] = Text(textTemplate, row, "Cost", "", 320f, 140f, 34f, TextAlignmentOptions.Left);

                var button = Object.Instantiate(buttonTemplate, row, false);
                button.name = "BuyButton";
                var buttonRect = (RectTransform)button.transform;
                buttonRect.anchoredPosition = new Vector2(490f, 0f);
                buttonRect.sizeDelta = new Vector2(190f, 96f);
                buttons[i] = button.GetComponent<Button>();
                labels[i] = button.transform.Find("Label").GetComponent<TMP_Text>();
                labels[i].text = "강화";
                labels[i].fontSize = 40f;
                labels[i].rectTransform.sizeDelta = new Vector2(170f, 80f);
            }

            // 복사해 온 종이 만들기 창의 내용물은 지운다
            foreach (var name in new[] { "Recipe_Scrap", "Recipe_ScrapAmount", "Recipe_Arrow", "Recipe_Paper", "Recipe_PaperAmount",
                         "Owned_Label", "Owned_Scrap", "Owned_ScrapCount", "Owned_Paper", "Owned_PaperCount", "CraftButton" })
                Remove(panel, name);

            var popupScript = popup.AddComponent<UpgradePopup>();
            var so = new SerializedObject(popupScript);
            SetArray(so, "levelTexts", levels);
            SetArray(so, "effectTexts", effects);
            SetArray(so, "costTexts", costs);
            SetArray(so, "buyButtons", buttons);
            SetArray(so, "buttonLabels", labels);
            so.FindProperty("closeButton").objectReferenceValue = panel.Find("CloseButton").GetComponent<Button>();
            so.ApplyModifiedPropertiesWithoutUndo();
            popup.SetActive(false);

            // 4. 작업대 선택 창: 단추 [종이 만들기] [강화]
            Remove(canvas.transform, "WorkbenchPopup");
            var chooser = Object.Instantiate(craftPopup.gameObject, canvas.transform, false);
            chooser.name = "WorkbenchPopup";
            chooser.transform.SetSiblingIndex(craftPopup.GetSiblingIndex());
            Object.DestroyImmediate(chooser.GetComponent<PaperCraftPopup>());
            var chooserPanel = chooser.transform.Find("Panel");
            ((RectTransform)chooserPanel).sizeDelta = new Vector2(900f, 480f);
            chooserPanel.Find("Title").GetComponent<TMP_Text>().text = "작업대";
            var paperButton = ChoiceButton(chooserPanel, "PaperButton", "종이 만들기", 20f);
            var upgradeButton = ChoiceButton(chooserPanel, "UpgradeButton", "강화", -120f);
            foreach (var name in new[] { "Recipe_Scrap", "Recipe_ScrapAmount", "Recipe_Arrow", "Recipe_Paper", "Recipe_PaperAmount",
                         "Owned_Label", "Owned_Scrap", "Owned_ScrapCount", "Owned_Paper", "Owned_PaperCount", "CraftButton" })
                Remove(chooserPanel, name);
            var chooserScript = chooser.AddComponent<WorkbenchPopup>();
            var chooserSo = new SerializedObject(chooserScript);
            chooserSo.FindProperty("paperButton").objectReferenceValue = paperButton;
            chooserSo.FindProperty("upgradeButton").objectReferenceValue = upgradeButton;
            chooserSo.FindProperty("paperPopup").objectReferenceValue = craftPopup.GetComponent<PaperCraftPopup>();
            chooserSo.FindProperty("upgradePopup").objectReferenceValue = popupScript;
            chooserSo.FindProperty("closeButton").objectReferenceValue = chooserPanel.Find("CloseButton").GetComponent<Button>();
            chooserSo.ApplyModifiedPropertiesWithoutUndo();
            chooser.SetActive(false);

            var deviceSo = new SerializedObject(device);
            deviceSo.FindProperty("popup").objectReferenceValue = chooserScript;
            deviceSo.ApplyModifiedPropertiesWithoutUndo();

            Selection.activeGameObject = table;
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[LastBullet] 1_Museum: 작업대(PaperCraftTable)에 선택 창과 강화 창을 만들었어요.");
        }

        // 선택 창의 큰 단추 (종이 만들기 창의 [만들기] 단추를 복사)
        static Button ChoiceButton(Transform panel, string name, string label, float y)
        {
            var button = Object.Instantiate(panel.Find("CraftButton").gameObject, panel, false);
            button.name = name;
            ((RectTransform)button.transform).anchoredPosition = new Vector2(0f, y);
            button.transform.Find("Label").GetComponent<TMP_Text>().text = label;
            return button.GetComponent<Button>();
        }

        static void Remove(Transform parent, string name)
        {
            var t = parent.Find(name);
            if (t != null)
                Object.DestroyImmediate(t.gameObject);
        }

        static TMP_Text Text(GameObject template, Transform parent, string name, string value, float x, float width, float fontSize, TextAlignmentOptions alignment)
        {
            var go = Object.Instantiate(template, parent, false);
            go.name = name;
            var rect = (RectTransform)go.transform;
            rect.anchoredPosition = new Vector2(x, 0f);
            rect.sizeDelta = new Vector2(width, 60f);
            var text = go.GetComponent<TMP_Text>();
            text.text = value;
            text.fontSize = fontSize;
            text.enableAutoSizing = false;
            text.alignment = alignment;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            return text;
        }

        static void SetArray(SerializedObject so, string property, Object[] values)
        {
            var array = so.FindProperty(property);
            array.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
                array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }
    }
}
