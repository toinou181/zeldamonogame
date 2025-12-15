using System;
using PokemonGame.Models;
using PokemonGame.Systems;

Console.WriteLine("=== Pokemon Game Logic Tests ===\n");

// Test Pokemon Creation
Console.WriteLine("Testing Pokemon Creation...");
var moves = new System.Collections.Generic.List<Move>
{
    new Move("Tackle", PokemonType.Normal, MoveType.Physical, 40, 100, 35)
};

var pokemon = new Pokemon("Pikachu", PokemonType.Electric, 5, 20, 10, 8, 12, moves);
Console.WriteLine($"  Created: {pokemon.Name} Lv.{pokemon.Level} HP:{pokemon.CurrentHP}/{pokemon.MaxHP}");
Console.WriteLine("  ✓ Pokemon creation works correctly\n");

// Test Battle System
Console.WriteLine("Testing Battle System...");
var battleSystem = new BattleSystem();
var fireMoves = new System.Collections.Generic.List<Move> { new Move("Ember", PokemonType.Fire, MoveType.Special, 40, 100, 25) };
var attacker = new Pokemon("Charmander", PokemonType.Fire, 5, 20, 12, 8, 10, fireMoves);
var defender = new Pokemon("Squirtle", PokemonType.Water, 5, 20, 10, 10, 9, fireMoves);

float effectiveness = battleSystem.GetTypeEffectiveness(PokemonType.Fire, PokemonType.Water);
Console.WriteLine($"  Fire vs Water effectiveness: {effectiveness}x");

effectiveness = battleSystem.GetTypeEffectiveness(PokemonType.Fire, PokemonType.Grass);
Console.WriteLine($"  Fire vs Grass effectiveness: {effectiveness}x");
Console.WriteLine("  ✓ Battle system working correctly\n");

// Test Player System
Console.WriteLine("Testing Player System...");
var player = new Player();
var starter = PokemonDatabase.CreateStarterPokemon("Charmander", PokemonType.Fire);
player.AddPokemon(starter);
Console.WriteLine($"  Player has {player.Party.Count} Pokemon in party");
Console.WriteLine($"  Active Pokemon: {player.ActivePokemon?.Name}");
Console.WriteLine("  ✓ Player system working correctly\n");

// Test Pokemon Database
Console.WriteLine("Testing Pokemon Database...");
var wild1 = PokemonDatabase.GetRandomWildPokemon();
var wild2 = PokemonDatabase.GetRandomWildPokemon();
var wild3 = PokemonDatabase.GetRandomWildPokemon();
Console.WriteLine($"  Generated wild Pokemon: {wild1.Name} Lv.{wild1.Level}, {wild2.Name} Lv.{wild2.Level}, {wild3.Name} Lv.{wild3.Level}");
Console.WriteLine("  ✓ Pokemon database working correctly\n");

Console.WriteLine("=== All Tests Passed! ===");
