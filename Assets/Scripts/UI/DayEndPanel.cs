using PukatScam.Gameplay;
using TMPro;
using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>"Hari Selesai" summary: score and accuracy.</summary>
    public class DayEndPanel : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI subtitleText;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI accuracyText;
        [SerializeField] private UnityEngine.UI.Button replayButton;

        public UnityEngine.UI.Button ReplayButton => replayButton;

        public void Show(DayState state)
        {
            gameObject.SetActive(true);
            if (subtitleText != null)
                subtitleText.text = state.OutOfBait ? "Umpan dah habis!" : $"Semua {state.TotalCatches} tangkapan selesai.";
            if (scoreText != null) scoreText.text = $"Mata: {state.Score}";
            if (accuracyText != null)
                accuracyText.text = $"Ketepatan: {Mathf.RoundToInt(state.Accuracy * 100f)}%  ({state.CorrectCount}/{state.AnsweredCount})";
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
