using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace PukatScam.Gameplay
{
    /// <summary>One answered (or timed-out) catch, as written to the playtest CSV.</summary>
    public struct CatchRecord
    {
        public int Day;
        public int CatchNumber;
        public string MessageId;
        public string Channel;
        public bool IsScam;
        /// <summary>Null when the tide ran out before a verdict.</summary>
        public Verdict? Verdict;
        public bool Correct;
        public float DecisionSeconds;
        public bool LensUsed;
        public bool TimedOut;
    }

    /// <summary>
    /// Playtest logging for user testing. One CSV per session (app launch) in
    /// <c>Application.persistentDataPath/playtest</c>, one row per catch, written as it happens so a
    /// closed or crashed app loses nothing. No personal data: only an optional player code such as "P01".
    /// </summary>
    public static class PlaytestLog
    {
        public const string FolderName = "playtest";
        public const int MaxCodeLength = 6;

        private const string Header =
            "session_id,timestamp,player_code,day,catch_number,message_id,channel,is_scam,verdict,correct,decision_seconds,lens_used,timed_out";

        /// <summary>Start time of this app session, e.g. 20261203-143005.</summary>
        public static string SessionId { get; private set; } = NewSessionId();

        /// <summary>Upper-case letters and digits only (empty if none was given).</summary>
        public static string PlayerCode { get; private set; } = string.Empty;

        /// <summary>The CSV for this session; it exists once the first catch is logged.</summary>
        public static string FilePath { get; private set; }

        public static string Folder => Path.Combine(Application.persistentDataPath, FolderName);

        /// <summary>
        /// A new session per play. On a device every launch is a new process anyway; this matters in the Editor,
        /// where Enter Play Mode skips the domain reload and statics would otherwise carry over.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSession()
        {
            SessionId = NewSessionId();
            PlayerCode = string.Empty;
            FilePath = null;
        }

        private static string NewSessionId() => DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);

        /// <summary>Keeps only letters and digits, upper-cased, at most <see cref="MaxCodeLength"/> characters.</summary>
        public static string CleanCode(string raw)
        {
            string code = Regex.Replace(raw ?? string.Empty, "[^A-Za-z0-9]", string.Empty).ToUpperInvariant();
            return code.Length > MaxCodeLength ? code.Substring(0, MaxCodeLength) : code;
        }

        /// <summary>Sets the player code for the rest of the session. Must come before the first catch is logged.</summary>
        public static void SetPlayerCode(string raw)
        {
            PlayerCode = CleanCode(raw);
            if (FilePath == null) return;
            Debug.LogWarning("PlaytestLog: player code changed after logging started; later rows use the new code.");
        }

        public static void Record(CatchRecord r)
        {
            try
            {
                if (FilePath == null) StartFile();
                var row = string.Join(",",
                    SessionId,
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                    PlayerCode.Length > 0 ? PlayerCode : "-",
                    r.Day.ToString(CultureInfo.InvariantCulture),
                    r.CatchNumber.ToString(CultureInfo.InvariantCulture),
                    Csv(r.MessageId),
                    Csv(r.Channel),
                    r.IsScam ? "1" : "0",
                    r.Verdict.HasValue ? (r.Verdict.Value == Gameplay.Verdict.Scam ? "scam" : "genuine") : "none",
                    r.Correct ? "1" : "0",
                    r.DecisionSeconds.ToString("0.00", CultureInfo.InvariantCulture),
                    r.LensUsed ? "1" : "0",
                    r.TimedOut ? "1" : "0");
                File.AppendAllText(FilePath, row + "\n", Encoding.UTF8);
            }
            catch (Exception e)
            {
                // Logging must never break the game.
                Debug.LogWarning("PlaytestLog: could not write the CSV: " + e.Message);
            }
        }

        /// <summary>Number of session files saved on this device.</summary>
        public static int SavedFileCount() =>
            Directory.Exists(Folder) ? Directory.GetFiles(Folder, "*.csv").Length : 0;

        private static void StartFile()
        {
            Directory.CreateDirectory(Folder);
            string name = PlayerCode.Length > 0 ? $"session_{SessionId}_{PlayerCode}.csv" : $"session_{SessionId}.csv";
            FilePath = Path.Combine(Folder, name);
            File.WriteAllText(FilePath, Header + "\n", Encoding.UTF8);
        }

        private static string Csv(string value)
        {
            value ??= string.Empty;
            return value.IndexOfAny(new[] { ',', '"', '\n', '\r' }) < 0 ? value : "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
