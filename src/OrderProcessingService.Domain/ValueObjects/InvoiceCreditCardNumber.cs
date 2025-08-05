using System;

namespace OrderProcessingService.Domain.ValueObjects
{
    public class InvoiceCreditCardNumber
    {
        public string Value { get; }

        public InvoiceCreditCardNumber(string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length < 10)
                throw new ArgumentException("Invalid credit card number.");
            Value = value;
        }
    }
} 