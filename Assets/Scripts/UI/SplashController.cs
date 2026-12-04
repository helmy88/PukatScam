using System.Collections;
using PukatScam.Gameplay;
using TMPro;
using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>
    /// Splash ("Tekan untuk mula"), the optional playtest player code, and the two onboarding cards.
    /// The player code is asked at every launch (one playtest session per launch); onboarding is shown once.
    /// </summary>
    public class SplashController : MonoBehaviour
    {
        public enum Screen
        {
            Splash,
            PlayerCode,
            Onboarding1,
            Onboarding2
        }

        [SerializeField] private GameObject splashScreen;
        [Tooltip("Full-screen button: tap anywhere to start.")]
        [SerializeField] private UnityEngine.UI.Button tapToStartButton;
        [SerializeField] private TextMeshProUGUI tapHint;
        [Header("Kod pemain (playtest)")]
        [SerializeField] private GameObject playerCodeScreen;
        [SerializeField] private TMP_InputField playerCodeInput;
        [SerializeField] private UnityEngine.UI.Button playerCodeStartButton;
        [SerializeField] private UnityEngine.UI.Button playerCodeSkipButton;

        [Header("Onboarding")]
        [SerializeField] private GameObject[] onboardingCards;
        [SerializeField] private UnityEngine.UI.Button[] onboardingNextButtons;
        [Tooltip("\"Langkau\" on each onboarding card: skip straight to Jeti Utama.")]
        [SerializeField] private UnityEngine.UI.Button[] onboardingSkipButtons;

        public Screen Current { get; private set; }

        private void Awake()
        {
            if (tapToStartButton != null) tapToStartButton.onClick.AddListener(TapToStart);
            for (int i = 0; i < onboardingNextButtons.Length; i++)
            {
                int index = i;
                if (onboardingNextButtons[i] != null) onboardingNextButtons[i].onClick.AddListener(() => NextFrom(index));
            }
            foreach (var skip in onboardingSkipButtons)
                if (skip != null) skip.onClick.AddListener(FinishOnboarding);

            if (playerCodeStartButton != null) playerCodeStartButton.onClick.AddListener(() => ConfirmPlayerCode(playerCodeInput != null ? playerCodeInput.text : ""));
            if (playerCodeSkipButton != null) playerCodeSkipButton.onClick.AddListener(() => ConfirmPlayerCode(""));
            if (playerCodeInput != null)
            {
                playerCodeInput.characterLimit = PlaytestLog.MaxCodeLength;
                // Letters and digits only, upper case: a code like P01, never a name with spaces.
                playerCodeInput.onValidateInput = (text, index, c) => char.IsLetterOrDigit(c) && c < 128 ? char.ToUpperInvariant(c) : '\0';
            }
        }

        private void Start()
        {
            Show(Screen.Splash);
            if (tapHint != null) StartCoroutine(PulseHint());
        }

        /// <summary>Tekan untuk mula.</summary>
        public void TapToStart()
        {
            if (Current != Screen.Splash) return;
            if (playerCodeScreen != null) Show(Screen.PlayerCode);
            else AfterPlayerCode();
        }

        /// <summary>MULA (with the typed code) or Langkau (no code).</summary>
        public void ConfirmPlayerCode(string code)
        {
            if (Current != Screen.PlayerCode) return;
            PlaytestLog.SetPlayerCode(code);
            AfterPlayerCode();
        }

        private void AfterPlayerCode()
        {
            if (ProgressStore.OnboardingSeen) GameSession.GoToJeti();
            else Show(Screen.Onboarding1);
        }

        private void NextFrom(int cardIndex)
        {
            if (cardIndex == 0) Show(Screen.Onboarding2);
            else FinishOnboarding();
        }

        private void FinishOnboarding()
        {
            ProgressStore.OnboardingSeen = true;
            GameSession.GoToJeti();
        }

        private void Show(Screen screen)
        {
            Current = screen;
            if (splashScreen != null) splashScreen.SetActive(screen == Screen.Splash);
            if (playerCodeScreen != null) playerCodeScreen.SetActive(screen == Screen.PlayerCode);
            for (int i = 0; i < onboardingCards.Length; i++)
            {
                if (onboardingCards[i] != null)
                    onboardingCards[i].SetActive((screen == Screen.Onboarding1 && i == 0) || (screen == Screen.Onboarding2 && i == 1));
            }
        }

        private IEnumerator PulseHint()
        {
            var baseColor = tapHint.color;
            while (true)
            {
                float a = 0.45f + 0.55f * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 3f));
                tapHint.color = new Color(baseColor.r, baseColor.g, baseColor.b, a);
                yield return null;
            }
        }
    }
}
