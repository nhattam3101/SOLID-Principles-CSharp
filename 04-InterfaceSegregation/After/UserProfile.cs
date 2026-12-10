namespace _04_InterfaceSegregation.After;

internal sealed class UserProfile(IUserLookup users)
{
    public string GetDisplayName(int userId) => users.FindById(userId)?.DisplayName ?? "Không tìm thấy người dùng";
}
