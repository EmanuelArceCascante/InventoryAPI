using FluentValidation;

namespace InventoryAPI.DTOs;

// Auth

public record LoginRequest(string Username, string Password);

public record LoginResponse(
    string  Token,
    string  Username,
    string  Email,
    string  Role,
    DateTime ExpiresAt);

public record RegisterRequest(
    string Username,
    string Email,
    string Password,
    int    RoleId);

// Paginación genérica

public class PagedResult<T>
{
    public IEnumerable<T> Data         { get; set; } = [];
    public int            TotalRecords { get; set; }
    public int            PageNumber   { get; set; }
    public int            PageSize     { get; set; }
    public int            TotalPages   => (int)Math.Ceiling((double)TotalRecords / PageSize);
}



public record CategoryDto(int CategoryId, string Name, string Description, bool IsActive, DateTime CreatedAt);

public record CreateCategoryRequest(string Name, string? Description);
public record UpdateCategoryRequest(string Name, string? Description);


public class ProductFilterRequest
{
    public int?    CategoryId  { get; set; }
    public string? SearchTerm  { get; set; }
    public bool    OnlyActive  { get; set; } = true;
    public int     PageNumber  { get; set; } = 1;
    public int     PageSize    { get; set; } = 20;
}

public record CreateProductRequest(
    string   SKU,
    string   Name,
    string?  Description,
    int      CategoryId,
    int?     SupplierId,
    decimal  Price,
    decimal  CostPrice,
    int      StockMin,
    int      StockMax,
    int      InitialQty);

public record UpdateProductRequest(
    string   SKU,
    string   Name,
    string?  Description,
    int      CategoryId,
    int?     SupplierId,
    decimal  Price,
    decimal  CostPrice,
    int      StockMin,
    int      StockMax);


public record StockMovementRequest(
    int     ProductId,
    int     MovementTypeId,
    int     Quantity,
    string? Notes);

public class StockMovementFilter
{
    public int?      ProductId  { get; set; }
    public DateTime? DateFrom   { get; set; }
    public DateTime? DateTo     { get; set; }
    public int       PageNumber { get; set; } = 1;
    public int       PageSize   { get; set; } = 50;
}


public class ApiResponse<T>
{
    public bool   Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T?     Data    { get; set; }

    public static ApiResponse<T> Ok(T data, string message = "OK") =>
        new() { Success = true, Message = message, Data = data };

    public static ApiResponse<T> Fail(string message) =>
        new() { Success = false, Message = message };
}


//  VALIDADORES FluentValidation


public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
    }
}

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MinimumLength(3).MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Matches("[A-Z]").WithMessage("La contraseña debe tener al menos una mayúscula.")
            .Matches("[0-9]").WithMessage("La contraseña debe tener al menos un número.");
        RuleFor(x => x.RoleId).GreaterThan(0);
    }
}

public class CreateCategoryValidator : AbstractValidator<CreateCategoryRequest>
{
    public CreateCategoryValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MinimumLength(2).MaximumLength(100);
        RuleFor(x => x.Description).MaximumLength(300).When(x => x.Description is not null);
    }
}

public class CreateProductValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.SKU).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Name).NotEmpty().MinimumLength(2).MaximumLength(200);
        RuleFor(x => x.CategoryId).GreaterThan(0);
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CostPrice).GreaterThanOrEqualTo(0);
        RuleFor(x => x.StockMin).GreaterThanOrEqualTo(0);
        RuleFor(x => x.StockMax).GreaterThan(0)
            .GreaterThanOrEqualTo(x => x.StockMin)
            .WithMessage("StockMax debe ser mayor o igual a StockMin.");
        RuleFor(x => x.InitialQty).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Description).MaximumLength(1000).When(x => x.Description is not null);
    }
}

public class UpdateProductValidator : AbstractValidator<UpdateProductRequest>
{
    public UpdateProductValidator()
    {
        RuleFor(x => x.SKU).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Name).NotEmpty().MinimumLength(2).MaximumLength(200);
        RuleFor(x => x.CategoryId).GreaterThan(0);
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CostPrice).GreaterThanOrEqualTo(0);
        RuleFor(x => x.StockMin).GreaterThanOrEqualTo(0);
        RuleFor(x => x.StockMax).GreaterThanOrEqualTo(x => x.StockMin)
            .WithMessage("StockMax debe ser mayor o igual a StockMin.");
    }
}

public class StockMovementValidator : AbstractValidator<StockMovementRequest>
{
    public StockMovementValidator()
    {
        RuleFor(x => x.ProductId).GreaterThan(0);
        RuleFor(x => x.MovementTypeId).GreaterThan(0);
        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("La cantidad debe ser mayor a cero.");
        RuleFor(x => x.Notes).MaximumLength(500).When(x => x.Notes is not null);
    }
}
