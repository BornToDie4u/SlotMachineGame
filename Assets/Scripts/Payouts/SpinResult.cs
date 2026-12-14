using System.Collections.Generic;
using SlotMachine.Data;

namespace SlotMachine.Payouts
{
    /// <summary>
    /// Immutable outcome summary produced after evaluating all stopped reels.
    /// </summary>
    public sealed class SpinResult
    {
        public bool IsWin { get; }
        public SymbolData MatchedSymbol { get; }
        public int PayoutAmount { get; }
        public int BonusFreeSpinsAwarded { get; }
        public IReadOnlyList<int> WinningReelIndices { get; }
        public string SummaryMessage { get; }

        public SpinResult(
            bool isWin,
            SymbolData matchedSymbol,
            int payoutAmount,
            int bonusFreeSpinsAwarded,
            IReadOnlyList<int> winningReelIndices,
            string summaryMessage)
        {
            IsWin = isWin;
            MatchedSymbol = matchedSymbol;
            PayoutAmount = payoutAmount;
            BonusFreeSpinsAwarded = bonusFreeSpinsAwarded;
            WinningReelIndices = winningReelIndices;
            SummaryMessage = summaryMessage;
        }
    }
}
