using System.Collections.Generic;
using SlotMachine.Data;

namespace SlotMachine.RNG
{
    /// <summary>
    /// Abstraction for random outcome generation, enabling deterministic testing or swapped RNG strategies.
    /// </summary>
    public interface IRNGProvider
    {
        /// <summary>
        /// Returns a random integer in [minInclusive, maxExclusive).
        /// </summary>
        int NextInt(int minInclusive, int maxExclusive);

        /// <summary>
        /// Selects a symbol from the provided list using each symbol's configured weight.
        /// </summary>
        SymbolData SelectWeightedSymbol(IReadOnlyList<SymbolData> symbols);
    }
}
