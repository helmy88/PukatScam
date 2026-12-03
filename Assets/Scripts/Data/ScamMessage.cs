using System.Collections.Generic;
using UnityEngine;

namespace PukatScam.Data
{
    /// <summary>
    /// One catch: a message the player judges as scam (Lepas) or genuine (Simpan).
    /// All player-facing strings are in Bahasa Malaysia.
    /// </summary>
    [CreateAssetMenu(fileName = "ScamMessage", menuName = "Pukat Scam/Scam Message")]
    public class ScamMessage : ScriptableObject
    {
        public const int MaxRedFlags = 3;

        public MessageChannel channel;

        [Tooltip("Sender as shown in the app: a name, a phone number or an e-mail address.")]
        public string sender;

        [Tooltip("Time shown on the message, e.g. \"10:42 pg\".")]
        public string timeText;

        [TextArea(3, 8)]
        public string body;

        [Tooltip("Optional link shown under the body. Leave empty for none.")]
        public string link;

        public bool isScam;

        [Tooltip("Up to 3 red flags. Normally only used when isScam is true.")]
        public List<RedFlag> redFlags = new List<RedFlag>();

        public bool HasLink => !string.IsNullOrWhiteSpace(link);

        private void OnValidate()
        {
            if (redFlags != null && redFlags.Count > MaxRedFlags)
            {
                Debug.LogWarning($"{name}: a message can have at most {MaxRedFlags} red flags; extra entries were removed.", this);
                redFlags.RemoveRange(MaxRedFlags, redFlags.Count - MaxRedFlags);
            }
        }
    }
}
