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
            bool isTwoOfAKind = false;
            List<int> winningIndices = new List<int>();
            int freeSpinMultiplier = isFreeSpin ? config.FreeSpinWinMultiplier : 1;

            if (allMatch && baseSymbol != null)
            {
                payout = currentBet * baseSymbol.PayoutMultiplier * freeSpinMultiplier;

                for (int i = 0; i < landedSymbols.Count; i++)
                {
                    winningIndices.Add(i);
                }
            }
            else if (landedSymbols.Count >= 2 && ArePairMatch(landedSymbols[0], landedSymbols[1], out SymbolData pairSymbol))
            {
                // 2-of-a-Kind mini consolation payout on the first two reels.
                isTwoOfAKind = true;
                baseSymbol = pairSymbol;
                payout = System.Math.Max(1, currentBet / 2) * freeSpinMultiplier;
                winningIndices.Add(0);
                winningIndices.Add(1);
            }

            bool isWin = payout > 0 || bonusFreeSpins > 0;
            bool isJackpot = allMatch && baseSymbol != null && (baseSymbol.PayoutMultiplier >= 10 || (payout > 0 && bonusFreeSpins > 0));
            string message = BuildSummaryMessage(payout, baseSymbol, bonusFreeSpins, isFreeSpin, isTwoOfAKind);

            return new SpinResult(isWin, baseSymbol, payout, bonusFreeSpins, winningIndices, message, isJackpot);
        }

        private static bool ArePairMatch(SymbolData first, SymbolData second, out SymbolData matched)
        {
            matched = null;
            if (first == null || second == null) return false;

            if (first.Category == SymbolCategory.Wild && second.Category == SymbolCategory.Wild)
            {
                matched = first;
                return true;
            }
            if (first.Category == SymbolCategory.Wild)
            {
                matched = second;
                return true;
            }
            if (second.Category == SymbolCategory.Wild || first.SymbolId == second.SymbolId)
            {
                matched = first;
                return true;
            }
            return false;
        }

        private static string BuildSummaryMessage(int payout, SymbolData matchedSymbol, int bonusFreeSpins, bool isFreeSpin, bool isTwoOfAKind)
        {
            if (payout > 0 && bonusFreeSpins > 0)
            {
                return $"★ JACKPOT + BONUS! {matchedSymbol.DisplayName.ToUpper()} • +{payout} CREDITS & +{bonusFreeSpins} FREE SPINS ★";
            }
            if (payout > 0 && isTwoOfAKind)
            {
                return $"★ 2-OF-A-KIND! {matchedSymbol.DisplayName.ToUpper()} x2 • +{payout} CREDITS ★";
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
