using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProductCatalog.Application.DTOs.Auth;
using ProductCatalog.Application.DTOs.Products;
using ProductCatalog.Infrastructure.Data;

namespace ProductCatalog.Api.Tests;

public sealed class AuthAndProductsTests : IClassFixture<AuthAndProductsTests.ProductCatalogFactory>
{
    private readonly ProductCatalogFactory _factory;

    public AuthAndProductsTests(ProductCatalogFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task ProductsEndpoint_WithoutToken_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/v1/products");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task AdminCanCreateAndReadProduct()
    {
        var client = _factory.CreateClient();
        var token = await LoginAsync(client);
        client.DefaultRequestHeaders.Authorization = new("Bearer", token.AccessToken);

        var createResponse = await client.PostAsJsonAsync(
            "/api/v1/products",
            new CreateProductRequest("Enterprise Mouse", new[] { new CreateItemRequest(5) }));

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<ProductDto>();
        Assert.NotNull(created);

        var getResponse = await client.GetAsync($"/api/v1/products/{created!.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    private static async Task<TokenResponse> LoginAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest("admin", "Admin@12345"));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<TokenResponse>())!;
    }

    public sealed class ProductCatalogFactory : WebApplicationFactory<Program>
    {
        private readonly string _databaseName = $"product-catalog-tests-{Guid.NewGuid()}";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
                if (descriptor is not null)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseInMemoryDatabase(_databaseName));
            });
        }
    }
}
