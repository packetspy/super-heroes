using Moq;
using SuperHero.Application.DTOs;
using SuperHero.Application.Repositories;
using SuperHero.Application.Services;
using SuperHero.Domain.Entities;

namespace SuperHero.Test.Service;

public class HeroServiceTests
{
    private readonly Mock<IHeroRepository> _heroRepositoryMock;
    private readonly Mock<ISuperpowerRepository> _superpowerRepositoryMock;
    private readonly HeroService _heroService;

    public HeroServiceTests()
    {
        _heroRepositoryMock = new Mock<IHeroRepository>();
        _superpowerRepositoryMock = new Mock<ISuperpowerRepository>();

        _heroService = new HeroService(
            _heroRepositoryMock.Object,
            _superpowerRepositoryMock.Object);
    }

    [Fact]
    public async Task GetAllHeroesAsync_ReturnsHeroes()
    {
        // Arrange
        var heroes = new List<Hero>
        {
            new() { Id = 1, Name = "Clark Kent", HeroName = "Superman" }
        };
        _heroRepositoryMock.Setup(repo => repo.GetAllAsync()).ReturnsAsync(heroes);

        // Act
        var result = await _heroService.GetAllHeroesAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("Superman", result.First().HeroName);
    }

    [Fact]
    public async Task GetHeroByIdAsync_ExistingId_ReturnsHero()
    {
        // Arrange
        var hero = new Hero { Id = 1, Name = "Bruce Wayne", HeroName = "Batman" };
        _heroRepositoryMock.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(hero);

        // Act
        var result = await _heroService.GetHeroByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Batman", result.HeroName);
    }

    [Fact]
    public async Task CreateHeroAsync_ValidData_CreatesHero()
    {
        // Arrange
        var createDto = new CreateHeroDto
        {
            Name = "Peter Parker",
            HeroName = "Spider-Man",
            BirthDate = new DateTime(2001, 8, 10),
            Height = 1.78f,
            Weight = 76.2f,
            SuperpowerIds = [1, 5]
        };

        var superpowers = new List<Superpower>
        {
            new() { Id = 1, Name = "Super Strength" },
            new() { Id = 5, Name = "Super Speed" }
        };

        _heroRepositoryMock.Setup(repo => repo.HeroNameExistsAsync("Spider-Man", null)).ReturnsAsync(false);
        _heroRepositoryMock.Setup(repo => repo.CreateAsync(It.IsAny<Hero>())).ReturnsAsync((Hero hero) =>
        {
            hero.Id = 1; // Simulate created hero ID
            return hero;
        });
        _superpowerRepositoryMock.Setup(repo => repo.GetByIdsAsync(It.IsAny<IEnumerable<int>>()))
            .ReturnsAsync(superpowers);

        // Act
        var result = await _heroService.CreateHeroAsync(createDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Spider-Man", result.HeroName);
        Assert.Equal(2, result.Superpowers.Count);
    }

    [Fact]
    public async Task DeleteHeroAsync_ExistingId_ReturnsTrue()
    {
        // Arrange
        var hero = new Hero { Id = 1, HeroName = "Test Hero" };
        _heroRepositoryMock.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(hero);

        // Act
        var result = await _heroService.DeleteHeroAsync(1);

        // Assert
        Assert.True(result);
    }
}