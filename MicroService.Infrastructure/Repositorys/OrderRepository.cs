using MicroService.Applicationn.Interfaces;
using MicroService.Domain.Entity;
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
    public class OrderRepository : IOrderRepository
    {
        private readonly MicroServiceDbContext _dbContext;
        private readonly IUnitOfWork _unitOfWork;

        public OrderRepository(MicroServiceDbContext dbContext,
             IUnitOfWork unitOfWork)
        {
            _dbContext = dbContext;
            _unitOfWork = unitOfWork;
        }

        public async Task AddAsync(
          Order order,
          CancellationToken cancellationToken)
        {
            await _dbContext.Orders.AddAsync(order, cancellationToken);

            // Siparişe ait outbox mesajını oluştur.
            var outboxMessage = new MicroService.Infrastructure.OutboxMessage.OutboxMessage
            {
                Id = Guid.NewGuid(),
                Type = "OrderCreated",
                Payload = JsonSerializer.Serialize(new
                {
                    OrderId = order.Id,
                    CustomerId = order.CustomerId,
                    TotalAmount = order.TotalAmount
                }),
                CreatedAtUtc = DateTime.UtcNow,
                PublishedAtUtc=DateTime.UtcNow
            };

            // Mesajı aynı DbContext'e ekle.
            await _dbContext.OutboxMessages.AddAsync(
                outboxMessage,
                cancellationToken);

            // Siparişi ve mesajı birlikte kaydet.
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

    
    }
}
