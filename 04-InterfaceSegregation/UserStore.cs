namespace _04_InterfaceSegregation;

internal sealed class UserStore(IEnumerable<User> users)
{
    private readonly Dictionary<int, User> _usersById = users.ToDictionary(user => user.Id);

    public User? FindById(int userId) => _usersById.GetValueOrDefault(userId);

    public bool TryDisable(int userId)
    {
        if (!_usersById.TryGetValue(userId, out var user))
            return false;

        _usersById[userId] = user with { IsActive = false };
        return true;
    }
}
