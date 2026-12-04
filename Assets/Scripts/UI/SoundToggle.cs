using TMPro;
using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>Tetapan: the on/off switch for sound effects (knob right and sea green = on).</summary>
    public class SoundToggle : MonoBehaviour
    {
        [SerializeField] private UnityEngine.UI.Button button;
        [SerializeField] private UnityEngine.UI.Image track;
        [SerializeField] private RectTransform knob;
        [SerializeField] private TextMeshProUGUI stateText;
        [Tooltip("Knob x position when off (on is the mirror image).")]
        [SerializeField] private float knobOffX = -24f;

        private void Awake()
        {
            if (button != null) button.onClick.AddListener(Toggle);
        }

        private void OnEnable() => Refresh();

        public void Toggle()
        {
            SoundFx.Muted = !SoundFx.Muted;
            Refresh();
            SoundFx.Play(Sfx.Tap); // only heard when switching on
        }

        private void Refresh()
        {
            bool on = !SoundFx.Muted;
            if (track != null) track.color = on ? Palette.Sea : Palette.Tan;
            if (knob != null) knob.anchoredPosition = new Vector2(on ? -knobOffX : knobOffX, knob.anchoredPosition.y);
            if (stateText != null) stateText.text = on ? "Hidup" : "Senyap";
        }
    }
}
