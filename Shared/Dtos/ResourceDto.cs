using Data;
using Data.Entities;

namespace Shared.Dtos;

public class ResourceDto
{
    public string? Name { get; set; }
    public string ResourceType { get; set; }
    public int? ResourceTypeId { get; set; }
    public string? Description { get; set; }
    public string? Url { get; set; }
    public string? Notes { get; set; }
    public int? CountyId { get; set; }
    public string? CountyName { get; set; }
    public int? StateId { get; set; }
    public string? StateName { get; set; }
    public int? CountryId { get; set; }
    public string? CountryName { get; set; }
    public DateTime? CreatedOn { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public ResourceDto() { }
    public ResourceDto(Resource resource)
    {
        (Name, Description, Url, Notes, CreatedOn, ModifiedOn) =
            (resource.Name, resource.Description, resource.Url, resource.Notes, resource.CreatedOn, resource.ModifiedOn);
        
        if (resource.Country != null)
        {
            CountryName = resource.Country.Name;
            CountryId = resource.Country.Id;
        }
        
        if (resource.County != null)
        {
            CountyName = resource.County.Name;
            CountyId = resource.County.Id;
        }
        
        if (resource.State != null)
        {
            StateName = resource.State.Name;
            StateId = resource.State.Id;
        }
        
        if (resource.ResourceType != null)
        {
            ResourceType = resource.ResourceType.Name;
            ResourceTypeId = resource.ResourceType.Id;
        }
    }
}