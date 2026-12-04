using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>Plays the tap sound when this button is clicked (disabled buttons stay silent).</summary>
    [RequireComponent(typeof(UnityEngine.UI.Button))]
    public class TapSound : MonoBehaviour
    {
        private void Awake() =>
            GetComponent<UnityEngine.UI.Button>().onClick.AddListener(() => SoundFx.Play(Sfx.Tap));
    }
}
