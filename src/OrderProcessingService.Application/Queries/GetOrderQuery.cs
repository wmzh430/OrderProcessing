using OrderProcessingService.Application.DTOs;
using MediatR;
using System;

namespace OrderProcessingService.Application.Queries
{
    public class GetOrderQuery : IRequest<OrderDto>
    {
        public Guid OrderNumber { get; set; }
    }
} 