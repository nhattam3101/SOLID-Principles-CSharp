namespace _04_InterfaceSegregation.Before;

internal sealed class UserProfile(IUserManagement users)
{
    public string GetDisplayName(int userId) => users.FindById(userId)?.DisplayName ?? "Không tìm thấy người dùng";
}
