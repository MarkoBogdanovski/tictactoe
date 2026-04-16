using System;
using System.Collections;
using UnityEngine;

namespace XOTicTacToe.UI
{
    public static class MiniTween
    {
        public static Coroutine ScaleTo(MonoBehaviour host, RectTransform target, Vector3 from, Vector3 to, float duration, AnimationCurve curve = null, Action onComplete = null)
        {
            return host.StartCoroutine(ScaleRoutine(target, from, to, duration, curve ?? EaseOutBack(), onComplete));
        }

        public static Coroutine FadeCanvasGroup(MonoBehaviour host, CanvasGroup target, float from, float to, float duration, AnimationCurve curve = null, Action onComplete = null)
        {
            return host.StartCoroutine(FadeRoutine(target, from, to, duration, curve ?? EaseOut(), onComplete));
        }

        public static Coroutine FillSize(MonoBehaviour host, RectTransform target, Vector2 from, Vector2 to, float duration, AnimationCurve curve = null, Action onComplete = null)
        {
            return host.StartCoroutine(SizeRoutine(target, from, to, duration, curve ?? EaseOut(), onComplete));
        }

        private static IEnumerator ScaleRoutine(RectTransform target, Vector3 from, Vector3 to, float duration, AnimationCurve curve, Action onComplete)
        {
            target.localScale = from;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                target.localScale = Vector3.LerpUnclamped(from, to, curve.Evaluate(t));
                yield return null;
            }

            target.localScale = to;
            onComplete?.Invoke();
        }

        private static IEnumerator FadeRoutine(CanvasGroup target, float from, float to, float duration, AnimationCurve curve, Action onComplete)
        {
            target.alpha = from;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                target.alpha = Mathf.LerpUnclamped(from, to, curve.Evaluate(t));
                yield return null;
            }

            target.alpha = to;
            onComplete?.Invoke();
        }

        private static IEnumerator SizeRoutine(RectTransform target, Vector2 from, Vector2 to, float duration, AnimationCurve curve, Action onComplete)
        {
            target.sizeDelta = from;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                target.sizeDelta = Vector2.LerpUnclamped(from, to, curve.Evaluate(t));
                yield return null;
            }

            target.sizeDelta = to;
            onComplete?.Invoke();
        }

        private static AnimationCurve EaseOut()
        {
            return new AnimationCurve(
                new Keyframe(0f, 0f, 0f, 2.2f),
                new Keyframe(1f, 1f, 0f, 0f));
        }

        private static AnimationCurve EaseOutBack()
        {
            return new AnimationCurve(
                new Keyframe(0f, 0f, 0f, 4f),
                new Keyframe(0.7f, 1.08f, 0f, 0f),
                new Keyframe(1f, 1f, -1.2f, 0f));
        }
    }
}
