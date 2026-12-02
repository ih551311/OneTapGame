using System.Collections;
using LastBullet.Drawing;
using LastBullet.Inventory;
using LastBullet.Stage;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastBullet.UI
{
    // 전투 장소로 갈 때 뜨는 로딩 화면 (2026-11-06 사용자 요청, 2026-12-02 사용자 요청으로 게임 팁 대신 내가 그린 그림들을 보여 준다).
    //  - 맵 이름, 얻는 물감 3색(그림 아이콘 + 이름), 큰 액자에 내 그림 한 장, 아래 줄에 내가 그동안 그린 다른 그림들(최대 칸 수만큼), 불러오는 막대.
    //  - 그림은 무작위 순서로 고른다. 작품이 없으면 큰 액자는 빈 그림, 아래 줄 대신 "아직 그린 그림이 없어요"가 나온다.
    //  - 로딩이 순식간에 끝나도 그림을 볼 수 있게 최소 시간(minTime)은 보여 준다. 씬은 비동기로 미리 불러 두었다가 시간이 되면 넘어간다.
    //  - 그림은 Assets/UI/Loading_*.png 라서 바꿔 끼울 수 있다.
    //  - 시간이 멈춘 상태(Time.timeScale 0)에서도 돌아가도록 unscaled 시간을 쓴다.
    // 붙일 곳: Canvas/LoadingScreen (평소에는 안 보인다. 메뉴 LastBullet > Phase 80 로딩 화면 만들기)
    public class LoadingScreen : MonoBehaviour
    {
        [Header("화면 요소")]
        [SerializeField] GameObject paintingFrame;
        [SerializeField] Image paintingImage;
        [SerializeField] Sprite emptyPainting;
        [SerializeField] TMP_Text mapName;
        [SerializeField] Image[] colorIcons;
        [SerializeField] TMP_Text[] colorNames;
        [Tooltip("아래 줄의 작은 그림 칸들 (부모가 작은 액자)")]
        [SerializeField] Image[] stripImages;
        [Tooltip("그린 그림이 하나도 없을 때 아래 줄 자리에 나오는 글")]
        [SerializeField] TMP_Text noPaintingText;
        [SerializeField] Image barFill;
        [SerializeField] TMP_Text loadingText;

        [Tooltip("물감 9색 아이콘 (빨강 주황 노랑 초록 파랑 보라 핑크 하양 검정 순서)")]
        [SerializeField] Sprite[] paintIcons;

        [Header("시간 (기본값)")]
        [Tooltip("로딩 화면을 최소한 이만큼은 보여 준다 (초). 2026-11-12 사용자 요청으로 3.5 → 1.5")]
        [SerializeField] float minTime = 1.5f;

        [Tooltip("화면이 서서히 나타나는 시간 (초)")]
        [SerializeField] float fadeTime = 0.2f;

        static LoadingScreen instance;

        CanvasGroup group;
        bool busy;
        readonly System.Collections.Generic.List<Object> made = new System.Collections.Generic.List<Object>(); // 이번에 만든 그림(지난번 것은 다음에 지운다)

        void Awake()
        {
            instance = this;
            group = GetComponent<CanvasGroup>();
            if (group == null)
                group = gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false; // 평소에는 뒤의 버튼이 눌려야 한다 (오브젝트는 켜 둔다 — 꺼 두면 Awake가 돌지 않아 Load가 못 찾는다)
            group.interactable = false;
        }

        void OnDestroy()
        {
            if (instance == this)
                instance = null;
            foreach (var item in made)
                Destroy(item);
        }

        // 씬을 옮기되 로딩 화면을 거친다. 이 씬에 로딩 화면이 없으면 예전 색 번짐 전환(없으면 바로 이동)으로 옮긴다.
        public static void Load(string sceneName)
        {
            if (instance == null)
            {
                PaintTransition.Load(sceneName);
                return;
            }
            if (instance.busy)
                return;
            LastBullet.Audio.GameSfx.Play(LastBullet.Audio.GameSfx.Kind.Portal); // 거울 포털로 들어가는 소리
            instance.StartCoroutine(instance.Run(sceneName));
        }

        IEnumerator Run(string sceneName)
        {
            busy = true;
            Prepare(sceneName);
            group.blocksRaycasts = true;
            group.interactable = true;

            for (float t = 0f; t < fadeTime; t += Mathf.Min(Time.unscaledDeltaTime, 0.05f))
            {
                group.alpha = Mathf.Clamp01(t / fadeTime);
                yield return null;
            }
            group.alpha = 1f;

            // 화면이 다 나타난 뒤에 불러오기를 시작한다 (불러오는 동안 화면이 멈춰 보이지 않게 미리 비동기로)
            var operation = SceneManager.LoadSceneAsync(sceneName);
            operation.allowSceneActivation = false;

            float elapsed = 0f;
            float shown = 0f;
            while (true)
            {
                elapsed += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
                // 막대: 실제 불러온 정도와 지나간 시간 중 느린 쪽을 따라간다 (끝까지 차야 넘어간다)
                float loaded = Mathf.Clamp01(operation.progress / 0.9f);
                float timed = Mathf.Clamp01(elapsed / minTime);
                float target = Mathf.Min(loaded, timed);
                shown = Mathf.MoveTowards(shown, target, Time.unscaledDeltaTime * 1.5f);
                if (barFill != null)
                    barFill.fillAmount = shown;
                if (loadingText != null)
                    loadingText.text = shown >= 1f ? "준비 끝!" : "불러오는 중...";

                if (shown >= 1f && loaded >= 1f)
                    break;
                yield return null;
            }

            yield return new WaitForSecondsRealtime(0.05f);
            operation.allowSceneActivation = true;
        }

        // 맵 이름, 물감 3색, 내 그림들을 채운다
        void Prepare(string sceneName)
        {
            if (mapName != null)
                mapName.text = StageNames.For(sceneName);

            var colors = StageColors.For(sceneName);
            for (int i = 0; colorIcons != null && i < colorIcons.Length; i++)
            {
                bool has = colors != null && i < colors.Count;
                colorIcons[i].gameObject.SetActive(has);
                if (colorNames != null && i < colorNames.Length)
                    colorNames[i].gameObject.SetActive(has);
                if (!has)
                    continue;
                int index = (int)colors[i];
                if (paintIcons != null && index < paintIcons.Length)
                    colorIcons[i].sprite = paintIcons[index];
                if (colorNames != null && i < colorNames.Length)
                    colorNames[i].text = PaintColors.KoreanNames[index];
            }

            ShowPaintings();

            if (barFill != null)
                barFill.fillAmount = 0f;
            if (loadingText != null)
                loadingText.text = "불러오는 중...";
        }

        // 내가 그린 작품들을 무작위 순서로: 첫 장은 큰 액자, 나머지는 아래 줄 칸에 (없으면 빈 그림과 안내 글)
        void ShowPaintings()
        {
            foreach (var item in made)
                Destroy(item);
            made.Clear();

            var list = PaintingLibrary.LoadList();
            for (int i = list.Count - 1; i > 0; i--) // 섞기
            {
                int k = Random.Range(0, i + 1);
                (list[i], list[k]) = (list[k], list[i]);
            }
            int next = 0;
            Sprite NextSprite()
            {
                while (next < list.Count)
                {
                    var texture = PaintingLibrary.LoadTexture(list[next++]);
                    if (texture == null)
                        continue;
                    var sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
                    made.Add(texture);
                    made.Add(sprite);
                    return sprite;
                }
                return null;
            }

            if (paintingImage != null)
            {
                var first = NextSprite();
                paintingImage.sprite = first != null ? first : emptyPainting;
                paintingImage.enabled = paintingImage.sprite != null;
            }
            for (int i = 0; stripImages != null && i < stripImages.Length; i++)
            {
                var sprite = NextSprite();
                stripImages[i].sprite = sprite;
                stripImages[i].transform.parent.gameObject.SetActive(sprite != null); // 칸(작은 액자)째로 숨긴다
            }
            if (noPaintingText != null)
                noPaintingText.gameObject.SetActive(list.Count == 0);
        }
    }
}
