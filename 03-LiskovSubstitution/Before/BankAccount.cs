namespace _03_LiskovSubstitution.Before;

public class BankAccount
{
    public BankAccount(decimal openingBalance)
    {
        if (openingBalance < 0m)
            throw new ArgumentOutOfRangeException(nameof(openingBalance));

        Balance = openingBalance;
    }

    public decimal Balance { get; private set; }

    public void Deposit(decimal amount)
    {
        if (amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount));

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
