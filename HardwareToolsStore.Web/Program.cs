using System.Globalization;
using HardwareToolsStore.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(o => o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o => { o.IdleTimeout = TimeSpan.FromHours(2); o.Cookie.HttpOnly = true; o.Cookie.IsEssential = true; });
builder.Services.AddHttpClient<StoreApiClient>(c => c.BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"]!));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Account/Login";
        o.AccessDeniedPath = "/Account/AccessDenied";
        o.ExpireTimeSpan = TimeSpan.FromHours(8);
        o.SlidingExpiration = true;
    });

// Every page requires a logged-in user unless it is marked [AllowAnonymous] (login, register, admin login).
builder.Services.AddAuthorization(o =>
    o.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

// Force "." decimal separator so prices like 12.50 bind correctly whatever the PC language is
builder.Services.Configure<RequestLocalizationOptions>(o =>
{
    var culture = new CultureInfo("en-US");
    o.DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture(culture);
    o.SupportedCultures = new[] { culture };
    o.SupportedUICultures = new[] { culture };
});

var app = builder.Build();

if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/Products/Error");
app.UseRequestLocalization();
app.UseStaticFiles(); // product images and CSS are public (served before authorization)
app.UseRouting();
app.UseSession();
app.UseAuthentication();

// Staff have no shop: the home page sends them to the admin area.
app.Use(async (context, next) =>
{
    if (context.Request.Path == "/" && context.User.IsInRole("Admin")) context.Response.Redirect("/Admin");
    else await next();
});
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Products}/{action=Index}/{id?}");
app.Run();
