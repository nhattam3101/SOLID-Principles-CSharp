namespace _04_InterfaceSegregation;

internal static class Program
{
    private static void Main()
    {
        User[] users =
        {
            new User(1, "An", true),
            new User(2, "Bình", true)
        };

        RunBefore(users);
        RunAfter(users);
    }

    private static void RunBefore(User[] users)
    {
        var store = new UserStore(users);
        var directory = new Before.UserDirectory(store);
        var admin = new Before.UserAdministration(store);
        var profile = new Before.UserProfile(directory);

        Verify(profile.GetDisplayName(1) == "An", "Hồ sơ phải hiển thị đúng tên.");
        Verify(profile.GetDisplayName(99) == "Không tìm thấy người dùng", "Xử lý ID chưa tồn tại.");
        Verify(directory.FindById(1)?.IsActive == true, "Người dùng ban đầu đang hoạt động.");
        Verify(!admin.TryDisable(99), "Từ chối vô hiệu hóa ID chưa tồn tại.");
        Verify(admin.TryDisable(1), "Vô hiệu hóa tài khoản của An.");
        Verify(admin.TryDisable(1), "Có thể gọi vô hiệu hóa lần nữa.");
        Verify(directory.FindById(1)?.IsActive == false, "Danh bạ thấy trạng thái mới của An.");
        Verify(directory.FindById(2)?.IsActive == true, "Tài khoản của Bình giữ nguyên.");
        Verify(profile.GetDisplayName(1) == "An", "Vẫn tra cứu được tài khoản đã vô hiệu hóa.");

        Console.WriteLine("Before — Đã tra cứu hồ sơ và vô hiệu hóa người dùng qua luồng quản trị.");
    }

    private static void RunAfter(User[] users)
    {
        var store = new UserStore(users);
        var directory = new After.UserDirectory(store);
        var admin = new After.UserAdministration(store);
        var profile = new After.UserProfile(directory);

        Verify(profile.GetDisplayName(1) == "An", "Hồ sơ phải hiển thị đúng tên.");
        Verify(profile.GetDisplayName(99) == "Không tìm thấy người dùng", "Xử lý ID chưa tồn tại.");
        Verify(directory.FindById(1)?.IsActive == true, "Người dùng ban đầu đang hoạt động.");
        Verify(!admin.TryDisable(99), "Từ chối vô hiệu hóa ID chưa tồn tại.");
        Verify(admin.TryDisable(1), "Vô hiệu hóa tài khoản của An.");
        Verify(admin.TryDisable(1), "Có thể gọi vô hiệu hóa lần nữa.");
        Verify(directory.FindById(1)?.IsActive == false, "Danh bạ thấy trạng thái mới của An.");
        Verify(directory.FindById(2)?.IsActive == true, "Tài khoản của Bình giữ nguyên.");
        Verify(profile.GetDisplayName(1) == "An", "Vẫn tra cứu được tài khoản đã vô hiệu hóa.");

        Console.WriteLine("After — Đã tra cứu hồ sơ và vô hiệu hóa người dùng qua luồng quản trị.");
    }

    private static void Verify(bool condition, string description)
    {
        if (!condition)
            throw new InvalidOperationException(description);
    }
}
