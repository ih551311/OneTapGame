using System.Collections.Generic;
using UnityEngine;

namespace LastBullet.Core
{
    // 옵션 설정 (소리 크기, 마우스 감도). 게임 진행(save.json)과 달리 이 컴퓨터의 설정이라 PlayerPrefs에 저장한다.
    // 소리 크기는 게임 전체 소리(AudioListener.volume)에 적용된다. 효과음·배경음은 Phase 11에서 넣는다.
    public static class GameSettings
    {
        const string VolumeKey = "MasterVolume";
        const string SensitivityKey = "MouseSensitivity";

        public const float MinSensitivity = 0.2f;
        public const float MaxSensitivity = 3f;

        // 0 ~ 1 (기본 1)
        public static float Volume
        {
            get => PlayerPrefs.GetFloat(VolumeKey, 1f);
            set
            {
                float v = Mathf.Clamp01(value);
                PlayerPrefs.SetFloat(VolumeKey, v);
                PlayerPrefs.Save();
                AudioListener.volume = v;
            }
        }

        // 기본 감도에 곱하는 배율, 0.2 ~ 3 (기본 1)
        public static float Sensitivity
        {
            get => PlayerPrefs.GetFloat(SensitivityKey, 1f);
            set
            {
                PlayerPrefs.SetFloat(SensitivityKey, Mathf.Clamp(value, MinSensitivity, MaxSensitivity));
                PlayerPrefs.Save();
            }
        }

        // 화면 모드 (2026-11-27): 0 = 전체 화면, 1 이상 = 창 모드(아래 크기 목록 중 하나, 모니터보다 큰 것은 빠진다)
        const string ScreenModeKey = "ScreenMode";
        static readonly Vector2Int[] WindowSizes =
        {
            new Vector2Int(1280, 720), new Vector2Int(1600, 900), new Vector2Int(1920, 1080), new Vector2Int(2560, 1440),
        };

        static List<Vector2Int> AvailableSizes()
        {
            var list = new List<Vector2Int>();
            int w = Display.main.systemWidth, h = Display.main.systemHeight;
            foreach (var size in WindowSizes)
                if (size.x <= w && size.y <= h - 80) // 창 제목줄과 작업 표시줄이 들어갈 여유
                    list.Add(size);
            if (list.Count == 0)
                list.Add(WindowSizes[0]);
            return list;
        }

        public static int ScreenModeCount => 1 + AvailableSizes().Count;

        public static int ScreenMode
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(ScreenModeKey, 0), 0, ScreenModeCount - 1);
            set
            {
                PlayerPrefs.SetInt(ScreenModeKey, ((value % ScreenModeCount) + ScreenModeCount) % ScreenModeCount);
                PlayerPrefs.Save();
                ApplyScreen();
            }
        }

        // 옵션 단추에 보이는 이름
        public static string ScreenModeName(int mode)
        {
            if (mode <= 0)
                return "전체 화면";
            var sizes = AvailableSizes();
            var size = sizes[Mathf.Min(mode - 1, sizes.Count - 1)];
            return $"창 모드 {size.x}x{size.y}";
        }

        static void ApplyScreen()
        {
            int mode = ScreenMode;
            if (mode <= 0)
            {
                Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
                return;
            }
            var sizes = AvailableSizes();
            var size = sizes[Mathf.Min(mode - 1, sizes.Count - 1)];
            Screen.SetResolution(size.x, size.y, FullScreenMode.Windowed);
        }

        // 게임이 켜질 때 저장된 소리 크기와 화면 모드를 적용한다
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void ApplyOnStart()
        {
            AudioListener.volume = Volume;
            if (!Application.isEditor && PlayerPrefs.HasKey(ScreenModeKey))
                ApplyScreen(); // 한 번도 안 바꿨으면 유니티 기본(전체 화면 창)을 그대로 쓴다
        }
    }
}
