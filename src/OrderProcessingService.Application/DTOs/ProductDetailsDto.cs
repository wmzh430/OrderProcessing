namespace OrderProcessingService.Application.DTOs
{
    public class ProductDetailsDto
    {
        public string ProductId { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int ProductAmount { get; set; }
        public decimal ProductPrice { get; set; }
    }
} 