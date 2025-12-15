namespace PokemonGame.Models;

public class Move
{
    public string Name { get; set; }
    public PokemonType Type { get; set; }
    public MoveType MoveType { get; set; }
    public int Power { get; set; }
    public int Accuracy { get; set; }
    public int PP { get; set; }
    public int CurrentPP { get; set; }

    public Move(string name, PokemonType type, MoveType moveType, int power, int accuracy, int pp)
    {
        Name = name;
        Type = type;
        MoveType = moveType;
        Power = power;
        Accuracy = accuracy;
        PP = pp;
        CurrentPP = pp;
    }

    public Move Clone()
    {
        return new Move(Name, Type, MoveType, Power, Accuracy, PP)
        {
            CurrentPP = CurrentPP
        };
    }
}
