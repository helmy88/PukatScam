using System;
using System.Collections.Generic;
using System.Linq;
using PukatScam.Data;
using TMPro;
using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>
    /// Mod Kanta overlay: the message with each red flag coloured and underlined, a numbered marker on the note's
    /// right edge level with each flag, and the "Tanda bahaya" list of explanations under the note.
    /// Also used, free of charge, after a wrong answer on a scam.
    /// </summary>
    public class LensPanel : MonoBehaviour
    {
        [Header("Header")]
        [SerializeField] private TextMeshProUGUI subtitleText;

        [Header("Message note")]
        [SerializeField] private RectTransform note;
        [SerializeField] private NoteLayout noteLayout;
        [SerializeField] private UnityEngine.UI.Image channelIcon;
        [SerializeField] private Sprite smsIcon;
        [SerializeField] private Sprite whatsAppIcon;
        [SerializeField] private Sprite emailIcon;
        [SerializeField] private TextMeshProUGUI senderText;
        [SerializeField] private TextMeshProUGUI metaText;
        [SerializeField] private TextMeshProUGUI bodyText;
        [SerializeField] private TextMeshProUGUI linkText;
        [Tooltip("Numbered coral circles; marker i shows flag i + 1. Children of the note, anchored to its top-right corner.")]
        [SerializeField] private RectTransform[] markers;
        [Tooltip("Horizontal position of a marker's centre, measured from the note's right edge.")]
        [SerializeField] private float markerOffsetX = 36f;

        [Header("Tanda bahaya card")]
        [SerializeField] private RectTransform flagsCard;
        [SerializeField] private float flagsCardGap = 60f;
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
            Show(message, "Semak semula", "SETERUSNYA");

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
            if (channelIcon != null) channelIcon.sprite = MessageCardView.IconFor(message.channel, smsIcon, whatsAppIcon, emailIcon);
            if (metaText != null) metaText.text = message.timeText;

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
            float noteHeight = noteLayout != null ? noteLayout.Fit() : 0f;
            if (senderText != null) senderText.ForceMeshUpdate();
            if (bodyText != null) bodyText.ForceMeshUpdate();
            if (linkText != null && linkText.gameObject.activeSelf) linkText.ForceMeshUpdate();

            FillFlagList(showFlags ? message.redFlags.Select(f => f.explanation).ToList() : null);
            if (flagsCard != null && note != null)
            {
                flagsCard.anchoredPosition = new Vector2(flagsCard.anchoredPosition.x,
                    note.anchoredPosition.y - noteHeight - flagsCardGap);
            }
            PlaceMarkers(message, matches);
        }

        private static void SetField(TextMeshProUGUI text, ScamMessage message, MessageField field, List<FlagMatch> matches)
        {
            if (text == null) return;
            text.richText = true;
            text.text = FlagMarkup.Build(RedFlagLocator.GetField(message, field), matches.Where(m => m.Field == field), Palette.Coral);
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
            if (note == null) return;

            var placed = new List<Vector2>();
            foreach (var m in matches.OrderBy(m => m.Number))
            {
                if (!m.Found || m.Number > markers.Length || markers[m.Number - 1] == null) continue;
                var text = TextFor(m.Field);
                if (text == null || !text.gameObject.activeInHierarchy) continue;

                string plain = RedFlagLocator.GetField(message, m.Field);
                var info = text.textInfo;
                if (m.Start >= info.characterCount) continue;
                var c = info.characterInfo[m.Start];
                if (c.character != plain[m.Start]) continue; // character indices out of step: skip rather than misplace

                // Level with the line the flag starts on, in the gutter right of the note.
                var lineMid = new Vector3(c.origin, (c.ascender + c.descender) * 0.5f, 0f);
                float y = note.InverseTransformPoint(text.rectTransform.TransformPoint(lineMid)).y;
                var marker = markers[m.Number - 1];
                var pos = new Vector2(markerOffsetX, y);
                // Two flags on one line: step the later marker inwards so they don't overlap.
                while (placed.Any(p => Mathf.Abs(p.y - pos.y) < marker.sizeDelta.y * 0.8f && Mathf.Abs(p.x - pos.x) < 1f))
                    pos.x -= marker.sizeDelta.x * 1.1f;
                marker.anchoredPosition = pos;
                marker.gameObject.SetActive(true);
                marker.SetAsLastSibling();
                placed.Add(pos);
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
            if (flagsCard != null) UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(flagsCard);
        }
    }
}
