namespace _04_InterfaceSegregation.After;

internal sealed class UserAdministration : IUserAdministration
{
    private readonly UserStore _store;

    public UserAdministration(UserStore store)
    {
        _store = store;
    }

    public bool TryDisable(int userId)
    {
        return _store.TryDisable(userId);
    }
}
