using TMPro;
using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>
    /// Sizes a paper message note to its text, as in the design: header and divider on top, then the body,
    /// then the link (if any), then bottom padding. The note grows downwards from its top edge.
    /// The body auto-sizes between its min and max font size so long messages still fit <see cref="maxHeight"/>.
    /// </summary>
    public class NoteLayout : MonoBehaviour
    {
        [SerializeField] private RectTransform note;
        [SerializeField] private TextMeshProUGUI bodyText;
        [SerializeField] private TextMeshProUGUI linkText;
        [Tooltip("Distance from the note's top edge to the top of the body text.")]
        [SerializeField] private float bodyTop = 200f;
        [SerializeField] private float linkGap = 28f;
        [SerializeField] private float bottomPadding = 50f;
        [Tooltip("Tallest the note may grow; the body shrinks its font to fit.")]
        [SerializeField] private float maxHeight = 900f;

        /// <summary>Call after the texts are set. Returns the note height.</summary>
        public float Fit()
        {
            if (note == null || bodyText == null) return 0f;
            bool hasLink = linkText != null && linkText.gameObject.activeSelf && !string.IsNullOrEmpty(linkText.text);

            // Give the body all the room it could have, let auto-size settle, then measure.
            float linkHeight = hasLink ? linkGap + LinkHeight() : 0f;
            float bodyRoom = maxHeight - bodyTop - bottomPadding - linkHeight;
            var bodyRt = bodyText.rectTransform;
            bodyRt.anchoredPosition = new Vector2(bodyRt.anchoredPosition.x, -bodyTop);
            bodyRt.sizeDelta = new Vector2(bodyRt.sizeDelta.x, bodyRoom);
            bodyText.ForceMeshUpdate();
            float bodyHeight = Mathf.Min(bodyText.GetRenderedValues(true).y, bodyRoom);
            if (float.IsNaN(bodyHeight) || bodyHeight < 0f) bodyHeight = 0f;

            float y = bodyTop + bodyHeight;
            if (hasLink)
            {
                var linkRt = linkText.rectTransform;
                linkRt.anchoredPosition = new Vector2(linkRt.anchoredPosition.x, -(y + linkGap));
                y += linkHeight;
            }

            float height = y + bottomPadding;
            note.sizeDelta = new Vector2(note.sizeDelta.x, height);
            return height;
        }

        private float LinkHeight()
        {
            linkText.ForceMeshUpdate();
            float h = linkText.GetRenderedValues(true).y;
            var rt = linkText.rectTransform;
            rt.sizeDelta = new Vector2(rt.sizeDelta.x, h);
            return float.IsNaN(h) ? 0f : h;
        }
    }
}
