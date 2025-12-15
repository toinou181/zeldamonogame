using System;
using System.Collections.Generic;
using System.Linq;

namespace PokemonGame.Models;

public class Pokemon
{
    public string Name { get; set; }
    public PokemonType Type { get; set; }
    public int Level { get; set; }
    
    // Base stats
    public int MaxHP { get; set; }
    public int Attack { get; set; }
    public int Defense { get; set; }
    public int Speed { get; set; }
    
    // Current stats
    public int CurrentHP { get; set; }
    
    public List<Move> Moves { get; set; }
    public bool IsFainted => CurrentHP <= 0;
    
    public Pokemon(string name, PokemonType type, int level, int hp, int attack, int defense, int speed, List<Move> moves)
    {
        Name = name;
        Type = type;
        Level = level;
        MaxHP = hp;
        Attack = attack;
        Defense = defense;
        Speed = speed;
        CurrentHP = hp;
        Moves = moves.Select(m => m.Clone()).ToList();
    }

    public void TakeDamage(int damage)
    {
        CurrentHP = Math.Max(0, CurrentHP - damage);
    }

    public void Heal(int amount)
    {
        CurrentHP = Math.Min(MaxHP, CurrentHP + amount);
    }

    public Pokemon Clone()
    {
        return new Pokemon(Name, Type, Level, MaxHP, Attack, Defense, Speed, Moves)
        {
            CurrentHP = CurrentHP
        };
    }
}
