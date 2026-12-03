using PukatScam.Data;
using UnityEngine.SceneManagement;

namespace PukatScam.Gameplay
{
    /// <summary>Scene names, in build order. The builders and the runtime both use these.</summary>
    public static class SceneNames
    {
        public const string Splash = "Splash";
        public const string Jeti = "Jeti";
        public const string Catch = "Catch";
    }

    /// <summary>
    /// What carries over between scenes while the app runs: the day picked on Pilih Hari.
    /// Saved progress lives in <see cref="ProgressStore"/>, not here.
    /// </summary>
    public static class GameSession
    {
        /// <summary>The day to play in the Catch scene. Null when Catch is opened directly in the Editor.</summary>
        public static DayInfo SelectedDay { get; private set; }

        public static void StartDay(DayInfo day)
        {
            SelectedDay = day;
            SceneManager.LoadScene(SceneNames.Catch);
        }

        public static void GoToJeti() => SceneManager.LoadScene(SceneNames.Jeti);
    }
}
