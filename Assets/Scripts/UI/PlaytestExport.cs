using System.IO;
using PukatScam.Gameplay;
using TMPro;
using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>
    /// Tetapan: a hidden "Eksport data" panel for playtest sessions. Tap the version line
    /// <see cref="tapsToReveal"/> times to show it; the button then shows where the CSV files are
    /// (and copies that folder path to the clipboard).
    /// </summary>
    public class PlaytestExport : MonoBehaviour
    {
        [SerializeField] private UnityEngine.UI.Button versionButton;
        [SerializeField] private GameObject exportPanel;
        [SerializeField] private UnityEngine.UI.Button exportButton;
        [SerializeField] private TextMeshProUGUI pathText;
        [SerializeField, Min(1)] private int tapsToReveal = 5;

        private int _taps;

        private void Awake()
        {
            if (versionButton != null) versionButton.onClick.AddListener(OnVersionTapped);
            if (exportButton != null) exportButton.onClick.AddListener(ShowPath);
        }

        private void OnEnable()
        {
            _taps = 0;
            if (exportPanel != null) exportPanel.SetActive(false);
            if (pathText != null) pathText.text = string.Empty;
        }

        private void OnVersionTapped()
        {
            if (++_taps >= tapsToReveal && exportPanel != null) exportPanel.SetActive(true);
        }

        public void ShowPath()
        {
            string folder = PlaytestLog.Folder;
            string current = PlaytestLog.FilePath != null ? Path.GetFileName(PlaytestLog.FilePath) : "belum ada (main sekurang-kurangnya satu tangkapan)";
            GUIUtility.systemCopyBuffer = folder;
            if (pathText != null)
            {
                pathText.text =
                    $"Fail CSV disimpan di:\n{folder}\n\n" +
                    $"Sesi ini: {current}\n" +
                    $"Jumlah fail sesi: {PlaytestLog.SavedFileCount()}\n" +
                    "(Laluan folder sudah disalin.)";
            }
        }
    }
}
