using System;
using UnityEngine;

public class StateMachine
{
    private ICharacterState[] _states;
    private CharacterAI _characterAI;
    private CharacterStateID _currentState;

    public void Initialize(CharacterAI character, ICharacterState[] states)
    {
        _characterAI = character;

        int count = Enum.GetNames(typeof(CharacterStateID)).Length;
        _states = new ICharacterState[count];

        foreach (var state in states)
        {
            int index = (int)state.GetID();
            _states[index] = state;
        }
    }

    public void Update()
    {
        GetState(_currentState)?.Update(_characterAI);
    }

    public void ChangeState(CharacterStateID newState)
    {
        if (_states == null)
        {
            throw new InvalidOperationException("StateMachine не инициализирована");
        }

        GetState(_currentState)?.Exit(_characterAI);
        _currentState = newState;
        GetState(_currentState)?.Enter(_characterAI);
    }

    public ICharacterState GetState(CharacterStateID stateID)
    {
        int index = (int)stateID;
        if (index < 0 || index >= _states.Length)
            throw new ArgumentOutOfRangeException(nameof(stateID), $"Нет состояния с ID {stateID}");
        return _states[index];
    }
}
