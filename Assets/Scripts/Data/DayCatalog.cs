using System;
using System.Collections.Generic;
using UnityEngine;

namespace PukatScam.Data
{
    /// <summary>One Hari as listed on Pilih Hari.</summary>
    [Serializable]
    public class DayInfo
    {
        public int dayNumber;
        [Tooltip("Shown in the top bar and the briefing, e.g. \"Kuala Sepetang\".")]
        public string locationName;
        [Tooltip("Leave empty for a day that isn't made yet: it shows as locked.")]
        public DayDeck deck;

        /// <summary>A day can be played once it has messages. Unlock rules beyond this are not decided yet.</summary>
        public bool IsPlayable => deck != null && deck.messages != null && deck.messages.Count > 0;
    }

    /// <summary>All days in the game, in order.</summary>
    [CreateAssetMenu(fileName = "DayCatalog", menuName = "Pukat Scam/Day Catalog")]
    public class DayCatalog : ScriptableObject
    {
        public List<DayInfo> days = new List<DayInfo>();

        public DayInfo GetDay(int dayNumber) => days.Find(d => d.dayNumber == dayNumber);
    }
}
