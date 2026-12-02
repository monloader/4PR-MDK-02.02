namespace HelpDesk.Core.Domain;

public class Equipment
{
    public int Id { get; set; }

    public string InventoryNumber { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public int? Department { get; set; }

    public bool IsDeleted { get; set; }

    public string? DepartmentName { get; set; }
}
