using System.Collections.Generic;
using SlotMachine.Data;

namespace SlotMachine.Payouts
{
    /// <summary>
    /// Strategy interface for evaluating slot spin outcomes and calculating payouts.
    /// </summary>
    public interface IPayoutEvaluator
    {
        SpinResult Evaluate(
            IReadOnlyList<SymbolData> landedSymbols,
            int currentBet,
            bool isFreeSpin,
            SlotMachineConfig config);
    }
}
