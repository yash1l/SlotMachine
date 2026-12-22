using SlotMachine.Core;

namespace SlotMachine.Logic
{
    /// <summary>Checks the center payline and counts bonus symbols.</summary>
    public class WinEvaluator
    {
        public bool IsWinningLine(SlotSymbol[] line)
        {
            if (line == null || line.Length != 3)
                return false;

            SlotSymbol? matchingSymbol = null;
            foreach (SlotSymbol symbol in line)
            {
                if (symbol == SlotSymbol.Free)
                    return false;

                if (symbol == SlotSymbol.Wild)
                    continue;

                if (matchingSymbol.HasValue && matchingSymbol.Value != symbol)
                    return false;

                matchingSymbol = symbol;
            }

            return true;
        }

        public int CountFreeSymbols(SlotSymbol[] line)
        {
            int count = 0;
            if (line == null)
                return count;

            foreach (SlotSymbol symbol in line)
            {
                if (symbol == SlotSymbol.Free)
                    count++;
            }

            return count;
        }
    }
}
