using OrderProcessingService.Application.DTOs;
using OrderProcessingService.Domain.Entities;
using OrderProcessingService.Domain.Interfaces;
using OrderProcessingService.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace OrderProcessingService.Application.Commands
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ILogger<CreateOrderCommandHandler> _logger;

        public CreateOrderCommandHandler(IOrderRepository orderRepository, ILogger<CreateOrderCommandHandler> logger)
        {
            _orderRepository = orderRepository;
            _logger = logger;
        }

        public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Processing CreateOrderCommand with {ProductCount} products.", request.Products.Count);

            // Map DTO to Domain model
            var products = request.Products.Select(p => new ProductDetails(p.ProductId, p.ProductName, p.ProductAmount, p.ProductPrice)).ToList();

            // Create Order in Domain layer
            var order = Order.Create(products, request.InvoiceAddress, request.InvoiceEmailAddress, request.InvoiceCreditCardNumber);

            // Check stock availability (mocked for simplicity)
            if (!await IsStockAvailable(products))
            {
                _logger.LogWarning("Product out of stock for order.");
                throw new ApplicationException("Product out of stock.");
            }

            // Persist to database via Infrastructure layer
            await _orderRepository.AddAsync(order);
            await _orderRepository.SaveChangesAsync();

            _logger.LogInformation("Order {OrderNumber} created successfully.", order.OrderNumber);
            return order.OrderNumber;
        }

        private Task<bool> IsStockAvailable(List<ProductDetails> products) => Task.FromResult(true); // Mocked
    }
} 