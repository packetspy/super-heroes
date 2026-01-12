using Microsoft.AspNetCore.Mvc;
using SuperHero.Application.DTOs;
using SuperHero.Application.Interfaces;

namespace SuperHero.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class HeroesController(IHeroService heroService) : ControllerBase
{
    private readonly IHeroService _heroService = heroService;

    /// <summary>
    /// Get all heroes
    /// </summary>
    /// <returns>List of heroes</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<HeroDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> GetAll()
    {
        var heroes = await _heroService.GetAllHeroesAsync();
        if (!heroes.Any())
            return NoContent();

        return Ok(heroes);
    }

    /// <summary>
    /// Get hero by ID
    /// </summary>
    /// <param name="id">Hero ID</param>
    /// <returns>Hero information</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(HeroDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var hero = await _heroService.GetHeroByIdAsync(id);
        if (hero == null)
            return NotFound(new { message = $"Hero with ID {id} not found." });

        return Ok(hero);
    }

    /// <summary>
    /// Create a new hero
    /// </summary>
    /// <param name="createHeroDto">Hero data</param>
    /// <returns>Created hero</returns>
    [HttpPost]
    [ProducesResponseType(typeof(HeroDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateHeroDto createHeroDto)
    {
        try
        {
            var hero = await _heroService.CreateHeroAsync(createHeroDto);
            return CreatedAtAction(nameof(GetById), new { id = hero.Id }, hero);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Update an existing hero
    /// </summary>
    /// <param name="id">Hero ID</param>
    /// <param name="updateHeroDto">Updated hero data</param>
    /// <returns>Updated hero</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(HeroDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateHeroDto updateHeroDto)
    {
        try
        {
            var updatedHero = await _heroService.UpdateHeroAsync(id, updateHeroDto);
            if (updatedHero == null)
                return NotFound(new { message = $"Hero with ID {id} not found." });

            return Ok(updatedHero);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Delete a hero
    /// </summary>
    /// <param name="id">Hero ID</param>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _heroService.DeleteHeroAsync(id);
        if (!deleted)
            return NotFound(new { message = $"Hero with ID {id} not found." });

        return NoContent();
    }

    /// <summary>
    /// Get all superpowers
    /// </summary>
    /// <returns>List of superpowers</returns>
    [HttpGet("superpowers")]
    [ProducesResponseType(typeof(IEnumerable<SuperpowerDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSuperpowers()
    {
        var superpowers = await _heroService.GetAllSuperpowersAsync();
        return Ok(superpowers);
    }
}