using Microsoft.EntityFrameworkCore;
using wt_lab8_8razor_postgresql_borisevich.Models;

namespace wt_lab8_8razor_postgresql_borisevich.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Car> Cars => Set<Car>();
}