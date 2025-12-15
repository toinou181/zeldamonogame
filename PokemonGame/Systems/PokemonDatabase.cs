using System;
using System.Collections.Generic;
using PokemonGame.Models;

namespace PokemonGame.Systems;

public static class PokemonDatabase
{
    private static Random _random = new Random();
    
    public static List<Move> GetStarterMoves(PokemonType type)
    {
        var moves = new List<Move>();
        
        switch (type)
        {
            case PokemonType.Fire:
                moves.Add(new Move("Ember", PokemonType.Fire, MoveType.Special, 40, 100, 25));
                moves.Add(new Move("Scratch", PokemonType.Normal, MoveType.Physical, 40, 100, 35));
                break;
            case PokemonType.Water:
                moves.Add(new Move("Water Gun", PokemonType.Water, MoveType.Special, 40, 100, 25));
                moves.Add(new Move("Tackle", PokemonType.Normal, MoveType.Physical, 40, 100, 35));
                break;
            case PokemonType.Grass:
                moves.Add(new Move("Vine Whip", PokemonType.Grass, MoveType.Physical, 45, 100, 25));
                moves.Add(new Move("Tackle", PokemonType.Normal, MoveType.Physical, 40, 100, 35));
                break;
            default:
                moves.Add(new Move("Tackle", PokemonType.Normal, MoveType.Physical, 40, 100, 35));
                break;
        }
        
        return moves;
    }
    
    public static Pokemon CreateStarterPokemon(string name, PokemonType type)
    {
        var moves = GetStarterMoves(type);
        return new Pokemon(name, type, 5, 20, 10, 10, 10, moves);
    }
    
    public static Pokemon GetRandomWildPokemon()
    {
        var pokemonTypes = new[]
        {
            (Name: "Rattata", Type: PokemonType.Normal, HP: 15, Atk: 8, Def: 7, Spd: 12),
            (Name: "Pidgey", Type: PokemonType.Flying, HP: 16, Atk: 7, Def: 6, Spd: 11),
            (Name: "Caterpie", Type: PokemonType.Bug, HP: 18, Atk: 6, Def: 8, Spd: 8),
            (Name: "Weedle", Type: PokemonType.Bug, HP: 16, Atk: 7, Def: 6, Spd: 9),
            (Name: "Zubat", Type: PokemonType.Flying, HP: 17, Atk: 7, Def: 6, Spd: 10)
        };
        
        var chosen = pokemonTypes[_random.Next(pokemonTypes.Length)];
        var level = _random.Next(2, 6);
        
        var moves = GetStarterMoves(chosen.Type);
        return new Pokemon(chosen.Name, chosen.Type, level, chosen.HP, chosen.Atk, chosen.Def, chosen.Spd, moves);
    }
}
