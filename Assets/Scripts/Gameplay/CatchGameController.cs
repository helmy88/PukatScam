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
    /// takes swipes or button presses, scores answers and shows the Hari Selesai panel.
    /// </summary>
    public class CatchGameController : MonoBehaviour
    {
        public enum Phase
        {
            Answering,
            Feedback,
            DayOver
        }

        [Header("Day")]
        [SerializeField] private DayDeck deck;
        [SerializeField] private int dayNumber = 1;
        [SerializeField] private string locationName = "Kuala Sepetang";
        [SerializeField] private float tideSeconds = 48f;
        [SerializeField] private float feedbackSeconds = 1.4f;

        [Header("Views")]
        [SerializeField] private SwipeCard card;
        [SerializeField] private MessageCardView cardView;
        [SerializeField] private CatchHud hud;
        [SerializeField] private FeedbackBanner feedback;
        [Tooltip("Hidden while paused, so the message can't be read with the tide stopped.")]
        [SerializeField] private CanvasGroup cardArea;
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
        [SerializeField] private UnityEvent onDayOver = new UnityEvent();

        public DayState State { get; private set; }
        public Phase CurrentPhase { get; private set; }
        public float TideLeft { get; private set; }
        public bool IsPaused { get; private set; }

        private void Awake()
        {
            if (card != null) card.Swiped += OnSwiped;
            if (lepasButton != null) lepasButton.onClick.AddListener(() => Choose(Verdict.Scam));
            if (simpanButton != null) simpanButton.onClick.AddListener(() => Choose(Verdict.Genuine));
            if (pauseButton != null) pauseButton.onClick.AddListener(() => SetPaused(true));
            if (resumeButton != null) resumeButton.onClick.AddListener(() => SetPaused(false));
            if (dayEndPanel != null && dayEndPanel.ReplayButton != null) dayEndPanel.ReplayButton.onClick.AddListener(Restart);
            // Mod Kanta is not built yet; the button is shown but disabled and dimmed.
            if (periksaButton != null)
            {
                periksaButton.interactable = false;
                if (periksaButton.TryGetComponent<CanvasGroup>(out var group)) group.alpha = 0.45f;
            }
        }

        private void Start()
        {
            if (deck == null || deck.messages.Count == 0)
            {
                Debug.LogError("CatchGameController: no DayDeck assigned, or the deck is empty.", this);
                enabled = false;
                return;
            }

            State = new DayState(deck.messages);
            if (pausePanel != null) pausePanel.SetActive(false);
            if (dayEndPanel != null) dayEndPanel.Hide();
            if (feedback != null) feedback.Hide();
            if (hud != null)
            {
                hud.SetDay(dayNumber, locationName);
                hud.SetBait(State.Bait);
            }
            ShowCurrent();
        }

        private void OnDestroy()
        {
            if (card != null) card.Swiped -= OnSwiped;
            Time.timeScale = 1f;
        }

        private void Update()
        {
            if (CurrentPhase != Phase.Answering || IsPaused) return;

            TideLeft -= Time.deltaTime;
            if (hud != null) hud.SetTide(TideLeft, tideSeconds);

            if (TideLeft <= 0f)
            {
                if (card != null) card.SinkAway();
                Resolve(State.TimeOut());
            }
        }

        /// <summary>Answer with a button: animates the card off in that direction, then scores it.</summary>
        public void Choose(Verdict verdict)
        {
            if (CurrentPhase != Phase.Answering || IsPaused) return;
            if (card != null && card.Interactable) card.FlyOut(verdict); // scores in OnSwiped
            else OnSwiped(verdict);
        }

        public void SetPaused(bool paused)
        {
            if (CurrentPhase == Phase.DayOver) paused = false;
            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            if (cardArea != null) cardArea.alpha = paused ? 0f : 1f;
            if (pausePanel != null) pausePanel.SetActive(paused);
        }

        public void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void OnSwiped(Verdict verdict)
        {
            if (CurrentPhase != Phase.Answering) return;
            Resolve(State.Answer(verdict));
        }

        private void Resolve(AnswerResult result)
        {
            CurrentPhase = Phase.Feedback;
            SetButtons(false);
            if (hud != null) hud.SetBait(State.Bait);
            if (feedback != null) feedback.Show(result);
            (result.IsCorrect ? onCorrect : onWrong).Invoke();
            StartCoroutine(NextAfterFeedback());
        }

        private IEnumerator NextAfterFeedback()
        {
            yield return new WaitForSeconds(feedbackSeconds);
            if (feedback != null) feedback.Hide();

            if (State.IsOver) EndDay();
            else ShowCurrent();
        }

        private void ShowCurrent()
        {
            CurrentPhase = Phase.Answering;
            TideLeft = tideSeconds;

            if (cardView != null) cardView.Show(State.Current);
            if (card != null)
            {
                card.ResetToRest();
                card.Interactable = true;
            }
            if (hud != null)
            {
                hud.SetCounter(State.CatchNumber, State.TotalCatches);
                hud.SetTide(TideLeft, tideSeconds);
            }
            SetButtons(true);
        }

        private void EndDay()
        {
            CurrentPhase = Phase.DayOver;
            SetButtons(false);
            if (card != null)
            {
                card.Interactable = false;
                card.gameObject.SetActive(false);
            }
            if (dayEndPanel != null) dayEndPanel.Show(State);
            onDayOver.Invoke();
        }

        private void SetButtons(bool on)
        {
            if (lepasButton != null) lepasButton.interactable = on;
            if (simpanButton != null) simpanButton.interactable = on;
        }
    }
}
