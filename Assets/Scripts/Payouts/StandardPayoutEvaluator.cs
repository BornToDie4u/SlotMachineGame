using System.Collections.Generic;
using SlotMachine.Data;

namespace SlotMachine.Payouts
{
    /// <summary>
    /// Evaluates classic all-match payline wins with support for Wild substitution
    /// and Scatter-triggered Free Spins bonuses.
    /// </summary>
    public class StandardPayoutEvaluator : IPayoutEvaluator
    {
        public SpinResult Evaluate(
            IReadOnlyList<SymbolData> landedSymbols,
            int currentBet,
            bool isFreeSpin,
            SlotMachineConfig config)
        {
            if (landedSymbols == null || landedSymbols.Count == 0 || config == null)
            {
                return new SpinResult(false, null, 0, 0, new int[0], "Invalid spin state.");
            }

            // 1. Count BonusScatter symbols across all reels for Free Spins trigger.
            int scatterCount = 0;
            for (int i = 0; i < landedSymbols.Count; i++)
            {
                if (landedSymbols[i] != null && landedSymbols[i].Category == SymbolCategory.BonusScatter)
                {
                    scatterCount++;
                }
            }

            int bonusFreeSpins = scatterCount >= config.ScatterCountForFreeSpins
                ? config.FreeSpinsAwarded
                : 0;

            // 2. Determine if all reels match (Wild substitutes for any Standard symbol).
            SymbolData baseSymbol = null;
            bool allMatch = true;

            for (int i = 0; i < landedSymbols.Count; i++)
            {
                SymbolData symbol = landedSymbols[i];
                if (symbol == null)
                {
                    allMatch = false;
                    break;
                }

                if (symbol.Category == SymbolCategory.Wild)
                {
                    continue;
                }

                if (baseSymbol == null)
                {
                    baseSymbol = symbol;
                }
                else if (symbol.SymbolId != baseSymbol.SymbolId)
                {
                    allMatch = false;
                    break;
                }
            }

            // Edge case: every reel landed on Wild -> use the first Wild symbol's multiplier.
            if (allMatch && baseSymbol == null)
            {
                baseSymbol = landedSymbols[0];
            }

            int payout = 0;
            List<int> winningIndices = new List<int>();

            if (allMatch && baseSymbol != null)
            {
                int freeSpinMultiplier = isFreeSpin ? config.FreeSpinWinMultiplier : 1;
                payout = currentBet * baseSymbol.PayoutMultiplier * freeSpinMultiplier;

                for (int i = 0; i < landedSymbols.Count; i++)
                {
                    winningIndices.Add(i);
                }
            }

            bool isWin = payout > 0 || bonusFreeSpins > 0;
            bool isJackpot = allMatch && baseSymbol != null && (baseSymbol.PayoutMultiplier >= 10 || (payout > 0 && bonusFreeSpins > 0));
            string message = BuildSummaryMessage(payout, baseSymbol, bonusFreeSpins, isFreeSpin);

            return new SpinResult(isWin, baseSymbol, payout, bonusFreeSpins, winningIndices, message, isJackpot);
        }

        private static string BuildSummaryMessage(int payout, SymbolData matchedSymbol, int bonusFreeSpins, bool isFreeSpin)
        {
            if (payout > 0 && bonusFreeSpins > 0)
            {
                return $"★ JACKPOT + BONUS! {matchedSymbol.DisplayName.ToUpper()} • +{payout} CREDITS & +{bonusFreeSpins} FREE SPINS ★";
            }
            if (payout > 0)
            {
                string prefix = isFreeSpin ? "FREE SPIN WIN!" : "BIG WIN!";
                return $"★ {prefix} {matchedSymbol.DisplayName.ToUpper()} x3 • +{payout} CREDITS ★";
            }
            if (bonusFreeSpins > 0)
            {
                return $"★ BONUS TRIGGERED! +{bonusFreeSpins} FREE SPINS ★";
            }

            return "No match — spin again!";
        }
    }
}
