namespace _03_LiskovSubstitution;

internal static class Program
{
    private static void Main()
    {
        Before.BankAccount checkingBefore = new Before.BankAccount(250_000m);
        Before.BankAccount savingsBefore = new Before.SavingsAccount(250_000m, 100_000m);

        Verify(TryWithdrawFullBalance(checkingBefore) && checkingBefore.Balance == 0m,
            "Before phải rút được toàn bộ số dư tài khoản thanh toán.");
        Verify(!TryWithdrawFullBalance(savingsBefore) && savingsBefore.Balance == 250_000m,
            "Before phải tái hiện việc subtype từ chối yêu cầu hợp lệ theo kiểu cơ sở.");
        Console.WriteLine("Before — Cùng yêu cầu rút hết số dư, BankAccount chấp nhận và SavingsAccount từ chối.");

        VerifyWithdrawalContract(new After.CheckingAccount(250_000m), 0m);
        VerifyWithdrawalContract(new After.SavingsAccount(250_000m, 100_000m), 100_000m);
        Console.WriteLine("After — Cả hai loại tài khoản đều cho rút hết phần có thể rút và giữ đúng số dư tối thiểu.");
    }

    private static bool TryWithdrawFullBalance(Before.BankAccount account)
    {
        return account.TryWithdraw(account.Balance);
    }

    private static void VerifyWithdrawalContract(After.BankAccount account, decimal expectedRemaining)
    {
        var openingBalance = account.Balance;
        var available = account.AvailableToWithdraw;
        Verify(available == openingBalance - expectedRemaining, "Giới hạn công khai phải đúng.");
        Verify(!account.TryWithdraw(0m) && !account.TryWithdraw(-1m), "Số tiền rút phải dương.");
        Verify(!account.TryWithdraw(available + 1m), "Số tiền vượt giới hạn phải bị từ chối.");
        Verify(account.Balance == openingBalance, "Thao tác thất bại phải giữ nguyên số dư.");
        Verify(account.TryWithdraw(available), "Phải rút được đúng giới hạn đã công bố.");
        Verify(account.Balance == expectedRemaining && account.AvailableToWithdraw == 0m,
            "Sau khi rút hết phần khả dụng, chỉ còn lại số dư tối thiểu.");

        account.Deposit(50_000m);
        Verify(account.AvailableToWithdraw == 50_000m, "Tiền nạp phải tăng phần có thể rút.");
        Verify(account.TryWithdraw(50_000m) && account.Balance == expectedRemaining,
            "Phải rút được khoản vừa nạp.");
    }

    private static void Verify(bool condition, string description)
    {
        if (!condition)
            throw new InvalidOperationException(description);
    }
}
