using System;
using UnityEngine;
using SlotMachine.Core;
namespace SlotMachine.Logic {
public class WeightedSymbolPicker {
 readonly SymbolDefinition[] symbols; readonly int total;
 public WeightedSymbolPicker(SymbolDefinition[] definitions){symbols=definitions; int sum=0; foreach(var s in symbols) sum+=Mathf.Max(0,s.weight); total=sum; if(total<=0) throw new ArgumentException("Symbol weights must total more than zero.");}
 public SlotSymbol Pick(){int roll=UnityEngine.Random.Range(0,total); foreach(var s in symbols){roll-=Mathf.Max(0,s.weight); if(roll<0)return s.symbol;} return symbols[symbols.Length-1].symbol;}
}
}
