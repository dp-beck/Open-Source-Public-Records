using Shared.Dtos;

namespace WebClient.Services;

public interface IResourcesService
{
    public Task<IEnumerable<ResourceDto>?> GetAllResourcesAsync();
}