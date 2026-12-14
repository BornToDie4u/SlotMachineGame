using System;
using System.Collections.Generic;
using SlotMachine.Data;

namespace SlotMachine.RNG
{
    /// <summary>
    /// Fair weighted Random Number Generator backed by System.Random.
    /// Uses cumulative weight sampling so higher-weight symbols appear more frequently
    /// while preserving unpredictable per-spin outcomes.
    /// </summary>
    public class WeightedRNGProvider : IRNGProvider
    {
        private readonly System.Random _random;

        public WeightedRNGProvider()
        {
            // Combine Guid hash and tick count to avoid identical seeds on rapid instantiation.
            int seed = Guid.NewGuid().GetHashCode() ^ Environment.TickCount;
            _random = new System.Random(seed);
        }

        public WeightedRNGProvider(int deterministicSeed)
        {
            _random = new System.Random(deterministicSeed);
        }

        public int NextInt(int minInclusive, int maxExclusive)
        {
            return _random.Next(minInclusive, maxExclusive);
        }

        public SymbolData SelectWeightedSymbol(IReadOnlyList<SymbolData> symbols)
        {
            if (symbols == null || symbols.Count == 0)
            {
                throw new ArgumentException("Symbol list cannot be null or empty.", nameof(symbols));
            }

            int totalWeight = 0;
            for (int i = 0; i < symbols.Count; i++)
            {
                if (symbols[i] != null)
                {
                    totalWeight += Math.Max(1, symbols[i].Weight);
                }
            }

            if (totalWeight <= 0)
            {
                return symbols[0];
            }

            int roll = _random.Next(0, totalWeight);
            int cumulative = 0;

            for (int i = 0; i < symbols.Count; i++)
            {
                SymbolData candidate = symbols[i];
                if (candidate == null) continue;

                cumulative += Math.Max(1, candidate.Weight);
                if (roll < cumulative)
                {
                    return candidate;
                }
            }

            return symbols[symbols.Count - 1];
        }
    }
}
