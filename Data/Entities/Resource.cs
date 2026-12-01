using System;
using System.ComponentModel.DataAnnotations;

namespace Data.Entities;

public class Resource
{
    public int Id { get; set; }
    [MaxLength(500)]
    [Required]
    public string Name { get; set; } = string.Empty;
    public ResourceType? ResourceType { get; set; }
    public int? ResourceTypeId { get; set; }
    [MaxLength(1000)]
    public string? Description { get; set; } 
    [MaxLength(500)]
    [Url]
    public string? Url { get; set; } 
    [MaxLength(1000)]
    public string? Notes { get; set; } 
    public int? CountyId { get; set; }
    public County? County { get; set; }
    public int? StateId { get; set; }
    public State? State { get; set; }
    public int? CountryId { get; set; }
    public Country? Country { get; set; }
    public DateTime? CreatedOn { get; set; }
    public DateTime? ModifiedOn { get; set; }
}