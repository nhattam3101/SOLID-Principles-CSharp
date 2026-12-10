namespace _04_InterfaceSegregation;

internal sealed class UserStore
{
    private readonly Dictionary<int, User> _usersById = new Dictionary<int, User>();

    public UserStore(IEnumerable<User> users)
    {
        foreach (User user in users)
            _usersById.Add(user.Id, user);
    }

    public User? FindById(int userId)
    {
        _usersById.TryGetValue(userId, out User? user);
        return user;
    }

    public bool TryDisable(int userId)
    {
        if (!_usersById.TryGetValue(userId, out User? user))
            return false;

        _usersById[userId] = new User(user.Id, user.DisplayName, false);
        return true;
    }
}
