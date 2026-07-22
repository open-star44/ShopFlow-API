using System.Security.Claims;
using FluentValidation;
using MediatR;
using ShopFlow.Application.Auth.Commands;
using ShopFlow.Application.Common;
using ShopFlow.Application.Orders.Commands;
using ShopFlow.Application.Orders.Queries;
using ShopFlow.Application.Products.Commands;
using ShopFlow.Application.Products.Queries;

namespace ShopFlow.Api.Endpoints;

public static class EndpointExtensions
{
    public static IEndpointRouteBuilder MapShopFlowEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api/v1").WithTags("ShopFlow");

        api.MapPost("/auth/register", async (RegisterCustomerCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return result.ToHttpResult();
            })
            .WithName("Register")
            .AllowAnonymous();

        api.MapPost("/auth/login", async (LoginCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return result.ToHttpResult();
            })
            .WithName("Login")
            .AllowAnonymous();

        api.MapGet("/products", async (ISender sender, bool activeOnly = true) =>
            {
                var result = await sender.Send(new ListProductsQuery(activeOnly));
                return result.ToHttpResult();
            })
            .WithName("ListProducts")
            .AllowAnonymous();

        api.MapGet("/products/{id:guid}", async (Guid id, ISender sender) =>
            {
                var result = await sender.Send(new GetProductByIdQuery(id));
                return result.ToHttpResult();
            })
            .WithName("GetProduct")
            .AllowAnonymous();

        api.MapPost("/products", async (CreateProductCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return result.ToHttpResult(StatusCodes.Status201Created);
            })
            .WithName("CreateProduct")
            .RequireAuthorization();

        api.MapPost("/orders", async (CreateOrderRequest body, ClaimsPrincipal user, ISender sender) =>
            {
                if (!TryGetCustomerId(user, out var customerId))
                {
                    return Results.Unauthorized();
                }

                var result = await sender.Send(new CreateOrderCommand(customerId, body.Items));
                return result.ToHttpResult(StatusCodes.Status201Created);
            })
            .WithName("CreateOrder")
            .RequireAuthorization();

        api.MapGet("/orders/me", async (ClaimsPrincipal user, ISender sender) =>
            {
                if (!TryGetCustomerId(user, out var customerId))
                {
                    return Results.Unauthorized();
                }

                var result = await sender.Send(new ListMyOrdersQuery(customerId));
                return result.ToHttpResult();
            })
            .WithName("ListMyOrders")
            .RequireAuthorization();

        api.MapGet("/orders/{id:guid}", async (Guid id, ClaimsPrincipal user, ISender sender) =>
            {
                if (!TryGetCustomerId(user, out var customerId))
                {
                    return Results.Unauthorized();
                }

                var result = await sender.Send(new GetOrderByIdQuery(id));
                if (!result.IsSuccess)
                {
                    return result.ToHttpResult();
                }

                if (result.Value!.CustomerId != customerId)
                {
                    return Results.Forbid();
                }

                return Results.Ok(result.Value);
            })
            .WithName("GetOrder")
            .RequireAuthorization();

        return app;
    }

    private static bool TryGetCustomerId(ClaimsPrincipal user, out Guid customerId)
    {
        var raw = user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? user.FindFirstValue("sub");
        return Guid.TryParse(raw, out customerId);
    }
}

public sealed record CreateOrderRequest(IReadOnlyList<OrderLineRequest> Items);

public static class ResultHttpExtensions
{
    public static IResult ToHttpResult<T>(this Result<T> result, int successStatus = StatusCodes.Status200OK)
    {
        if (result.IsSuccess)
        {
            return successStatus switch
            {
                StatusCodes.Status201Created => Results.Created((string?)null, result.Value),
                _ => Results.Ok(result.Value)
            };
        }

        return result.ErrorCode switch
        {
            "not_found" => Results.NotFound(new { error = result.Error, code = result.ErrorCode }),
            "sku_conflict" or "email_conflict" => Results.Conflict(new { error = result.Error, code = result.ErrorCode }),
            "invalid_credentials" => Results.Unauthorized(),
            _ => Results.BadRequest(new { error = result.Error, code = result.ErrorCode })
        };
    }
}

public static class ExceptionHandlers
{
    public static IApplicationBuilder UseShopFlowExceptionHandler(this IApplicationBuilder app)
    {
        app.Use(async (context, next) =>
        {
            try
            {
                await next();
            }
            catch (ValidationException ex)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Validation failed.",
                    code = "validation_error",
                    details = ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage })
                });
            }
        });

        return app;
    }
}
