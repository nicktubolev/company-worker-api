namespace CompanyWorkerApi.Model;

public class EntityNotFound : Exception
{
    public EntityNotFound(string message) : base(message) { }

    public EntityNotFound(string entityName, object key) : base($"{entityName} with key '{key}' was not found.") { }
}
