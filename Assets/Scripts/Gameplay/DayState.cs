using System;
using System.Collections.Generic;
using PukatScam.Data;

namespace PukatScam.Gameplay
{
    /// <summary>The player's call on a catch: Lepas (scam) or Simpan (genuine).</summary>
    public enum Verdict
    {
        Scam,
        Genuine
    }

    /// <summary>What happened when a catch was answered or timed out.</summary>
    public readonly struct AnswerResult
    {
        public readonly bool IsCorrect;
        public readonly bool TimedOut;
        public readonly bool WasScam;
        public readonly int ScoreDelta;
        public readonly int BaitDelta;

        public AnswerResult(bool isCorrect, bool timedOut, bool wasScam, int scoreDelta, int baitDelta)
        {
            IsCorrect = isCorrect;
            TimedOut = timedOut;
            WasScam = wasScam;
            ScoreDelta = scoreDelta;
            BaitDelta = baitDelta;
        }
    }

    /// <summary>
    /// Rules for one Hari, independent of any UI.
    /// Start with 3 Umpan; correct = +10 Mata; wrong or timeout = -1 Umpan.
    /// The day ends after every catch is answered or when Umpan reaches 0.
    /// </summary>
    public class DayState
    {
        public const int StartingBait = 3;
        public const int PointsPerCorrect = 10;
        public const int LensUsesPerDay = 2;

        private readonly IReadOnlyList<ScamMessage> _messages;

        public int Index { get; private set; }
        public int Bait { get; private set; } = StartingBait;
        public int Score { get; private set; }
        public int CorrectCount { get; private set; }
        public int AnsweredCount { get; private set; }
        /// <summary>Scams correctly released (Lepas).</summary>
        public int ScamsReleased { get; private set; }
        /// <summary>Genuine messages correctly kept (Simpan).</summary>
        public int GenuineKept { get; private set; }
        /// <summary>Scam messages answered or timed out so far.</summary>
        public int ScamsSeen { get; private set; }
        /// <summary>Genuine messages answered or timed out so far.</summary>
        public int GenuineSeen { get; private set; }
        /// <summary>Wrong answers, timeouts included.</summary>
        public int MistakeCount => AnsweredCount - CorrectCount;
        /// <summary>Mod Kanta charges left this Hari.</summary>
        public int LensUsesLeft { get; private set; } = LensUsesPerDay;

        public int TotalCatches => _messages.Count;
        /// <summary>1-based number of the catch being shown.</summary>
        public int CatchNumber => Math.Min(Index + 1, TotalCatches);
        public bool OutOfBait => Bait <= 0;
        public bool IsOver => OutOfBait || Index >= TotalCatches;
        public ScamMessage Current => IsOver ? null : _messages[Index];

        /// <summary>Share of answered catches that were correct, 0..1.</summary>
        public float Accuracy => AnsweredCount == 0 ? 0f : (float)CorrectCount / AnsweredCount;

        public DayState(IReadOnlyList<ScamMessage> messages)
        {
            _messages = messages ?? throw new ArgumentNullException(nameof(messages));
        }

        public AnswerResult Answer(Verdict verdict)
        {
            if (IsOver) throw new InvalidOperationException("The day is already over.");
            bool wasScam = Current.isScam;
            bool correct = (verdict == Verdict.Scam) == wasScam;
            return Resolve(correct, timedOut: false, wasScam);
        }

        /// <summary>Spends one Mod Kanta charge on the current catch. False if none are left.</summary>
        public bool TryUseLens()
        {
            if (IsOver || LensUsesLeft <= 0) return false;
            LensUsesLeft--;
            return true;
        }

        /// <summary>The tide ran out before the player answered: counts as wrong.</summary>
        public AnswerResult TimeOut()
        {
            if (IsOver) throw new InvalidOperationException("The day is already over.");
            return Resolve(correct: false, timedOut: true, Current.isScam);
        }

        private AnswerResult Resolve(bool correct, bool timedOut, bool wasScam)
        {
            AnsweredCount++;
            Index++;
            if (wasScam) ScamsSeen++;
            else GenuineSeen++;

            if (correct)
            {
                CorrectCount++;
                if (wasScam) ScamsReleased++;
                else GenuineKept++;
                Score += PointsPerCorrect;
                return new AnswerResult(true, timedOut, wasScam, PointsPerCorrect, 0);
            }

            Bait = Math.Max(0, Bait - 1);
            return new AnswerResult(false, timedOut, wasScam, 0, -1);
        }
    }
}
