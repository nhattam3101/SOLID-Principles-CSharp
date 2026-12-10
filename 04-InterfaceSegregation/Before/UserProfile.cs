namespace _04_InterfaceSegregation.Before;

internal sealed class UserProfile
{
    private readonly IUserManagement _users;

    public UserProfile(IUserManagement users)
    {
        _users = users;
    }

    public string GetDisplayName(int userId)
    {
        User? user = _users.FindById(userId);
        if (user == null)
            return "Không tìm thấy người dùng";

        return user.DisplayName;
    }
}
