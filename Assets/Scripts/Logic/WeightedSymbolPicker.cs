using System;
using SlotMachine.Core;
using UnityEngine;

namespace SlotMachine.Logic
{
    /// <summary>Selects symbols in proportion to their configured weights.</summary>
    public class WeightedSymbolPicker
    {
        readonly SymbolDefinition[] symbols;
        readonly int totalWeight;

        public WeightedSymbolPicker(SymbolDefinition[] definitions)
        {
            if (definitions == null || definitions.Length == 0)
                throw new ArgumentException("At least one symbol definition is required.");

            symbols = definitions;
            foreach (SymbolDefinition definition in symbols)
                totalWeight += Mathf.Max(0, definition.weight);

            if (totalWeight <= 0)
                throw new ArgumentException("Symbol weights must total more than zero.");
        }

        public SlotSymbol Pick()
        {
            int roll = UnityEngine.Random.Range(0, totalWeight);
            foreach (SymbolDefinition definition in symbols)
            {
                roll -= Mathf.Max(0, definition.weight);
                if (roll < 0)
                    return definition.symbol;
            }

            return symbols[symbols.Length - 1].symbol;
        }
    }
}
