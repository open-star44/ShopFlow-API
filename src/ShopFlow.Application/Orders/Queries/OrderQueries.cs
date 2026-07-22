using MediatR;
using ShopFlow.Application.Abstractions;
using ShopFlow.Application.Common;
using ShopFlow.Application.Products;

namespace ShopFlow.Application.Orders.Queries;

public sealed record GetOrderByIdQuery(Guid Id) : IRequest<Result<OrderDto>>;

public sealed class GetOrderByIdQueryHandler(IOrderRepository orders)
    : IRequestHandler<GetOrderByIdQuery, Result<OrderDto>>
{
    public async Task<Result<OrderDto>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(request.Id, cancellationToken);
        return order is null
            ? Result<OrderDto>.Failure("Order not found.", "not_found")
            : Result<OrderDto>.Success(order.ToDto());
    }
}

public sealed record ListMyOrdersQuery(Guid CustomerId) : IRequest<Result<IReadOnlyList<OrderDto>>>;

public sealed class ListMyOrdersQueryHandler(IOrderRepository orders)
    : IRequestHandler<ListMyOrdersQuery, Result<IReadOnlyList<OrderDto>>>
{
    public async Task<Result<IReadOnlyList<OrderDto>>> Handle(
        ListMyOrdersQuery request,
        CancellationToken cancellationToken)
    {
        var items = await orders.ListByCustomerAsync(request.CustomerId, cancellationToken);
        return Result<IReadOnlyList<OrderDto>>.Success(items.Select(o => o.ToDto()).ToList());
    }
}
