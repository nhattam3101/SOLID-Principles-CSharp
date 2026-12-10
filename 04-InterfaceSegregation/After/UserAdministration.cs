namespace _04_InterfaceSegregation.After;

internal sealed class UserAdministration(UserStore store) : IUserAdministration
{
    public bool TryDisable(int userId) => store.TryDisable(userId);
}
