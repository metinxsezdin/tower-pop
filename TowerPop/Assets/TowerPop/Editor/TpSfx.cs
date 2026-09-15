// Prosedürel ses efektleri (köpüklü / cartoon): editörde sentezlenip Resources/Sfx/*.wav olarak yazılır.
// Playworks'te AudioClip.Create/SetData olmadığından runtime sentez yok; Sfx.Play hazır klibi tonla çalar.
//   unity run TowerPop -- -executeMethod TowerPop.EditorTools.TpSfx.Generate -logFile Logs/sfx.log
using System;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace TowerPop.EditorTools
{
    public static class TpSfx
    {
        const int Rate = 22050;
        static readonly string Dir = "Assets/TowerPop/Resources/" + Sfx.Folder + "/";

        [MenuItem("Tower Pop/Sesleri üret")]
        public static void Generate()
        {
            Directory.CreateDirectory(Dir);
            Write(Sfx.Swap, SwapSound());
            Write(Sfx.Reject, RejectSound());
            Write(Sfx.Pop, PopSound());
            Write(Sfx.Combo, ComboSound());
            Write(Sfx.Bomb, BombSound());
            Write(Sfx.Blade, BladeSound());
            Write(Sfx.RowUp, RowUpSound());
            Write(Sfx.UhOh, UhOhSound());
            Write(Sfx.Tick, TickSound());
            Write(Sfx.Win, WinSound());
            Write(Sfx.ChestClose, ChestCloseSound());
            Write(Sfx.Collapse, CollapseSound());
            Write(Sfx.Lose, LoseSound());
            AssetDatabase.Refresh();

            foreach (var name in Sfx.All)
            {
                string path = Dir + name + ".wav";
                var importer = AssetImporter.GetAtPath(path) as AudioImporter;
                if (importer == null) { Debug.LogWarning("[TowerPop] ses içe aktarılamadı: " + path); continue; }
                importer.forceToMono = true;
                var settings = importer.defaultSampleSettings;
                settings.loadType = AudioClipLoadType.DecompressOnLoad;
                settings.compressionFormat = AudioCompressionFormat.Vorbis;
                settings.quality = 0.7f;
                importer.defaultSampleSettings = settings;
                importer.SaveAndReimport();
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "[TowerPop] ses {0}: {1:0.00} sn", name, clip != null ? clip.length : 0f));
            }
            ImportMusic();
        }

        /// Stable Audio döngüsü (elle konur): mono, düşük kaliteli Vorbis. Playable boyut sınırı sıkı.
        static void ImportMusic()
        {
            string path = Dir + Sfx.Music + ".wav";
            var importer = AssetImporter.GetAtPath(path) as AudioImporter;
            if (importer == null) { Debug.LogWarning("[TowerPop] müzik yok: " + path); return; }
            importer.forceToMono = true;
            importer.loadInBackground = true;
            var settings = importer.defaultSampleSettings;
            settings.loadType = AudioClipLoadType.CompressedInMemory;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = 0.35f;
            settings.sampleRateSetting = AudioSampleRateSetting.OverrideSampleRate;
            settings.sampleRateOverride = 22050;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "[TowerPop] müzik {0}: {1:0.00} sn, {2} kanal, {3} Hz",
                Sfx.Music, clip != null ? clip.length : 0f, clip != null ? clip.channels : 0, clip != null ? clip.frequency : 0));
        }

        // ---- sesler -------------------------------------------------------------------------------

        /// Blok değiştirme: yukarı kayan yumuşak "blup".
        static float[] SwapSound()
        {
            var b = Buffer(0.13f);
            Tone(b, 0f, 0.12f, t => Mathf.Lerp(320f, 800f, Mathf.Pow(t, 0.6f)), t => Attack(t, 60f) * Mathf.Exp(-4f * t) * (1f - t), 0.7f, 0.15f);
            return b;
        }

        /// Geçersiz hamle: iki inen "bonk".
        static float[] RejectSound()
        {
            var b = Buffer(0.32f);
            Tone(b, 0f, 0.12f, t => 270f - 90f * t, Pluck(6f), 0.65f, 0.5f);
            Tone(b, 0.14f, 0.16f, t => 205f - 75f * t, Pluck(6f), 0.65f, 0.5f);
            return b;
        }

        /// Eşleşme: su damlası "pop" (hızlı üstel yükseliş + minik tık).
        static float[] PopSound()
        {
            var b = Buffer(0.11f);
            Tone(b, 0f, 0.09f, t => 480f * Mathf.Pow(3.4f, t), t => Attack(t, 90f) * Mathf.Exp(-6f * t), 0.85f, 0f);
            Noise(b, 0f, 0.02f, t => 4500f, t => Mathf.Exp(-10f * t), 0.25f, 11);
            return b;
        }

        /// Kombo: yükselen üç köpük (Do-Mi-Sol).
        static float[] ComboSound()
        {
            var b = Buffer(0.46f);
            float[] notes = { 523.25f, 659.25f, 783.99f };
            for (int i = 0; i < notes.Length; i++)
            {
                float f = notes[i];
                Tone(b, i * 0.12f, 0.16f, t => f * (0.8f + 0.35f * Mathf.Sqrt(t)), Pluck(5f), 0.6f, 0.1f);
            }
            return b;
        }

        /// Bomba: köpüklü "bloop" üstünde inen gümbürtü + gürültü patlaması.
        static float[] BombSound()
        {
            var b = Buffer(0.62f);
            Tone(b, 0f, 0.55f, t => Mathf.Lerp(240f, 55f, Mathf.Sqrt(t)), t => Attack(t, 100f) * Mathf.Exp(-3.5f * t), 0.9f, 0.3f);
            Noise(b, 0f, 0.38f, t => Mathf.Lerp(3000f, 300f, t), t => Mathf.Exp(-5f * t), 0.6f, 23);
            Tone(b, 0f, 0.13f, t => 600f + 900f * t, Pluck(8f), 0.3f, 0f);
            return b;
        }

        /// Bıçak: yükselen "zzip" + süzgeçli gürültü hışırtısı.
        static float[] BladeSound()
        {
            var b = Buffer(0.34f);
            Noise(b, 0f, 0.3f, t => Mathf.Lerp(600f, 5000f, t), t => Mathf.Sin(Mathf.PI * t), 0.55f, 37);
            Tone(b, 0f, 0.28f, t => 400f * Mathf.Pow(4f, t), t => Mathf.Sin(Mathf.PI * t) * 0.6f, 0.4f, 0f);
            return b;
        }

        /// Yeni sıra: alçak, sessiz "bloop".
        static float[] RowUpSound()
        {
            var b = Buffer(0.2f);
            Tone(b, 0f, 0.19f, t => Mathf.Lerp(140f, 260f, Mathf.Pow(t, 0.7f)), t => Attack(t, 20f) * Mathf.Exp(-3f * t) * (1f - t), 0.6f, 0.2f);
            return b;
        }

        /// Panik: çizgi film "uh-oh" (titreşimli iki ton, ikincisi aşağı kayar).
        static float[] UhOhSound()
        {
            var b = Buffer(0.62f);
            Tone(b, 0f, 0.22f, t => 520f * (1f + 0.03f * Mathf.Sin(t * 40f)), t => Attack(t, 30f) * (1f - Mathf.Pow(t, 4f)), 0.6f, 0.35f);
            Tone(b, 0.26f, 0.34f, t => Mathf.Lerp(470f, 330f, t) * (1f + 0.03f * Mathf.Sin(t * 40f)), t => Attack(t, 30f) * (1f - t * t), 0.6f, 0.35f);
            return b;
        }

        /// Gerilim tiki: "blip-blop".
        static float[] TickSound()
        {
            var b = Buffer(0.16f);
            Tone(b, 0f, 0.05f, t => 900f - 100f * t, Pluck(12f), 0.5f, 0f);
            Tone(b, 0.07f, 0.08f, t => 660f - 80f * t, Pluck(12f), 0.5f, 0f);
            return b;
        }

        /// Kazanma: yükselen köpük arpeji, sonunda zıplayan "boing" ve pırıltılar.
        static float[] WinSound()
        {
            var b = Buffer(1.15f);
            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.5f };
            for (int i = 0; i < notes.Length; i++)
            {
                float f = notes[i];
                Tone(b, i * 0.12f, 0.2f, t => f * (0.85f + 0.2f * Mathf.Sqrt(t)), Pluck(4f), 0.55f, 0.12f);
            }
            Tone(b, 0.48f, 0.6f, t => 1046.5f * (1f + 0.06f * Mathf.Sin(t * 50f) * Mathf.Exp(-3f * t)), t => Attack(t, 50f) * Mathf.Exp(-3f * t), 0.5f, 0.1f);
            var rng = new System.Random(5);
            for (int i = 0; i < 6; i++)
            {
                float f = 2000f + (float)rng.NextDouble() * 1400f;
                Tone(b, 0.52f + i * 0.07f + (float)rng.NextDouble() * 0.03f, 0.08f, t => f, Pluck(14f), 0.18f, 0f);
            }
            return b;
        }

        /// Sandık kapanışı: tahta "tok" + yaylı boing.
        static float[] ChestCloseSound()
        {
            var b = Buffer(0.46f);
            Tone(b, 0f, 0.2f, t => Mathf.Lerp(130f, 70f, t), t => Attack(t, 120f) * Mathf.Exp(-8f * t), 0.9f, 0.4f);
            Noise(b, 0f, 0.05f, t => 1500f, t => Mathf.Exp(-20f * t), 0.4f, 41);
            Tone(b, 0.05f, 0.4f, t => 300f * (1f + 0.18f * Mathf.Sin(t * 60f) * Mathf.Exp(-4f * t)), t => Attack(t, 40f) * Mathf.Exp(-4f * t), 0.35f, 0.1f);
            return b;
        }

        /// Çöküş: inen, dağınık bonk'lar ve gürültü yuvarlanması.
        static float[] CollapseSound()
        {
            var b = Buffer(1.05f);
            var rng = new System.Random(77);
            for (int i = 0; i < 10; i++)
            {
                float f = Mathf.Lerp(700f, 180f, i / 9f) * (0.9f + 0.2f * (float)rng.NextDouble());
                Tone(b, i * 0.08f + (float)rng.NextDouble() * 0.03f, 0.13f, t => f * (1.3f - 0.5f * t), Pluck(8f), 0.5f, 0.3f);
            }
            Noise(b, 0f, 0.95f, t => Mathf.Lerp(2500f, 400f, t), t => Mathf.Exp(-2.5f * t), 0.35f, 91);
            return b;
        }

        /// Kaybetme: üzgün "vah-vah-vah-vaaah" (titreşimli, pirinç tınılı inen notalar).
        static float[] LoseSound()
        {
            var b = Buffer(1.55f);
            float[] notes = { 392f, 370f, 349.23f };
            for (int i = 0; i < notes.Length; i++)
            {
                float f = notes[i];
                Tone(b, i * 0.3f, 0.26f, t => f * (1f + 0.025f * Mathf.Sin(t * 10f)), t => Attack(t, 15f) * (1f - Mathf.Pow(t, 3f)), 0.5f, 0.6f);
            }
            Tone(b, 0.9f, 0.62f, t => Mathf.Lerp(330f, 290f, t) * (1f + 0.035f * Mathf.Sin(t * 30f)), t => Attack(t, 15f) * (1f - Mathf.Pow(t, 2f)), 0.55f, 0.6f);
            return b;
        }

        // ---- sentez yardımcıları ------------------------------------------------------------------

        static float[] Buffer(float seconds) { return new float[Mathf.CeilToInt(seconds * Rate)]; }

        static float Attack(float t, float speed) { return Mathf.Min(1f, t * speed); }

        static Func<float, float> Pluck(float decay) { return t => Attack(t, 40f) * Mathf.Exp(-decay * t); }

        /// Faz birikimli sinüs (frekans kayarken tık yok); t 0..1 notanın kendi zamanı. harmonics tınıyı kalınlaştırır.
        static void Tone(float[] buf, float start, float duration, Func<float, float> freq, Func<float, float> env, float gain, float harmonics)
        {
            int s0 = Mathf.RoundToInt(start * Rate), n = Mathf.RoundToInt(duration * Rate);
            double phase = 0;
            for (int i = 0; i < n && s0 + i < buf.Length; i++)
            {
                float t = (float)i / n;
                phase += 2.0 * Math.PI * freq(t) / Rate;
                float v = (float)(Math.Sin(phase) + harmonics * 0.5 * Math.Sin(2 * phase) + harmonics * 0.25 * Math.Sin(3 * phase));
                buf[s0 + i] += v * env(t) * gain;
            }
        }

        /// Tek kutuplu alçak geçiren süzgeçten geçmiş beyaz gürültü; cutoff Hz, t 0..1.
        static void Noise(float[] buf, float start, float duration, Func<float, float> cutoff, Func<float, float> env, float gain, int seed)
        {
            var rng = new System.Random(seed);
            int s0 = Mathf.RoundToInt(start * Rate), n = Mathf.RoundToInt(duration * Rate);
            float y = 0f;
            for (int i = 0; i < n && s0 + i < buf.Length; i++)
            {
                float t = (float)i / n;
                float a = 1f - Mathf.Exp(-2f * Mathf.PI * cutoff(t) / Rate);
                y += a * ((float)(rng.NextDouble() * 2.0 - 1.0) - y);
                buf[s0 + i] += y * env(t) * gain * 2f;
            }
        }

        /// Tepe 0.85'e normalize, son 5 ms'de sönümle; 16 bit mono PCM WAV yaz.
        static void Write(string name, float[] samples)
        {
            float peak = 0f;
            foreach (var s in samples) peak = Mathf.Max(peak, Mathf.Abs(s));
            float scale = peak > 1e-5f ? 0.85f / peak : 1f;
            int fade = Mathf.Min(samples.Length, Rate / 200);
            for (int i = 0; i < samples.Length; i++)
            {
                float v = samples[i] * scale;
                int fromEnd = samples.Length - 1 - i;
                if (fromEnd < fade) v *= (float)fromEnd / fade;
                samples[i] = Mathf.Clamp(v, -1f, 1f);
            }

            using (var stream = new FileStream(Dir + name + ".wav", FileMode.Create))
            using (var w = new BinaryWriter(stream))
            {
                int dataBytes = samples.Length * 2;
                w.Write(new[] { 'R', 'I', 'F', 'F' });
                w.Write(36 + dataBytes);
                w.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' });
                w.Write(16);
                w.Write((short)1);      // PCM
                w.Write((short)1);      // mono
                w.Write(Rate);
                w.Write(Rate * 2);      // byte rate
                w.Write((short)2);      // block align
                w.Write((short)16);     // bits
                w.Write(new[] { 'd', 'a', 't', 'a' });
                w.Write(dataBytes);
                foreach (var s in samples) w.Write((short)Mathf.RoundToInt(s * short.MaxValue));
            }
        }
    }
}
