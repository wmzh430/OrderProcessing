using System;
using System.Text.RegularExpressions;

namespace OrderProcessingService.Domain.ValueObjects
{
    public class InvoiceEmailAddress
    {
        public string Value { get; }

        public InvoiceEmailAddress(string value)
        {
            if (!IsValidEmail(value))
                throw new ArgumentException("Invalid email address.");
            Value = value;
        }

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrEmpty(email)) return false;
            var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            return regex.IsMatch(email);
        }
    }
} 