using System;
using System.Collections;
using PukatScam.Gameplay;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PukatScam.Views
{
    /// <summary>
    /// Drag the card left (Lepas = scam) or right (Simpan = genuine).
    /// Works with touch and mouse through the EventSystem. Past the threshold the card flies off and
    /// <see cref="Swiped"/> fires; otherwise it snaps back.
    /// </summary>
    [RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
    public class SwipeCard : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [Tooltip("Fraction of the card width the card must travel to count as a swipe.")]
        [SerializeField, Range(0.1f, 0.6f)] private float thresholdFraction = 0.3f;
        [SerializeField] private float maxTiltDegrees = 12f;
        [SerializeField] private float flyOutDistance = 1500f;
        [SerializeField] private float flyOutSeconds = 0.22f;
        [SerializeField] private float snapBackSeconds = 0.15f;

        [Tooltip("Shown while dragging left.")]
        [SerializeField] private CanvasGroup scamStamp;
        [Tooltip("Shown while dragging right.")]
        [SerializeField] private CanvasGroup genuineStamp;

        public event Action<Verdict> Swiped;

        /// <summary>The moment the player commits (drag released past the threshold, or a button), before the fly-out.</summary>
        public event Action<Verdict> Committed;

        /// <summary>When false, drags are ignored (during feedback, pause or day end).</summary>
        public bool Interactable { get; set; } = true;

        private RectTransform _rect;
        private RectTransform _parent;
        private CanvasGroup _group;
        private Vector2 _restPosition;
        private Vector2 _dragStartLocal;
        private bool _dragging;
        private Coroutine _anim;

        private float Threshold => _rect.rect.width * thresholdFraction;

        [Tooltip("The card lifts slightly while held.")]
        [SerializeField] private float liftScale = 1.04f;
        [Tooltip("How quickly the tilt follows the finger (higher = snappier).")]
        [SerializeField] private float tiltFollow = 14f;

        private float _tilt;

        private void Awake()
        {
            _rect = (RectTransform)transform;
            _parent = _rect.parent as RectTransform;
            _group = GetComponent<CanvasGroup>();
            _restPosition = _rect.anchoredPosition;
            SetStamps(0f);
        }

        /// <summary>Puts the card back in the middle, upright and fully visible.</summary>
        public void ResetToRest()
        {
            StopAnim();
            _dragging = false;
            _rect.anchoredPosition = _restPosition;
            _rect.localRotation = Quaternion.identity;
            _rect.localScale = Vector3.one;
            _tilt = 0f;
            _group.alpha = 1f;
            SetStamps(0f);
        }

        /// <summary>Throws the card off-screen in the verdict's direction, then raises <see cref="Swiped"/>.</summary>
        public void FlyOut(Verdict verdict)
        {
            if (!Interactable) return;
            Interactable = false;
            _dragging = false;
            Committed?.Invoke(verdict);
            float dir = verdict == Verdict.Scam ? -1f : 1f;
            SetStamps(dir);
            StartAnim(Move(new Vector2(_restPosition.x + dir * flyOutDistance, _rect.anchoredPosition.y + 120f),
                           -dir * maxTiltDegrees * 2f, 0f, flyOutSeconds, () => Swiped?.Invoke(verdict)));
        }

        /// <summary>Sinks and fades the card, used when the tide runs out. Raises no event.</summary>
        public void SinkAway()
        {
            Interactable = false;
            _dragging = false;
            SetStamps(0f);
            StartAnim(Move(_restPosition + new Vector2(0f, -300f), 0f, 0f, 0.35f, null));
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!Interactable) return;
            StopAnim();
            _dragging = RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _parent, eventData.position, eventData.pressEventCamera, out _dragStartLocal);
            _dragStartLocal -= _rect.anchoredPosition - _restPosition;
            _tilt = Mathf.DeltaAngle(0f, _rect.localEulerAngles.z);
            if (_dragging) _rect.localScale = Vector3.one * liftScale;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!_dragging || !Interactable) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _parent, eventData.position, eventData.pressEventCamera, out var local)) return;

            Vector2 offset = local - _dragStartLocal;
            _rect.anchoredPosition = _restPosition + new Vector2(offset.x, offset.y * 0.15f);
            float t = Mathf.Clamp(offset.x / Threshold, -1.5f, 1.5f);
            // Lean towards the side it's dragged to, easing after the finger so it feels like paper.
            _tilt = Mathf.Lerp(_tilt, -t * maxTiltDegrees, 1f - Mathf.Exp(-tiltFollow * Time.unscaledDeltaTime));
            _rect.localRotation = Quaternion.Euler(0f, 0f, _tilt);
            SetStamps(Mathf.Clamp(t, -1f, 1f));
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!_dragging) return;
            _dragging = false;
            if (!Interactable) return;

            float x = _rect.anchoredPosition.x - _restPosition.x;
            if (x <= -Threshold) FlyOut(Verdict.Scam);
            else if (x >= Threshold) FlyOut(Verdict.Genuine);
            else StartAnim(Move(_restPosition, 0f, 1f, snapBackSeconds, () => SetStamps(0f)));
        }

        /// <param name="stampSide">-1 = full LEPAS stamp, +1 = full SIMPAN stamp, 0 = none.</param>
        private void SetStamps(float stampSide)
        {
            if (scamStamp != null) scamStamp.alpha = Mathf.Clamp01(-stampSide);
            if (genuineStamp != null) genuineStamp.alpha = Mathf.Clamp01(stampSide);
        }

        private IEnumerator Move(Vector2 target, float targetTilt, float targetAlpha, float seconds, Action done)
        {
            Vector2 startPos = _rect.anchoredPosition;
            float startTilt = Mathf.DeltaAngle(0f, _rect.localEulerAngles.z);
            float startAlpha = _group.alpha;
            float startScale = _rect.localScale.x;
            // Snap-back keeps the card visible; fly-out and sink fade it.
            bool fade = targetAlpha < startAlpha;

            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                float k = 1f - Mathf.Pow(1f - t / seconds, 3f); // ease-out cubic
                _rect.anchoredPosition = Vector2.LerpUnclamped(startPos, target, k);
                _rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.LerpUnclamped(startTilt, targetTilt, k));
                if (fade) _group.alpha = Mathf.Lerp(startAlpha, targetAlpha, k);
                _rect.localScale = Vector3.one * Mathf.LerpUnclamped(startScale, 1f, k);
                yield return null;
            }

            _rect.anchoredPosition = target;
            _rect.localRotation = Quaternion.Euler(0f, 0f, targetTilt);
            if (fade) _group.alpha = targetAlpha;
            _rect.localScale = Vector3.one;
            _anim = null;
            done?.Invoke();
        }

        private void StartAnim(IEnumerator routine)
        {
            StopAnim();
            _anim = StartCoroutine(routine);
        }

        private void StopAnim()
        {
            if (_anim == null) return;
            StopCoroutine(_anim);
            _anim = null;
        }
    }
}
