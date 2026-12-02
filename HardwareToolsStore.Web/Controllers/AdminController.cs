using HardwareToolsStore.Web.Models;
using HardwareToolsStore.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HardwareToolsStore.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(StoreApiClient api) : Controller
{
    public IActionResult Index() => View();

    // ---------- Products ----------
    public async Task<IActionResult> Products() => View(await api.GetProductsAsync());

    [HttpGet]
    public async Task<IActionResult> CreateProduct()
    {
        ViewBag.Categories = await api.GetCategoriesAsync();
        return View("ProductForm", new ProductVm());
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct(ProductVm model)
    {
        if (ModelState.IsValid)
        {
            var error = await api.CreateProductAsync(model);
            if (error is null) { TempData["Success"] = "Product created."; return RedirectToAction(nameof(Products)); }
            ModelState.AddModelError(string.Empty, error);
        }
        ViewBag.Categories = await api.GetCategoriesAsync();
        return View("ProductForm", model);
    }

    [HttpGet]
    public async Task<IActionResult> EditProduct(int id)
    {
        var p = await api.GetProductAsync(id);
        if (p is null) return NotFound();
        ViewBag.Categories = await api.GetCategoriesAsync();
        return View("ProductForm", p);
    }

    [HttpPost]
    public async Task<IActionResult> EditProduct(ProductVm model)
    {
        if (ModelState.IsValid)
        {
            var error = await api.UpdateProductAsync(model);
            if (error is null) { TempData["Success"] = "Product updated."; return RedirectToAction(nameof(Products)); }
            ModelState.AddModelError(string.Empty, error);
        }
        ViewBag.Categories = await api.GetCategoriesAsync();
        return View("ProductForm", model);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var error = await api.DeleteProductAsync(id);
        if (error is null) TempData["Success"] = "Product deleted."; else TempData["Error"] = error;
        return RedirectToAction(nameof(Products));
    }

    // ---------- Categories ----------
    public async Task<IActionResult> Categories() => View(await api.GetCategoriesAsync());

    [HttpPost]
    public async Task<IActionResult> SaveCategory(int id, string name)
    {
        var vm = new CategoryVm { Id = id, Name = name?.Trim() ?? string.Empty };
        if (string.IsNullOrWhiteSpace(vm.Name)) { TempData["Error"] = "Name is required."; return RedirectToAction(nameof(Categories)); }

        var error = id == 0 ? await api.CreateCategoryAsync(vm) : await api.UpdateCategoryAsync(vm);
        if (error is null) TempData["Success"] = "Category saved."; else TempData["Error"] = error;
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var error = await api.DeleteCategoryAsync(id);
        if (error is null) TempData["Success"] = "Category deleted."; else TempData["Error"] = error;
        return RedirectToAction(nameof(Categories));
    }

    // ---------- Orders ----------
    public async Task<IActionResult> Orders() => View(await api.GetOrdersAsync());

    public async Task<IActionResult> OrderDetails(int id)
    {
        var o = await api.GetOrderAsync(id);
        return o is null ? NotFound() : View(o);
    }

    [HttpPost]
    public async Task<IActionResult> DeliverOrder(int id, bool fromDetails = false)
    {
        var error = await api.DeliverOrderAsync(id);
        if (error is null) TempData["Success"] = $"Order #{id} marked as delivered."; else TempData["Error"] = error;
        return fromDetails ? RedirectToAction(nameof(OrderDetails), new { id }) : RedirectToAction(nameof(Orders));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        var error = await api.DeleteOrderAsync(id);
        if (error is null) TempData["Success"] = "Order cancelled and stock restored."; else TempData["Error"] = error;
        return RedirectToAction(nameof(Orders));
    }
}
