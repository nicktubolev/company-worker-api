namespace CompanyWorkerApi.Model;

public class EntityConflict : Exception
{
    public EntityConflict(string message) : base(message) { }
}
