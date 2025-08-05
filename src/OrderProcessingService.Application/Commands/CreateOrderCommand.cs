using OrderProcessingService.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;

namespace OrderProcessingService.Application.Commands
{
    public class CreateOrderCommand : IRequest<Guid>
    {
        public List<ProductDetailsDto> Products { get; set; } = new();
        public string InvoiceAddress { get; set; } = string.Empty;
        public string InvoiceEmailAddress { get; set; } = string.Empty;
        public string InvoiceCreditCardNumber { get; set; } = string.Empty;
    }
} 