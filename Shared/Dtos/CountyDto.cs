using Data.Entities;

namespace Shared.Dtos;

public class CountyDto
{
    public string? Name { get; set; }
    public string? FederalCourtDistrictName { get; set; }

    public CountyDto() { }

    public CountyDto(County county)
    {
        Name = county.Name;
        FederalCourtDistrictName = county.FederalCourtDistrictName;
    } 
}