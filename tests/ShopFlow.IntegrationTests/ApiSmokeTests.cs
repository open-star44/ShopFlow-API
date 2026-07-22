using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace ShopFlow.IntegrationTests;

public class ApiSmokeTests : IClassFixture<ShopFlowWebApplicationFactory>
{
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public ApiSmokeTests(ShopFlowWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Health_ReturnsOk()
    {
        var response = await _client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task ListProducts_ReturnsSeededCatalog()
    {
        var response = await _client.GetAsync("/api/v1/products");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var products = await response.Content.ReadFromJsonAsync<List<ProductResponse>>(JsonOptions);
        Assert.NotNull(products);
        Assert.True(products.Count >= 3);
    }

    [Fact]
    public async Task Login_And_CreateOrder_Works()
    {
        var login = await _client.PostAsJsonAsync("/api/v1/auth/login", new
        {
            email = "demo@shopflow.dev",
            password = "Demo1234!"
        });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);

        var auth = await login.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);
        Assert.NotNull(auth);
        Assert.False(string.IsNullOrWhiteSpace(auth.AccessToken));

        var productsResponse = await _client.GetAsync("/api/v1/products");
        var products = await productsResponse.Content.ReadFromJsonAsync<List<ProductResponse>>(JsonOptions);
        Assert.NotNull(products);
        var productId = products.First().Id;

        using var orderRequest = new HttpRequestMessage(HttpMethod.Post, "/api/v1/orders");
        orderRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);
        orderRequest.Content = JsonContent.Create(new
        {
            items = new[] { new { productId, quantity = 1 } }
        });

        var orderResponse = await _client.SendAsync(orderRequest);
        Assert.Equal(HttpStatusCode.Created, orderResponse.StatusCode);
    }

    private sealed record ProductResponse(Guid Id, string Name, string Sku, decimal Price);
    private sealed record AuthResponse(Guid CustomerId, string Email, string DisplayName, string AccessToken);
}
