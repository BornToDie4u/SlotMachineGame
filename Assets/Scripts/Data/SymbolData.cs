using UnityEngine;

namespace SlotMachine.Data
{
    /// <summary>
    /// Defines the functional role of a symbol during win evaluation.
    /// </summary>
    public enum SymbolCategory
    {
        Standard,
        Wild,
        BonusScatter
    }

    /// <summary>
    /// ScriptableObject representing a single slot symbol's visual, probability weight, and payout data.
    /// Create via Assets -> Create -> Slot Machine -> Symbol Data.
    /// </summary>
    [CreateAssetMenu(fileName = "NewSymbolData", menuName = "Slot Machine/Symbol Data", order = 1)]
    public class SymbolData : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string symbolId = "symbol_default";
        [SerializeField] private string displayName = "Symbol";
        [SerializeField] private SymbolCategory category = SymbolCategory.Standard;

        [Header("Visuals")]
        [SerializeField] private Sprite sprite;
        [SerializeField] private Color highlightColor = Color.yellow;

        [Header("RNG & Payout")]
        [Tooltip("Relative probability weight used by the RNG when selecting reel outcomes.")]
        [Min(1)]
        [SerializeField] private int weight = 10;

        [Tooltip("Payout multiplier applied to the current bet when all reels match this symbol.")]
        [Min(0)]
        [SerializeField] private int payoutMultiplier = 5;

        public string SymbolId => symbolId;
        public string DisplayName => displayName;
        public SymbolCategory Category => category;
        public Sprite Sprite => sprite;
        public Color HighlightColor => highlightColor;
        public int Weight => weight;
        public int PayoutMultiplier => payoutMultiplier;
    }
}
