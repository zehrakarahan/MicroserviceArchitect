using MicroService.Applicationn.Interfaces;
using MicroService.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MicroService.Infrastructure.Repositorys
{
    public class OutboxRepository : IOutboxRepository
    {
        private readonly MicroServiceDbContext _dbContext;

        public OutboxRepository(MicroServiceDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddOrderCreatedAsync(
       Guid orderId,
       Guid customerId,
       decimal totalAmount,
       CancellationToken cancellationToken)
        {
            var message = new MicroService.Infrastructure.OutboxMessage.OutboxMessage
            {
                Id = Guid.NewGuid(),
                Type = "OrderCreated",
                Payload = JsonSerializer.Serialize(new
                {
                    OrderId = orderId,
                    CustomerId = customerId,
                    TotalAmount = totalAmount
                }),
               CreatedAtUtc = DateTime.UtcNow,
               PublishedAtUtc= DateTime.UtcNow
            };

            await _dbContext.OutboxMessages.AddAsync(message, cancellationToken);
        }
    }
}
