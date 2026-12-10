namespace _03_LiskovSubstitution.After;

public sealed class SavingsAccount : BankAccount
{
    private readonly decimal _minimumBalance;

    public SavingsAccount(decimal openingBalance, decimal minimumBalance) : base(openingBalance)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(minimumBalance);
        ArgumentOutOfRangeException.ThrowIfLessThan(openingBalance, minimumBalance);
        _minimumBalance = minimumBalance;
    }

    public override decimal AvailableToWithdraw => Balance - _minimumBalance;
}
