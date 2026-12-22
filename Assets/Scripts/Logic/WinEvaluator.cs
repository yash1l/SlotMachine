using SlotMachine.Core;
namespace SlotMachine.Logic {
public class WinEvaluator {
 public bool IsWinningLine(SlotSymbol[] line){if(line==null||line.Length!=3)return false; SlotSymbol? baseSymbol=null; foreach(var symbol in line){if(symbol==SlotSymbol.Free)return false; if(symbol==SlotSymbol.Wild)continue; if(baseSymbol.HasValue&&baseSymbol.Value!=symbol)return false; baseSymbol=symbol;} return true;}
 public int CountFreeSymbols(SlotSymbol[] line){int count=0;foreach(var symbol in line)if(symbol==SlotSymbol.Free)count++;return count;}
}
}
