using SGCM.Domain.Entities;
using SGCM.Persistence.Context;

namespace SGCM.Persistence.Repositories;

public class AuditRepository
{
    private readonly SGCMDbContext _context;

    public AuditRepository(SGCMDbContext context)
    {
        _context = context;
    }

    public async Task LogAction(string action)
    {
        var log = new AuditLog
        {
            Action = action,
            Date = DateTime.Now
        };

        await _context.AuditLogs.AddAsync(log);
        await _context.SaveChangesAsync();
    }
}