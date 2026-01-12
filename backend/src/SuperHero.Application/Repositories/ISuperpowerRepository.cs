using SuperHero.Domain.Entities;

namespace SuperHero.Application.Repositories;

public interface ISuperpowerRepository
{
    Task<IEnumerable<Superpower>> GetAllAsync();
    Task<Superpower?> GetByIdAsync(int id);
    Task<IEnumerable<Superpower>> GetByIdsAsync(IEnumerable<int> ids);
}
