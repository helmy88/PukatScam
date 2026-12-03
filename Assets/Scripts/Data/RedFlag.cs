using System;
using UnityEngine;

namespace PukatScam.Data
{
    /// <summary>One warning sign shown in Mod Kanta (lens mode).</summary>
    [Serializable]
    public class RedFlag
    {
        [Tooltip("Exact text to underline. Searched in the sender, then the body, then the link.")]
        public string highlightText;

        [Tooltip("Short explanation in Bahasa Malaysia.")]
        [TextArea(2, 4)]
        public string explanation;
    }
}
