using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperHero.Domain.Entities;

public class HeroSuperpower
{
    public int HeroId { get; set; }
    public Hero Hero { get; set; } = null!;

    public int SuperpowerId { get; set; }
    public Superpower Superpower { get; set; } = null!;
}
