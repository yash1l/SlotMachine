using SlotMachine.Core;

namespace SlotMachine.Logic
{
    /// <summary>Converts a winning payline into credits using the configured multiplier.</summary>
    public class PayoutCalculator
    {
        readonly GameConfig config;
        readonly WinEvaluator winEvaluator = new WinEvaluator();

        public PayoutCalculator(GameConfig gameConfig)
        {
            config = gameConfig;
        }

        public int Calculate(SlotSymbol[] line, int bet)
        {
            if (!winEvaluator.IsWinningLine(line))
                return 0;

            SlotSymbol payingSymbol = SlotSymbol.Wild;
            foreach (SlotSymbol symbol in line)
            {
                if (symbol != SlotSymbol.Wild)
                {
                    payingSymbol = symbol;
                    break;
                }
            }

            foreach (SymbolDefinition definition in config.symbols)
            {
                if (definition.symbol == payingSymbol)
                    return bet * definition.payoutMultiplier;
            }

            return 0;
        }
    }
}
