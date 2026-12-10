namespace _04_InterfaceSegregation.After;

internal interface IUserAdministration
{
    bool TryDisable(int userId);
}
