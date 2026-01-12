using SuperHero.Domain.Entities;

namespace SuperHero.Application.DTOs;

public class HeroDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string HeroName { get; set; } = string.Empty;
    public string BirthDate { get; set; } = string.Empty;
    public float Height { get; set; }
    public float Weight { get; set; }
    public List<SuperpowerDto> Superpowers { get; set; } = [];

    public static HeroDto MapToDto(Hero hero)
    {
        return new HeroDto
        {
            Id = hero.Id,
            Name = hero.Name,
            HeroName = hero.HeroName,
            BirthDate = hero.BirthDate.ToString("yyyy-MM-dd"),
            Height = hero.Height,
            Weight = hero.Weight,
            Superpowers = hero.HeroSuperpowers
                .Select(hs => SuperpowerDto.MapToDto(hs.Superpower))
                .ToList()
        };
    }
}

public class CreateHeroDto
{
    public string Name { get; set; } = string.Empty;
    public string HeroName { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public float Height { get; set; }
    public float Weight { get; set; }
    public List<int> SuperpowerIds { get; set; } = [];

    public static Hero MapToentity(CreateHeroDto createHeroDto)
    {
        return new Hero
        {
            Name = createHeroDto.Name,
            HeroName = createHeroDto.HeroName,
            BirthDate = createHeroDto.BirthDate,
            Height = createHeroDto.Height,
            Weight = createHeroDto.Weight,
        };
    }
}

public class UpdateHeroDto
{
    public string Name { get; set; } = string.Empty;
    public string HeroName { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public float Height { get; set; }
    public float Weight { get; set; }
    public List<int> SuperpowerIds { get; set; } = [];

    public Hero MapToentity()
    {
        return new Hero
        {
            Name = this.Name,
            HeroName = this.HeroName,
            BirthDate = this.BirthDate,
            Height = this.Height,
            Weight = this.Weight
        };
    }
}