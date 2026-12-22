using System;
using UnityEngine;

namespace SlotMachine.Core
{
    [Serializable]
    public class SymbolDefinition
    {
        public SlotSymbol symbol;
        [Min(1)] public int weight = 1;
        [Min(0)] public int payoutMultiplier;
        public string displayName;
    }
}
