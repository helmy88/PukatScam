using System.IO;
using System.Linq;
using PukatScam.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PukatScam.EditorTools
{
    /// <summary>
    /// Portfolio captures, played by <see cref="PortfolioDriver"/> in Play mode from the Splash scene:
    /// seven 1080 × 2340 screenshots in Portfolio/Screenshots, and a 720 × 1560 gameplay video (Unity Recorder)
    /// at Portfolio/pukat-scam-gameplay.mp4. Portfolio/ is git-ignored.
    /// Saved progress and the playtest CSVs the run creates are put back as they were afterwards.
    /// Set the Game view to 1080 × 2340 before capturing screenshots (they are taken at the Game view's size).
    /// </summary>
    [InitializeOnLoad]
    public static class PortfolioCapture
    {
        public const string Folder = "Portfolio";
        public static string ScreenshotFolder => Path.GetFullPath(Path.Combine(Folder, "Screenshots"));
        public static string VideoPathNoExtension => Path.GetFullPath(Path.Combine(Folder, "pukat-scam-gameplay")).Replace('\\', '/');

        private const string JobKey = "PukatScam.Portfolio.Job";
        private const string RestoreKey = "PukatScam.Portfolio.Restore";
        private const string CsvBeforeKey = "PukatScam.Portfolio.CsvBefore";
        private const string RunInBackgroundKey = "PukatScam.Portfolio.RunInBackground";
        private const int DaysToRestore = 10;

        static PortfolioCapture() => EditorApplication.playModeStateChanged += OnPlayModeChanged;

        [MenuItem("Pukat Scam/Portfolio/Capture Screenshots")]
        public static void CaptureScreenshots()
        {
            if (Prepare(PortfolioDriver.Job.Screenshots)) EditorApplication.EnterPlaymode();
        }

        [MenuItem("Pukat Scam/Portfolio/Record Gameplay Video")]
        public static void RecordVideo()
        {
            if (Prepare(PortfolioDriver.Job.Video)) EditorApplication.EnterPlaymode();
        }

        /// <summary>
        /// Opens Splash and arms the job for the next Play mode. Use directly when Play mode is entered another way
        /// (e.g. the unity CLI, which also keeps the game ticking while the Editor is unfocused).
        /// </summary>
        public static bool Prepare(PortfolioDriver.Job job)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("Portfolio: exit Play mode first.");
                return false;
            }
            if (EditorSceneManager.GetActiveScene().isDirty)
            {
                Debug.LogWarning("Portfolio: the open scene has unsaved changes; save or discard them first.");
                return false;
            }

            Directory.CreateDirectory(ScreenshotFolder);
            SaveProgressSnapshot();
            // Start from a returning player: no onboarding cards, sound on for the video.
            ProgressStore.OnboardingSeen = true;
            ProgressStore.SoundMuted = false;

            // Keep the game ticking while the Editor window is unfocused; restored afterwards.
            SessionState.SetInt(RunInBackgroundKey, PlayerSettings.runInBackground ? 2 : 1);
            PlayerSettings.runInBackground = true;

            SessionState.SetInt(JobKey, (int)job + 1);
            EditorSceneManager.OpenScene("Assets/Scenes/Splash.unity");
            return true;
        }

        private static void OnPlayModeChanged(PlayModeStateChange change)
        {
            int job = SessionState.GetInt(JobKey, 0);
            if (change == PlayModeStateChange.EnteredPlayMode && job > 0)
            {
                SessionState.EraseInt(JobKey);
                new PortfolioDriver
                {
                    job = (PortfolioDriver.Job)(job - 1),
                    screenshotFolder = ScreenshotFolder,
                    videoPathNoExtension = VideoPathNoExtension
                }.Begin();
            }
            else if (change == PlayModeStateChange.EnteredEditMode)
            {
                int runInBackground = SessionState.GetInt(RunInBackgroundKey, 0);
                if (runInBackground > 0)
                {
                    PlayerSettings.runInBackground = runInBackground == 2;
                    SessionState.EraseInt(RunInBackgroundKey);
                }
                if (SessionState.GetString(RestoreKey, "") != "") RestoreProgress();
            }
        }

        /// <summary>Onboarding flag, sound setting, best scores and the playtest CSVs already on disk.</summary>
        private static void SaveProgressSnapshot()
        {
            var parts = new[] { ProgressStore.OnboardingSeen ? "1" : "0", ProgressStore.SoundMuted ? "1" : "0" }
                .Concat(Enumerable.Range(1, DaysToRestore)
                    .Select(d => ProgressStore.HasBestScore(d) ? ProgressStore.GetBestScore(d).ToString() : "-"));
            SessionState.SetString(RestoreKey, string.Join(",", parts));
            SessionState.SetString(CsvBeforeKey, string.Join("|", CsvFiles()));
        }

        private static void RestoreProgress()
        {
            var parts = SessionState.GetString(RestoreKey, "").Split(',');
            SessionState.EraseString(RestoreKey);
            ProgressStore.ClearAll();
            ProgressStore.OnboardingSeen = parts[0] == "1";
            ProgressStore.SoundMuted = parts[1] == "1";
            for (int d = 1; d <= DaysToRestore && d + 1 < parts.Length; d++)
                if (int.TryParse(parts[d + 1], out int best)) ProgressStore.RecordScore(d, best);

            var before = SessionState.GetString(CsvBeforeKey, "").Split('|');
            SessionState.EraseString(CsvBeforeKey);
            foreach (var file in CsvFiles().Where(f => !before.Contains(f))) File.Delete(file);
            Debug.Log("Portfolio: saved progress restored and the run's playtest CSVs removed.");
        }

        private static string[] CsvFiles() =>
            Directory.Exists(PlaytestLog.Folder) ? Directory.GetFiles(PlaytestLog.Folder, "*.csv") : new string[0];
    }
}
