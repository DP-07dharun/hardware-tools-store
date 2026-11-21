using HardwareToolsStore.Web.Models;
using HardwareToolsStore.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace HardwareToolsStore.Web.Controllers;

public class ProductsController(StoreApiClient api) : Controller
{
    public async Task<IActionResult> Index(int? categoryId, string? search)
    {
        var vm = new ProductListVm
        {
            Products = await api.GetProductsAsync(categoryId, search),
            Categories = await api.GetCategoriesAsync(),
            SelectedCategoryId = categoryId,
            Search = search
        };
        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var p = await api.GetProductAsync(id);
        return p is null ? NotFound() : View(p);
    }

    [Microsoft.AspNetCore.Authorization.AllowAnonymous]
    public IActionResult Error() => View();
}
