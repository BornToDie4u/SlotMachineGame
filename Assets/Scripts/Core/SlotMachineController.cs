using System;
using System.Collections.Generic;
using UnityEngine;
using SlotMachine.Data;
using SlotMachine.Payouts;
using SlotMachine.Reels;
using SlotMachine.RNG;

namespace SlotMachine.Core
{
    public enum MachineState
    {
        Idle,
        Spinning,
        Evaluating
    }

    /// <summary>
    /// Coordinates the slot machine's lifecycle, credits, bets, RNG outcome selection,
    /// staggered reel stops, and payout evaluation.
    /// </summary>
    public class SlotMachineController : MonoBehaviour
    {
        [Header("Configuration & Reels")]
        [SerializeField] private SlotMachineConfig config;
        [SerializeField] private List<Reel> reels = new List<Reel>();

        public MachineState CurrentState { get; private set; } = MachineState.Idle;
        public int Credits { get; private set; }
        public int CurrentBet => (config != null && config.BetAmounts.Length > 0) ? config.BetAmounts[_betIndex] : 10;
        public int RemainingFreeSpins { get; private set; }
        public bool IsAutoSpinEnabled { get; private set; }

        // Events for decoupled UI and Audio listeners.
        public event Action<int> OnCreditsChanged;
        public event Action<int> OnBetChanged;
        public event Action<int> OnFreeSpinsChanged;
        public event Action OnSpinStarted;
        public event Action OnReelStopped;
        public event Action OnSuspenseTriggered;
        public event Action<SpinResult> OnSpinCompleted;
        public event Action<MachineState> OnStateChanged;

        private IRNGProvider _rng;
        private IPayoutEvaluator _payoutEvaluator;
        private int _betIndex;
        private int _stoppedReelsCount;
        private bool _currentSpinIsFree;
        private bool _isSuspenseSpin;

        private void Awake()
        {
            InitializeDependencies(new WeightedRNGProvider(), new StandardPayoutEvaluator());
        }

        private void Start()
        {
            if (config == null)
            {
                Debug.LogError("[SlotMachineController] SlotMachineConfig is not assigned!");
                return;
            }

            Credits = config.StartingCredits;
            _betIndex = 0;

            for (int i = 0; i < reels.Count; i++)
            {
                if (reels[i] != null)
                {
                    reels[i].Initialize(config.Symbols, _rng);
                }
            }

            OnCreditsChanged?.Invoke(Credits);
            OnBetChanged?.Invoke(CurrentBet);
            OnFreeSpinsChanged?.Invoke(RemainingFreeSpins);
            SetState(MachineState.Idle);
        }

        /// <summary>
        /// Allows injecting custom RNG or payout strategies (useful for unit tests or bonus modes).
        /// </summary>
        public void InitializeDependencies(IRNGProvider rngProvider, IPayoutEvaluator payoutEvaluator)
        {
            _rng = rngProvider ?? throw new ArgumentNullException(nameof(rngProvider));
            _payoutEvaluator = payoutEvaluator ?? throw new ArgumentNullException(nameof(payoutEvaluator));
        }

        public bool CanSpin()
        {
            if (CurrentState != MachineState.Idle || config == null || reels.Count == 0)
            {
                return false;
            }

            return RemainingFreeSpins > 0 || Credits >= CurrentBet;
        }

