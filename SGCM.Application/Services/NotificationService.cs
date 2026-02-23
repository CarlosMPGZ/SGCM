using SGCM.Domain.Entities;
using SGCM.Persistence.Repositories;

namespace SGCM.Application.Services;

public class NotificationService
{
    private readonly NotificationRepository _repository;

    public NotificationService(NotificationRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Notification>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }
}