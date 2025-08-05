using OrderProcessingService.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace OrderProcessingService.Domain.Interfaces
{
    public interface IOrderRepository
    {
        Task AddAsync(Order order);
        Task<Order> GetByOrderNumberAsync(Guid orderNumber);
        Task SaveChangesAsync();
    }
} 