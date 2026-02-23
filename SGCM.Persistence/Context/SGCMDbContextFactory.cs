using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SGCM.Persistence.Context;

public class SGCMDbContextFactory : IDesignTimeDbContextFactory<SGCMDbContext>
{
    public SGCMDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<SGCMDbContext>();

        optionsBuilder.UseSqlServer(
            "Server=(localdb)\\MSSQLLocalDB;Database=SGCM_DB;Trusted_Connection=True;TrustServerCertificate=True");

        return new SGCMDbContext(optionsBuilder.Options);
    }
}