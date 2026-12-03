using System;
using System.Collections.Generic;

namespace PukatScam.Data
{
    /// <summary>The part of a message a red flag was found in.</summary>
    public enum MessageField
    {
        Sender,
        Body,
        Link
    }

    /// <summary>Where one red flag's highlightText sits in a message.</summary>
    public readonly struct FlagMatch
    {
        /// <summary>1-based number shown on the marker and in the explanation list.</summary>
        public readonly int Number;
        public readonly RedFlag Flag;
        public readonly bool Found;
        public readonly MessageField Field;
        public readonly int Start;
        public readonly int Length;

        public FlagMatch(int number, RedFlag flag, bool found, MessageField field, int start, int length)
        {
            Number = number;
            Flag = flag;
            Found = found;
            Field = field;
            Start = start;
            Length = length;
        }
    }

    /// <summary>
    /// Finds each red flag's highlightText in the sender, then the body, then the link
    /// (first match wins; exact case first, then ignoring case).
    /// </summary>
    public static class RedFlagLocator
    {
        private static readonly MessageField[] SearchOrder = { MessageField.Sender, MessageField.Body, MessageField.Link };

        public static List<FlagMatch> Locate(ScamMessage message)
        {
            var result = new List<FlagMatch>();
            if (message == null || message.redFlags == null) return result;

            for (int i = 0; i < message.redFlags.Count; i++)
            {
                var flag = message.redFlags[i];
                result.Add(Find(message, flag, i + 1));
            }
            return result;
        }

        public static string GetField(ScamMessage message, MessageField field) => field switch
        {
            MessageField.Sender => message.sender ?? string.Empty,
            MessageField.Body => message.body ?? string.Empty,
            MessageField.Link => message.link ?? string.Empty,
            _ => string.Empty
        };

        private static FlagMatch Find(ScamMessage message, RedFlag flag, int number)
        {
            string needle = flag?.highlightText;
            if (!string.IsNullOrEmpty(needle))
            {
                foreach (var comparison in new[] { StringComparison.Ordinal, StringComparison.OrdinalIgnoreCase })
                {
                    foreach (var field in SearchOrder)
                    {
                        int index = GetField(message, field).IndexOf(needle, comparison);
                        if (index >= 0) return new FlagMatch(number, flag, true, field, index, needle.Length);
                    }
                }
            }
            return new FlagMatch(number, flag, false, MessageField.Body, -1, 0);
        }
    }
}
