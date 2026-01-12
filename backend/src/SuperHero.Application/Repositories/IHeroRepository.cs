using SuperHero.Domain.Entities;

namespace SuperHero.Application.Repositories;

public interface IHeroRepository
{
    Task<IEnumerable<Hero>> GetAllAsync();
    Task<Hero?> GetByIdAsync(int id);
    Task<Hero?> GetByHeroNameAsync(string heroName);
    Task<Hero> CreateAsync(Hero hero);
    Task UpdateAsync(Hero hero);
    Task DeleteAsync(Hero hero);
    Task<bool> HeroExistsAsync(int id);
    Task<bool> HeroNameExistsAsync(string heroName, int? excludeId = null);
}
