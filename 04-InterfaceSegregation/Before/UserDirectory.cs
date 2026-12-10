namespace _04_InterfaceSegregation.Before;

internal sealed class UserDirectory : IUserManagement
{
    private readonly UserStore _store;

    public UserDirectory(UserStore store)
    {
        _store = store;
    }

    public User? FindById(int userId)
    {
        return _store.FindById(userId);
    }

    public bool TryDisable(int userId)
    {
        throw new NotSupportedException("Danh bạ chỉ hỗ trợ tra cứu người dùng.");
    }
}
