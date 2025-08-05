using Microsoft.EntityFrameworkCore;
using OrderProcessingService.Domain.Entities;
using OrderProcessingService.Domain.Interfaces;
using System;
using System.Threading.Tasks;

namespace OrderProcessingService.Infrastructure.Data
{
    public class OrderRepository : IOrderRepository
    {
        private readonly OrderDbContext _context;

        public OrderRepository(OrderDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
        }

        public async Task<Order> GetByOrderNumberAsync(Guid orderNumber)
        {
            return await _context.Orders
                .Include(o => o.Products)
                .Include(o => o.InvoiceAddress)
                .Include(o => o.InvoiceEmailAddress)
                .Include(o => o.InvoiceCreditCardNumber)
                .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
} 