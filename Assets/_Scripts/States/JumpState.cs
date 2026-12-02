using DG.Tweening;
using UnityEngine;

public class JumpState : ICharacterState
{
    private bool _isJumping;
    private float _timer;

    public CharacterStateID GetID() => CharacterStateID.Jump;

    public void Enter(CharacterAI characterAI)
    {
        _isJumping = true;
        _timer = 0;
        characterAI.Mover.StopMoving();
        characterAI.Animator.SetState(2);
        characterAI.Effects.StartScalePulse(1.3f, 0.25f);

        Vector3 jumpTarget = characterAI.transform.position + characterAI.transform.forward * 4f;

        characterAI.transform.DOJump(jumpTarget, 3f, 1, 1.5f)
            .SetEase(Ease.InOutSine)
            .OnComplete(() => _isJumping = false);
    }

    public void Exit(CharacterAI characterAI)
    {
        characterAI.Effects.StopAllEffects();
    }

    public void Update(CharacterAI characterAI)
    {
        _timer += Time.deltaTime;

        if (!_isJumping || _timer > 2f)
        {
            characterAI.HasJumped = true;
            characterAI.StateMachine.ChangeState(CharacterStateID.Walk);
        }
    }
}