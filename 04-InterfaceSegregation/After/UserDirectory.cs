namespace _04_InterfaceSegregation.After;

internal sealed class UserDirectory(UserStore store) : IUserLookup
{
    public User? FindById(int userId) => store.FindById(userId);
}
