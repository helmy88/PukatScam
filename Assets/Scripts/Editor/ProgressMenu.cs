using PukatScam.Gameplay;
using UnityEditor;
using UnityEngine;

namespace PukatScam.EditorTools
{
    /// <summary>Editor-only helpers for saved progress.</summary>
    public static class ProgressMenu
    {
        /// <summary>Clears this game's PlayerPrefs (onboarding seen, best scores) so onboarding shows again.</summary>
        [MenuItem("Pukat Scam/Reset Saved Progress")]
        public static void ResetProgress()
        {
            ProgressStore.ClearAll();
            Debug.Log("Pukat Scam: saved progress cleared (onboarding will show again, best scores removed).");
        }
    }
}
