namespace SGCM.Domain.Entities;

public class AuditLog
{
    public int Id { get; set; }

    public string Action { get; set; } = string.Empty;

    public DateTime Date { get; set; }
}
