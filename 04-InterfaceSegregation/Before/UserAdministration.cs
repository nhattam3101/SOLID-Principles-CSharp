namespace _04_InterfaceSegregation.Before;

internal sealed class UserAdministration(UserStore store) : IUserManagement
{
    public User? FindById(int userId) => store.FindById(userId);

    public bool TryDisable(int userId) => store.TryDisable(userId);
}
