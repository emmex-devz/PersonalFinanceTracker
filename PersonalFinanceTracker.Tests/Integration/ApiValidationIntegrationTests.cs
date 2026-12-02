
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Xunit;

namespace PersonalFinanceTracker.Tests.Integration;

public class ApiValidationIntegrationTests
{
    private static StringContent Json(string json)
    {
        return new StringContent(
            json,
            Encoding.UTF8,
            "application/json");
    }

    private static HttpClient CreateAuthenticatedClient(
        CustomWebApplicationFactory factory)
    {
        var client = factory.CreateClient();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Test");

        return client;
    }

    [Theory]
    [InlineData("{\"name\":\"   \",\"type\":\"Income\"}")]
    [InlineData("{\"name\":\"Transport\",\"type\":\"Invalid\"}")]
    public async Task CreateCategory_WithInvalidData_ReturnsBadRequest(
        string requestBody)
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = CreateAuthenticatedClient(factory);
        using var content = Json(requestBody);

        var response = await client.PostAsync(
            "/api/Category", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("{\"title\":\"   \",\"amount\":100,\"type\":\"Income\",\"categoryId\":1,\"transactionDate\":\"2026-12-02T00:00:00Z\"}")]
    [InlineData("{\"title\":\"Salary\",\"amount\":0,\"type\":\"Income\",\"categoryId\":1,\"transactionDate\":\"2026-12-02T00:00:00Z\"}")]
    [InlineData("{\"title\":\"Salary\",\"amount\":-100,\"type\":\"Income\",\"categoryId\":1,\"transactionDate\":\"2026-12-02T00:00:00Z\"}")]
    [InlineData("{\"title\":\"Salary\",\"amount\":100,\"type\":\"Transfer\",\"categoryId\":1,\"transactionDate\":\"2026-12-02T00:00:00Z\"}")]
    [InlineData("{\"title\":\"Salary\",\"amount\":100,\"type\":\"Income\",\"categoryId\":0,\"transactionDate\":\"2026-12-02T00:00:00Z\"}")]
    [InlineData("{\"title\":\"Salary\",\"amount\":100,\"type\":\"Income\",\"categoryId\":1,\"transactionDate\":\"0001-01-01T00:00:00Z\"}")]
    public async Task CreateTransaction_WithInvalidData_ReturnsBadRequest(
        string requestBody)
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = CreateAuthenticatedClient(factory);
        using var content = Json(requestBody);

        var response = await client.PostAsync(
            "/api/Transaction", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("{\"title\":\"   \",\"amount\":100,\"type\":\"Income\",\"categoryId\":1,\"transactionDate\":\"2026-12-02T00:00:00Z\"}")]
    [InlineData("{\"title\":\"Salary\",\"amount\":0,\"type\":\"Income\",\"categoryId\":1,\"transactionDate\":\"2026-12-02T00:00:00Z\"}")]
    [InlineData("{\"title\":\"Salary\",\"amount\":100,\"type\":\"Income\",\"categoryId\":0,\"transactionDate\":\"2026-12-02T00:00:00Z\"}")]
    [InlineData("{\"title\":\"Salary\",\"amount\":100,\"type\":\"Income\",\"categoryId\":1,\"transactionDate\":\"0001-01-01T00:00:00Z\"}")]
    public async Task UpdateTransaction_WithInvalidData_ReturnsBadRequest(
        string requestBody)
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = CreateAuthenticatedClient(factory);
        using var content = Json(requestBody);

        var response = await client.PutAsync(
            "/api/Transaction/1", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("{\"fullName\":\"   \",\"email\":\"test@example.com\",\"password\":\"Password123\"}")]
    [InlineData("{\"fullName\":\"Test User\",\"email\":\"invalid-email\",\"password\":\"Password123\"}")]
    [InlineData("{\"fullName\":\"Test User\",\"email\":\"test@example.com\",\"password\":\"short\"}")]
    public async Task Register_WithInvalidData_ReturnsBadRequest(
        string requestBody)
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();
        using var content = Json(requestBody);

        var response = await client.PostAsync(
            "/api/Auth/register", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
