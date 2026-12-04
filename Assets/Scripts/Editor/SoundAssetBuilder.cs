using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace PukatScam.EditorTools
{
    /// <summary>
    /// Synthesises the placeholder sound effects as WAV files in Assets/Audio/Sfx: a "bloop" when a message is
    /// reeled in, a rising two-note chime for Tepat!, a falling "wah-wah" for Alamak! and a short tick for buttons.
    /// Replace the files with real sounds of the same names whenever they're ready.
    /// </summary>
    public static class SoundAssetBuilder
    {
        public const string Folder = "Assets/Audio/Sfx";
        public const string Catch = Folder + "/Catch.wav";
        public const string Tepat = Folder + "/Tepat.wav";
        public const string Alamak = Folder + "/Alamak.wav";
        public const string Tap = Folder + "/Tap.wav";

        private const int Rate = 44100;

        public static bool AllExist() => File.Exists(Catch) && File.Exists(Tepat) && File.Exists(Alamak) && File.Exists(Tap);

        [MenuItem("Pukat Scam/Create Placeholder Sounds")]
        public static void Create()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Audio")) AssetDatabase.CreateFolder("Assets", "Audio");
            if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/Audio", "Sfx");

            Write(Catch, CatchSound());
            Write(Tepat, TepatSound());
            Write(Alamak, AlamakSound());
            Write(Tap, TapSound());
            foreach (var p in new[] { Catch, Tepat, Alamak, Tap }) AssetDatabase.ImportAsset(p, ImportAssetOptions.ForceUpdate);
            Debug.Log("Pukat Scam: placeholder sounds written to " + Folder + ".");
        }

        // ---------- Sounds ----------

        /// <summary>A rising bloop with a little splash: the line comes up out of the water.</summary>
        private static float[] CatchSound()
        {
            var s = new float[(int)(Rate * 0.34f)];
            var rnd = new System.Random(7);
            double phase = 0;
            float lp = 0f;
            for (int i = 0; i < s.Length; i++)
            {
                float t = i / (float)Rate;
                float f = Mathf.Lerp(220f, 760f, Mathf.Clamp01(t / 0.16f));
                phase += 2 * Math.PI * f / Rate;
                float tone = (float)Math.Sin(phase) * Attack(t, 0.006f) * Mathf.Exp(-t * 13f);
                lp += 0.18f * ((float)rnd.NextDouble() * 2f - 1f - lp); // soft noise
                float splash = lp * Mathf.Exp(-t * 22f) * 0.9f;
                s[i] = (tone * 0.55f + splash) * 0.8f;
            }
            return s;
        }

        /// <summary>Two bright notes going up (G5, D6).</summary>
        private static float[] TepatSound()
        {
            var s = new float[(int)(Rate * 0.5f)];
            AddNote(s, 0f, 0.3f, 784f, 0.45f);
            AddNote(s, 0.1f, 0.4f, 1175f, 0.45f);
            return s;
        }

        /// <summary>Two soft notes sliding down, like "wah-wah".</summary>
        private static float[] AlamakSound()
        {
            var s = new float[(int)(Rate * 0.55f)];
            AddSlide(s, 0f, 0.22f, 392f, 330f);
            AddSlide(s, 0.22f, 0.33f, 330f, 233f);
            return s;
        }

        /// <summary>A short wooden tick.</summary>
        private static float[] TapSound()
        {
            var s = new float[(int)(Rate * 0.06f)];
            for (int i = 0; i < s.Length; i++)
            {
                float t = i / (float)Rate;
                float env = Attack(t, 0.001f) * Mathf.Exp(-t * 95f);
                s[i] = (Mathf.Sin(2 * Mathf.PI * 1250f * t) + 0.35f * Mathf.Sin(2 * Mathf.PI * 2600f * t)) * env * 0.5f;
            }
            return s;
        }

        private static void AddNote(float[] s, float start, float length, float freq, float gain)
        {
            int from = (int)(start * Rate), count = (int)(length * Rate);
            for (int i = 0; i < count && from + i < s.Length; i++)
            {
                float t = i / (float)Rate;
                float wave = Mathf.Sin(2 * Mathf.PI * freq * t) + 0.35f * Mathf.Sin(4 * Mathf.PI * freq * t) + 0.12f * Mathf.Sin(6 * Mathf.PI * freq * t);
                s[from + i] += wave * Attack(t, 0.004f) * Mathf.Exp(-t * 8f) * gain;
            }
        }

        private static void AddSlide(float[] s, float start, float length, float fromFreq, float toFreq)
        {
            int from = (int)(start * Rate), count = (int)(length * Rate);
            double phase = 0;
            for (int i = 0; i < count && from + i < s.Length; i++)
            {
                float t = i / (float)Rate;
                float f = Mathf.Lerp(fromFreq, toFreq, t / length) * (1f + 0.012f * Mathf.Sin(2 * Mathf.PI * 6f * t));
                phase += 2 * Math.PI * f / Rate;
                // Triangle wave: softer than a square, still a bit "buzzy".
                float tri = (float)(2.0 / Math.PI * Math.Asin(Math.Sin(phase)));
                float env = Attack(t, 0.01f) * Mathf.Clamp01((length - t) / 0.06f);
                s[from + i] += tri * env * 0.4f;
            }
        }

        private static float Attack(float t, float seconds) => Mathf.Clamp01(t / seconds);

        // ---------- WAV ----------

        private static void Write(string path, float[] samples)
        {
            using var stream = new FileStream(path, FileMode.Create);
            using var w = new BinaryWriter(stream);
            int dataBytes = samples.Length * 2;
            w.Write(new[] { 'R', 'I', 'F', 'F' });
            w.Write(36 + dataBytes);
            w.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' });
            w.Write(16);
            w.Write((short)1);        // PCM
            w.Write((short)1);        // mono
            w.Write(Rate);
            w.Write(Rate * 2);        // byte rate
            w.Write((short)2);        // block align
            w.Write((short)16);       // bits per sample
            w.Write(new[] { 'd', 'a', 't', 'a' });
            w.Write(dataBytes);
            foreach (float v in samples) w.Write((short)(Mathf.Clamp(v, -1f, 1f) * short.MaxValue));
        }
    }
}
