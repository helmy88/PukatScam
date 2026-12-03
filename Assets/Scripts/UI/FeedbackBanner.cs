using System.Collections;
using PukatScam.Gameplay;
using TMPro;
using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>Short "Tepat!" / "Alamak!" message after each answer.</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class FeedbackBanner : MonoBehaviour
    {
        [SerializeField] private UnityEngine.UI.Image background;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI detailText;

        private CanvasGroup _group;
        private Coroutine _pop;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _group.blocksRaycasts = false;
            _group.interactable = false;
            Hide();
        }

        public void Show(AnswerResult result)
        {
            if (result.IsCorrect)
            {
                // Paper card on the sea, so it stands out from the background.
                Set("Tepat!", $"+{result.ScoreDelta} mata", Palette.Paper, Palette.Sea, Palette.Ink);
            }
            else
            {
                string what = result.WasScam ? "Itu mesej SCAM." : "Itu mesej BETUL.";
                string lead = result.TimedOut ? "Air dah surut! " : string.Empty;
                Set("Alamak!", $"{lead}{what}\n-1 umpan", Palette.Red, Palette.Paper, Palette.Paper);
            }

            if (_pop != null) StopCoroutine(_pop);
            _pop = StartCoroutine(Pop());
        }

        public void Hide()
        {
            if (_pop != null) StopCoroutine(_pop);
            _pop = null;
            if (_group == null) _group = GetComponent<CanvasGroup>();
            _group.alpha = 0f;
        }

        private void Set(string title, string detail, Color background, Color titleColor, Color detailColor)
        {
            if (titleText != null)
            {
                titleText.text = title;
                titleText.color = titleColor;
            }
            if (detailText != null)
            {
                detailText.text = detail;
                detailText.color = detailColor;
            }
            if (this.background != null) this.background.color = background;
        }

        private IEnumerator Pop()
        {
            const float seconds = 0.18f;
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                float k = t / seconds;
                _group.alpha = k;
                transform.localScale = Vector3.one * Mathf.Lerp(0.85f, 1f, 1f - (1f - k) * (1f - k));
                yield return null;
            }
            _group.alpha = 1f;
            transform.localScale = Vector3.one;
            _pop = null;
        }
    }
}
