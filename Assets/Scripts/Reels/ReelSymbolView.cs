using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using SlotMachine.Data;

namespace SlotMachine.Reels
{
    /// <summary>
    /// Visual representation of a single symbol cell on a reel strip.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class ReelSymbolView : MonoBehaviour
    {
        [SerializeField] private Image iconImage;

        public SymbolData CurrentSymbol { get; private set; }
        public RectTransform RectTransform { get; private set; }

        private Coroutine _pulseCoroutine;
        private Vector3 _baseScale = Vector3.one;

        private void Awake()
        {
            RectTransform = GetComponent<RectTransform>();
            _baseScale = RectTransform.localScale;
        }

        /// <summary>
        /// Assigns a SymbolData asset to this cell and updates its sprite.
        /// </summary>
        public void SetSymbol(SymbolData symbol)
        {
            CurrentSymbol = symbol;
            if (iconImage != null && symbol != null)
            {
                iconImage.sprite = symbol.Sprite;
                iconImage.enabled = symbol.Sprite != null;
            }
        }

        /// <summary>
        /// Plays a brief scale-pulse highlight when this symbol participates in a win.
        /// </summary>
        public void PlayWinHighlight(float duration = 0.6f, float maxScale = 1.18f)
        {
            if (_pulseCoroutine != null)
            {
                StopCoroutine(_pulseCoroutine);
            }
            _pulseCoroutine = StartCoroutine(PulseRoutine(duration, maxScale));
        }

        public void ResetVisuals()
        {
            if (_pulseCoroutine != null)
            {
                StopCoroutine(_pulseCoroutine);
                _pulseCoroutine = null;
            }
            if (RectTransform != null)
            {
                RectTransform.localScale = _baseScale;
            }
        }

        private IEnumerator PulseRoutine(float duration, float maxScale)
        {
            float half = duration * 0.5f;
            float elapsed = 0f;

            while (elapsed < half)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / half);
                RectTransform.localScale = Vector3.Lerp(_baseScale, _baseScale * maxScale, Mathf.SmoothStep(0f, 1f, t));
                yield return null;
            }

            elapsed = 0f;
            while (elapsed < half)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / half);
                RectTransform.localScale = Vector3.Lerp(_baseScale * maxScale, _baseScale, Mathf.SmoothStep(0f, 1f, t));
                yield return null;
            }

            RectTransform.localScale = _baseScale;
            _pulseCoroutine = null;
        }
    }
}
