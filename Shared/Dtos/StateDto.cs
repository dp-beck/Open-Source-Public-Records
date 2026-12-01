using Data.Entities;

namespace Shared.Dtos;

public class StateDto
{
    public string? Name { get; set; }

    public StateDto() { }

    public StateDto(State state)
    {
        Name = state.Name;
    }
}