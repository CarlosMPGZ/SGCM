using SGCM.Persistence.Repositories;

namespace SGCM.Application.Services;

public class AuditService
{
    private readonly AuditRepository _repository;

    public AuditService(AuditRepository repository)
    {
        _repository = repository;
    }

    public async Task Log(string action)
    {
        await _repository.LogAction(action);
    }
}