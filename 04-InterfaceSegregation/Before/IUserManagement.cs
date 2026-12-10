namespace _04_InterfaceSegregation.Before;

internal interface IUserManagement
{
    User? FindById(int userId);
    bool TryDisable(int userId);
}
