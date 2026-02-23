using Microsoft.EntityFrameworkCore;
using SGCM.Application.Services;
using SGCM.Persistence.Context;
using SGCM.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<SGCMDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// SERVICES
builder.Services.AddScoped<AppointmentService>();
builder.Services.AddScoped<AvailabilityService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<ReportService>();

// REPOSITORIES
builder.Services.AddScoped<AppointmentRepository>();
builder.Services.AddScoped<AvailabilityRepository>();
builder.Services.AddScoped<NotificationRepository>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<AuditRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();