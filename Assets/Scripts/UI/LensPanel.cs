using System;
using System.Collections.Generic;
using System.Linq;
using PukatScam.Data;
using TMPro;
using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>
    /// Mod Kanta overlay: the message with each red flag underlined in red and numbered,
    /// plus the "Tanda bahaya" list of explanations. Also used, free of charge, after a wrong answer on a scam.
    /// </summary>
    public class LensPanel : MonoBehaviour
    {
        [Header("Header")]
        [SerializeField] private TextMeshProUGUI subtitleText;

        [Header("Message card")]
        [SerializeField] private TextMeshProUGUI senderText;
        [SerializeField] private TextMeshProUGUI metaText;
        [SerializeField] private TextMeshProUGUI bodyText;
        [SerializeField] private TextMeshProUGUI linkText;
        [SerializeField] private float linkSpacing = 28f;
        [Tooltip("Numbered red circles; marker i shows flag i + 1.")]
        [SerializeField] private RectTransform[] markers;

        [Header("Tanda bahaya card")]
        [SerializeField] private GameObject[] flagRows;
        [SerializeField] private TextMeshProUGUI[] flagRowTexts;
        [SerializeField] private TextMeshProUGUI noFlagsText;

        [Header("Close")]
        [SerializeField] private UnityEngine.UI.Button closeButton;
        [SerializeField] private TextMeshProUGUI closeButtonLabel;

        /// <summary>Raised when the player closes the panel.</summary>
        public event Action Closed;

        public bool IsOpen => gameObject.activeSelf;

        private void Awake()
        {
            if (closeButton != null) closeButton.onClick.AddListener(Close);
            foreach (var t in flagRowTexts) if (t != null) t.richText = false;
            if (metaText != null) metaText.richText = false;
        }

        /// <summary>Opened from the periksa button (spends a charge).</summary>
        public void ShowLens(ScamMessage message, int usesLeft) =>
            Show(message, $"Kanta tinggal: {usesLeft}", "FAHAM, TUTUP");

        /// <summary>Shown after a wrong answer on a scam (no charge spent).</summary>
        public void ShowReview(ScamMessage message) =>
            Show(message, "Semak semula (kanta tidak digunakan)", "SETERUSNYA");

        public void Close()
        {
            if (!IsOpen) return;
            gameObject.SetActive(false);
            Closed?.Invoke();
        }

        public void Hide() => gameObject.SetActive(false);

        private void Show(ScamMessage message, string subtitle, string buttonLabel)
        {
            if (message == null) return;
            gameObject.SetActive(true);
            transform.SetAsLastSibling();

            if (subtitleText != null) subtitleText.text = subtitle;
            if (closeButtonLabel != null) closeButtonLabel.text = buttonLabel;
            if (metaText != null) metaText.text = $"{MessageCardView.ChannelName(message.channel)}  ·  {message.timeText}";

            bool showFlags = message.isScam && message.redFlags != null && message.redFlags.Count > 0;
            var matches = showFlags ? RedFlagLocator.Locate(message) : new List<FlagMatch>();

            SetField(senderText, message, MessageField.Sender, matches);
            SetField(bodyText, message, MessageField.Body, matches);
            if (linkText != null)
            {
                linkText.gameObject.SetActive(message.HasLink);
                if (message.HasLink) SetField(linkText, message, MessageField.Link, matches);
            }

            Canvas.ForceUpdateCanvases();
            if (senderText != null) senderText.ForceMeshUpdate();
            if (bodyText != null) bodyText.ForceMeshUpdate();
            if (message.HasLink && linkText != null && bodyText != null)
            {
                var rt = linkText.rectTransform;
                rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -(bodyText.GetRenderedValues(true).y + linkSpacing));
                linkText.ForceMeshUpdate();
            }

            PlaceMarkers(message, matches);
            FillFlagList(showFlags ? message.redFlags.Select(f => f.explanation).ToList() : null);
        }

        private static void SetField(TextMeshProUGUI text, ScamMessage message, MessageField field, List<FlagMatch> matches)
        {
            if (text == null) return;
            text.richText = true;
            text.text = FlagMarkup.Build(RedFlagLocator.GetField(message, field), matches.Where(m => m.Field == field), Palette.Red);
        }

        private TextMeshProUGUI TextFor(MessageField field) => field switch
        {
            MessageField.Sender => senderText,
            MessageField.Body => bodyText,
            MessageField.Link => linkText,
            _ => null
        };

        private void PlaceMarkers(ScamMessage message, List<FlagMatch> matches)
        {
            if (markers == null) return;
            foreach (var marker in markers) if (marker != null) marker.gameObject.SetActive(false);

            foreach (var m in matches)
            {
                if (!m.Found || m.Number > markers.Length || markers[m.Number - 1] == null) continue;
                var text = TextFor(m.Field);
                if (text == null || !text.gameObject.activeInHierarchy) continue;

                string plain = RedFlagLocator.GetField(message, m.Field);
                int last = m.Start + m.Length - 1;
                var info = text.textInfo;
                if (last >= info.characterCount) continue;
                var c = info.characterInfo[last];
                if (c.character != plain[last]) continue; // character indices out of step: skip rather than misplace

                // Centre the marker in the gap left after the underlined text, on that line.
                float gap = FlagMarkup.MarkerGapEm * c.pointSize;
                var local = new Vector3(c.xAdvance + gap * 0.5f, (c.ascender + c.descender) * 0.5f, 0f);
                var marker = markers[m.Number - 1];
                // Size the marker to the text so it always fits in its gap (gap is 1.3 em, marker 1.05 em).
                float diameter = Mathf.Clamp(c.pointSize * 1.05f, 28f, 52f);
                marker.sizeDelta = new Vector2(diameter, diameter);
                marker.gameObject.SetActive(true);
                marker.position = text.rectTransform.TransformPoint(local);
                marker.SetAsLastSibling();
            }
        }

        private void FillFlagList(List<string> explanations)
        {
            int count = explanations?.Count ?? 0;
            for (int i = 0; i < flagRows.Length; i++)
            {
                bool on = i < count;
                if (flagRows[i] != null) flagRows[i].SetActive(on);
                if (on && i < flagRowTexts.Length && flagRowTexts[i] != null) flagRowTexts[i].text = explanations[i];
            }
            if (noFlagsText != null) noFlagsText.gameObject.SetActive(count == 0);
        }
    }
}
