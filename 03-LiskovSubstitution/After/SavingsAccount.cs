namespace _03_LiskovSubstitution.After;

public sealed class SavingsAccount : BankAccount
{
    private readonly decimal _minimumBalance;

    public SavingsAccount(decimal openingBalance, decimal minimumBalance) : base(openingBalance)
    {
        if (minimumBalance < 0m)
            throw new ArgumentOutOfRangeException(nameof(minimumBalance));
        if (openingBalance < minimumBalance)
            throw new ArgumentOutOfRangeException(nameof(openingBalance));

        _minimumBalance = minimumBalance;
    }

    public override decimal AvailableToWithdraw
    {
        get { return Balance - _minimumBalance; }
    }
}
