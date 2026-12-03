using PukatScam.Data;
using TMPro;
using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>
    /// Shows one message on the paper-note card: channel icon, sender, time, body and link.
    /// Message text is shown with rich text off, so senders like "Name &lt;a@b.c&gt;" display as written.
    /// The link is display-only: underlined text, never a raycast target, never opened.
    /// </summary>
    public class MessageCardView : MonoBehaviour
    {
        [SerializeField] private UnityEngine.UI.Image channelIcon;
        [SerializeField] private Sprite smsIcon;
        [SerializeField] private Sprite whatsAppIcon;
        [SerializeField] private Sprite emailIcon;
        [SerializeField] private TextMeshProUGUI senderText;
        [SerializeField] private TextMeshProUGUI metaText;
        [SerializeField] private TextMeshProUGUI bodyText;
        [SerializeField] private TextMeshProUGUI linkText;
        [Tooltip("Sizes the note to the message.")]
        [SerializeField] private NoteLayout layout;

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

            if (channelIcon != null) channelIcon.sprite = IconFor(message.channel, smsIcon, whatsAppIcon, emailIcon);
            if (senderText != null) senderText.text = message.sender;
            if (metaText != null) metaText.text = message.timeText;
            if (bodyText != null) bodyText.text = message.body;
            if (linkText != null)
            {
                linkText.gameObject.SetActive(message.HasLink);
                linkText.text = message.HasLink ? message.link : string.Empty;
            }
            if (layout != null) layout.Fit();
        }

        public static Sprite IconFor(MessageChannel channel, Sprite sms, Sprite whatsApp, Sprite email) => channel switch
        {
            MessageChannel.WhatsApp => whatsApp,
            MessageChannel.Emel => email,
            _ => sms
        };

        public static string ChannelName(MessageChannel channel) => channel switch
        {
            MessageChannel.SMS => "SMS",
            MessageChannel.WhatsApp => "WhatsApp",
            MessageChannel.Emel => "E-mel",
            _ => channel.ToString()
        };
    }
}
