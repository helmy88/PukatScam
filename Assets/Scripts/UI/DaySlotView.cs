using PukatScam.Data;
using TMPro;
using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>One row on Pilih Hari: playable days show the location and best score; others show as locked.</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class DaySlotView : MonoBehaviour
    {
        [SerializeField] private UnityEngine.UI.Button button;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI detailText;
        [SerializeField] private GameObject lockIcon;

        public UnityEngine.UI.Button Button => button;
        public DayInfo Day { get; private set; }

        public void Bind(DayInfo day, bool hasBest, int best)
        {
            Day = day;
            gameObject.SetActive(day != null);
            if (day == null) return;

            bool playable = day.IsPlayable;
            if (titleText != null) titleText.text = $"Hari {day.dayNumber}";
            if (detailText != null)
            {
                detailText.text = !playable ? "Terkunci"
                    : hasBest ? $"{day.locationName}  ·  Terbaik: {best}"
                    : day.locationName;
            }
            if (lockIcon != null) lockIcon.SetActive(!playable);
            if (button != null) button.interactable = playable;
            GetComponent<CanvasGroup>().alpha = playable ? 1f : 0.55f;
        }
    }
}
