namespace _03_LiskovSubstitution.Before;

public class BankAccount
{
    public BankAccount(decimal openingBalance)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(openingBalance);
        Balance = openingBalance;
    }

    public decimal Balance { get; private set; }

    public void Deposit(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        Balance += amount;
    }

    // Hợp đồng của kiểu cơ sở: rút được mọi số tiền dương không vượt quá Balance.
    public virtual bool TryWithdraw(decimal amount)
    {
        if (amount <= 0m || amount > Balance)
            return false;

        Balance -= amount;
        return true;
    }
}
