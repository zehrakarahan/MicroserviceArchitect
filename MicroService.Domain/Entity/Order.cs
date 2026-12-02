using MicroService.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MicroService.Domain.Entity
{
    public class Order
    {
        public Guid Id { get; private set; }
        public Guid CustomerId { get; private set; }
        public decimal TotalAmount { get; private set; }
        public OrderStatus Status { get; private set; }
        public DateTime CreatedAtUtc { get; private set; }

        public Order(Guid customerId, decimal totalAmount)
        {
            if (customerId == Guid.Empty)
                throw new ArgumentException("Müşteri kimliği boş olamaz.");

            if (totalAmount <= 0)
                throw new ArgumentException("Tutar sıfırdan büyük olmalı.");

            Id = Guid.NewGuid();
            CustomerId = customerId;
            TotalAmount = totalAmount;
            Status = OrderStatus.Pending;
            CreatedAtUtc = DateTime.UtcNow;
        }
    }
}
