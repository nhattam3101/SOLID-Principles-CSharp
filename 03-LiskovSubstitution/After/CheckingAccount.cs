namespace _03_LiskovSubstitution.After;

public sealed class CheckingAccount : BankAccount
{
    public CheckingAccount(decimal openingBalance) : base(openingBalance)
    {
    }

    public override decimal AvailableToWithdraw
    {
        get { return Balance; }
    }
}
