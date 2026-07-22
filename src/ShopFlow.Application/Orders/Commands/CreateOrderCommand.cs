using FluentValidation;
using MediatR;
using ShopFlow.Application.Abstractions;
using ShopFlow.Application.Common;
using ShopFlow.Application.Products;
using ShopFlow.Domain.Entities;
using ShopFlow.Domain.Exceptions;

namespace ShopFlow.Application.Orders.Commands;

public sealed record OrderLineRequest(Guid ProductId, int Quantity);

public sealed record CreateOrderCommand(Guid CustomerId, IReadOnlyList<OrderLineRequest> Items)
    : IRequest<Result<OrderDto>>;

public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.Items).NotEmpty();
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(x => x.ProductId).NotEmpty();
            item.RuleFor(x => x.Quantity).GreaterThan(0);
        });
    }
}

public sealed class CreateOrderCommandHandler(
    IProductRepository products,
    IOrderRepository orders,
    ICustomerRepository customers,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateOrderCommand, Result<OrderDto>>
{
    public async Task<Result<OrderDto>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var customer = await customers.GetByIdAsync(request.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result<OrderDto>.Failure("Customer not found.", "not_found");
        }

        var lines = new List<(Product Product, int Quantity)>();
        foreach (var item in request.Items)
        {
            var product = await products.GetByIdAsync(item.ProductId, cancellationToken);
            if (product is null)
            {
                return Result<OrderDto>.Failure($"Product '{item.ProductId}' not found.", "not_found");
            }

            lines.Add((product, item.Quantity));
        }

        try
        {
            var order = Order.Create(request.CustomerId, lines);
            await orders.AddAsync(order, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result<OrderDto>.Success(order.ToDto());
        }
        catch (DomainException ex)
        {
            return Result<OrderDto>.Failure(ex.Message, "domain_error");
        }
    }
}
