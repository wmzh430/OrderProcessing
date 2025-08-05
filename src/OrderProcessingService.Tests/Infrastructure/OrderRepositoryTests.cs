using Microsoft.EntityFrameworkCore;
using OrderProcessingService.Domain.Entities;
using OrderProcessingService.Domain.ValueObjects;
using OrderProcessingService.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace OrderProcessingService.Tests.Infrastructure
{
    public class OrderRepositoryTests
    {
        private DbContextOptions<OrderDbContext> CreateNewContextOptions()
        {
            return new DbContextOptionsBuilder<OrderDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
        }

        [Fact]
        public async Task AddAsync_ValidOrder_AddsToDatabase()
        {
            var options = CreateNewContextOptions();
            using var context = new OrderDbContext(options);
            var repository = new OrderRepository(context);

            var products = new List<ProductDetails> { new ProductDetails("12345", "Gaming Laptop", 2, 1499.99m) };
            var order = Order.Create(products, "123 Sample Street", "customer@example.com", "1234-5678-9101-1121");

            await repository.AddAsync(order);
            await repository.SaveChangesAsync();

            var savedOrder = await context.Orders.FirstOrDefaultAsync(o => o.OrderNumber == order.OrderNumber);
            Assert.NotNull(savedOrder);
            Assert.Equal(order.OrderNumber, savedOrder.OrderNumber);
        }

        [Fact]
        public async Task GetByOrderNumberAsync_ExistingOrder_ReturnsOrder()
        {
            var options = CreateNewContextOptions();
            using var context = new OrderDbContext(options);
            var repository = new OrderRepository(context);

            var products = new List<ProductDetails> { new ProductDetails("12345", "Gaming Laptop", 2, 1499.99m) };
            var order = Order.Create(products, "123 Sample Street", "customer@example.com", "1234-5678-9101-1121");

            await repository.AddAsync(order);
            await repository.SaveChangesAsync();

            var retrievedOrder = await repository.GetByOrderNumberAsync(order.OrderNumber);
            Assert.NotNull(retrievedOrder);
            Assert.Equal(order.OrderNumber, retrievedOrder.OrderNumber);
        }
    }
} 