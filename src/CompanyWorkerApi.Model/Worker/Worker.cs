namespace CompanyWorkerApi.Model;

public class Worker
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public string Position { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public int CompanyId { get; set; }

    public Company Company { get; set; } = null!;

    // Soft delete (optional requirement)
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
}
