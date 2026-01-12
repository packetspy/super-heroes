using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SuperHero.Domain.Entities;

namespace SuperHero.Infra.Data;


public class ApplicationDbContext : DbContext
{
    private readonly IConfiguration _configuration;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IConfiguration configuration) : base(options)
    {
        _configuration = configuration;
    }

    public DbSet<Hero> Heroes { get; set; }
    public DbSet<Superpower> Superpowers { get; set; }
    public DbSet<HeroSuperpower> HeroSuperpowers { get; set; }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var databaseMode = _configuration.GetSection("DatabaseMode").Value;
        if (databaseMode == "sqlserver")
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlServer(_configuration.GetConnectionString("DefaultConnection"));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Hero entity
        modelBuilder.Entity<Hero>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(120).IsRequired();
            entity.Property(e => e.HeroName).HasMaxLength(120).IsRequired();
            entity.Property(e => e.BirthDate).IsRequired();
            entity.Property(e => e.Height).IsRequired();
            entity.Property(e => e.Weight).IsRequired();

            // Unique constraint for HeroName
            entity.HasIndex(e => e.HeroName).IsUnique();

            // Configure relationships
            entity.HasMany(e => e.HeroSuperpowers)
                  .WithOne(e => e.Hero)
                  .HasForeignKey(e => e.HeroId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Superpower entity
        modelBuilder.Entity<Superpower>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(250).IsRequired();

            entity.HasMany(e => e.HeroSuperpowers)
                  .WithOne(e => e.Superpower)
                  .HasForeignKey(e => e.SuperpowerId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure HeroSuperpower join entity
        modelBuilder.Entity<HeroSuperpower>(entity =>
        {
            entity.HasKey(e => new { e.HeroId, e.SuperpowerId });

            entity.HasOne(e => e.Hero)
                  .WithMany(e => e.HeroSuperpowers)
                  .HasForeignKey(e => e.HeroId);

            entity.HasOne(e => e.Superpower)
                  .WithMany(e => e.HeroSuperpowers)
                  .HasForeignKey(e => e.SuperpowerId);
        });

        // Seed initial data for Superpowers
        modelBuilder.Entity<Superpower>().HasData(
            new Superpower { Id = 1, Name = "Super força", Description = "Habilidade de exercer força física extrema" },
            new Superpower { Id = 2, Name = "Voo", Description = "Habilidade de voar pelo ar" },
            new Superpower { Id = 3, Name = "Invisibilidade", Description = "Habilidade de se tornar invisível" },
            new Superpower { Id = 4, Name = "Telepatia", Description = "Habilidade de ler mentes" },
            new Superpower { Id = 5, Name = "Super Velocidade", Description = "Habilidade de se mover a velocidades incríveis" },
            new Superpower { Id = 6, Name = "Fator de Cura", Description = "Habilidade de se curar rapidamente de ferimentos" },
            new Superpower { Id = 7, Name = "Explosões de Energia", Description = "Habilidade de projetar explosões de energia" },
            new Superpower { Id = 8, Name = "Mudança de Forma", Description = "Habilidade de mudar de forma física" },
            new Superpower { Id = 9, Name = "Telecinese", Description = "Habilidade de mover objetos com a mente" },
            new Superpower { Id = 10, Name = "Manipulação do Tempo", Description = "Habilidade de manipular o tempo" },
            new Superpower { Id = 11, Name = "Inteligência", Description = "Capacidade intelectual excepcional" },
            new Superpower { Id = 12, Name = "Riqueza", Description = "Riqueza e recursos" }
        );

        modelBuilder.Entity<Hero>().HasData(
            new Hero { Id = 1, Name = "Clark Kent", HeroName = "Superman", BirthDate = new DateTime(1938, 6, 1), Height = 191.0f, Weight = 107.0f },
            new Hero { Id = 2, Name = "Diana Prince", HeroName = "Mulher Maravilha", BirthDate = new DateTime(1941, 12, 1), Height = 183.0f, Weight = 74.0f },
            new Hero { Id = 3, Name = "Bruce Wayne", HeroName = "Batman", BirthDate = new DateTime(1939, 5, 1), Height = 188.0f, Weight = 95.0f }
        );

        modelBuilder.Entity<HeroSuperpower>().HasData(
            new HeroSuperpower { HeroId = 1, SuperpowerId = 1 },
            new HeroSuperpower { HeroId = 1, SuperpowerId = 2 },
            new HeroSuperpower { HeroId = 2, SuperpowerId = 1 },
            new HeroSuperpower { HeroId = 2, SuperpowerId = 3 },
            new HeroSuperpower { HeroId = 3, SuperpowerId = 11 },
            new HeroSuperpower { HeroId = 3, SuperpowerId = 12 }
        );
    }
}