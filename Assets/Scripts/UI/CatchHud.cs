using TMPro;
using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>Top bar (Hari, location, catch counter, Umpan dots) and the Air surut tide bar.</summary>
    public class CatchHud : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI dayText;
        [SerializeField] private TextMeshProUGUI locationText;
        [SerializeField] private TextMeshProUGUI counterText;
        [SerializeField] private UnityEngine.UI.Image[] baitDots;

        [SerializeField] private TextMeshProUGUI tideText;
        [Tooltip("Stretched horizontally inside the tide bar; its anchorMax.x is the time left (0..1).")]
        [SerializeField] private RectTransform tideFill;
        [SerializeField] private UnityEngine.UI.Image tideFillImage;
        [Tooltip("Below this many seconds the tide bar turns red.")]
        [SerializeField] private float lowTideSeconds = 10f;

        public void SetDay(int day, string location)
        {
            if (dayText != null) dayText.text = $"Hari {day}";
            if (locationText != null) locationText.text = location;
        }

        public void SetCounter(int catchNumber, int total)
        {
            if (counterText != null) counterText.text = $"J {catchNumber}/{total}";
        }

        public void SetBait(int bait)
        {
            if (baitDots == null) return;
            for (int i = 0; i < baitDots.Length; i++)
            {
                if (baitDots[i] == null) continue;
                // Full dot = bait left; faded dot = bait lost.
                baitDots[i].color = i < bait ? Palette.Brown : Palette.Brown.WithAlpha(0.2f);
            }
        }

        public void SetTide(float secondsLeft, float totalSeconds)
        {
            int whole = Mathf.CeilToInt(Mathf.Max(0f, secondsLeft));
            if (tideText != null) tideText.text = $"Air surut dalam {whole / 60}:{whole % 60:00}";

            float fraction = totalSeconds > 0f ? Mathf.Clamp01(secondsLeft / totalSeconds) : 0f;
            if (tideFill != null)
            {
                var max = tideFill.anchorMax;
                max.x = fraction;
                tideFill.anchorMax = max;
            }
            if (tideFillImage != null)
                tideFillImage.color = secondsLeft <= lowTideSeconds ? Palette.Red : Palette.Sand;
        }
    }
}
