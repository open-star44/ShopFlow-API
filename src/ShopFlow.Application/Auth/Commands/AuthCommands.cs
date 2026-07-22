using FluentValidation;
using MediatR;
using ShopFlow.Application.Abstractions;
using ShopFlow.Application.Common;
using ShopFlow.Application.Products;
using ShopFlow.Domain.Entities;

namespace ShopFlow.Application.Auth.Commands;

public sealed record RegisterCustomerCommand(string Email, string DisplayName, string Password)
    : IRequest<Result<AuthResponseDto>>;

public sealed class RegisterCustomerCommandValidator : AbstractValidator<RegisterCustomerCommand>
{
    public RegisterCustomerCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(100);
    }
}

public sealed class RegisterCustomerCommandHandler(
    ICustomerRepository customers,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService,
    IUnitOfWork unitOfWork) : IRequestHandler<RegisterCustomerCommand, Result<AuthResponseDto>>
{
    public async Task<Result<AuthResponseDto>> Handle(
        RegisterCustomerCommand request,
        CancellationToken cancellationToken)
    {
        var existing = await customers.GetByEmailAsync(request.Email, cancellationToken);
        if (existing is not null)
        {
            return Result<AuthResponseDto>.Failure("Email is already registered.", "email_conflict");
        }

        var customer = Customer.Create(
            request.Email,
            request.DisplayName,
            passwordHasher.Hash(request.Password));

        await customers.AddAsync(customer, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<AuthResponseDto>.Success(new AuthResponseDto(
            customer.Id,
            customer.Email,
            customer.DisplayName,
            jwtTokenService.CreateToken(customer)));
    }
}

public sealed record LoginCommand(string Email, string Password) : IRequest<Result<AuthResponseDto>>;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public sealed class LoginCommandHandler(
    ICustomerRepository customers,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService) : IRequestHandler<LoginCommand, Result<AuthResponseDto>>
{
    public async Task<Result<AuthResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var customer = await customers.GetByEmailAsync(request.Email, cancellationToken);
        if (customer is null || !passwordHasher.Verify(request.Password, customer.PasswordHash))
        {
            return Result<AuthResponseDto>.Failure("Invalid email or password.", "invalid_credentials");
        }

        return Result<AuthResponseDto>.Success(new AuthResponseDto(
            customer.Id,
            customer.Email,
            customer.DisplayName,
            jwtTokenService.CreateToken(customer)));
    }
}
