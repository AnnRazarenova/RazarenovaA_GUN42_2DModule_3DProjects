using UnityEngine;

public class IdleState : ICharacterState
{
    private float _timer;

    public CharacterStateID GetID() => CharacterStateID.Idle;

    public void Enter(CharacterAI characterAI)
    {
        _timer = 0;
        characterAI.Animator.SetState(0);
        characterAI.Mover.StopMoving();

        characterAI.HasJumped = false;
        characterAI.IsReturning = false;
    }

    public void Exit(CharacterAI characterAI)
    {
        
    }


    public void Update(CharacterAI characterAI)
    {
        _timer += Time.deltaTime;
        if (_timer > 2f)
        {
            characterAI.StateMachine.ChangeState(CharacterStateID.Walk);
        }
    }
}
