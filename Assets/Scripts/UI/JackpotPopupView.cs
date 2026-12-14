using System.Collections;
using TMPro;
using UnityEngine;

namespace SlotMachine.UI
{
    /// <summary>
    /// Displays an animated "Congratulations / Jackpot" celebration banner
    /// with pop-in overshoot, gentle pulse, and smooth fade-out.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class JackpotPopupView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TMP_Text messageText;

        [Header("Animation Settings")]
        [SerializeField] private float popInDuration = 0.35f;
        [SerializeField] private float holdDuration = 2.0f;
        [SerializeField] private float fadeOutDuration = 0.45f;
        [SerializeField] private float overshootScale = 1.25f;

        private CanvasGroup _canvasGroup;
        private Coroutine _playCoroutine;

        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
            HideImmediate();
        }

        /// <summary>
        /// Triggers the animated celebration popup with the given message.
        /// </summary>
        public void Show(string message)
        {
            if (messageText != null)
            {
                messageText.text = message;
            }

            gameObject.SetActive(true);

            if (_playCoroutine != null)
            {
                StopCoroutine(_playCoroutine);
            }
            _playCoroutine = StartCoroutine(AnimatePopupRoutine());
        }

        /// <summary>
        /// Immediately hides the popup (e.g., when a new spin begins).
        /// </summary>
        public void HideImmediate()
        {
            if (_playCoroutine != null)
            {
                StopCoroutine(_playCoroutine);
                _playCoroutine = null;
            }

            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = 0f;
            }
            transform.localScale = Vector3.zero;
            gameObject.SetActive(false);
        }

        private IEnumerator AnimatePopupRoutine()
        {
            // Phase 1: Pop-in with scale overshoot and fade-in.
            float elapsed = 0f;
            while (elapsed < popInDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / popInDuration);

                // Smooth overshoot curve: rises above 1.0 then settles to 1.0.
                float scale = t < 0.7f
                    ? Mathf.Lerp(0f, overshootScale, Mathf.SmoothStep(0f, 1f, t / 0.7f))
                    : Mathf.Lerp(overshootScale, 1f, (t - 0.7f) / 0.3f);

                transform.localScale = Vector3.one * scale;
                _canvasGroup.alpha = Mathf.Clamp01(t * 2f);
                yield return null;
            }

            transform.localScale = Vector3.one;
            _canvasGroup.alpha = 1f;

            // Phase 2: Hold with subtle breathing pulse.
            elapsed = 0f;
            while (elapsed < holdDuration)
            {
                elapsed += Time.deltaTime;
                float pulse = 1f + Mathf.Sin(elapsed * 6f) * 0.05f;
                transform.localScale = Vector3.one * pulse;
                yield return null;
            }

            // Phase 3: Smooth fade-out.
            elapsed = 0f;
            while (elapsed < fadeOutDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / fadeOutDuration);
                _canvasGroup.alpha = 1f - t;
                yield return null;
            }

            HideImmediate();
        }
    }
}
