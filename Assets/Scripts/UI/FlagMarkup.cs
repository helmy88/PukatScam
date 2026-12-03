using System.Collections.Generic;
using System.Linq;
using System.Text;
using PukatScam.Data;
using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>
    /// Builds TMP rich text for Mod Kanta: message text is wrapped in &lt;noparse&gt; so it shows exactly as written,
    /// and each red flag is coloured and underlined in the flag colour. No &lt;link&gt; tags.
    /// Visible characters keep the same indices as the plain text, so markers can be placed from TMP's character info.
    /// </summary>
    public static class FlagMarkup
    {
        public static string Build(string plain, IEnumerable<FlagMatch> matchesInField, Color flagColor)
        {
            plain ??= string.Empty;
            string hex = ColorUtility.ToHtmlStringRGB(flagColor);
            var sb = new StringBuilder();
            int pos = 0;

            foreach (var m in matchesInField.Where(m => m.Found).OrderBy(m => m.Start))
            {
                if (m.Start < pos) continue; // overlaps an earlier flag: keep the first
                sb.Append(Literal(plain.Substring(pos, m.Start - pos)));
                sb.Append("<color=#").Append(hex).Append("><u>")
                  .Append(Literal(plain.Substring(m.Start, m.Length)))
                  .Append("</u></color>");
                pos = m.Start + m.Length;
            }

            sb.Append(Literal(plain.Substring(pos)));
            return sb.ToString();
        }

        private static string Literal(string s) =>
            string.IsNullOrEmpty(s) ? string.Empty : "<noparse>" + s.Replace("</noparse>", string.Empty) + "</noparse>";
    }
}
