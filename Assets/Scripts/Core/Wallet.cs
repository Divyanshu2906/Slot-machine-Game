using System;

public class Wallet
{
    public int Balance { get; private set; }

    public event Action<int> BalanceChanged;

    public Wallet(int startingBalance)
    {
        Balance = startingBalance;
    }

    public bool TrySpend(int amount)
    {
        if (amount <= 0 || amount > Balance) return false;
        Balance -= amount;
        BalanceChanged?.Invoke(Balance);
        return true;
    }

    public void Add(int amount)
    {
        if (amount <= 0) return;
        Balance += amount;
        BalanceChanged?.Invoke(Balance);
    }

    public void Reset(int startingBalance)
    {
        Balance = startingBalance;
        BalanceChanged?.Invoke(Balance);
    }
}