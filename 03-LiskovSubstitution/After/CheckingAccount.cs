namespace _03_LiskovSubstitution.After;

public sealed class CheckingAccount(decimal openingBalance) : BankAccount(openingBalance)
{
    public override decimal AvailableToWithdraw => Balance;
}
