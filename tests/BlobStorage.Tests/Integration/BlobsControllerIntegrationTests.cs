using BlobStorage.Core.DTOs;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Xunit;

namespace BlobStorage.Tests.Integration;

public class BlobsControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public BlobsControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "dev-token-12345");
    }

    [Fact]
    public async Task PostBlob_WithValidData_ReturnsCreated()
    {
        var request = new StoreBlobRequest
        {
            Id = $"integration-test-{Guid.NewGuid()}",
            Data = Convert.ToBase64String(Encoding.UTF8.GetBytes("Integration Test Data"))
        };

        var response = await _client.PostAsJsonAsync("/v1/blobs", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task PostBlob_WithoutAuthentication_ReturnsUnauthorized()
    {
        var clientWithoutAuth = _factory.CreateClient();
        var request = new StoreBlobRequest
        {
            Id = "test-id",
            Data = Convert.ToBase64String(Encoding.UTF8.GetBytes("Test"))
        };

        var response = await clientWithoutAuth.PostAsJsonAsync("/v1/blobs", request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task PostBlob_WithInvalidBase64_ReturnsBadRequest()
    {
        var request = new StoreBlobRequest
        {
            Id = "invalid-data-test",
            Data = "not-valid-base64!!!"
        };

        var response = await _client.PostAsJsonAsync("/v1/blobs", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetBlob_WithExistingBlob_ReturnsOk()
    {
        var id = $"get-test-{Guid.NewGuid()}";
        var originalData = "Get Test Data";
        var createRequest = new StoreBlobRequest
        {
            Id = id,
            Data = Convert.ToBase64String(Encoding.UTF8.GetBytes(originalData))
        };
        await _client.PostAsJsonAsync("/v1/blobs", createRequest);

        var response = await _client.GetAsync($"/v1/blobs/{id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var blobResponse = await response.Content.ReadFromJsonAsync<BlobResponse>();
        Assert.NotNull(blobResponse);
        Assert.Equal(id, blobResponse.Id);
        Assert.Equal(createRequest.Data, blobResponse.Data);
        Assert.Equal(originalData.Length.ToString(), blobResponse.Size);
    }

    [Fact]
    public async Task GetBlob_WithNonExistingBlob_ReturnsNotFound()
    {
        var id = "non-existing-blob-12345";

        var response = await _client.GetAsync($"/v1/blobs/{id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetBlob_WithoutAuthentication_ReturnsUnauthorized()
    {
        var clientWithoutAuth = _factory.CreateClient();
        var id = "test-id";

        var response = await clientWithoutAuth.GetAsync($"/v1/blobs/{id}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task PostBlob_DuplicateId_ReturnsConflict()
    {
        var id = $"duplicate-test-{Guid.NewGuid()}";
        var request = new StoreBlobRequest
        {
            Id = id,
            Data = Convert.ToBase64String(Encoding.UTF8.GetBytes("Test"))
        };

        var firstResponse = await _client.PostAsJsonAsync("/v1/blobs", request);
        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);

        var secondResponse = await _client.PostAsJsonAsync("/v1/blobs", request);

        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
    }

    [Fact]
    public async Task HealthCheck_ReturnsOk()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("healthy", content);
    }
}