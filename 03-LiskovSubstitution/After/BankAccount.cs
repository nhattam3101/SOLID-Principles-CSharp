namespace _03_LiskovSubstitution.After;

public abstract class BankAccount
{
    protected BankAccount(decimal openingBalance)
    {
        if (openingBalance < 0m)
            throw new ArgumentOutOfRangeException(nameof(openingBalance));

        Balance = openingBalance;
    }

    public decimal Balance { get; private set; }

    // Từ 0 đến Balance. Đây là giới hạn rút tiền của kiểu cơ sở.
    public abstract decimal AvailableToWithdraw { get; }

    public void Deposit(decimal amount)
    {
        if (amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount));

        Balance += amount;
    }

    // Thành công khi số tiền dương và không vượt AvailableToWithdraw.
    public bool TryWithdraw(decimal amount)
    {
        if (amount <= 0m || amount > AvailableToWithdraw)
            return false;

        Balance -= amount;
        return true;
    }
}
