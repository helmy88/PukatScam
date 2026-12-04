using PukatScam.Gameplay;
using UnityEngine;

namespace PukatScam.Views
{
    public enum Sfx
    {
        /// <summary>A new message is reeled in.</summary>
        Catch,
        Tepat,
        Alamak,
        /// <summary>Any button.</summary>
        Tap
    }

    /// <summary>
    /// Plays the short sound effects. Every scene has one; the first one loaded survives scene changes
    /// (so a tap that loads a scene still finishes playing) and later copies remove themselves.
    /// Respects the Tetapan sound setting (<see cref="ProgressStore.SoundMuted"/>).
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class SoundFx : MonoBehaviour
    {
        [SerializeField] private AudioClip catchClip;
        [SerializeField] private AudioClip tepatClip;
        [SerializeField] private AudioClip alamakClip;
        [SerializeField] private AudioClip tapClip;
        [SerializeField, Range(0f, 1f)] private float volume = 0.8f;

        private static SoundFx _instance;
        private AudioSource _source;

        public static bool Muted
        {
            get => ProgressStore.SoundMuted;
            set => ProgressStore.SoundMuted = value;
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            _source = GetComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.ignoreListenerPause = true;
            if (transform.parent == null) DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (_instance == this) _instance = null;
        }

        public static void Play(Sfx sfx)
        {
            if (_instance == null || Muted) return;
            var clip = _instance.ClipFor(sfx);
            if (clip != null) _instance._source.PlayOneShot(clip, _instance.volume);
        }

        private AudioClip ClipFor(Sfx sfx) => sfx switch
        {
            Sfx.Catch => catchClip,
            Sfx.Tepat => tepatClip,
            Sfx.Alamak => alamakClip,
            _ => tapClip
        };
    }
}
