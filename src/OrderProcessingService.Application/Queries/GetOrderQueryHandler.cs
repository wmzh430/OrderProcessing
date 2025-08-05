using OrderProcessingService.Application.DTOs;
using OrderProcessingService.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace OrderProcessingService.Application.Queries
{
    public class GetOrderQueryHandler : IRequestHandler<GetOrderQuery, OrderDto?>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ILogger<GetOrderQueryHandler> _logger;

        public GetOrderQueryHandler(IOrderRepository orderRepository, ILogger<GetOrderQueryHandler> logger)
        {
            _orderRepository = orderRepository;
            _logger = logger;
        }

        public async Task<OrderDto> Handle(GetOrderQuery request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Retrieving order {OrderNumber}.", request.OrderNumber);

            // Fetch order from Infrastructure layer
            var order = await _orderRepository.GetByOrderNumberAsync(request.OrderNumber);
            if (order == null)
            {
                _logger.LogWarning("Order {OrderNumber} not found.", request.OrderNumber);
                throw new ApplicationException($"Order {request.OrderNumber} not found.");
            }

            // Map to DTO for API response
            return new OrderDto
            {
                OrderNumber = order.OrderNumber,
                Products = order.Products.Select(p => new ProductDetailsDto
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    ProductAmount = p.ProductAmount,
                    ProductPrice = p.ProductPrice
                }).ToList(),
                InvoiceAddress = order.InvoiceAddress.Value,
                InvoiceEmailAddress = order.InvoiceEmailAddress.Value,
                InvoiceCreditCardNumber = order.InvoiceCreditCardNumber.Value,
                CreatedAt = order.CreatedAt
            };
        }
    }
} 