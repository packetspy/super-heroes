using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SuperHero.Domain.Entities;
using SuperHero.Infra.Data;
using SuperHero.Infra.Repositories;

namespace SuperHero.Test.Repository;

public class HeroRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly HeroRepository _repository;

    public HeroRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        _context = new ApplicationDbContext(options, configuration);
        _repository = new HeroRepository(_context);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllHeroes_WithSuperpowers()
    {
        // Arrange
        var superpower1 = new Superpower { Id = 1, Name = "Flight" };
        var superpower2 = new Superpower { Id = 2, Name = "Super Strength" };

        var hero1 = new Hero { Id = 1, HeroName = "Superman", Name = "Clark Kent" };
        var hero2 = new Hero { Id = 2, HeroName = "Batman", Name = "Bruce Wayne" };

        hero1.HeroSuperpowers =
        [
            new HeroSuperpower { HeroId = 1, SuperpowerId = 1, Superpower = superpower1 }
        ];

        _context.Superpowers.AddRange(superpower1, superpower2);
        _context.Heroes.AddRange(hero1, hero2);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        var heroes = result.ToList();
        Assert.Equal(2, heroes.Count);
        Assert.Contains(heroes, h => h.HeroName == "Superman");
        Assert.Contains(heroes, h => h.HeroName == "Batman");
        Assert.NotNull(heroes.First(h => h.HeroName == "Superman").HeroSuperpowers);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsEmptyList_WhenNoHeroesExist()
    {
        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsHero_WhenHeroExists()
    {
        // Arrange
        var superpower = new Superpower { Id = 1, Name = "Flight" };
        var hero = new Hero
        {
            Id = 1,
            HeroName = "Superman",
            Name = "Clark Kent",
            HeroSuperpowers =
            [
                new HeroSuperpower { HeroId = 1, SuperpowerId = 1, Superpower = superpower }
            ]
        };

        _context.Superpowers.Add(superpower);
        _context.Heroes.Add(hero);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Superman", result.HeroName);
        Assert.Equal("Clark Kent", result.Name);
        Assert.NotNull(result.HeroSuperpowers);
        Assert.Single(result.HeroSuperpowers);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenHeroDoesNotExist()
    {
        // Act
        var result = await _repository.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByHeroNameAsync_ReturnsHero_WhenHeroExists()
    {
        // Arrange
        var hero = new Hero { Id = 1, HeroName = "Superman", Name = "Clark Kent" };
        _context.Heroes.Add(hero);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByHeroNameAsync("Superman");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Superman", result.HeroName);
        Assert.Equal("Clark Kent", result.Name);
    }

    [Fact]
    public async Task GetByHeroNameAsync_ReturnsNull_WhenHeroDoesNotExist()
    {
        // Act
        var result = await _repository.GetByHeroNameAsync("NonExistent");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_AddsHeroToDatabase()
    {
        // Arrange
        var hero = new Hero { HeroName = "Wonder Woman", Name = "Diana Prince" };

        // Act
        var result = await _repository.CreateAsync(hero);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Id > 0);
        Assert.Equal("Wonder Woman", result.HeroName);

        var heroInDb = await _context.Heroes.FindAsync(result.Id);
        Assert.NotNull(heroInDb);
        Assert.Equal("Wonder Woman", heroInDb.HeroName);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesExistingHero()
    {
        // Arrange
        var hero = new Hero { HeroName = "Superman", Name = "Clark Kent" };
        _context.Heroes.Add(hero);
        await _context.SaveChangesAsync();

        // Detach to simulate a new context
        _context.Entry(hero).State = EntityState.Detached;

        var updatedHero = new Hero
        {
            Id = hero.Id,
            HeroName = "Superman",
            Name = "Clark Kent",
        };

        // Act
        await _repository.UpdateAsync(updatedHero);

        // Assert
        var heroInDb = await _context.Heroes.FindAsync(hero.Id);
        Assert.NotNull(heroInDb);
        Assert.Equal("Clark Kent", heroInDb.Name);
    }

    [Fact]
    public async Task DeleteAsync_RemovesHeroFromDatabase()
    {
        // Arrange
        var hero = new Hero { HeroName = "Superman", Name = "Clark Kent" };
        _context.Heroes.Add(hero);
        await _context.SaveChangesAsync();

        // Act
        await _repository.DeleteAsync(hero);

        // Assert
        var heroInDb = await _context.Heroes.FindAsync(hero.Id);
        Assert.Null(heroInDb);
    }

    [Fact]
    public async Task HeroExistsAsync_ReturnsTrue_WhenHeroExists()
    {
        // Arrange
        var hero = new Hero { Id = 1, HeroName = "Superman", Name = "Clark Kent" };
        _context.Heroes.Add(hero);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.HeroExistsAsync(1);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task HeroExistsAsync_ReturnsFalse_WhenHeroDoesNotExist()
    {
        // Act
        var result = await _repository.HeroExistsAsync(999);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task HeroNameExistsAsync_ReturnsTrue_WhenHeroNameExists()
    {
        // Arrange
        var hero = new Hero { Id = 1, HeroName = "Superman", Name = "Clark Kent" };
        _context.Heroes.Add(hero);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.HeroNameExistsAsync("Superman");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task HeroNameExistsAsync_ReturnsFalse_WhenHeroNameDoesNotExist()
    {
        // Act
        var result = await _repository.HeroNameExistsAsync("NonExistent");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task HeroNameExistsAsync_WithExcludeId_ReturnsTrue_WhenHeroNameExistsForDifferentHero()
    {
        // Arrange
        var hero1 = new Hero { Id = 1, HeroName = "Superman", Name = "Clark Kent" };
        var hero2 = new Hero { Id = 2, HeroName = "Batman", Name = "Bruce Wayne" };
        _context.Heroes.AddRange(hero1, hero2);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.HeroNameExistsAsync("Superman", excludeId: 2);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task HeroNameExistsAsync_WithExcludeId_ReturnsFalse_WhenHeroNameExistsOnlyForExcludedHero()
    {
        // Arrange
        var hero = new Hero { Id = 1, HeroName = "Superman", Name = "Clark Kent" };
        _context.Heroes.Add(hero);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.HeroNameExistsAsync("Superman", excludeId: 1);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task HeroNameExistsAsync_WithExcludeId_ReturnsFalse_WhenHeroNameDoesNotExist()
    {
        // Arrange
        var hero = new Hero { Id = 1, HeroName = "Superman", Name = "Clark Kent" };
        _context.Heroes.Add(hero);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.HeroNameExistsAsync("Batman", excludeId: 1);

        // Assert
        Assert.False(result);
    }
}
