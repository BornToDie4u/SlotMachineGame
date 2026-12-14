using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SlotMachine.Data;
using SlotMachine.RNG;

namespace SlotMachine.Reels
{
    /// <summary>
    /// Controls a single vertical slot reel with smooth continuous scrolling,
    /// symbol recycling, and an eased deceleration settle onto the RNG target symbol.
    /// </summary>
    public class Reel : MonoBehaviour
    {
        [Header("Reel Strip Setup")]
        [Tooltip("Symbol cells ordered from top to bottom inside the masked reel viewport.")]
        [SerializeField] private List<ReelSymbolView> symbolCells = new List<ReelSymbolView>();

        [Tooltip("Vertical spacing (in UI units) between adjacent symbol cells.")]
        [SerializeField] private float cellHeight = 160f;

        [Tooltip("Index in symbolCells representing the center payline.")]
        [SerializeField] private int centerCellIndex = 1;

        [Header("Settle Feel")]
        [SerializeField] private float settleDuration = 0.35f;
        [SerializeField] private float overshootDistance = 18f;

        public bool IsSpinning { get; private set; }
        public SymbolData LandedSymbol { get; private set; }

        private IReadOnlyList<SymbolData> _availableSymbols;
        private IRNGProvider _rng;
        private float[] _initialYPositions;
        private Coroutine _spinCoroutine;

        /// <summary>
        /// Initializes the reel with available symbols and an RNG provider for filler symbols during spin.
        /// </summary>
        public void Initialize(IReadOnlyList<SymbolData> availableSymbols, IRNGProvider rng)
        {
            _availableSymbols = availableSymbols;
            _rng = rng;

            CacheInitialPositions();
            PopulateInitialSymbols();
        }

        private void CacheInitialPositions()
        {
            _initialYPositions = new float[symbolCells.Count];
            for (int i = 0; i < symbolCells.Count; i++)
            {
                if (symbolCells[i] != null)
                {
                    _initialYPositions[i] = symbolCells[i].RectTransform.anchoredPosition.y;
                }
            }
        }

        private void PopulateInitialSymbols()
        {
            if (_availableSymbols == null || _availableSymbols.Count == 0) return;

            for (int i = 0; i < symbolCells.Count; i++)
            {
                if (symbolCells[i] == null) continue;
                SymbolData symbol = _rng != null
                    ? _rng.SelectWeightedSymbol(_availableSymbols)
                    : _availableSymbols[i % _availableSymbols.Count];
                symbolCells[i].SetSymbol(symbol);
            }

            if (centerCellIndex >= 0 && centerCellIndex < symbolCells.Count && symbolCells[centerCellIndex] != null)
            {
                LandedSymbol = symbolCells[centerCellIndex].CurrentSymbol;
            }
        }

        /// <summary>
        /// Starts spinning the reel and settles on targetSymbol after spinDuration seconds.
        /// </summary>
        public void SpinToSymbol(SymbolData targetSymbol, float spinDuration, float spinSpeed, Action<Reel> onReelStopped = null)
        {
            if (_spinCoroutine != null)
            {
                StopCoroutine(_spinCoroutine);
            }

            ResetCellVisuals();
            _spinCoroutine = StartCoroutine(SpinRoutine(targetSymbol, spinDuration, spinSpeed, onReelStopped));
        }

        public void HighlightCenterSymbol()
        {
            if (centerCellIndex >= 0 && centerCellIndex < symbolCells.Count && symbolCells[centerCellIndex] != null)
            {
                symbolCells[centerCellIndex].PlayWinHighlight();
            }
        }

        public void ResetCellVisuals()
        {
            for (int i = 0; i < symbolCells.Count; i++)
            {
                if (symbolCells[i] != null)
                {
                    symbolCells[i].ResetVisuals();
                }
            }
        }

        private IEnumerator SpinRoutine(SymbolData targetSymbol, float spinDuration, float spinSpeed, Action<Reel> onReelStopped)
        {
            IsSpinning = true;

            if (symbolCells.Count == 0 || _initialYPositions == null || _initialYPositions.Length != symbolCells.Count)
            {
                CacheInitialPositions();
            }

            float totalStripHeight = cellHeight * symbolCells.Count;
            float bottomThreshold = _initialYPositions[symbolCells.Count - 1] - cellHeight * 0.5f;

            // Phase 1: High-speed continuous spin with seamless cell wrapping.
            float elapsed = 0f;
            while (elapsed < spinDuration)
            {
                float delta = spinSpeed * Time.deltaTime;
                elapsed += Time.deltaTime;

                for (int i = 0; i < symbolCells.Count; i++)
                {
                    RectTransform rt = symbolCells[i].RectTransform;
                    Vector2 pos = rt.anchoredPosition;
                    pos.y -= delta;

                    if (pos.y < bottomThreshold)
                    {
                        pos.y += totalStripHeight;
                        if (_availableSymbols != null && _availableSymbols.Count > 0 && _rng != null)
                        {
                            symbolCells[i].SetSymbol(_rng.SelectWeightedSymbol(_availableSymbols));
                        }
                    }

                    rt.anchoredPosition = pos;
                }

                yield return null;
            }

            // Phase 2: Snap cells to overshoot offset with targetSymbol placed in the center payline cell,
            // then smoothly ease back to exact aligned positions for a crisp mechanical stop feel.
            for (int i = 0; i < symbolCells.Count; i++)
            {
                if (i == centerCellIndex)
                {
                    symbolCells[i].SetSymbol(targetSymbol);
                }
                else if (_availableSymbols != null && _availableSymbols.Count > 0 && _rng != null)
                {
                    symbolCells[i].SetSymbol(_rng.SelectWeightedSymbol(_availableSymbols));
                }

                Vector2 pos = symbolCells[i].RectTransform.anchoredPosition;
                pos.y = _initialYPositions[i] - overshootDistance;
                symbolCells[i].RectTransform.anchoredPosition = pos;
            }

            float settleElapsed = 0f;
            while (settleElapsed < settleDuration)
            {
                settleElapsed += Time.deltaTime;
                float t = Mathf.Clamp01(settleElapsed / settleDuration);
                // Cubic ease-out for natural rebound from overshoot to exact alignment.
                float eased = 1f - Mathf.Pow(1f - t, 3f);

                for (int i = 0; i < symbolCells.Count; i++)
                {
                    Vector2 pos = symbolCells[i].RectTransform.anchoredPosition;
                    pos.y = Mathf.Lerp(_initialYPositions[i] - overshootDistance, _initialYPositions[i], eased);
                    symbolCells[i].RectTransform.anchoredPosition = pos;
                }

                yield return null;
            }

            // Guarantee exact pixel alignment at rest.
            for (int i = 0; i < symbolCells.Count; i++)
            {
                Vector2 pos = symbolCells[i].RectTransform.anchoredPosition;
                pos.y = _initialYPositions[i];
                symbolCells[i].RectTransform.anchoredPosition = pos;
            }

            LandedSymbol = targetSymbol;
            IsSpinning = false;
            _spinCoroutine = null;
            onReelStopped?.Invoke(this);
        }
    }
}
