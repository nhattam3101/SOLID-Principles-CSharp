namespace _04_InterfaceSegregation.After;

internal sealed class UserProfile
{
    private readonly IUserLookup _users;

    public UserProfile(IUserLookup users)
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
