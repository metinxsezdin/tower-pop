using System.Collections.Generic;
using UnityEngine;

namespace TowerPop
{
    /// Prosedürel ses efektleri: TpSfx editörde sentezler → Resources/Sfx/*.wav (luna.json includes).
    /// Playworks'ün AudioClip'inde Create/SetData yok; sesler hazır klip, ton ve seviye burada verilir.
    public static class Sfx
    {
        /// Klasör adında büyük 'I' olmamalı: Luna export'u yolları Türkçe kültürle küçültüyor.
        public const string Folder = "Sfx";

        public const string Swap = "sfx_swap";
        public const string Reject = "sfx_reject";
        public const string Pop = "sfx_pop";
        public const string Combo = "sfx_combo";
        public const string Bomb = "sfx_bomb";
        public const string Blade = "sfx_blade";
        public const string RowUp = "sfx_row_up";
        public const string UhOh = "sfx_uh_oh";
        public const string Tick = "sfx_tick";
        public const string Win = "sfx_win";
        public const string ChestClose = "sfx_chest_close";
        public const string Collapse = "sfx_collapse";
        public const string Lose = "sfx_lose";

        public static readonly string[] All =
        {
            Swap, Reject, Pop, Combo, Bomb, Blade, RowUp, UhOh, Tick, Win, ChestClose, Collapse, Lose,
        };

        /// Stable Audio ile üretilen arka plan döngüsü (TpSfx sıkıştırır).
        public const string Music = "music_loop";

        const int Voices = 6;
        static AudioSource[] sources;
        static AudioSource music;
        static int next;
        static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();

        /// GameRoot'un kalıcı objesine bir kez kurulur; oturum yeniden kurulsa da sesler yaşar.
        public static void Init(Transform host)
        {
            if (sources != null && sources[0] != null) return;
            var root = Objects.Create("sfx").transform;
            root.SetParent(host, false);
            sources = new AudioSource[Voices];
            for (int i = 0; i < Voices; i++)
            {
                var voice = Objects.Create("voice");
                voice.transform.SetParent(root, false);
                var source = voice.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 0f;
                sources[i] = source;
            }
            var musicVoice = Objects.Create("music");
            musicVoice.transform.SetParent(root, false);
            music = musicVoice.AddComponent<AudioSource>();
            music.playOnAwake = false;
            music.spatialBlend = 0f;
            music.loop = true;
            next = 0;
        }

        /// Döngüdeki müzik; zaten bu klip çalıyorsa sadece seviyeyi günceller.
        /// Tarayıcı ilk dokunuşa kadar sesi açmaz; Playworks çalmayı o ana erteler.
        public static void PlayMusic(string name, float volume)
        {
            if (music == null) return;
            var clip = Load(name);
            if (clip == null) return;
            music.volume = volume;
            if (music.clip == clip && music.isPlaying) return;
            music.clip = clip;
            music.Play();
        }

        public static void SetMusicVolume(float volume)
        {
            if (music != null) music.volume = volume;
        }

        public static void Play(string name) { Play(name, 1f, 1f); }

        public static void Play(string name, float volume) { Play(name, volume, 1f); }

        /// Sıradaki sesi çalar; her ses kaynağının tonu ayrı olduğu için üst üste binen sesler birbirini bozmaz.
        public static void Play(string name, float volume, float pitch)
        {
            if (sources == null || sources[0] == null) return;
            var clip = Load(name);
            if (clip == null) return;
            var source = sources[next];
            next = (next + 1) % sources.Length;
            source.pitch = pitch;
            source.PlayOneShot(clip, volume);
        }

        /// Hafif rastgele ton: aynı ses art arda mekanik duyulmasın.
        public static float Vary(float pitch, float amount)
        {
            return pitch * (1f + Random.Range(-amount, amount));
        }

        static AudioClip Load(string name)
        {
            AudioClip clip;
            if (clips.TryGetValue(name, out clip) && clip != null) return clip;
            clip = Resources.Load<AudioClip>(Folder + "/" + name);
            clips[name] = clip;
            return clip;
        }
    }
}
