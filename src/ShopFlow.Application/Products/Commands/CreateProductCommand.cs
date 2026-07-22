using FluentValidation;
using MediatR;
using ShopFlow.Application.Abstractions;
using ShopFlow.Application.Common;
using ShopFlow.Domain.Entities;
using ShopFlow.Domain.Exceptions;

namespace ShopFlow.Application.Products.Commands;

public sealed record CreateProductCommand(
    string Name,
    string Sku,
    string Description,
    decimal Price,
    int StockQuantity) : IRequest<Result<ProductDto>>;

public sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Sku).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        RuleFor(x => x.StockQuantity).GreaterThanOrEqualTo(0);
    }
}

public sealed class CreateProductCommandHandler(
    IProductRepository products,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateProductCommand, Result<ProductDto>>
{
    public async Task<Result<ProductDto>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var existing = await products.GetBySkuAsync(request.Sku, cancellationToken);
        if (existing is not null)
        {
            return Result<ProductDto>.Failure($"SKU '{request.Sku}' already exists.", "sku_conflict");
        }

        try
        {
            var product = Product.Create(
                request.Name,
                request.Sku,
                request.Description,
                request.Price,
                request.StockQuantity);

            await products.AddAsync(product, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<ProductDto>.Success(product.ToDto());
        }
        catch (DomainException ex)
        {
            return Result<ProductDto>.Failure(ex.Message, "domain_error");
        }
    }
}
