using SGCM.Domain.Entities;
using SGCM.Persistence.Repositories;

namespace SGCM.Application.Services;

public class AppointmentService
{
    private readonly AppointmentRepository _repository;

    public AppointmentService(AppointmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Appointment>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Appointment?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }
}