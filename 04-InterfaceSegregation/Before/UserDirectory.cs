namespace _04_InterfaceSegregation.Before;

internal sealed class UserDirectory(UserStore store) : IUserManagement
{
    public User? FindById(int userId) => store.FindById(userId);

    public bool TryDisable(int userId) =>
        throw new NotSupportedException("Danh bạ chỉ hỗ trợ tra cứu người dùng.");
}
