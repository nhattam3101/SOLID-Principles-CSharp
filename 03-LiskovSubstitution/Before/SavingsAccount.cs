namespace _03_LiskovSubstitution.Before;

public sealed class SavingsAccount : BankAccount
{
    private readonly decimal _minimumBalance;

    public SavingsAccount(decimal openingBalance, decimal minimumBalance) : base(openingBalance)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(minimumBalance);
        ArgumentOutOfRangeException.ThrowIfLessThan(openingBalance, minimumBalance);
        _minimumBalance = minimumBalance;
    }

    public override bool TryWithdraw(decimal amount)
    {
        if (amount > Balance - _minimumBalance)
            return false;

        return base.TryWithdraw(amount);
    }
}
