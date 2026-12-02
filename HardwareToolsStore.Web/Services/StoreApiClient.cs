using System.Net.Http.Json;
using System.Text.Json;
using HardwareToolsStore.Web.Models;

namespace HardwareToolsStore.Web.Services;

/// <summary>All communication with the Web API goes through here (the site never touches the database).</summary>
public class StoreApiClient(HttpClient http)
{
    // ---- Products ----
    public async Task<List<ProductVm>> GetProductsAsync(int? categoryId = null, string? search = null)
    {
        var qs = new List<string>();
        if (categoryId.HasValue) qs.Add($"categoryId={categoryId}");
        if (!string.IsNullOrWhiteSpace(search)) qs.Add($"search={Uri.EscapeDataString(search)}");
        var url = "api/products" + (qs.Count > 0 ? "?" + string.Join("&", qs) : "");
        return await http.GetFromJsonAsync<List<ProductVm>>(url) ?? new();
    }

    public async Task<ProductVm?> GetProductAsync(int id)
    {
        var r = await http.GetAsync($"api/products/{id}");
        return r.IsSuccessStatusCode ? await r.Content.ReadFromJsonAsync<ProductVm>() : null;
    }

    public Task<string?> CreateProductAsync(ProductVm p) => SendAsync(HttpMethod.Post, "api/products", p);
    public Task<string?> UpdateProductAsync(ProductVm p) => SendAsync(HttpMethod.Put, $"api/products/{p.Id}", p);
    public Task<string?> DeleteProductAsync(int id) => SendAsync(HttpMethod.Delete, $"api/products/{id}");

    // ---- Categories ----
    public async Task<List<CategoryVm>> GetCategoriesAsync() =>
        await http.GetFromJsonAsync<List<CategoryVm>>("api/categories") ?? new();

    public Task<string?> CreateCategoryAsync(CategoryVm c) => SendAsync(HttpMethod.Post, "api/categories", c);
    public Task<string?> UpdateCategoryAsync(CategoryVm c) => SendAsync(HttpMethod.Put, $"api/categories/{c.Id}", c);
    public Task<string?> DeleteCategoryAsync(int id) => SendAsync(HttpMethod.Delete, $"api/categories/{id}");

    // ---- Customer accounts ----
    public Task<(CustomerVm? Customer, string? Error)> LoginAsync(LoginVm m) =>
        PostForCustomerAsync("api/auth/login", new { m.Email, m.Password });

    public Task<(CustomerVm? Customer, string? Error)> RegisterAsync(RegisterVm m) =>
        PostForCustomerAsync("api/auth/register", new { m.FullName, m.Email, m.Address, m.Password });

    private async Task<(CustomerVm?, string?)> PostForCustomerAsync(string url, object body)
    {
        var r = await http.PostAsJsonAsync(url, body);
        if (!r.IsSuccessStatusCode) return (null, await ReadErrorAsync(r));
        return (await r.Content.ReadFromJsonAsync<CustomerVm>(), null);
    }

    // ---- Orders ----
    public async Task<List<OrderVm>> GetOrdersAsync(int? customerId = null) =>
        await http.GetFromJsonAsync<List<OrderVm>>("api/orders" + (customerId.HasValue ? $"?customerId={customerId}" : "")) ?? new();

    public async Task<OrderVm?> GetOrderAsync(int id)
    {
        var r = await http.GetAsync($"api/orders/{id}");
        return r.IsSuccessStatusCode ? await r.Content.ReadFromJsonAsync<OrderVm>() : null;
    }

    public Task<string?> DeliverOrderAsync(int id) => SendAsync(HttpMethod.Post, $"api/orders/{id}/deliver");

    public Task<string?> DeleteOrderAsync(int id) => SendAsync(HttpMethod.Delete, $"api/orders/{id}");

    public async Task<(OrderVm? Order, string? Error)> CreateOrderAsync(CheckoutVm customer, IEnumerable<CartItem> cart)
    {
        var body = new
        {
            customer.FullName,
            customer.Email,
            customer.Address,
            Items = cart.Select(i => new { i.ProductId, i.Quantity }).ToList()
        };
        var r = await http.PostAsJsonAsync("api/orders", body);
        if (!r.IsSuccessStatusCode) return (null, await ReadErrorAsync(r));
        return (await r.Content.ReadFromJsonAsync<OrderVm>(), null);
    }

    // ---- helpers ----
    private async Task<string?> SendAsync(HttpMethod method, string url, object? body = null)
    {
        using var req = new HttpRequestMessage(method, url);
        if (body is not null) req.Content = JsonContent.Create(body);
        var r = await http.SendAsync(req);
        return r.IsSuccessStatusCode ? null : await ReadErrorAsync(r);
    }

    private static async Task<string> ReadErrorAsync(HttpResponseMessage r)
    {
        var text = await r.Content.ReadAsStringAsync();
        try
        {
            using var doc = JsonDocument.Parse(text);
            var root = doc.RootElement;
            foreach (var name in new[] { "message", "detail" })
                if (root.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String)
                    return v.GetString()!;
            if (root.TryGetProperty("errors", out var errs) && errs.ValueKind == JsonValueKind.Object)
            {
                var msgs = errs.EnumerateObject().SelectMany(p => p.Value.EnumerateArray().Select(e => e.GetString()));
                return string.Join(" ", msgs);
            }
        }
        catch (JsonException) { }
        return $"The API returned an error ({(int)r.StatusCode}).";
    }
}
