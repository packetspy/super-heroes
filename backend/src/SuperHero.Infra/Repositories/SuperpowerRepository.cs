using Microsoft.EntityFrameworkCore;
using SuperHero.Application.Repositories;
using SuperHero.Domain.Entities;
using SuperHero.Infra.Data;

namespace SuperHero.Infra.Repositories;

public class SuperpowerRepository(ApplicationDbContext context) : ISuperpowerRepository
{
    private readonly ApplicationDbContext _context = context;

    public async Task<IEnumerable<Superpower>> GetAllAsync()
    {
        return await _context.Superpowers.ToListAsync();
    }

    public async Task<Superpower?> GetByIdAsync(int id)
    {
        return await _context.Superpowers.FindAsync(id);
    }

    public async Task<IEnumerable<Superpower>> GetByIdsAsync(IEnumerable<int> ids)
    {
        return await _context.Superpowers
            .Where(s => ids.Contains(s.Id))
            .ToListAsync();
    }
}
