using Microsoft.EntityFrameworkCore;
using SGCM.Domain.Entities;
using System.Numerics;

namespace SGCM.Persistence.Context;

public class SGCMDbContext : DbContext
{
    public SGCMDbContext(DbContextOptions<SGCMDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<Availability> Availabilities { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
}