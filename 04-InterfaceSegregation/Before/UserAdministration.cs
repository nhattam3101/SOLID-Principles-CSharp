namespace _04_InterfaceSegregation.Before;

internal sealed class UserAdministration : IUserManagement
{
    private readonly UserStore _store;

    public UserAdministration(UserStore store)
    {
        _store = store;
    }

    public User? FindById(int userId)
    {
        return _store.FindById(userId);
    }

    public bool TryDisable(int userId)
    {
        return _store.TryDisable(userId);
    }
}
