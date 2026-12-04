using PukatScam.Gameplay;
using TMPro;
using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>
    /// "Hari selesai" result sheet: what was caught, Mata, best score, with MAIN SEMULA and KEMBALI KE JETI.
    /// </summary>
    public class DayEndPanel : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI subtitleText;
        [SerializeField] private TextMeshProUGUI scamsText;
        [SerializeField] private TextMeshProUGUI genuineText;
        [SerializeField] private TextMeshProUGUI mistakesText;
        [SerializeField] private TextMeshProUGUI accuracyText;
        [Tooltip("Accuracy on scam messages, e.g. \"5/6 · 83%\".")]
        [SerializeField] private TextMeshProUGUI scamAccuracyText;
        [Tooltip("Accuracy on genuine messages.")]
        [SerializeField] private TextMeshProUGUI genuineAccuracyText;
        [SerializeField] private TextMeshProUGUI averageTimeText;
        [SerializeField] private TextMeshProUGUI scoreText;
        [Tooltip("\"Rekod baru!\" or \"Terbaik\" heading in the tan box.")]
        [SerializeField] private TextMeshProUGUI bestTitleText;
        [SerializeField] private TextMeshProUGUI bestText;
        [SerializeField] private UnityEngine.UI.Button replayButton;
        [SerializeField] private UnityEngine.UI.Button jetiButton;

        public UnityEngine.UI.Button ReplayButton => replayButton;
        public UnityEngine.UI.Button JetiButton => jetiButton;

        public void Show(int dayNumber, DayState state, int bestScore, bool isNewBest, float averageDecisionSeconds)
        {
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            if (titleText != null) titleText.text = state.OutOfBait ? "Umpan habis!" : $"Hari {dayNumber} selesai!";
            if (subtitleText != null)
                subtitleText.text = state.OutOfBait
                    ? $"Hari {dayNumber}: {state.MistakeCount} kali tersilap."
                    : $"Semua {state.TotalCatches} tangkapan selesai.";
            if (scamsText != null) scamsText.text = state.ScamsReleased.ToString();
            if (genuineText != null) genuineText.text = state.GenuineKept.ToString();
            if (mistakesText != null) mistakesText.text = state.MistakeCount.ToString();
            if (accuracyText != null) accuracyText.text = $"{Mathf.RoundToInt(state.Accuracy * 100f)}%";
            if (scamAccuracyText != null) scamAccuracyText.text = Share(state.ScamsReleased, state.ScamsSeen);
            if (genuineAccuracyText != null) genuineAccuracyText.text = Share(state.GenuineKept, state.GenuineSeen);
            if (averageTimeText != null)
                averageTimeText.text = state.AnsweredCount == 0 ? "-" : $"{averageDecisionSeconds.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)} s";
            if (scoreText != null) scoreText.text = $"+{state.Score} mata";
            if (bestTitleText != null) bestTitleText.text = isNewBest ? "Rekod baru!" : "Rekod terbaik";
            if (bestText != null) bestText.text = $"Terbaik untuk Hari {dayNumber}: {bestScore} mata";
        }

        public void Hide() => gameObject.SetActive(false);

        /// <summary>"5/6 · 83%", or "-" when there were none.</summary>
        private static string Share(int correct, int seen) =>
            seen == 0 ? "-" : $"{correct}/{seen} · {Mathf.RoundToInt(100f * correct / seen)}%";
    }
}
