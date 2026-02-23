using Microsoft.EntityFrameworkCore;
using SGCM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using SGCM.Persistence.Context;

namespace SGCM.Persistence.Repositories
{
    public class AvailabilityRepository
    {
        private readonly SGCMDbContext _context;

        public AvailabilityRepository(SGCMDbContext context)
        {
            _context = context;
        }

        public async Task<List<Availability>> GetAllAsync()
        {
            return await _context.Availabilities.ToListAsync();
        }
    }
}