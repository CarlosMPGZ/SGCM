using Microsoft.EntityFrameworkCore;
using SGCM.Domain.Entities;
using SGCM.Persistence.Context;

namespace SGCM.Persistence.Repositories;

public class AppointmentRepository
{
    private readonly SGCMDbContext _context;

    public AppointmentRepository(SGCMDbContext context)
    {
        _context = context;
    }

    public async Task<List<Appointment>> GetAllAsync()
    {
        return await _context.Appointments.ToListAsync();
    }

    public async Task<Appointment?> GetByIdAsync(int id)
    {
        return await _context.Appointments.FindAsync(id);
    }

    public async Task AddAsync(Appointment appointment)
    {
        await _context.Appointments.AddAsync(appointment);
        await _context.SaveChangesAsync();
    }
}