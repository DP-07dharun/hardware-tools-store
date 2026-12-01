using System.Security.Claims;
using HardwareToolsStore.Web.Models;
using HardwareToolsStore.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HardwareToolsStore.Web.Controllers;

[AllowAnonymous]
public class AccountController(IConfiguration config, StoreApiClient api) : Controller
{
    // ---------- Customer login ----------
    [HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", User.IsInRole("Admin") ? "Admin" : "Products");
        return View(new LoginVm { ReturnUrl = returnUrl });
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginVm model)
    {
        if (!ModelState.IsValid) return View(model);

        var (customer, error) = await api.LoginAsync(model);
        if (customer is null)
        {
            ModelState.AddModelError(string.Empty, error ?? "Login failed.");
            return View(model);
        }
        await SignInCustomerAsync(customer);
        return Url.IsLocalUrl(model.ReturnUrl) ? Redirect(model.ReturnUrl) : RedirectToAction("Index", "Products");
    }

    // ---------- New customer registration ----------
    [HttpGet]
    public IActionResult Register() => View(new RegisterVm());

    [HttpPost]
    public async Task<IActionResult> Register(RegisterVm model)
    {
        if (!ModelState.IsValid) return View(model);

        var (customer, error) = await api.RegisterAsync(model);
        if (customer is null)
        {
            ModelState.AddModelError(string.Empty, error ?? "Registration failed.");
            return View(model);
        }
        await SignInCustomerAsync(customer);
        TempData["Success"] = $"Welcome, {customer.FullName}! Your account has been created.";
        return RedirectToAction("Index", "Products");
    }

    // ---------- Admin login ----------
    [HttpGet]
    public IActionResult AdminLogin(string? returnUrl) { ViewBag.ReturnUrl = returnUrl; return View(); }

    [HttpPost]
    public async Task<IActionResult> AdminLogin(string username, string password, string? returnUrl)
    {
        if (username == config["Admin:Username"] && password == config["Admin:Password"])
        {
            await SignInAsync(new[]
            {
                new Claim(ClaimTypes.Name, "Administrator"),
                new Claim(ClaimTypes.Role, "Admin")
            });
            // Only admin pages: the shop pages are for customers.
            return Url.IsLocalUrl(returnUrl) && returnUrl.StartsWith("/Admin", StringComparison.OrdinalIgnoreCase)
                ? Redirect(returnUrl)
                : RedirectToAction("Index", "Admin");
        }
        ViewBag.Error = "Invalid username or password.";
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    // ---------- Logout / access denied ----------
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        HttpContext.Session.Clear(); // empty the cart of the user who leaves
        return RedirectToAction(nameof(Login));
    }

    public IActionResult AccessDenied() => View();

    private Task SignInCustomerAsync(CustomerVm c) => SignInAsync(new[]
    {
        new Claim(ClaimTypes.NameIdentifier, c.Id.ToString()),
        new Claim(ClaimTypes.Name, c.FullName),
        new Claim(ClaimTypes.Email, c.Email),
        new Claim(ClaimTypes.StreetAddress, c.Address),
        new Claim(ClaimTypes.Role, "Customer")
    });

    private Task SignInAsync(IEnumerable<Claim> claims)
    {
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
    }
}
