using PukatScam.Data;
using PukatScam.Gameplay;
using TMPro;
using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>
    /// The Jeti scene: Jeti Utama (main menu), Pilih Hari, Taklimat Hari, the "Dah Terkena Scam?" help screen and Tetapan.
    /// One screen is shown at a time.
    /// </summary>
    public class JetiController : MonoBehaviour
    {
        public enum Screen
        {
            Home,
            PilihHari,
            Taklimat,
            Help,
            Tetapan
        }

        [SerializeField] private DayCatalog catalog;

        [Header("Screens")]
        [SerializeField] private GameObject homeScreen;
        [SerializeField] private GameObject pilihHariScreen;
        [SerializeField] private GameObject taklimatScreen;
        [SerializeField] private GameObject helpScreen;
        [SerializeField] private GameObject tetapanScreen;

        [Header("Jeti Utama")]
        [SerializeField] private UnityEngine.UI.Button mainButton;
        [SerializeField] private UnityEngine.UI.Button helpButton;
        [Tooltip("The Tetapan tab in the tab bar.")]
        [SerializeField] private UnityEngine.UI.Button tetapanButton;

        [Header("Pilih Hari")]
        [SerializeField] private DaySlotView[] daySlots;
        [SerializeField] private UnityEngine.UI.Button pilihHariBackButton;

        [Header("Taklimat Hari")]
        [SerializeField] private TextMeshProUGUI briefingTitle;
        [SerializeField] private TextMeshProUGUI briefingLocation;
        [SerializeField] private TextMeshProUGUI briefingCatches;
        [SerializeField] private TextMeshProUGUI briefingBait;
        [SerializeField] private TextMeshProUGUI briefingLens;
        [SerializeField] private UnityEngine.UI.Button startDayButton;
        [SerializeField] private UnityEngine.UI.Button taklimatBackButton;

        [Header("Dah Terkena Scam?")]
        [SerializeField] private UnityEngine.UI.Button helpBackButton;

        [Header("Tetapan")]
        [SerializeField] private UnityEngine.UI.Button tetapanBackButton;

        public Screen Current { get; private set; }
        public DayInfo BriefedDay { get; private set; }

        private void Awake()
        {
            Listen(mainButton, () => Show(Screen.PilihHari));
            Listen(helpButton, () => Show(Screen.Help));
            Listen(pilihHariBackButton, () => Show(Screen.Home));
            Listen(taklimatBackButton, () => Show(Screen.PilihHari));
            Listen(helpBackButton, () => Show(Screen.Home));
            Listen(tetapanButton, () => Show(Screen.Tetapan));
            Listen(tetapanBackButton, () => Show(Screen.Home));
            Listen(startDayButton, StartBriefedDay);

            foreach (var slot in daySlots)
            {
                if (slot == null) continue;
                var s = slot;
                Listen(s.Button, () => OpenBriefing(s.Day));
            }
        }

        private void Start() => Show(Screen.Home);

        public void Show(Screen screen)
        {
            Current = screen;
            if (screen == Screen.PilihHari) RefreshDays();
            if (homeScreen != null) homeScreen.SetActive(screen == Screen.Home);
            if (pilihHariScreen != null) pilihHariScreen.SetActive(screen == Screen.PilihHari);
            if (taklimatScreen != null) taklimatScreen.SetActive(screen == Screen.Taklimat);
            if (helpScreen != null) helpScreen.SetActive(screen == Screen.Help);
            if (tetapanScreen != null) tetapanScreen.SetActive(screen == Screen.Tetapan);
        }

        /// <summary>Taklimat Hari for a playable day.</summary>
        public void OpenBriefing(DayInfo day)
        {
            if (day == null || !day.IsPlayable) return;
            BriefedDay = day;
            if (briefingTitle != null) briefingTitle.text = $"Taklimat Hari {day.dayNumber}";
            if (briefingLocation != null) briefingLocation.text = day.locationName;
            if (briefingCatches != null) briefingCatches.text = Stat(day.deck.messages.Count, "tangkapan");
            if (briefingBait != null) briefingBait.text = Stat(DayState.StartingBait, "umpan");
            if (briefingLens != null) briefingLens.text = Stat(DayState.LensUsesPerDay, "kanta");
            Show(Screen.Taklimat);
        }

        public void StartBriefedDay()
        {
            if (BriefedDay != null) GameSession.StartDay(BriefedDay);
        }

        private void RefreshDays()
        {
            if (catalog == null) return;
            for (int i = 0; i < daySlots.Length; i++)
            {
                if (daySlots[i] == null) continue;
                var day = i < catalog.days.Count ? catalog.days[i] : null;
                int n = day?.dayNumber ?? 0;
                daySlots[i].Bind(day, day != null && ProgressStore.HasBestScore(n), ProgressStore.GetBestScore(n));
            }
        }

        /// <summary>Big number over its label, e.g. "10" / "tangkapan".</summary>
        private static string Stat(int value, string label) => $"<size=180%>{value}</size>\n{label}";

        private static void Listen(UnityEngine.UI.Button button, UnityEngine.Events.UnityAction action)
        {
            if (button != null) button.onClick.AddListener(action);
        }
    }
}
