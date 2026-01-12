using Microsoft.EntityFrameworkCore;
using SuperHero.Application.Repositories;
using SuperHero.Domain.Entities;
using SuperHero.Infra.Data;

namespace SuperHero.Infra.Repositories;

public class HeroRepository(ApplicationDbContext context) : IHeroRepository
{
    private readonly ApplicationDbContext _context = context;

    public async Task<IEnumerable<Hero>> GetAllAsync()
    {
        return await _context.Heroes
            .Include(h => h.HeroSuperpowers)
            .ThenInclude(hs => hs.Superpower)
            .ToListAsync();
    }

    public async Task<Hero?> GetByIdAsync(int id)
    {
        return await _context.Heroes
            .Include(h => h.HeroSuperpowers)
            .ThenInclude(hs => hs.Superpower)
            .FirstOrDefaultAsync(h => h.Id == id);
    }

    public async Task<Hero?> GetByHeroNameAsync(string heroName)
    {
        return await _context.Heroes
            .FirstOrDefaultAsync(h => h.HeroName == heroName);
    }

    public async Task<Hero> CreateAsync(Hero hero)
    {
        _context.Heroes.Add(hero);
        await _context.SaveChangesAsync();
        return hero;
    }

    public async Task UpdateAsync(Hero hero)
    {
        _context.Entry(hero).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Hero hero)
    {
        _context.Heroes.Remove(hero);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> HeroExistsAsync(int id)
    {
        return await _context.Heroes.AnyAsync(h => h.Id == id);
    }

    public async Task<bool> HeroNameExistsAsync(string heroName, int? excludeId = null)
    {
        if (excludeId.HasValue)
            return await _context.Heroes
                .AnyAsync(h => h.HeroName == heroName && h.Id != excludeId.Value);
        

        return await _context.Heroes.AnyAsync(h => h.HeroName == heroName);
    }
}
