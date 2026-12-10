namespace _04_InterfaceSegregation.After;

internal interface IUserLookup
{
    User? FindById(int userId);
}
