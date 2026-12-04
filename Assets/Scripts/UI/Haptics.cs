using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>Phone vibration. Only Android vibrates; elsewhere (and in the Editor) this does nothing.</summary>
    public static class Haptics
    {
        /// <summary>A short buzz for a wrong answer.</summary>
        public static void Wrong()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            Handheld.Vibrate();
#endif
        }
    }
}
