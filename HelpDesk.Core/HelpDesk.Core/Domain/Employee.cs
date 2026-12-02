namespace HelpDesk.Core.Domain;

public class Employee
{
    public int Id { get; set; }

    public string Fio { get; set; } = string.Empty;

    public int? Role { get; set; }

    public int? Department { get; set; }

    public bool IsDeleted { get; set; }

    public string? RoleName { get; set; }

    public string? DepartmentName { get; set; }
}
