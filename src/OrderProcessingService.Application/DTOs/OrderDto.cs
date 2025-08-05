using System;
using System.Collections.Generic;

namespace OrderProcessingService.Application.DTOs
{
    public class OrderDto
    {
        public Guid OrderNumber { get; set; }
        public List<ProductDetailsDto> Products { get; set; } = new();
        public string InvoiceAddress { get; set; } = string.Empty;
        public string InvoiceEmailAddress { get; set; } = string.Empty;
        public string InvoiceCreditCardNumber { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
} 