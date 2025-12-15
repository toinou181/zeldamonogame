using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using PokemonGame.Models;

namespace PokemonGame.Systems;

public class Player
{
    public Vector2 Position { get; set; }
    public List<Pokemon> Party { get; set; }
    public Pokemon ActivePokemon => Party.FirstOrDefault(p => !p.IsFainted);
    
    public Player()
    {
        Position = new Vector2(400, 300);
        Party = new List<Pokemon>();
    }
    
    public void AddPokemon(Pokemon pokemon)
    {
        if (Party.Count < 6)
            Party.Add(pokemon);
    }
    
    public bool HasAlivePokemon()
    {
        return Party.Any(p => !p.IsFainted);
    }
}
