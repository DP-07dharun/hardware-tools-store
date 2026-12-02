using System.ComponentModel.DataAnnotations;

namespace HardwareToolsStore.Web.Models;

public class CategoryVm
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
}

public class ProductVm
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    [StringLength(500)] public string Description { get; set; } = string.Empty;
    [Range(0.01, 1000000)] public decimal Price { get; set; }
    [Display(Name = "Stock")] [Range(0, int.MaxValue)] public int StockQuantity { get; set; }
    [Display(Name = "Category")] [Range(1, int.MaxValue, ErrorMessage = "Choose a category")] public int CategoryId { get; set; }
    public string? CategoryName { get; set; }
    [Display(Name = "Image URL")] [StringLength(300)] public string? ImageUrl { get; set; }

    public string ImageOrPlaceholder => string.IsNullOrWhiteSpace(ImageUrl) ? "/images/placeholder.svg" : ImageUrl;
}

public class CustomerVm
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}

public class LoginVm
{
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required, DataType(DataType.Password)] public string Password { get; set; } = string.Empty;
    public string? ReturnUrl { get; set; }
}

public class RegisterVm
{
    [Required, StringLength(100), Display(Name = "Full name")] public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(200)] public string Email { get; set; } = string.Empty;
    [Required, StringLength(300), Display(Name = "Delivery address")] public string Address { get; set; } = string.Empty;
    [Required, StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters."), DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
    [Required, Compare(nameof(Password), ErrorMessage = "Passwords do not match."), DataType(DataType.Password), Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class ProductListVm
{
    public List<ProductVm> Products { get; set; } = new();
    public List<CategoryVm> Categories { get; set; } = new();
    public int? SelectedCategoryId { get; set; }
    public string? Search { get; set; }
}

public class OrderItemVm
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class OrderVm
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public bool IsDelivered => DeliveredAt.HasValue;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public List<OrderItemVm> Items { get; set; } = new();
}

public class CartItem
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal Total => UnitPrice * Quantity;
}

public class CheckoutVm
{
    [Required, StringLength(100), Display(Name = "Full name")] public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(200)] public string Email { get; set; } = string.Empty;
    [Required, StringLength(300), Display(Name = "Delivery address")] public string Address { get; set; } = string.Empty;
}
