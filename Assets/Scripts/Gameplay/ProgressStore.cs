using UnityEngine;

namespace PukatScam.Gameplay
{
    /// <summary>
    /// Saved progress and settings, in PlayerPrefs: whether onboarding was seen, the best score per day,
    /// and the sound setting (a setting, so <see cref="ClearAll"/> keeps it).
    /// </summary>
    public static class ProgressStore
    {
        private const string Prefix = "pukatscam.";
        private const string OnboardingKey = Prefix + "onboardingSeen";
        private const string BestScorePrefix = Prefix + "bestScore.day";
        private const string SoundMutedKey = Prefix + "soundMuted";

        /// <summary>Highest day number whose best score may be stored; used when clearing progress.</summary>
        private const int MaxDays = 100;

        public static bool OnboardingSeen
        {
            get => PlayerPrefs.GetInt(OnboardingKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(OnboardingKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Tetapan: sound effects off.</summary>
        public static bool SoundMuted
        {
            get => PlayerPrefs.GetInt(SoundMutedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(SoundMutedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool HasBestScore(int day) => PlayerPrefs.HasKey(BestScorePrefix + day);

        public static int GetBestScore(int day) => PlayerPrefs.GetInt(BestScorePrefix + day, 0);

        /// <summary>Stores the score if it beats the saved best. Returns true for a new best.</summary>
        public static bool RecordScore(int day, int score)
        {
            if (HasBestScore(day) && score <= GetBestScore(day)) return false;
            PlayerPrefs.SetInt(BestScorePrefix + day, score);
            PlayerPrefs.Save();
            return true;
        }

        /// <summary>Removes only this game's keys (onboarding flag and best scores).</summary>
        public static void ClearAll()
        {
            PlayerPrefs.DeleteKey(OnboardingKey);
            for (int day = 1; day <= MaxDays; day++) PlayerPrefs.DeleteKey(BestScorePrefix + day);
            PlayerPrefs.Save();
        }
    }
}
