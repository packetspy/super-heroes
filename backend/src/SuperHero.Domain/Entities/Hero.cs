namespace SuperHero.Domain.Entities;

public class Hero
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string HeroName { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public float Height { get; set; }
    public float Weight { get; set; }

    // Navigation properties
    public ICollection<HeroSuperpower> HeroSuperpowers { get; set; } = [];
}
