using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SlotMachine.Core;
using SlotMachine.Payouts;

namespace SlotMachine.UI
{
    /// <summary>
    /// Drives ambient cabinet glow, center payline highlight, and marquee bulb chase lighting
    /// in response to SlotMachineController spin and win events.
    /// </summary>
    public class CasinoLightingController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SlotMachineController machineController;
        [SerializeField] private Image ambientBackGlow;
        [SerializeField] private Image paylineGlow;
        [SerializeField] private List<Image> marqueeBulbs = new List<Image>();
        [SerializeField] private List<Image> backgroundLights = new List<Image>();

        [Header("Colors")]
        [SerializeField] private Color idleGlowColor = new Color(0.45f, 0.2f, 0.95f, 0.45f);
        [SerializeField] private Color spinGlowColor = new Color(0.15f, 0.75f, 1f, 0.65f);
        [SerializeField] private Color winGlowColor = new Color(1f, 0.78f, 0.15f, 0.9f);
        [SerializeField] private Color bulbOffColor = new Color(0.45f, 0.35f, 0.2f, 0.45f);
        [SerializeField] private Color bulbOnColor = new Color(1f, 0.9f, 0.35f, 1f);

        private enum LightMode { Idle, Spinning, Suspense, Win }
        private LightMode _mode = LightMode.Idle;
        private float _winTimer;

        private void OnEnable()
        {
            if (machineController == null) return;
            machineController.OnSpinStarted += HandleSpinStarted;
            machineController.OnSuspenseTriggered += HandleSuspenseTriggered;
            machineController.OnSpinCompleted += HandleSpinCompleted;
        }

        private void OnDisable()
        {
            if (machineController == null) return;
            machineController.OnSpinStarted -= HandleSpinStarted;
            machineController.OnSuspenseTriggered -= HandleSuspenseTriggered;
            machineController.OnSpinCompleted -= HandleSpinCompleted;
        }

        private void HandleSpinStarted()
        {
            _mode = LightMode.Spinning;
        }

        private void HandleSuspenseTriggered()
        {
            _mode = LightMode.Suspense;
        }

        private void HandleSpinCompleted(SpinResult result)
        {
            if (result != null && result.IsWin)
            {
                _mode = LightMode.Win;
                _winTimer = result.IsJackpot ? 3.0f : 1.8f;
            }
            else
            {
                _mode = LightMode.Idle;
            }
        }

        private void Update()
        {
            float t = Time.time;

            if (_mode == LightMode.Win)
            {
                _winTimer -= Time.deltaTime;
                if (_winTimer <= 0f)
                {
                    _mode = LightMode.Idle;
                }
            }

            UpdateAmbientGlow(t);
            UpdatePaylineGlow(t);
            UpdateMarqueeBulbs(t);
            UpdateBackgroundLights(t);
        }

        private void UpdateAmbientGlow(float t)
        {
            if (ambientBackGlow == null) return;

            Color target = _mode switch
            {
                LightMode.Spinning => spinGlowColor,
                LightMode.Suspense => winGlowColor,
                LightMode.Win => winGlowColor,
                _ => idleGlowColor
            };

            float pulse = (_mode == LightMode.Win || _mode == LightMode.Suspense)
                ? 0.85f + Mathf.Sin(t * 10f) * 0.15f
                : 0.85f + Mathf.Sin(t * 2.2f) * 0.15f;

            target.a *= pulse;
            ambientBackGlow.color = Color.Lerp(ambientBackGlow.color, target, Time.deltaTime * 8f);
        }

        private void UpdatePaylineGlow(float t)
        {
            if (paylineGlow == null) return;

            float targetAlpha = _mode switch
            {
                LightMode.Win => 0.55f + Mathf.Sin(t * 14f) * 0.35f,
                LightMode.Suspense => 0.4f + Mathf.Sin(t * 16f) * 0.25f,
                LightMode.Spinning => 0.18f,
                _ => 0.08f
            };

            Color c = _mode == LightMode.Win ? winGlowColor : Color.white;
            c.a = targetAlpha;
            paylineGlow.color = Color.Lerp(paylineGlow.color, c, Time.deltaTime * 10f);
        }

        private void UpdateMarqueeBulbs(float t)
        {
            if (marqueeBulbs == null || marqueeBulbs.Count == 0) return;

            int count = marqueeBulbs.Count;
            for (int i = 0; i < count; i++)
            {
                if (marqueeBulbs[i] == null) continue;

                bool lit = _mode switch
                {
                    LightMode.Spinning => ((int)(t * 12f) + i) % 3 == 0,
                    LightMode.Suspense => ((int)(t * 22f) + i) % 2 == 0,
                    LightMode.Win => ((int)(t * 10f) + i) % 2 == 0,
                    _ => ((int)(t * 2f) + i) % 4 == 0
                };

                marqueeBulbs[i].color = Color.Lerp(
                    marqueeBulbs[i].color,
                    lit ? bulbOnColor : bulbOffColor,
                    Time.deltaTime * 15f);
            }
        }

        private void UpdateBackgroundLights(float t)
        {
            if (backgroundLights == null || backgroundLights.Count == 0) return;

            for (int i = 0; i < backgroundLights.Count; i++)
            {
                Image img = backgroundLights[i];
                if (img == null) continue;

                float speed = _mode == LightMode.Win ? 5.5f : (_mode == LightMode.Spinning ? 3.2f : 1.4f);
                float phase = i * 1.17f;
                float alphaWave = 0.25f + 0.45f * ((Mathf.Sin(t * speed + phase) + 1f) * 0.5f);
                if (_mode == LightMode.Win) alphaWave = Mathf.Min(0.9f, alphaWave * 1.35f);

                Color c = img.color;
                c.a = Mathf.Lerp(c.a, alphaWave, Time.deltaTime * 6f);
                img.color = c;
            }
        }
    }
}
