using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using PukatScam.Data;
using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>
    /// Builds TMP rich text for Mod Kanta: message text is wrapped in &lt;noparse&gt; so it shows exactly as written,
    /// each red flag is underlined in red, and a gap is left after it for its numbered marker.
    /// Visible characters keep the same indices as the plain text, so markers can be placed from TMP's character info.
    /// </summary>
    public static class FlagMarkup
    {
        /// <summary>Width of the gap after a flag, in em, where the numbered marker sits.</summary>
        public const float MarkerGapEm = 1.3f;

        public static string Build(string plain, IEnumerable<FlagMatch> matchesInField, Color underline)
        {
            plain ??= string.Empty;
            string hex = ColorUtility.ToHtmlStringRGB(underline);
            string gap = MarkerGapEm.ToString(CultureInfo.InvariantCulture);
            var sb = new StringBuilder();
            int pos = 0;

            foreach (var m in matchesInField.Where(m => m.Found).OrderBy(m => m.Start))
            {
                if (m.Start < pos) continue; // overlaps an earlier flag: keep the first
                sb.Append(Literal(plain.Substring(pos, m.Start - pos)));
                sb.Append("<u color=#").Append(hex).Append('>')
                  .Append(Literal(plain.Substring(m.Start, m.Length)))
                  .Append("</u><space=").Append(gap).Append("em>");
                pos = m.Start + m.Length;
            }

            sb.Append(Literal(plain.Substring(pos)));
            return sb.ToString();
        }

        private static string Literal(string s) =>
            string.IsNullOrEmpty(s) ? string.Empty : "<noparse>" + s.Replace("</noparse>", string.Empty) + "</noparse>";
    }
}
