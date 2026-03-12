using EFCore.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace EFCore.Persistence.Context
{
    public class EFCoreDbContext : DbContext
    {
        public EFCoreDbContext(DbContextOptions<EFCoreDbContext> options)
            : base(options)
        {
        }

        public DbSet<Order> Orders => Set<Order>();
    }
}