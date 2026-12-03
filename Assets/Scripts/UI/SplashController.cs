using System.Collections;
using PukatScam.Gameplay;
using TMPro;
using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>
    /// Splash ("Tekan untuk mula") and the two onboarding cards. Onboarding is shown once;
    /// after that, a tap on the splash goes straight to Jeti Utama.
    /// </summary>
    public class SplashController : MonoBehaviour
    {
        public enum Screen
        {
            Splash,
            Onboarding1,
            Onboarding2
        }

        [SerializeField] private GameObject splashScreen;
        [Tooltip("Full-screen button: tap anywhere to start.")]
        [SerializeField] private UnityEngine.UI.Button tapToStartButton;
        [SerializeField] private TextMeshProUGUI tapHint;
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
