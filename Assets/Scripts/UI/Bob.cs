using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>
    /// A gentle looping sway around the element's starting pose: drifting position and a slight rock.
    /// Used for the message note, the bobber and the Splash waves. Stops with the game while paused.
    /// </summary>
    public class Bob : MonoBehaviour
    {
        [Tooltip("Largest offset from the start position, in canvas units.")]
        [SerializeField] private Vector2 amplitude = new Vector2(0f, 6f);
        [Tooltip("Largest rotation either way, in degrees.")]
        [SerializeField] private float rockDegrees = 0f;
        [SerializeField, Min(0.1f)] private float period = 2.4f;
        [Tooltip("Where in the cycle this element starts (0..1), so neighbours don't move in step.")]
        [SerializeField, Range(0f, 1f)] private float phase = 0f;

        private RectTransform _rect;
        private Vector2 _basePosition;
        private float _baseAngle;

        private void Awake()
        {
            _rect = (RectTransform)transform;
            _basePosition = _rect.anchoredPosition;
            _baseAngle = _rect.localEulerAngles.z;
        }

        private void OnDisable()
        {
            if (_rect == null) return;
            _rect.anchoredPosition = _basePosition;
            _rect.localRotation = Quaternion.Euler(0f, 0f, _baseAngle);
        }

        private void Update()
        {
            float a = (Time.time / period + phase) * Mathf.PI * 2f;
            // Horizontal drift at half speed gives a figure-of-eight rather than a straight line.
            _rect.anchoredPosition = _basePosition + new Vector2(amplitude.x * Mathf.Sin(a * 0.5f), amplitude.y * Mathf.Sin(a));
            if (rockDegrees != 0f)
                _rect.localRotation = Quaternion.Euler(0f, 0f, _baseAngle + rockDegrees * Mathf.Sin(a + 0.8f));
        }

        /// <summary>For the scene builders.</summary>
        public void Configure(Vector2 amplitude, float rockDegrees, float period, float phase)
        {
            this.amplitude = amplitude;
            this.rockDegrees = rockDegrees;
            this.period = period;
            this.phase = phase;
        }
    }
}
