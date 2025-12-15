using System.Collections.Generic;

namespace PokemonGame.GameStates;

public class GameStateManager
{
    private Stack<GameState> _states = new Stack<GameState>();
    
    public GameState CurrentState => _states.Count > 0 ? _states.Peek() : null;
    
    public void PushState(GameState state)
    {
        _states.Push(state);
    }
    
    public void PopState()
    {
        if (_states.Count > 0)
            _states.Pop();
    }
    
    public void ChangeState(GameState state)
    {
        if (_states.Count > 0)
            _states.Pop();
        _states.Push(state);
    }
}
