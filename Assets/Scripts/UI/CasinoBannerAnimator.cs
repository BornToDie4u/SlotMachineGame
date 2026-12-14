using System.Collections;
using TMPro;
using UnityEngine;

namespace SlotMachine.UI
{
    /// <summary>
    /// Animates the status banner with casino-style gold gradients, outlines,
    /// pop-in scale punch, and celebratory neon shimmer on wins.
    /// </summary>
    [RequireComponent(typeof(TMP_Text))]
    public class CasinoBannerAnimator : MonoBehaviour
    {
        [Header("Colors")]
        [SerializeField] private Color winTopColor = new Color(1f, 0.95f, 0.45f);
        [SerializeField] private Color winBottomColor = new Color(1f, 0.52f, 0.08f);
        [SerializeField] private Color shimmerTopColor = Color.white;
        [SerializeField] private Color shimmerBottomColor = new Color(1f, 0.85f, 0.2f);
        [SerializeField] private Color spinTopColor = new Color(0.55f, 0.95f, 1f);
        [SerializeField] private Color spinBottomColor = new Color(0.25f, 0.65f, 1f);
        [SerializeField] private Color neutralColor = new Color(0.9f, 0.92f, 1f);

        private TMP_Text _text;
        private Coroutine _animCoroutine;
        private Vector3 _baseScale = Vector3.one;

        private void Awake()
        {
            _text = GetComponent<TMP_Text>();
            _baseScale = transform.localScale;
            ApplyCasinoOutline();
        }

        private void ApplyCasinoOutline()
        {
            if (_text == null) return;
            _text.enableVertexGradient = true;
            _text.outlineWidth = 0.22f;
            _text.outlineColor = new Color32(18, 10, 42, 255);
        }

        public void ShowSpinning(string message)
        {
            StopActiveAnimation();
            if (_text == null) return;

            _text.text = message;
            _text.colorGradient = new VertexGradient(spinTopColor, spinTopColor, spinBottomColor, spinBottomColor);
            transform.localScale = _baseScale;
        }

        public void ShowNeutral(string message)
        {
            StopActiveAnimation();
            if (_text == null) return;

            _text.text = message;
            _text.colorGradient = new VertexGradient(neutralColor);
            transform.localScale = _baseScale;
        }

        public void ShowWin(string message, bool isJackpot)
        {
            StopActiveAnimation();
            if (_text == null) return;

            _text.text = message;
            _animCoroutine = StartCoroutine(WinMarqueeRoutine(isJackpot));
        }

        private void StopActiveAnimation()
        {
            if (_animCoroutine != null)
            {
                StopCoroutine(_animCoroutine);
                _animCoroutine = null;
            }
            transform.localScale = _baseScale;
        }

        private IEnumerator WinMarqueeRoutine(bool isJackpot)
        {
            // Phase 1: Punchy pop-in scale.
            float popDuration = 0.28f;
            float maxScale = isJackpot ? 1.28f : 1.18f;
            float elapsed = 0f;

            while (elapsed < popDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / popDuration);
                float scale = t < 0.6f
                    ? Mathf.Lerp(0.8f, maxScale, Mathf.SmoothStep(0f, 1f, t / 0.6f))
                    : Mathf.Lerp(maxScale, 1.0f, (t - 0.6f) / 0.4f);

                transform.localScale = _baseScale * scale;
                _text.colorGradient = new VertexGradient(winTopColor, winTopColor, winBottomColor, winBottomColor);
                yield return null;
            }

            transform.localScale = _baseScale;

            // Phase 2: Casino marquee shimmer pulse.
            float shimmerDuration = isJackpot ? 2.2f : 1.4f;
            elapsed = 0f;
            while (elapsed < shimmerDuration)
            {
                elapsed += Time.deltaTime;
                float wave = (Mathf.Sin(elapsed * 14f) + 1f) * 0.5f;
                Color top = Color.Lerp(winTopColor, shimmerTopColor, wave);
                Color bottom = Color.Lerp(winBottomColor, shimmerBottomColor, wave);
                _text.colorGradient = new VertexGradient(top, top, bottom, bottom);

                float subtlePulse = 1f + Mathf.Sin(elapsed * 8f) * 0.03f;
                transform.localScale = _baseScale * subtlePulse;
                yield return null;
            }

            _text.colorGradient = new VertexGradient(winTopColor, winTopColor, winBottomColor, winBottomColor);
            transform.localScale = _baseScale;
            _animCoroutine = null;
        }
    }
}
