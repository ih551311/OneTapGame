using System.Collections.Generic;
using UnityEngine;

namespace LastBullet.Audio
{
    // 소리 파일이 없던 몇 가지 순간(물감 줍기, 맞았을 때, 쓰러짐, 종이 만들기, 그림 완성, 액자 걸기)에 쓰는 효과음 (2026-11-27 사용자 요청).
    // 파일 없이 코드가 처음 쓸 때 직접 만들어 둔다 (짧은 소리라서 순간적이다). 그래서 따로 가져온 소리의 저작권을 걱정할 일이 없다.
    // 소리 크기는 옵션의 소리 크기(AudioListener.volume)를 그대로 따른다.
    // 소리를 바꾸고 싶으면 아래 Build 함수의 주파수·길이를 고치거나, 그 자리에 Assets/Audio 의 파일을 불러 쓰도록 바꾼다.
    public static class GameSfx
    {
        // 2026-12-02 사용자 요청: 에셋 RPG Essentials Sound Effects(Leohpaz)의 소리를 쓴다.
        // 종류 이름과 같은 파일(Assets/Resources/Sfx/<이름>.wav)이 있으면 그 소리를, 없으면 아래 Build가 만든 소리를 낸다.
        // 소리를 바꾸려면 그 폴더의 wav 파일을 같은 이름으로 덮어쓴다.
        public enum Kind { Pickup, Hurt, Down, Craft, Done, Hang, Upgrade, Pause, Unpause, Portal }

        const int Rate = 44100;

        static readonly Dictionary<Kind, AudioClip> clips = new Dictionary<Kind, AudioClip>();
        static AudioSource source;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnPlay()
        {
            clips.Clear();
            source = null;
        }

        public static void Play(Kind kind, float volume = 1f)
        {
            if (source == null)
            {
                var go = new GameObject("GameSfx");
                Object.DontDestroyOnLoad(go);
                source = go.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 0f;
                source.ignoreListenerPause = true;
            }
            if (!clips.TryGetValue(kind, out var clip) || clip == null)
            {
                clip = Resources.Load<AudioClip>("Sfx/" + kind);
                if (clip == null)
                    clip = Build(kind);
                clips[kind] = clip;
            }
            source.pitch = Random.Range(0.95f, 1.05f);
            source.PlayOneShot(clip, volume);
        }

        static AudioClip Build(Kind kind)
        {
            switch (kind)
            {
                case Kind.Pickup: // 맑은 두 음이 올라간다
                    return Make("sfx_pickup", 0.2f, (t, n) =>
                        Tone(t, t < 0.08f ? 880f : 1318f, 0.5f) * Env(t, 0.004f, 14f) * 0.45f);
                case Kind.Hurt: // 둔한 퍽 소리
                    return Make("sfx_hurt", 0.25f, (t, n) =>
                        (Tone(t, Mathf.Lerp(150f, 55f, t / 0.25f), 0f) * 0.8f + Noise(n) * Env(t, 0.001f, 40f) * 0.5f) * Env(t, 0.002f, 12f) * 0.7f);
                case Kind.Down: // 낮아지며 사그라든다
                    return Make("sfx_down", 0.8f, (t, n) =>
                        (Tone(t, Mathf.Lerp(320f, 70f, t / 0.8f), 0.3f) * 0.7f + Noise(n) * 0.12f) * Env(t, 0.005f, 3.5f) * 0.6f);
                case Kind.Craft: // 종이 바스락 + 작은 톡
                    return Make("sfx_craft", 0.35f, (t, n) =>
                        Noise(n) * Env(t, 0.003f, 16f) * 0.35f * (Mathf.Sin(t * 70f) * 0.5f + 0.7f)
                        + Tone(t > 0.12f ? t - 0.12f : 0f, 520f, 0.2f) * (t > 0.12f ? Env(t - 0.12f, 0.002f, 18f) : 0f) * 0.4f);
                case Kind.Done: // 도·미·솔 세 음
                    return Make("sfx_done", 0.7f, (t, n) =>
                    {
                        float v = 0f;
                        if (t >= 0f) v += Tone(t, 523.25f, 0.4f) * Env(t, 0.004f, 5f);
                        if (t >= 0.12f) v += Tone(t - 0.12f, 659.25f, 0.4f) * Env(t - 0.12f, 0.004f, 5f);
                        if (t >= 0.24f) v += Tone(t - 0.24f, 783.99f, 0.4f) * Env(t - 0.24f, 0.004f, 4f);
                        return v * 0.3f;
                    });
                default: // Hang: 나무에 톡 걸리는 소리
                    return Make("sfx_hang", 0.22f, (t, n) =>
                        (Tone(t, 190f, 0.1f) * 0.8f + Noise(n) * Env(t, 0.001f, 70f) * 0.5f) * Env(t, 0.001f, 20f) * 0.7f);
            }
        }

        delegate float Sample(float t, int index);

        static AudioClip Make(string name, float seconds, Sample sample)
        {
            int count = Mathf.CeilToInt(seconds * Rate);
            var data = new float[count];
            for (int i = 0; i < count; i++)
                data[i] = Mathf.Clamp(sample(i / (float)Rate, i), -1f, 1f);
            var clip = AudioClip.Create(name, count, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        // 사인파 + 약간의 배음(harm: 배음 양)
        static float Tone(float t, float hz, float harm)
        {
            float p = 2f * Mathf.PI * hz * t;
            return Mathf.Sin(p) + harm * Mathf.Sin(2f * p);
        }

        // 빠르게 커졌다가(attack) 지수로 줄어드는(decay) 소리 모양
        static float Env(float t, float attack, float decay)
        {
            return Mathf.Clamp01(t / attack) * Mathf.Exp(-decay * t);
        }

        // 같은 번호는 늘 같은 잡음 (소리가 매번 똑같이 만들어지게)
        static float Noise(int index)
        {
            uint x = (uint)index * 747796405u + 2891336453u;
            x = ((x >> (int)((x >> 28) + 4u)) ^ x) * 277803737u;
            x = (x >> 22) ^ x;
            return (x & 0xFFFF) / 32767.5f - 1f;
        }
    }
}
