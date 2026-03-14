namespace CompanyWorkerApi.Model;

public class Company
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime FoundedAt { get; set; }
    public int EmployeeCount { get; set; }
    public bool IsActive { get; set; }

    // Soft delete (optional requirement)
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public ICollection<Worker> Workers { get; set; } = new List<Worker>();
}
