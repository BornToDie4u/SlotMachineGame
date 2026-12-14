using System.Collections.Generic;
using UnityEngine;

namespace SlotMachine.Data
{
    /// <summary>
    /// Central configuration asset for the slot machine's economy, reels, and bonus rules.
    /// Create via Assets -> Create -> Slot Machine -> Machine Config.
    /// </summary>
    [CreateAssetMenu(fileName = "SlotMachineConfig", menuName = "Slot Machine/Machine Config", order = 0)]
    public class SlotMachineConfig : ScriptableObject
    {
        [Header("Symbols")]
        [SerializeField] private List<SymbolData> symbols = new List<SymbolData>();

        [Header("Economy & Betting")]
        [Min(1)]
        [SerializeField] private int startingCredits = 1000;
        [SerializeField] private int[] betAmounts = new int[] { 10, 25, 50, 100 };

        [Header("Reel Timing & Feel")]
        [Min(0.5f)]
        [SerializeField] private float baseSpinDuration = 1.2f;
        [Min(0.1f)]
        [SerializeField] private float staggerStopDelay = 0.35f;
        [Min(100f)]
        [SerializeField] private float spinSpeed = 1600f;

        [Header("Bonus Feature (Scatter Free Spins)")]
        [Min(1)]
        [SerializeField] private int scatterCountForFreeSpins = 2;
        [Min(1)]
        [SerializeField] private int freeSpinsAwarded = 5;
        [Min(1)]
        [SerializeField] private int freeSpinWinMultiplier = 2;

        public IReadOnlyList<SymbolData> Symbols => symbols;
        public int StartingCredits => startingCredits;
        public int[] BetAmounts => betAmounts;
        public float BaseSpinDuration => baseSpinDuration;
        public float StaggerStopDelay => staggerStopDelay;
        public float SpinSpeed => spinSpeed;
        public int ScatterCountForFreeSpins => scatterCountForFreeSpins;
        public int FreeSpinsAwarded => freeSpinsAwarded;
        public int FreeSpinWinMultiplier => freeSpinWinMultiplier;
    }
}
