using OrderProcessingService.Domain.Entities;
using OrderProcessingService.Domain.Exceptions;
using OrderProcessingService.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using Xunit;

namespace OrderProcessingService.Tests.Domain
{
    public class OrderTests
    {
        [Fact]
        public void CreateOrder_ValidInput_CreatesOrderSuccessfully()
        {
            var products = new List<ProductDetails> { new ProductDetails("12345", "Gaming Laptop", 2, 1499.99m) };
            var order = Order.Create(products, "123 Sample Street", "customer@example.com", "1234-5678-9101-1121");

            Assert.NotEqual(Guid.Empty, order.OrderNumber);
            Assert.Equal(products, order.Products);
            Assert.Equal("customer@example.com", order.InvoiceEmailAddress.Value);
        }

        [Fact]
        public void CreateOrder_InvalidEmail_ThrowsDomainException()
        {
            var products = new List<ProductDetails> { new ProductDetails("12345", "Gaming Laptop", 2, 1499.99m) };
            Assert.Throws<DomainException>(() => Order.Create(products, "123 Sample Street", "invalid-email", "1234-5678-9101-1121"));
        }

        [Fact]
        public void CreateOrder_EmptyProducts_ThrowsDomainException()
        {
            var products = new List<ProductDetails>();
            Assert.Throws<DomainException>(() => Order.Create(products, "123 Sample Street", "customer@example.com", "1234-5678-9101-1121"));
        }
    }
} 