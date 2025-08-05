using OrderProcessingService.Domain.ValueObjects;
using OrderProcessingService.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OrderProcessingService.Domain.Entities
{
    public class Order
    {
        public Guid OrderNumber { get; private set; }
        public IReadOnlyList<ProductDetails> Products { get; private set; } = new List<ProductDetails>();
        public InvoiceAddress InvoiceAddress { get; private set; } = null!;
        public InvoiceEmailAddress InvoiceEmailAddress { get; private set; } = null!;
        public InvoiceCreditCardNumber InvoiceCreditCardNumber { get; private set; } = null!;
        public DateTime CreatedAt { get; private set; }

        // Private constructor for EF Core
        private Order() { }

        // Factory method to create an Order, enforcing business rules
        public static Order Create(List<ProductDetails> products, string invoiceAddress, string invoiceEmailAddress, string invoiceCreditCardNumber)
        {
            // Validate inputs
            if (products == null || !products.Any())
                throw new DomainException("Order must contain at least one product.");
            if (!InvoiceEmailAddress.IsValidEmail(invoiceEmailAddress))
                throw new DomainException("Invalid email address.");

            var order = new Order
            {
                OrderNumber = Guid.NewGuid(),
                Products = products.AsReadOnly(),
                InvoiceAddress = new InvoiceAddress(invoiceAddress),
                InvoiceEmailAddress = new InvoiceEmailAddress(invoiceEmailAddress),
                InvoiceCreditCardNumber = new InvoiceCreditCardNumber(invoiceCreditCardNumber),
                CreatedAt = DateTime.UtcNow
            };

            return order;
        }
    }
} 