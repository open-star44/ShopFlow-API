using MediatR;
using ShopFlow.Application.Abstractions;
using ShopFlow.Application.Common;

namespace ShopFlow.Application.Products.Queries;

public sealed record GetProductByIdQuery(Guid Id) : IRequest<Result<ProductDto>>;

public sealed class GetProductByIdQueryHandler(IProductRepository products)
    : IRequestHandler<GetProductByIdQuery, Result<ProductDto>>
{
    public async Task<Result<ProductDto>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(request.Id, cancellationToken);
        return product is null
            ? Result<ProductDto>.Failure("Product not found.", "not_found")
            : Result<ProductDto>.Success(product.ToDto());
    }
}

public sealed record ListProductsQuery(bool ActiveOnly = true) : IRequest<Result<IReadOnlyList<ProductDto>>>;

public sealed class ListProductsQueryHandler(IProductRepository products)
    : IRequestHandler<ListProductsQuery, Result<IReadOnlyList<ProductDto>>>
{
    public async Task<Result<IReadOnlyList<ProductDto>>> Handle(
        ListProductsQuery request,
        CancellationToken cancellationToken)
    {
        var items = await products.ListAsync(request.ActiveOnly, cancellationToken);
        return Result<IReadOnlyList<ProductDto>>.Success(items.Select(p => p.ToDto()).ToList());
    }
}
