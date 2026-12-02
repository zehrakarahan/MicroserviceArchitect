using MicroService.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace MicroService.Infrastructure.DbContexts
{
    public class MicroServiceDbContext : DbContext
    {
        public MicroServiceDbContext(DbContextOptions<MicroServiceDbContext> options)
            : base(options)
        {
        }

        public DbSet<Order> Orders => Set< Order>();

      public DbSet<MicroService.Infrastructure.OutboxMessage.OutboxMessage> OutboxMessages => Set<MicroService.Infrastructure.OutboxMessage.OutboxMessage>();
    }
}
