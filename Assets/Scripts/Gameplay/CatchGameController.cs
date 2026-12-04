using System.Collections;
using PukatScam.Data;
using PukatScam.Views;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace PukatScam.Gameplay
{
    /// <summary>
    /// Runs one Hari in the Catch scene: shows each message, runs the Air surut timer,
    /// takes swipes or button presses, scores answers, opens Mod Kanta, reviews missed scams
    /// and shows the Hari Selesai panel.
    /// </summary>
    public class CatchGameController : MonoBehaviour
    {
        public enum Phase
        {
            /// <summary>Card is live and the tide is running.</summary>
            Answering,
            /// <summary>Mod Kanta is open; the tide is stopped.</summary>
            Lens,
            /// <summary>Tepat!/Alamak! banner is showing.</summary>
            Feedback,
            /// <summary>Red flags of a missed scam are shown; waits for SETERUSNYA.</summary>
            Review,
            DayOver
        }

        [Header("Day")]
        [SerializeField] private DayCatalog catalog;
        [Tooltip("Played when the scene is opened directly (no day picked on Pilih Hari).")]
        [SerializeField] private int fallbackDayNumber = 1;
        [SerializeField] private float tideSeconds = 48f;
        [SerializeField] private float feedbackSeconds = 1.4f;

        [Header("Views")]
        [SerializeField] private SwipeCard card;
        [SerializeField] private MessageCardView cardView;
        [SerializeField] private CatchHud hud;
        [SerializeField] private FeedbackBanner feedback;
        [Tooltip("Hidden while paused, so the message can't be read with the tide stopped.")]
        [SerializeField] private CanvasGroup cardArea;
        [Tooltip("Top bar, tide timer and answer buttons; hidden when the day ends.")]
        [SerializeField] private CanvasGroup playUi;
        [SerializeField] private LensPanel lensPanel;
        [SerializeField] private DayEndPanel dayEndPanel;

        [Header("Buttons")]
        [SerializeField] private UnityEngine.UI.Button lepasButton;
        [SerializeField] private UnityEngine.UI.Button simpanButton;
        [SerializeField] private UnityEngine.UI.Button periksaButton;
        [SerializeField] private UnityEngine.UI.Button pauseButton;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private UnityEngine.UI.Button resumeButton;

        [Header("Sound hooks (optional)")]
        [SerializeField] private UnityEvent onCorrect = new UnityEvent();
        [SerializeField] private UnityEvent onWrong = new UnityEvent();
        [SerializeField] private UnityEvent onLensOpened = new UnityEvent();
        [SerializeField] private UnityEvent onDayOver = new UnityEvent();

        public DayInfo Day { get; private set; }
        public DayState State { get; private set; }
        public Phase CurrentPhase { get; private set; }
        public float TideLeft { get; private set; }
        public bool IsPaused { get; private set; }

        private CanvasGroup _periksaGroup;

        // Playtest logging for the catch on screen.
        private float _decisionSeconds;
        private bool _deciding;
        private bool _lensUsedThisCatch;
        private Verdict? _verdict;
        private float _decisionTotal;
        private int _decisionCount;

        /// <summary>Average decision time this Hari, in seconds (0 before the first answer).</summary>
        public float AverageDecisionSeconds => _decisionCount == 0 ? 0f : _decisionTotal / _decisionCount;

        private void Awake()
        {
            if (card != null)
            {
                card.Swiped += OnSwiped;
                card.Committed += StopDecisionClock;
            }
            if (lensPanel != null) lensPanel.Closed += OnLensClosed;
            if (lepasButton != null) lepasButton.onClick.AddListener(() => Choose(Verdict.Scam));
            if (simpanButton != null) simpanButton.onClick.AddListener(() => Choose(Verdict.Genuine));
            if (periksaButton != null)
            {
                periksaButton.onClick.AddListener(OpenLens);
                periksaButton.TryGetComponent(out _periksaGroup);
            }
            if (pauseButton != null) pauseButton.onClick.AddListener(() => SetPaused(true));
            if (resumeButton != null) resumeButton.onClick.AddListener(() => SetPaused(false));
            if (dayEndPanel != null)
            {
                if (dayEndPanel.ReplayButton != null) dayEndPanel.ReplayButton.onClick.AddListener(Restart);
                if (dayEndPanel.JetiButton != null) dayEndPanel.JetiButton.onClick.AddListener(BackToJeti);
            }
        }

        private void Start()
        {
            Day = GameSession.SelectedDay ?? (catalog != null ? catalog.GetDay(fallbackDayNumber) : null);
            if (Day == null || !Day.IsPlayable)
            {
                Debug.LogError("CatchGameController: no playable day (pick one on Pilih Hari, or check the DayCatalog).", this);
                enabled = false;
                return;
            }

            State = new DayState(Day.deck.messages);
            if (pausePanel != null) pausePanel.SetActive(false);
            if (lensPanel != null) lensPanel.Hide();
            if (dayEndPanel != null) dayEndPanel.Hide();
            if (feedback != null) feedback.Hide();
            if (hud != null)
            {
                hud.SetDay(Day.dayNumber, Day.locationName);
                hud.SetBait(State.Bait);
            }
            ShowCurrent();
        }

        private void OnDestroy()
        {
            if (card != null)
            {
                card.Swiped -= OnSwiped;
                card.Committed -= StopDecisionClock;
            }
            if (lensPanel != null) lensPanel.Closed -= OnLensClosed;
            Time.timeScale = 1f;
        }

        private void Update()
        {
            // Decision time: from the catch appearing to the verdict, Mod Kanta included, Jeda excluded.
            if (_deciding && !IsPaused && (CurrentPhase == Phase.Answering || CurrentPhase == Phase.Lens))
                _decisionSeconds += Time.deltaTime;

            if (CurrentPhase != Phase.Answering || IsPaused) return;

            TideLeft -= Time.deltaTime;
            if (hud != null) hud.SetTide(TideLeft, tideSeconds);

            if (TideLeft <= 0f)
            {
                if (card != null) card.SinkAway();
                var message = State.Current;
                Resolve(State.TimeOut(), message);
            }
        }

        /// <summary>Answer with a button: animates the card off in that direction, then scores it.</summary>
        public void Choose(Verdict verdict)
        {
            if (CurrentPhase != Phase.Answering || IsPaused) return;
            StopDecisionClock(verdict);
            if (card != null && card.Interactable) card.FlyOut(verdict); // scores in OnSwiped
            else OnSwiped(verdict);
        }

        /// <summary>periksa: spend a Kanta charge, stop the tide and show the red flags.</summary>
        public void OpenLens()
        {
            if (CurrentPhase != Phase.Answering || IsPaused || lensPanel == null) return;
            if (!State.TryUseLens()) return;
            _lensUsedThisCatch = true;

            CurrentPhase = Phase.Lens;
            SetAnswerInput(false);
            lensPanel.ShowLens(State.Current, State.LensUsesLeft);
            onLensOpened.Invoke();
        }

        public void SetPaused(bool paused)
        {
            if (CurrentPhase == Phase.DayOver) paused = false;
            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            if (cardArea != null) cardArea.alpha = paused ? 0f : 1f;
            if (pausePanel != null) pausePanel.SetActive(paused);
        }

        /// <summary>MAIN SEMULA: play the same day again.</summary>
        public void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        /// <summary>KEMBALI KE JETI.</summary>
        public void BackToJeti()
        {
            Time.timeScale = 1f;
            GameSession.GoToJeti();
        }

        private void OnSwiped(Verdict verdict)
        {
            if (CurrentPhase != Phase.Answering) return;
            StopDecisionClock(verdict); // no-op if the card already reported it
            var message = State.Current;
            Resolve(State.Answer(verdict), message);
        }

        private void OnLensClosed()
        {
            switch (CurrentPhase)
            {
                case Phase.Lens:
                    // Back to the same catch; the tide carries on from where it stopped.
                    CurrentPhase = Phase.Answering;
                    SetAnswerInput(true);
                    break;
                case Phase.Review:
                    Advance();
                    break;
            }
        }

        private void StopDecisionClock(Verdict verdict)
        {
            if (!_deciding) return;
            _deciding = false;
            _verdict = verdict;
        }

        private void Resolve(AnswerResult result, ScamMessage answered)
        {
            _deciding = false;
            _decisionTotal += _decisionSeconds;
            _decisionCount++;
            PlaytestLog.Record(new CatchRecord
            {
                Day = Day.dayNumber,
                CatchNumber = State.AnsweredCount,
                MessageId = answered != null ? answered.name : "",
                Channel = answered != null ? answered.channel.ToString() : "",
                IsScam = result.WasScam,
                Verdict = result.TimedOut ? null : _verdict,
                Correct = result.IsCorrect,
                DecisionSeconds = _decisionSeconds,
                LensUsed = _lensUsedThisCatch,
                TimedOut = result.TimedOut
            });

            CurrentPhase = Phase.Feedback;
            SetAnswerInput(false);
            if (hud != null) hud.SetBait(State.Bait);
            if (feedback != null) feedback.Show(result);
            SoundFx.Play(result.IsCorrect ? Sfx.Tepat : Sfx.Alamak);
            if (!result.IsCorrect) Haptics.Wrong();
            (result.IsCorrect ? onCorrect : onWrong).Invoke();
            StartCoroutine(NextAfterFeedback(result, answered));
        }

        private IEnumerator NextAfterFeedback(AnswerResult result, ScamMessage answered)
        {
            yield return new WaitForSeconds(feedbackSeconds);
            if (feedback != null) feedback.Hide();

            // A missed scam: show its red flags for free before moving on.
            if (!result.IsCorrect && result.WasScam && lensPanel != null)
            {
                CurrentPhase = Phase.Review;
                lensPanel.ShowReview(answered);
                yield break;
            }
            Advance();
        }

        private void Advance()
        {
            if (State.IsOver) EndDay();
            else ShowCurrent();
        }

        private void ShowCurrent()
        {
            CurrentPhase = Phase.Answering;
            TideLeft = tideSeconds;
            _decisionSeconds = 0f;
            _deciding = true;
            _lensUsedThisCatch = false;
            _verdict = null;

            if (cardView != null) cardView.Show(State.Current);
            if (card != null) card.ResetToRest();
            SoundFx.Play(Sfx.Catch);
            if (hud != null)
            {
                hud.SetCounter(State.CatchNumber, State.TotalCatches);
                hud.SetTide(TideLeft, tideSeconds);
            }
            SetAnswerInput(true);
        }

        private void EndDay()
        {
            CurrentPhase = Phase.DayOver;
            SetAnswerInput(false);
            if (card != null) card.gameObject.SetActive(false);
            bool isNewBest = ProgressStore.RecordScore(Day.dayNumber, State.Score);
            // The result sheet replaces the play screen, as in the design: hide the top bar, timer and buttons.
            if (playUi != null)
            {
                playUi.alpha = 0f;
                playUi.blocksRaycasts = false;
            }
            if (dayEndPanel != null) dayEndPanel.Show(Day.dayNumber, State, ProgressStore.GetBestScore(Day.dayNumber), isNewBest, AverageDecisionSeconds);
            onDayOver.Invoke();
        }

        /// <summary>Enables swiping and the three bottom buttons together.</summary>
        private void SetAnswerInput(bool on)
        {
            if (card != null) card.Interactable = on;
            if (lepasButton != null) lepasButton.interactable = on;
            if (simpanButton != null) simpanButton.interactable = on;
            RefreshPeriksa(on);
        }

        /// <summary>periksa works only while answering with charges left; at 0 charges it is dimmed.</summary>
        private void RefreshPeriksa(bool answering)
        {
            bool hasCharges = State != null && State.LensUsesLeft > 0;
            if (periksaButton != null) periksaButton.interactable = answering && hasCharges;
            if (_periksaGroup != null) _periksaGroup.alpha = hasCharges ? 1f : 0.45f;
        }
    }
}
