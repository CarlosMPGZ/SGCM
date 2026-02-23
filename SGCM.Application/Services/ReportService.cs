using SGCM.Domain.Entities;
using SGCM.Persistence.Repositories;

namespace SGCM.Application.Services;

public class ReportService
{
    private readonly AppointmentRepository _repository;

    public ReportService(AppointmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Appointment>> GetAppointments()
    {
        return await _repository.GetAllAsync();
    }
}