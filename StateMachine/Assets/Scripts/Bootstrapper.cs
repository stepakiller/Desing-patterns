using UnityEngine;
using TMPro;

public class Bootstrapper : MonoBehaviour
{
    [SerializeField] PlayerContext _playerContext;
    [SerializeField] PlayerMovement _playerMovement;
    [SerializeField] TMP_Text _hudText;

    InputReader _inputReader;
    StateMachine _playerSM;
    StateMachine _gameSM;
    GameState _gameState;
    PauseState _pauseState;
    FinalState _finalState;

    void Awake()
    {
        _inputReader = new InputReader();
        _inputReader.OnMove += HandleMove;
        _playerMovement.Init(_playerContext);
        _playerSM = new StateMachine();
        new PlayerStateFactory(_playerSM, _playerContext, _inputReader, _hudText);

        _gameSM = new StateMachine();
        _gameState = new GameState(_inputReader);
        _pauseState = new PauseState();
        _finalState = new FinalState(_playerContext, _playerMovement);

        _inputReader.OnTogglePause += TogglePause;
        _inputReader.OnFinalState += SetFinalState;
        _gameSM.Initialize(_gameState);
    }

    void Update()
    {
        _gameSM.Update();
        _playerSM.Update();
        if (_gameSM.CurrentState is GameState) _playerMovement.Tick();
    }

    void HandleMove(Vector2 direction) => _playerContext.MoveDirection = direction;

    void TogglePause()
    {
        if (_gameSM.CurrentState is GameState) _gameSM.ChangeState(_pauseState);
        else if (_gameSM.CurrentState is PauseState) _gameSM.ChangeState(_gameState);
    }

    void SetFinalState()
    {
        if (!(_gameSM.CurrentState is FinalState))_gameSM.ChangeState(_finalState);
    }

    void OnDestroy()
    {
        if (_inputReader != null)
        {
            _inputReader.OnMove -= HandleMove;
            _inputReader.OnTogglePause -= TogglePause;
            _inputReader.OnFinalState -= SetFinalState;
            _inputReader.DisableGameInput(); 
        }
    }
}