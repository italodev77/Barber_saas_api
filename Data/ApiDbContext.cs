using barber_saas.Users.Entities;
using Microsoft.EntityFrameworkCore;

namespace barber_saas.Data;

public class ApiDbContext : DbContext
{
    public ApiDbContext(DbContextOptions options)
        : base(options)
    {
    }

    public DbSet<User> User { get; set; }
    
}