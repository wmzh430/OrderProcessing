using Moq;
using OrderProcessingService.Application.Commands;
using OrderProcessingService.Application.DTOs;
using OrderProcessingService.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace OrderProcessingService.Tests.Application
{
    public class CreateOrderCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ValidCommand_ReturnsOrderNumber()
        {
            var mockRepo = new Mock<IOrderRepository>();
            var mockLogger = new Mock<ILogger<CreateOrderCommandHandler>>();
            var handler = new CreateOrderCommandHandler(mockRepo.Object, mockLogger.Object);
            var command = new CreateOrderCommand
            {
                Products = new List<ProductDetailsDto> { new ProductDetailsDto { ProductId = "12345", ProductName = "Gaming Laptop", ProductAmount = 2, ProductPrice = 1499.99m } },
                InvoiceAddress = "123 Sample Street",
                InvoiceEmailAddress = "customer@example.com",
                InvoiceCreditCardNumber = "1234-5678-9101-1121"
            };

            var orderNumber = await handler.Handle(command, CancellationToken.None);

            Assert.NotEqual(Guid.Empty, orderNumber);
            mockRepo.Verify(r => r.AddAsync(It.IsAny<OrderProcessingService.Domain.Entities.Order>()), Times.Once());
            mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once());
        }
    }
} 