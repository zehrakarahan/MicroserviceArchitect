using MicroService.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MicroService.Applicationn.Interfaces
{
    public interface IOutboxRepository
    {
        Task AddOrderCreatedAsync(
            Guid orderId,
            Guid customerId,
            decimal totalAmount,
            CancellationToken cancellationToken);
    }
}