        /// <summary>
        /// Triggers a new spin if the machine is idle and the player has sufficient credits or free spins.
        /// </summary>
        public void Spin()
        {
            if (!CanSpin()) return;

            SetState(MachineState.Spinning);

            _currentSpinIsFree = RemainingFreeSpins > 0;
            if (_currentSpinIsFree)
            {
                RemainingFreeSpins--;
                OnFreeSpinsChanged?.Invoke(RemainingFreeSpins);
            }
            else
            {
                Credits -= CurrentBet;
                OnCreditsChanged?.Invoke(Credits);
            }

            _stoppedReelsCount = 0;
            OnSpinStarted?.Invoke();

            // Pre-determine each reel's target symbol via RNG.
            var targets = new List<SymbolData>(reels.Count);
            for (int i = 0; i < reels.Count; i++)
            {
                targets.Add(_rng.SelectWeightedSymbol(config.Symbols));
            }

            // Trigger Near-Miss Suspense if the first two reels match (or include Wild).
            _isSuspenseSpin = reels.Count >= 3 && ArePairCompatible(targets[0], targets[1]);

            for (int i = 0; i < reels.Count; i++)
            {
                float duration = config.BaseSpinDuration + (i * config.StaggerStopDelay);
                if (_isSuspenseSpin && i == reels.Count - 1)
                {
                    duration += 1.15f;
                }
                reels[i].SpinToSymbol(targets[i], duration, config.SpinSpeed, HandleReelStopped);
            }
        }

        private static bool ArePairCompatible(SymbolData a, SymbolData b)
        {
            if (a == null || b == null) return false;
            if (a.Category == SymbolCategory.Wild || b.Category == SymbolCategory.Wild) return true;
            return a.SymbolId == b.SymbolId;
        }

        public void IncreaseBet()
        {
            if (CurrentState != MachineState.Idle || config == null || config.BetAmounts.Length == 0) return;
            _betIndex = (_betIndex + 1) % config.BetAmounts.Length;
            OnBetChanged?.Invoke(CurrentBet);
        }

        public void DecreaseBet()
        {
            if (CurrentState != MachineState.Idle || config == null || config.BetAmounts.Length == 0) return;
            _betIndex = (_betIndex - 1 + config.BetAmounts.Length) % config.BetAmounts.Length;
            OnBetChanged?.Invoke(CurrentBet);
        }

        public void ToggleAutoSpin()
        {
            IsAutoSpinEnabled = !IsAutoSpinEnabled;
            if (IsAutoSpinEnabled && CanSpin())
            {
                Spin();
            }
        }

        public void AddDemoCredits(int amount = 500)
        {
            if (CurrentState != MachineState.Idle || amount <= 0) return;
            Credits += amount;
            OnCreditsChanged?.Invoke(Credits);
        }

        private void HandleReelStopped(Reel reel)
        {
            _stoppedReelsCount++;
            OnReelStopped?.Invoke();

            if (_isSuspenseSpin && _stoppedReelsCount == reels.Count - 1)
            {
                OnSuspenseTriggered?.Invoke();
            }

            if (_stoppedReelsCount >= reels.Count)
            {
                EvaluateSpinOutcome();
            }
        }

        private void EvaluateSpinOutcome()
        {
            SetState(MachineState.Evaluating);

            List<SymbolData> landed = new List<SymbolData>(reels.Count);
            for (int i = 0; i < reels.Count; i++)
            {
                landed.Add(reels[i].LandedSymbol);
            }

            SpinResult result = _payoutEvaluator.Evaluate(landed, CurrentBet, _currentSpinIsFree, config);

            if (result.PayoutAmount > 0)
            {
                Credits += result.PayoutAmount;
                OnCreditsChanged?.Invoke(Credits);
            }

            if (result.BonusFreeSpinsAwarded > 0)
            {
                RemainingFreeSpins += result.BonusFreeSpinsAwarded;
                OnFreeSpinsChanged?.Invoke(RemainingFreeSpins);
            }

            for (int i = 0; i < result.WinningReelIndices.Count; i++)
            {
                int idx = result.WinningReelIndices[i];
                if (idx >= 0 && idx < reels.Count)
                {
                    reels[idx].HighlightCenterSymbol();
                }
            }

            OnSpinCompleted?.Invoke(result);
            SetState(MachineState.Idle);

            if (IsAutoSpinEnabled)
            {
                if (CanSpin())
                {
                    Invoke(nameof(Spin), 0.9f);
                }
                else
                {
                    IsAutoSpinEnabled = false;
                }
            }
        }

        private void SetState(MachineState newState)
        {
            CurrentState = newState;
            OnStateChanged?.Invoke(newState);
        }
    }
}
