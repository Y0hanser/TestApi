using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ShopApi.Data;
using ShopApi.Entities; // Ваш namespace из основного проекта

namespace ShopApi.Tests;

public class ProductTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ProductTests(WebApplicationFactory<Program> factory)
    {
        // Настраиваем "виртуальный" сервер с подменой базы данных
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // 1. Удаляем настройку реального PostgreSQL
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));

                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // 2. Добавляем In-Memory базу данных для тестов
                services.AddDbContext<AppDbContext>(options =>
                {
                    options.UseInMemoryDatabase("InMemoryShopDbForTesting");
                });
            });
        });
    }

    [Fact]
    public async Task Post_Product_ShouldReturnCreated()
    {
        // Arrange (Подготовка)
        var client = _factory.CreateClient();
        var newProduct = new { Name = "Test Laptop", Price = 1500.00 };

        // Act (Действие) - отправляем POST запрос
        var response = await client.PostAsJsonAsync("/products", newProduct);

        // Assert (Проверка)
        // Проверяем, что вернулся статус 201 Created
        response.EnsureSuccessStatusCode(); 
        
        // Проверяем, что вернулся созданный объект
        var createdProduct = await response.Content.ReadFromJsonAsync<Product>();
        Assert.NotNull(createdProduct);
        Assert.Equal("Test Laptop", createdProduct.Name);
        Assert.True(createdProduct.Id > 0); // Проверяем, что ID присвоился
    }

    [Fact]
    public async Task Get_Products_ShouldReturnList()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/products");

        // Assert
        response.EnsureSuccessStatusCode();
        var products = await response.Content.ReadFromJsonAsync<List<Product>>();
        Assert.NotNull(products);
    }
}