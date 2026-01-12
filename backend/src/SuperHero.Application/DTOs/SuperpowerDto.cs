using SuperHero.Domain.Entities;

namespace SuperHero.Application.DTOs;

public class SuperpowerDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public static SuperpowerDto MapToDto(Superpower superpower)
    {
        return new SuperpowerDto
        {
            Id = superpower.Id,
            Name = superpower.Name,
            Description = superpower.Description
        };
    }
}
