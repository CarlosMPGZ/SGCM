using Microsoft.EntityFrameworkCore;
using SGCM.Domain.Entities;
using SGCM.Persistence.Context;

namespace SGCM.Persistence.Repositories;

public class UserRepository
{
    private readonly SGCMDbContext _context;

    public UserRepository(SGCMDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    public async Task<List<User>> GetAllAsync()
    {
        return await _context.Users.ToListAsync();
    }
}