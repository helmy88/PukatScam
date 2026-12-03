using PukatScam.Data;
using TMPro;
using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>
    /// Shows one message on the paper-note card.
    /// Message text is shown with rich text off, so senders like "Name &lt;a@b.c&gt;" display as written.
    /// The link is display-only: underlined text, never a raycast target, never opened.
    /// </summary>
    public class MessageCardView : MonoBehaviour
    {
        [SerializeField] private UnityEngine.UI.Image channelIcon;
        [SerializeField] private TextMeshProUGUI channelIconLabel;
        [SerializeField] private TextMeshProUGUI senderText;
        [SerializeField] private TextMeshProUGUI metaText;
        [SerializeField] private TextMeshProUGUI bodyText;
        [SerializeField] private TextMeshProUGUI linkText;
        [Tooltip("Gap between the end of the body text and the link.")]
        [SerializeField] private float linkSpacing = 28f;

        private void Awake()
        {
            foreach (var t in new[] { senderText, metaText, bodyText, linkText })
            {
                if (t == null) continue;
                t.richText = false;
                t.raycastTarget = false;
            }
            if (linkText != null) linkText.fontStyle |= FontStyles.Underline;
        }

        public void Show(ScamMessage message)
        {
            if (message == null) return;

            if (channelIcon != null) channelIcon.color = IconColor(message.channel);
            if (channelIconLabel != null)
            {
                channelIconLabel.text = IconLabel(message.channel);
                channelIconLabel.color = message.channel == MessageChannel.Emel ? Palette.Ink : Palette.Paper;
            }
            if (senderText != null) senderText.text = message.sender;
            if (metaText != null) metaText.text = $"{ChannelName(message.channel)}  ·  {message.timeText}";
            if (bodyText != null) bodyText.text = message.body;
            if (linkText != null)
            {
                linkText.gameObject.SetActive(message.HasLink);
                linkText.text = message.HasLink ? message.link : string.Empty;
                if (message.HasLink) PlaceLinkUnderBody();
            }
        }

        /// <summary>Moves the link to just below the body text as rendered (after auto-size).</summary>
        private void PlaceLinkUnderBody()
        {
            if (bodyText == null) return;
            bodyText.ForceMeshUpdate();
            float bodyHeight = bodyText.GetRenderedValues(true).y;
            var rt = linkText.rectTransform;
            rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -(bodyHeight + linkSpacing));
        }

        public static string ChannelName(MessageChannel channel) => channel switch
        {
            MessageChannel.SMS => "SMS",
            MessageChannel.WhatsApp => "WhatsApp",
            MessageChannel.Emel => "E-mel",
            _ => channel.ToString()
        };

        private static string IconLabel(MessageChannel channel) => channel switch
        {
            MessageChannel.SMS => "SMS",
            MessageChannel.WhatsApp => "WA",
            MessageChannel.Emel => "@",
            _ => "?"
        };

        private static Color IconColor(MessageChannel channel) => channel switch
        {
            MessageChannel.SMS => Palette.Brown,
            MessageChannel.WhatsApp => Palette.Sea,
            MessageChannel.Emel => Palette.Sand,
            _ => Palette.InkSoft
        };
    }
}
