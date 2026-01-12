using Microsoft.AspNetCore.Mvc;
using Moq;
using SuperHero.Api.Controllers;
using SuperHero.Application.DTOs;
using SuperHero.Application.Interfaces;

namespace SuperHero.Test.Controller;

public class HeroControllerTests
{
    private readonly Mock<IHeroService> _heroServiceMock;
    private readonly HeroesController _controller;

    public HeroControllerTests()
    {
        _heroServiceMock = new Mock<IHeroService>();
        _controller = new HeroesController(_heroServiceMock.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsOkResult_WhenHeroesExist()
    {
        // Arrange
        var heroes = new List<HeroDto>
        {
            new() { Id = 1, Name = "Superman", Superpowers = [] },
            new() { Id = 2, Name = "Batman", Superpowers = [] }
        };
        _heroServiceMock.Setup(s => s.GetAllHeroesAsync()).ReturnsAsync(heroes);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedHeroes = Assert.IsAssignableFrom<IEnumerable<HeroDto>>(okResult.Value);
        Assert.Equal(2, returnedHeroes.Count());
    }

    [Fact]
    public async Task GetAll_ReturnsNoContent_WhenNoHeroesExist()
    {
        // Arrange
        _heroServiceMock.Setup(s => s.GetAllHeroesAsync()).ReturnsAsync([]);

        // Act
        var result = await _controller.GetAll();

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task GetById_ReturnsOkResult_WhenHeroExists()
    {
        // Arrange
        var heroId = 1;
        var hero = new HeroDto { Id = heroId, Name = "Superman", Superpowers = [] };
        _heroServiceMock.Setup(s => s.GetHeroByIdAsync(heroId)).ReturnsAsync(hero);

        // Act
        var result = await _controller.GetById(heroId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedHero = Assert.IsType<HeroDto>(okResult.Value);
        Assert.Equal(heroId, returnedHero.Id);
        Assert.Equal("Superman", returnedHero.Name);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenHeroDoesNotExist()
    {
        // Arrange
        var heroId = 999;
        _heroServiceMock.Setup(s => s.GetHeroByIdAsync(heroId)).ReturnsAsync((HeroDto?)null);

        // Act
        var result = await _controller.GetById(heroId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.NotNull(notFoundResult.Value);
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtAction_WhenHeroIsValid()
    {
        // Arrange
        var createHeroDto = new CreateHeroDto { Name = "Wonder Woman", SuperpowerIds = [1, 2] };
        var createdHero = new HeroDto { Id = 1, Name = "Wonder Woman", Superpowers = [] };
        _heroServiceMock.Setup(s => s.CreateHeroAsync(createHeroDto)).ReturnsAsync(createdHero);

        // Act
        var result = await _controller.Create(createHeroDto);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(_controller.GetById), createdResult.ActionName);
        Assert.Equal(1, createdResult.RouteValues?["id"]);
        var returnedHero = Assert.IsType<HeroDto>(createdResult.Value);
        Assert.Equal("Wonder Woman", returnedHero.Name);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenArgumentExceptionIsThrown()
    {
        // Arrange
        var createHeroDto = new CreateHeroDto { Name = "", SuperpowerIds = [] };
        _heroServiceMock.Setup(s => s.CreateHeroAsync(createHeroDto))
            .ThrowsAsync(new ArgumentException("Hero name is required."));

        // Act
        var result = await _controller.Create(createHeroDto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(badRequestResult.Value);
    }

    [Fact]
    public async Task Update_ReturnsOkResult_WhenHeroIsUpdatedSuccessfully()
    {
        // Arrange
        var heroId = 1;
        var updateHeroDto = new UpdateHeroDto { Name = "Updated Hero", SuperpowerIds = [1] };
        var updatedHero = new HeroDto { Id = heroId, Name = "Updated Hero", Superpowers = [] };
        _heroServiceMock.Setup(s => s.UpdateHeroAsync(heroId, updateHeroDto)).ReturnsAsync(updatedHero);

        // Act
        var result = await _controller.Update(heroId, updateHeroDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedHero = Assert.IsType<HeroDto>(okResult.Value);
        Assert.Equal("Updated Hero", returnedHero.Name);
    }

    [Fact]
    public async Task Update_ReturnsNotFound_WhenHeroDoesNotExist()
    {
        // Arrange
        var heroId = 999;
        var updateHeroDto = new UpdateHeroDto { Name = "Updated Hero", SuperpowerIds = [] };
        _heroServiceMock.Setup(s => s.UpdateHeroAsync(heroId, updateHeroDto)).ReturnsAsync((HeroDto?)null);

        // Act
        var result = await _controller.Update(heroId, updateHeroDto);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.NotNull(notFoundResult.Value);
    }

    [Fact]
    public async Task Update_ReturnsBadRequest_WhenArgumentExceptionIsThrown()
    {
        // Arrange
        var heroId = 1;
        var updateHeroDto = new UpdateHeroDto { Name = "", SuperpowerIds = [] };
        _heroServiceMock.Setup(s => s.UpdateHeroAsync(heroId, updateHeroDto))
            .ThrowsAsync(new ArgumentException("Hero name is required."));

        // Act
        var result = await _controller.Update(heroId, updateHeroDto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(badRequestResult.Value);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenHeroIsDeletedSuccessfully()
    {
        // Arrange
        var heroId = 1;
        _heroServiceMock.Setup(s => s.DeleteHeroAsync(heroId)).ReturnsAsync(true);

        // Act
        var result = await _controller.Delete(heroId);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenHeroDoesNotExist()
    {
        // Arrange
        var heroId = 999;
        _heroServiceMock.Setup(s => s.DeleteHeroAsync(heroId)).ReturnsAsync(false);

        // Act
        var result = await _controller.Delete(heroId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.NotNull(notFoundResult.Value);
    }

    [Fact]
    public async Task GetSuperpowers_ReturnsOkResult_WithListOfSuperpowers()
    {
        // Arrange
        var superpowers = new List<SuperpowerDto>
        {
            new() { Id = 1, Name = "Flight" },
            new() { Id = 2, Name = "Super Strength" }
        };
        _heroServiceMock.Setup(s => s.GetAllSuperpowersAsync()).ReturnsAsync(superpowers);

        // Act
        var result = await _controller.GetSuperpowers();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedSuperpowers = Assert.IsAssignableFrom<IEnumerable<SuperpowerDto>>(okResult.Value);
        Assert.Equal(2, returnedSuperpowers.Count());
    }
}
