using System.Security.Claims;
using HardwareToolsStore.Web.Infrastructure;
using HardwareToolsStore.Web.Models;
using HardwareToolsStore.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HardwareToolsStore.Web.Controllers;

[Authorize(Roles = "Customer")]
public class CartController(StoreApiClient api) : Controller
{
    private const string Key = "cart";
    private List<CartItem> GetCart() => HttpContext.Session.GetObject<List<CartItem>>(Key) ?? new();
    private void SaveCart(List<CartItem> cart) => HttpContext.Session.SetObject(Key, cart);

    public IActionResult Index() => View(GetCart());

    [HttpPost]
    public async Task<IActionResult> Add(int productId, int quantity = 1)
    {
        var product = await api.GetProductAsync(productId);
        if (product is null) return NotFound();

        var cart = GetCart();
        var item = cart.FirstOrDefault(i => i.ProductId == productId);
        var newQty = (item?.Quantity ?? 0) + Math.Max(1, quantity);

        if (newQty > product.StockQuantity)
        {
            newQty = product.StockQuantity;
            TempData["Error"] = $"Only {product.StockQuantity} of '{product.Name}' in stock.";
        }
        if (newQty <= 0)
        {
            TempData["Error"] = $"'{product.Name}' is out of stock.";
            return RedirectToAction("Index", "Products");
        }

        if (item is null)
            cart.Add(new CartItem { ProductId = product.Id, Name = product.Name, ImageUrl = product.ImageOrPlaceholder, UnitPrice = product.Price, Quantity = newQty });
        else { item.Quantity = newQty; item.UnitPrice = product.Price; }

        SaveCart(cart);
        TempData["Success"] ??= $"'{product.Name}' added to cart.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Update(int productId, int quantity)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(i => i.ProductId == productId);
        if (item is null) return RedirectToAction(nameof(Index));

        if (quantity <= 0) cart.Remove(item);
        else
        {
            var product = await api.GetProductAsync(productId);
            var max = product?.StockQuantity ?? item.Quantity;
            if (quantity > max) { quantity = max; TempData["Error"] = $"Only {max} in stock."; }
            item.Quantity = quantity;
        }
        SaveCart(cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Remove(int productId)
    {
        var cart = GetCart();
        cart.RemoveAll(i => i.ProductId == productId);
        SaveCart(cart);
        return RedirectToAction(nameof(Index));
    }

    // Checkout details come from the logged-in customer.
    [HttpGet]
    public IActionResult Checkout()
    {
        if (GetCart().Count == 0) return RedirectToAction(nameof(Index));
        return View(new CheckoutVm
        {
            FullName = User.FindFirstValue(ClaimTypes.Name) ?? "",
            Email = User.FindFirstValue(ClaimTypes.Email) ?? "",
            Address = User.FindFirstValue(ClaimTypes.StreetAddress) ?? ""
        });
    }

    [HttpPost]
    public async Task<IActionResult> Checkout(CheckoutVm model)
    {
        var cart = GetCart();
        if (cart.Count == 0) return RedirectToAction(nameof(Index));
        // The order always belongs to the logged-in account, whatever was posted.
        model.Email = User.FindFirstValue(ClaimTypes.Email) ?? model.Email;
        ModelState.Remove(nameof(CheckoutVm.Email));
        if (!ModelState.IsValid) return View(model);

        var (order, error) = await api.CreateOrderAsync(model, cart);
        if (order is null)
        {
            ModelState.AddModelError(string.Empty, error ?? "Checkout failed.");
            return View(model);
        }

        SaveCart(new List<CartItem>());
        return RedirectToAction(nameof(Confirmation), new { id = order.Id });
    }

    public async Task<IActionResult> Confirmation(int id)
    {
        var order = await api.GetOrderAsync(id);
        if (order is null || order.CustomerId != CurrentCustomerId()) return NotFound();
        return View(order);
    }

    // ---------- My orders ----------
    public async Task<IActionResult> MyOrders() => View(await api.GetOrdersAsync(CurrentCustomerId()));

    private int? CurrentCustomerId() =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
}
