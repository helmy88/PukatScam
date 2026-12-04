using System;
using System.Collections;
using System.IO;
using System.Reflection;
using PukatScam.Gameplay;
using PukatScam.Views;
using TMPro;
using UnityEditor;
using UnityEditor.Recorder;
using UnityEditor.Recorder.Encoder;
using UnityEditor.Recorder.Input;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace PukatScam.EditorTools
{
    /// <summary>
    /// Plays the game by script in Play mode for <see cref="PortfolioCapture"/>: taps buttons, drags the card like a
    /// finger, opens Mod Kanta. Waits are in game time, so the recorded video has the same pacing however fast the
    /// Editor renders. Editor-only: pumped from <see cref="EditorApplication.update"/> (a MonoBehaviour can't live in an Editor folder).
    /// Yield <c>null</c> to wait one game frame, a <see cref="Seconds"/> to wait game time, or a nested IEnumerator.
    /// </summary>
    public class PortfolioDriver
    {
        public enum Job
        {
            Screenshots,
            Video
        }

        public Job job;
        public string screenshotFolder;
        public string videoPathNoExtension;
        public Vector2Int videoSize = new Vector2Int(720, 1560);

        private RecorderController _recorder;
        private readonly System.Collections.Generic.Stack<IEnumerator> _stack = new System.Collections.Generic.Stack<IEnumerator>();
        private object _waiting;
        private int _waitFrame;

        /// <summary>Waits this many seconds of game time.</summary>
        private sealed class Seconds
        {
            public readonly float Until;
            public Seconds(float seconds) => Until = Time.time + seconds;
        }

        public void Begin()
        {
            _stack.Push(job == Job.Video ? Video() : Screenshots());
            _waiting = null;
            _waitFrame = Time.frameCount;
            EditorApplication.update += Tick;
        }

        private void Tick()
        {
            if (!EditorApplication.isPlaying)
            {
                Finish();
                return;
            }
            // Resolve the current wait: null = next game frame, Seconds = game time.
            if (_waiting == null && Time.frameCount == _waitFrame) return;
            if (_waiting is Seconds s && Time.time < s.Until) return;

            try
            {
                while (_stack.Count > 0)
                {
                    var top = _stack.Peek();
                    if (!top.MoveNext())
                    {
                        _stack.Pop();
                        continue;
                    }
                    if (top.Current is IEnumerator nested)
                    {
                        _stack.Push(nested);
                        continue;
                    }
                    _waiting = top.Current;
                    _waitFrame = Time.frameCount;
                    return;
                }
            }
            catch (Exception e)
            {
                Debug.LogError("Portfolio: capture stopped: " + e);
            }
            Finish();
            EditorApplication.ExitPlaymode();
        }

        private void Finish()
        {
            EditorApplication.update -= Tick;
            _stack.Clear();
            StopRecorder();
        }

        // ---------- Screenshots ----------

        private IEnumerator Screenshots()
        {
            yield return Wait(2.2f); // let the waves drift
            yield return Shot("01-splash");

            Click("TapToStart");
            yield return Wait(0.5f);
            Click("SkipButton"); // Kod pemain: Langkau
            yield return WaitForScene(SceneNames.Jeti);
            yield return Wait(1.2f);
            yield return Shot("02-jeti-utama");

            yield return EnterCatch(0.6f);
            yield return Wait(5.5f); // the tide bar has visibly started to go down
            yield return Shot("03-catch-sms");

            Click("PeriksaButton");
            yield return Wait(0.8f);
            yield return Shot("05-mod-kanta");
            CloseLens();
            yield return Wait(0.6f);

            // Hold the POS LAJU card mid-swipe to the left: LEPAS stamp fully in.
            var drag = new CardDrag();
            yield return drag.To(-1.05f, 0.45f);
            yield return drag.Hold(0.6f);
            yield return Shot("04-swipe");
            drag.Release(); // past the threshold: Lepas, correct
            yield return WaitForNextCatch();

            // Catch 2 is a scam; keeping it is wrong. Hold the banner long enough to capture.
            SetFeedbackSeconds(3f);
            yield return Wait(0.5f);
            yield return Answer(correct: false, dragSeconds: 0.35f);
            yield return Wait(0.6f);
            yield return Shot("06-alamak");

            SetFeedbackSeconds(0.5f);
            yield return PlayOut(readSeconds: 0.2f, dragSeconds: 0.25f);
            yield return Wait(1.5f);
            yield return Shot("07-hari-selesai");
        }

        // ---------- Video ----------

        private IEnumerator Video()
        {
            StartRecorder();
            yield return Wait(1.7f); // Splash

            Click("TapToStart");
            yield return Wait(0.6f);
            var input = GameObject.Find("CodeInput").GetComponent<TMP_InputField>();
            foreach (var code in new[] { "P", "P0", "P01" })
            {
                input.text = code;
                yield return Wait(0.18f);
            }
            yield return Wait(0.2f);
            Click("StartButton"); // MULA
            yield return WaitForScene(SceneNames.Jeti);
            yield return Wait(1.0f);

            yield return EnterCatch(0.7f);

            // Catch 1 (POS LAJU): read, check with Mod Kanta, then swipe Lepas.
            yield return Wait(1.2f);
            Click("PeriksaButton");
            yield return Wait(2.6f);
            CloseLens();
            yield return Wait(0.4f);
            yield return Answer(correct: true, dragSeconds: 0.55f);
            yield return WaitForNextCatch();

            // A few swipes at a natural pace, then quicker to reach the end of the day.
            yield return Wait(0.6f);
            yield return Answer(correct: true, dragSeconds: 0.45f);
            yield return WaitForNextCatch();
            SetFeedbackSeconds(0.5f);
            yield return PlayOut(readSeconds: 0.35f, dragSeconds: 0.32f, wrongAtCatch: 8);
            yield return Wait(2.6f); // Hari Selesai
        }

        // ---------- Steps ----------

        /// <summary>Jeti Utama → MULA MEMANCING → Hari 1 → Taklimat MULA → Catch.</summary>
        private IEnumerator EnterCatch(float pause)
        {
            Click("MainButton");
            yield return Wait(pause);
            Click("Day1");
            yield return Wait(pause);
            Click("StartButton");
            yield return WaitForScene(SceneNames.Catch);
            yield return WaitUntil(() => Controller != null && Controller.State != null);
        }

        /// <summary>Answers every catch left (all correct except <paramref name="wrongAtCatch"/>) until Hari Selesai.</summary>
        private IEnumerator PlayOut(float readSeconds, float dragSeconds, int wrongAtCatch = -1)
        {
            while (Controller.CurrentPhase != CatchGameController.Phase.DayOver)
            {
                if (Controller.CurrentPhase == CatchGameController.Phase.Review) CloseLens();
                if (Controller.CurrentPhase != CatchGameController.Phase.Answering)
                {
                    yield return null;
                    continue;
                }
                yield return Wait(readSeconds);
                yield return Answer(Controller.State.CatchNumber != wrongAtCatch, dragSeconds);
                yield return WaitUntil(() => Controller.CurrentPhase != CatchGameController.Phase.Answering);
            }
        }

        /// <summary>Drags the card off to the side that is right (or wrong) for the current message.</summary>
        private IEnumerator Answer(bool correct, float dragSeconds)
        {
            bool scam = Controller.State.Current.isScam;
            float side = scam == correct ? -1f : 1f; // left = Lepas (scam)
            var drag = new CardDrag();
            yield return drag.To(side * 1.5f, dragSeconds);
            drag.Release();
        }

        private IEnumerator WaitForNextCatch()
        {
            int answered = Controller.State.AnsweredCount;
            yield return WaitUntil(() => Controller.State.AnsweredCount > answered || Controller.CurrentPhase == CatchGameController.Phase.DayOver);
            yield return WaitUntil(() =>
            {
                if (Controller.CurrentPhase == CatchGameController.Phase.Review) CloseLens();
                return Controller.CurrentPhase == CatchGameController.Phase.Answering ||
                       Controller.CurrentPhase == CatchGameController.Phase.DayOver;
            });
        }

        // ---------- Helpers ----------

        private static CatchGameController Controller => UnityEngine.Object.FindAnyObjectByType<CatchGameController>();

        private static void Click(string name)
        {
            var go = GameObject.Find(name);
            if (go == null) throw new InvalidOperationException($"'{name}' is not on screen.");
            ExecuteEvents.Execute(go, new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left },
                ExecuteEvents.pointerClickHandler);
        }

        private static void CloseLens()
        {
            var lens = UnityEngine.Object.FindAnyObjectByType<LensPanel>();
            if (lens != null && lens.IsOpen) lens.Close();
        }

        private static void SetFeedbackSeconds(float seconds) =>
            typeof(CatchGameController).GetField("feedbackSeconds", BindingFlags.NonPublic | BindingFlags.Instance)
                .SetValue(Controller, seconds);

        private static IEnumerator Wait(float seconds)
        {
            yield return new Seconds(seconds);
        }

        private static IEnumerator WaitUntil(Func<bool> done, float timeout = 20f)
        {
            float end = Time.realtimeSinceStartup + timeout;
            while (!done())
            {
                if (Time.realtimeSinceStartup > end) throw new TimeoutException("Portfolio: timed out waiting.");
                yield return null;
            }
        }

        private static IEnumerator WaitForScene(string scene)
        {
            yield return WaitUntil(() => SceneManager.GetActiveScene().name == scene);
            yield return null;
        }

        /// <summary>Saves the Game view (at its own resolution) at the end of the next frame.</summary>
        private IEnumerator Shot(string name)
        {
            string path = Path.Combine(screenshotFolder, name + ".png");
            if (File.Exists(path)) File.Delete(path);
            ScreenCapture.CaptureScreenshot(path);
            yield return WaitUntil(() => File.Exists(path) && new FileInfo(path).Length > 0, 10f);
            yield return null;
            Debug.Log($"Portfolio: saved {path}.");
        }

        private void StartRecorder()
        {
            var settings = ScriptableObject.CreateInstance<RecorderControllerSettings>();
            var movie = ScriptableObject.CreateInstance<MovieRecorderSettings>();
            movie.name = "Pukat Scam gameplay";
            movie.Enabled = true;
            movie.EncoderSettings = new CoreEncoderSettings
            {
                Codec = CoreEncoderSettings.OutputCodec.MP4,
                EncodingQuality = CoreEncoderSettings.VideoEncodingQuality.High
            };
            movie.CaptureAudio = true;
            movie.ImageInputSettings = new GameViewInputSettings { OutputWidth = videoSize.x, OutputHeight = videoSize.y };
            movie.OutputFile = videoPathNoExtension;

            settings.AddRecorderSettings(movie);
            settings.SetRecordModeToManual();
            settings.FrameRatePlayback = FrameRatePlayback.Constant;
            settings.FrameRate = 30f;
            settings.CapFrameRate = true;

            _recorder = new RecorderController(settings);
            _recorder.PrepareRecording();
            if (!_recorder.StartRecording()) throw new InvalidOperationException("Portfolio: Recorder did not start.");
            Debug.Log($"Portfolio: recording {videoSize.x}x{videoSize.y} to {videoPathNoExtension}.mp4");
        }

        private void StopRecorder()
        {
            if (_recorder == null || !_recorder.IsRecording()) return;
            _recorder.StopRecording();
            Debug.Log($"Portfolio: video saved to {videoPathNoExtension}.mp4");
        }

        /// <summary>A finger drag on the message card, through SwipeCard's own drag handlers.</summary>
        private class CardDrag
        {
            private readonly SwipeCard _card;
            private readonly PointerEventData _data;
            private readonly Vector2 _start;
            private readonly Func<float, Vector2> _screenAt;

            public CardDrag()
            {
                _card = UnityEngine.Object.FindAnyObjectByType<SwipeCard>();
                var rt = (RectTransform)_card.transform;
                var canvas = _card.GetComponentInParent<Canvas>().rootCanvas;
                var cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
                float threshold = (float)typeof(SwipeCard)
                    .GetProperty("Threshold", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(_card);
                Vector3 rest = rt.localPosition;
                var parent = rt.parent;
                // Screen point for an offset in thresholds, with a slight rise like a thumb's arc.
                _screenAt = t => RectTransformUtility.WorldToScreenPoint(cam,
                    parent.TransformPoint(rest + new Vector3(t * threshold, Mathf.Abs(t) * 18f, 0f)));
                _start = _screenAt(0f);
                _data = new PointerEventData(EventSystem.current)
                {
                    button = PointerEventData.InputButton.Left,
                    position = _start,
                    pressPosition = _start,
                    pointerPressRaycast = new RaycastResult { module = canvas.GetComponent<BaseRaycaster>() }
                };
                _card.OnBeginDrag(_data);
            }

            private float _at;

            /// <summary>Moves to <paramref name="thresholds"/> × the swipe threshold (negative = left), easing out.</summary>
            public IEnumerator To(float thresholds, float seconds)
            {
                float from = _at, start = Time.time;
                for (float t = 0f; t < seconds; t = Time.time - start)
                {
                    float u = 1f - Mathf.Pow(1f - t / seconds, 2f);
                    Move(Mathf.Lerp(from, thresholds, u));
                    yield return null;
                }
                Move(thresholds);
            }

            public IEnumerator Hold(float seconds)
            {
                for (float start = Time.time; Time.time - start < seconds;)
                {
                    Move(_at);
                    yield return null;
                }
            }

            public void Release() => _card.OnEndDrag(_data);

            private void Move(float thresholds)
            {
                _at = thresholds;
                _data.position = _screenAt(thresholds);
                _card.OnDrag(_data);
            }
        }
    }
}
