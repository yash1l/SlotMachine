using SlotMachine.Core;
namespace SlotMachine.Logic {
public class PayoutCalculator {
 readonly GameConfig config; public PayoutCalculator(GameConfig value){config=value;}
 public int Calculate(SlotSymbol[] line,int bet){var evaluator=new WinEvaluator();if(!evaluator.IsWinningLine(line))return 0; SlotSymbol paySymbol=SlotSymbol.Wild;foreach(var s in line)if(s!=SlotSymbol.Wild){paySymbol=s;break;} foreach(var def in config.symbols)if(def.symbol==paySymbol)return bet*def.payoutMultiplier; return 0;}
}
}

