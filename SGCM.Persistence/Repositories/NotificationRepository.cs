using Microsoft.EntityFrameworkCore;
using SGCM.Domain.Entities;
using System;
using Microsoft.EntityFrameworkCore;
using SGCM.Domain.Entities;
using SGCM.Persistence.Context;

namespace SGCM.Persistence.Repositories;

public class NotificationRepository
{
    private readonly SGCMDbContext _context;

    public NotificationRepository(SGCMDbContext context)
    {
        _context = context;
    }

    public async Task<List<Notification>> GetAllAsync()
    {
        return await _context.Notifications.ToListAsync();
    }
}


