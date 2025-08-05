using System;

namespace OrderProcessingService.Domain.ValueObjects
{
    public class InvoiceAddress
    {
        public string Value { get; }

        public InvoiceAddress(string value)
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("InvoiceAddress cannot be empty.");
            Value = value;
        }
    }
} 