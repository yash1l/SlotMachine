namespace SlotMachine.Logic
{
    /// <summary>Stores awarded free turns and consumes one when a free spin starts.</summary>
    public class FreeSpinCounter
    {
        public int Remaining { get; private set; }
        public bool HasSpins => Remaining > 0;

        public void Award(int spins)
        {
            if (spins > 0)
                Remaining += spins;
        }

        public bool Use()
        {
            if (Remaining <= 0)
                return false;

            Remaining--;
            return true;
        }
    }
}
