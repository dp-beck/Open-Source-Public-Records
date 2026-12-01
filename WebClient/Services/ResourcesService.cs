using System.Text.Json;
using System.Text.Json.Serialization;
using Shared.Dtos;

namespace WebClient.Services;

public class ResourcesService : IResourcesService
{
    private readonly HttpClient _httpClient;

    private readonly JsonSerializerOptions _jsonSerializerOptions =
        new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            ReferenceHandler = ReferenceHandler.Preserve
        };

    public ResourcesService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<ResourceDto>?> GetAllResourcesAsync()
    {

        var resourcesResponse = await _httpClient.GetAsync("resources/");

        resourcesResponse.EnsureSuccessStatusCode();

        var recordsJson = await resourcesResponse.Content.ReadAsStringAsync();
        var resourceDtos = JsonSerializer.Deserialize<IEnumerable<ResourceDto>>(recordsJson, _jsonSerializerOptions);

        return resourceDtos;
    }
}