using TMPro;

public class PlayerStateFactory
{
    BaseState[] _states;
    int _currentIndex = 0;
    StateMachine _stateMachine;
    TMP_Text _hudText;

    public PlayerStateFactory(StateMachine sm, PlayerContext context, InputReader input, TMP_Text hud)
    {
        _stateMachine = sm;
        _hudText = hud;

        _states = new BaseState[]
        {
            new PlayerShootState(context, input),
            new PlayerAoEState(context, input),
            new PlayerGhostState(context, input)
        };
        
        input.OnSwitchPlayerState += SwitchNextState;
        _stateMachine.Initialize(_states[_currentIndex]);
        UpdateHUD();
    }

    void SwitchNextState()
    {
        _currentIndex = (_currentIndex + 1) % _states.Length;
        _stateMachine.ChangeState(_states[_currentIndex]);
        UpdateHUD();
    }

    private void UpdateHUD() => _hudText.text = $"Current State: {_states[_currentIndex].GetType().Name}";
}
