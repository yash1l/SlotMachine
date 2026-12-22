using UnityEngine;

namespace SlotMachine.Core
{
    [CreateAssetMenu(menuName = "Slot Machine/Game Config")]
    public class GameConfig : ScriptableObject
    {
        public int startingBalance = 1000;
        public int[] betSizes = { 10, 50, 100 };
        public int freeSpinAward = 5;

        public SymbolDefinition[] symbols =
        {
            new SymbolDefinition { symbol = SlotSymbol.Wild, weight = 2, payoutMultiplier = 50, displayName = "WILD" },
            new SymbolDefinition { symbol = SlotSymbol.Seven, weight = 2, payoutMultiplier = 20, displayName = "SEVEN" },
            new SymbolDefinition { symbol = SlotSymbol.Bar, weight = 3, payoutMultiplier = 12, displayName = "BAR" },
            new SymbolDefinition { symbol = SlotSymbol.Bell, weight = 4, payoutMultiplier = 10, displayName = "BELL" },
            new SymbolDefinition { symbol = SlotSymbol.Cherry, weight = 7, payoutMultiplier = 2, displayName = "CHERRY" },
            new SymbolDefinition { symbol = SlotSymbol.Free, weight = 2, payoutMultiplier = 0, displayName = "FREE" }
        };
    }
}
