using System;
using PokemonGame.Models;

namespace PokemonGame.Systems;

public class BattleSystem
{
    private Random _random = new Random();
    
    public int CalculateDamage(Pokemon attacker, Pokemon defender, Move move)
    {
        if (_random.Next(100) >= move.Accuracy)
            return 0; // Miss
        
        if (move.MoveType == MoveType.Status)
            return 0;
        
        // Simple damage calculation
        float typeEffectiveness = GetTypeEffectiveness(move.Type, defender.Type);
        float attackStat = move.MoveType == MoveType.Physical ? attacker.Attack : attacker.Attack;  // Special attack would use different stat
        float defenseStat = move.MoveType == MoveType.Physical ? defender.Defense : defender.Defense;  // Special defense would use different stat
        
        // Note: In a full implementation, Pokemon would have separate Special Attack and Special Defense stats
        // For this simplified version, we use the same Attack/Defense for both physical and special moves
        
        float damage = ((2 * attacker.Level / 5 + 2) * move.Power * (attackStat / defenseStat) / 50 + 2);
        damage *= typeEffectiveness;
        
        // Random factor (0.85 to 1.0)
        damage *= 0.85f + (float)(_random.NextDouble() * 0.15);
        
        return Math.Max(1, (int)damage);
    }
    
    public float GetTypeEffectiveness(PokemonType attackType, PokemonType defenseType)
    {
        // Simplified type chart
        if (attackType == PokemonType.Fire && defenseType == PokemonType.Grass) return 2.0f;
        if (attackType == PokemonType.Fire && defenseType == PokemonType.Water) return 0.5f;
        if (attackType == PokemonType.Water && defenseType == PokemonType.Fire) return 2.0f;
        if (attackType == PokemonType.Water && defenseType == PokemonType.Grass) return 0.5f;
        if (attackType == PokemonType.Grass && defenseType == PokemonType.Water) return 2.0f;
        if (attackType == PokemonType.Grass && defenseType == PokemonType.Fire) return 0.5f;
        if (attackType == PokemonType.Electric && defenseType == PokemonType.Water) return 2.0f;
        if (attackType == PokemonType.Electric && defenseType == PokemonType.Flying) return 2.0f;
        
        return 1.0f; // Normal effectiveness
    }
    
    public string GetEffectivenessMessage(float effectiveness)
    {
        if (effectiveness > 1.0f) return "It's super effective!";
        if (effectiveness < 1.0f) return "It's not very effective...";
        return "";
    }
}
