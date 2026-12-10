namespace _04_InterfaceSegregation.After;

internal sealed class UserDirectory : IUserLookup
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
}
