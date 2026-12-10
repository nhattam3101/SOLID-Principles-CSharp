namespace _04_InterfaceSegregation;

internal static class Program
{
    private static void Main()
    {
        User[] users = [new(1, "An", true), new(2, "Bình", true)];

        var beforeStore = new UserStore(users);
        Before.IUserManagement beforeDirectory = new Before.UserDirectory(beforeStore);
        Before.IUserManagement beforeAdmin = new Before.UserAdministration(beforeStore);
        var beforeProfile = new Before.UserProfile(beforeDirectory);
        VerifyUserManagement("Before", beforeProfile.GetDisplayName, beforeDirectory.FindById, beforeAdmin.TryDisable);

        var afterStore = new UserStore(users);
        After.IUserLookup afterDirectory = new After.UserDirectory(afterStore);
        After.IUserAdministration afterAdmin = new After.UserAdministration(afterStore);
        var afterProfile = new After.UserProfile(afterDirectory);
        VerifyUserManagement("After", afterProfile.GetDisplayName, afterDirectory.FindById, afterAdmin.TryDisable);
    }

    private static void VerifyUserManagement(
        string version,
        Func<int, string> getDisplayName,
        Func<int, User?> findById,
        Func<int, bool> tryDisable)
    {
        Verify(getDisplayName(1) == "An", "Hồ sơ phải hiển thị đúng tên.");
        Verify(getDisplayName(99) == "Không tìm thấy người dùng", "Phải xử lý người dùng chưa tồn tại.");
        Verify(findById(1) is { IsActive: true }, "Người dùng ban đầu ở trạng thái hoạt động.");
        Verify(!tryDisable(99), "Phải báo thất bại khi vô hiệu hóa mã chưa tồn tại.");
        Verify(tryDisable(1), "Quản trị viên phải vô hiệu hóa được người dùng.");
        Verify(tryDisable(1), "Vô hiệu hóa lại người dùng đã bị vô hiệu hóa vẫn thành công.");
        Verify(findById(1) is { IsActive: false }, "Danh bạ phải thấy trạng thái mới.");
        Verify(findById(2) is { IsActive: true }, "Tài khoản khác giữ nguyên trạng thái.");
        Verify(getDisplayName(1) == "An", "Hồ sơ vẫn tra cứu được tài khoản đã vô hiệu hóa.");

        Console.WriteLine($"{version} — Đã tra cứu hồ sơ và vô hiệu hóa người dùng qua luồng quản trị.");
    }

    private static void Verify(bool condition, string description)
    {
        if (!condition)
            throw new InvalidOperationException(description);
    }
}
