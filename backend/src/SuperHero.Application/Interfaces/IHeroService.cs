using SuperHero.Application.DTOs;

namespace SuperHero.Application.Interfaces;

public interface IHeroService
{
    Task<IEnumerable<HeroDto>> GetAllHeroesAsync();
    Task<HeroDto?> GetHeroByIdAsync(int id);
    Task<HeroDto> CreateHeroAsync(CreateHeroDto createHeroDto);
    Task<HeroDto?> UpdateHeroAsync(int id, UpdateHeroDto updateHeroDto);
    Task<bool> DeleteHeroAsync(int id);
    Task<IEnumerable<SuperpowerDto>> GetAllSuperpowersAsync();
}
