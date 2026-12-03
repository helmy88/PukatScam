using System.Collections.Generic;
using UnityEngine;

namespace PukatScam.Data
{
    /// <summary>The catches for one Hari (day).</summary>
    [CreateAssetMenu(fileName = "DayDeck", menuName = "Pukat Scam/Day Deck")]
    public class DayDeck : ScriptableObject
    {
        public List<ScamMessage> messages = new List<ScamMessage>();
    }
}
