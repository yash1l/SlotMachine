namespace SlotMachine.Logic {
public class Wallet { public int Balance{get;private set;} public Wallet(int startingBalance){Balance=startingBalance;} public bool TrySpend(int amount){if(amount<0||Balance<amount)return false;Balance-=amount;return true;}public void Add(int amount){if(amount>0)Balance+=amount;} }
}
