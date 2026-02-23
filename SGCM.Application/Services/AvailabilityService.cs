using SGCM.Domain.Entities;
using SGCM.Persistence.Repositories;

namespace SGCM.Application.Services;

public class AvailabilityService
{
    private readonly AvailabilityRepository _repository;

    public AvailabilityService(AvailabilityRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Availability>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }
}