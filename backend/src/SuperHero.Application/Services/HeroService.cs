using SuperHero.Application.DTOs;
using SuperHero.Application.Interfaces;
using SuperHero.Application.Repositories;
using SuperHero.Domain.Entities;

namespace SuperHero.Application.Services;

public class HeroService(
    IHeroRepository heroRepository,
    ISuperpowerRepository superpowerRepository) : IHeroService
{
    private readonly IHeroRepository _heroRepository = heroRepository;
    private readonly ISuperpowerRepository _superpowerRepository = superpowerRepository;

    public async Task<IEnumerable<HeroDto>> GetAllHeroesAsync()
    {
        var heroes = await _heroRepository.GetAllAsync();
        return heroes.Select(HeroDto.MapToDto);
    }

    public async Task<HeroDto?> GetHeroByIdAsync(int id)
    {
        var hero = await _heroRepository.GetByIdAsync(id);

        if (hero == null)
            return null;

        return HeroDto.MapToDto(hero);
    }

    public async Task<HeroDto> CreateHeroAsync(CreateHeroDto createHeroDto)
    {
        // Check if hero name already exists
        if (await _heroRepository.HeroNameExistsAsync(createHeroDto.HeroName))
            throw new ArgumentException($"Hero with name '{createHeroDto.HeroName}' already exists.");

        // Validate superpowers exist
        var superpowers = await _superpowerRepository.GetByIdsAsync(createHeroDto.SuperpowerIds);
        if (superpowers.Count() != createHeroDto.SuperpowerIds.Count)
            throw new ArgumentException("One or more superpower IDs are invalid.");

        // Create hero entity
        var hero = CreateHeroDto.MapToentity(createHeroDto);

        // Add superpower relationships
        foreach (var superpower in superpowers)
        {
            hero.HeroSuperpowers.Add(new HeroSuperpower
            {
                Superpower = superpower
            });
        }

        // Save hero
        var createdHero = await _heroRepository.CreateAsync(hero);
        return HeroDto.MapToDto(createdHero);
    }

    public async Task<HeroDto?> UpdateHeroAsync(int id, UpdateHeroDto updateHeroDto)
    {
        var existingHero = await _heroRepository.GetByIdAsync(id);
        if (existingHero == null)
            return null;

        // Check if hero name already exists (excluding current hero)
        if (await _heroRepository.HeroNameExistsAsync(updateHeroDto.HeroName, id))
            throw new ArgumentException($"Hero with name '{updateHeroDto.HeroName}' already exists.");

        // Validate superpowers exist
        var superpowers = await _superpowerRepository.GetByIdsAsync(updateHeroDto.SuperpowerIds);
        if (superpowers.Count() != updateHeroDto.SuperpowerIds.Count)
            throw new ArgumentException("One or more superpower IDs are invalid.");

        // Update hero properties
        existingHero.Name = updateHeroDto.Name;
        existingHero.HeroName = updateHeroDto.HeroName;
        existingHero.BirthDate = updateHeroDto.BirthDate;
        existingHero.Height = updateHeroDto.Height;
        existingHero.Weight = updateHeroDto.Weight;

        // Update superpower relationships
        existingHero.HeroSuperpowers.Clear();
        foreach (var superpower in superpowers)
        {
            existingHero.HeroSuperpowers.Add(new HeroSuperpower
            {
                HeroId = existingHero.Id,
                SuperpowerId = superpower.Id
            });
        }

        await _heroRepository.UpdateAsync(existingHero);
        return HeroDto.MapToDto(existingHero);
    }

    public async Task<bool> DeleteHeroAsync(int id)
    {
        var hero = await _heroRepository.GetByIdAsync(id);
        if (hero == null)
            return false;

        await _heroRepository.DeleteAsync(hero);
        return true;
    }

    public async Task<IEnumerable<SuperpowerDto>> GetAllSuperpowersAsync()
    {
        var superpowers = await _superpowerRepository.GetAllAsync();
        return superpowers.Select(SuperpowerDto.MapToDto);
    }
}
