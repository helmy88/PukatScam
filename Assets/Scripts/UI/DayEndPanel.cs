using PukatScam.Gameplay;
using TMPro;
using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>"Hari Selesai" summary: score, accuracy and best score, with MAIN SEMULA and KEMBALI KE JETI.</summary>
    public class DayEndPanel : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI subtitleText;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI accuracyText;
        [SerializeField] private TextMeshProUGUI bestText;
        [SerializeField] private UnityEngine.UI.Button replayButton;
        [SerializeField] private UnityEngine.UI.Button jetiButton;

        public UnityEngine.UI.Button ReplayButton => replayButton;
        public UnityEngine.UI.Button JetiButton => jetiButton;

        public void Show(DayState state, int bestScore, bool isNewBest)
        {
            gameObject.SetActive(true);
            if (subtitleText != null)
                subtitleText.text = state.OutOfBait ? "Umpan dah habis!" : $"Semua {state.TotalCatches} tangkapan selesai.";
            if (scoreText != null) scoreText.text = $"Mata: {state.Score}";
            if (accuracyText != null)
                accuracyText.text = $"Ketepatan: {Mathf.RoundToInt(state.Accuracy * 100f)}%  ({state.CorrectCount}/{state.AnsweredCount})";
            if (bestText != null) bestText.text = isNewBest ? $"Rekod baru! Terbaik: {bestScore}" : $"Terbaik: {bestScore}";
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
