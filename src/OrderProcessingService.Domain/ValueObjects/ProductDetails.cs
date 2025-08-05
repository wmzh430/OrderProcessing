using System;

namespace OrderProcessingService.Domain.ValueObjects
{
    public class ProductDetails
    {
        public string ProductId { get; }
        public string ProductName { get; }
        public int ProductAmount { get; }
        public decimal ProductPrice { get; }

        public ProductDetails(string productId, string productName, int productAmount, decimal productPrice)
        {
            if (string.IsNullOrEmpty(productId))
                throw new ArgumentException("ProductId cannot be empty.");
            if (string.IsNullOrEmpty(productName))
                throw new ArgumentException("ProductName cannot be empty.");
            if (productAmount <= 0)
                throw new ArgumentException("ProductAmount must be positive.");
            if (productPrice < 0)
                throw new ArgumentException("ProductPrice cannot be negative.");

            ProductId = productId;
            ProductName = productName;
            ProductAmount = productAmount;
            ProductPrice = productPrice;
        }
    }
} 