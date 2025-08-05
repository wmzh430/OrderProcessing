using FluentValidation;
using OrderProcessingService.Application.Commands;

namespace OrderProcessingService.Application.Validators
{
    public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
    {
        public CreateOrderCommandValidator()
        {
            RuleFor(x => x.InvoiceEmailAddress)
                .NotEmpty().WithMessage("Email address is required.")
                .EmailAddress().WithMessage("Invalid email address.");
            RuleFor(x => x.InvoiceAddress)
                .NotEmpty().WithMessage("Invoice address is required.");
            RuleFor(x => x.InvoiceCreditCardNumber)
                .NotEmpty().WithMessage("Credit card number is required.")
                .Length(10, 20).WithMessage("Invalid credit card number.");
            RuleFor(x => x.Products)
                .NotEmpty().WithMessage("At least one product is required.");
            RuleForEach(x => x.Products).ChildRules(product =>
            {
                product.RuleFor(p => p.ProductId).NotEmpty().WithMessage("Product ID is required.");
                product.RuleFor(p => p.ProductName).NotEmpty().WithMessage("Product name is required.");
                product.RuleFor(p => p.ProductAmount).GreaterThan(0).WithMessage("Product amount must be positive.");
                product.RuleFor(p => p.ProductPrice).GreaterThanOrEqualTo(0).WithMessage("Product price cannot be negative.");
            });
        }
    }
} 