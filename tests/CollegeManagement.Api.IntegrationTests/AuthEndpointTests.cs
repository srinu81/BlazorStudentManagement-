using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Xunit;

namespace CollegeManagement.Api.IntegrationTests;

public class AuthEndpointTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public AuthEndpointTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Protected_endpoint_rejects_anonymous_with_401()
    {
        var response = await _client.GetAsync("/api/courses");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_with_invalid_payload_returns_400()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login",
            new { email = "not-an-email", password = "" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Swagger_document_is_served()
    {
        var response = await _client.GetAsync("/swagger/v1/swagger.json");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
