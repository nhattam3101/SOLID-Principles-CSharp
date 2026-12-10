namespace _04_InterfaceSegregation;

internal sealed class User
{
    public User(int id, string displayName, bool isActive)
    {
        Id = id;
        DisplayName = displayName;
        IsActive = isActive;
    }

    public int Id { get; }
    public string DisplayName { get; }
    public bool IsActive { get; }
}
