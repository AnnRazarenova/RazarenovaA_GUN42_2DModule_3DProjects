using System.Collections.Generic;
using UnityEngine;

public class WalkState : ICharacterState
{
    private bool _pathStarted;
    private float _jumpDistance = 1.5f;

    public CharacterStateID GetID() => CharacterStateID.Walk;

    public void Enter(CharacterAI characterAI)
    {
        _pathStarted = false;
        characterAI.Animator.SetState(1);
        characterAI.Effects.StartColorPulse(Color.yellow, 0.5f);
    }

    public void Exit(CharacterAI characterAI)
    {
        characterAI.Mover.StopMoving();
        characterAI.Effects.StopAllEffects();
    }

    public void Update(CharacterAI characterAI)
    {
        if (!_pathStarted)
        {
            Vector3 startPos = characterAI.transform.position;
            Vector3 housePos = characterAI.HousePoint.position;

            var paths = new List<Vector3[]>();

            if (characterAI.IsReturning)
            {
                // Путь домой (по прямой)
                paths.Add(new Vector3[] { startPos, characterAI.StartPosition });
                characterAI.Mover.MoveAlongSequence(paths, (stageIndex) =>
                {
                    if (stageIndex == 0) characterAI.StateMachine.ChangeState(CharacterStateID.Idle);
                });
            }
            else if (characterAI.HasJumped)
            {
                // Путь от прыжка к дому
                paths.Add(new Vector3[] { startPos, housePos });
                characterAI.Mover.MoveAlongSequence(paths, (stageIndex) =>
                {
                    if (stageIndex == 0)
                    {
                        characterAI.IsReturning = true;
                        _pathStarted = false; // Пересчитываем путь
                    }
                });
            }
            else
            {
                // Путь от старта к точке обхода
                Transform chosenPoint = Random.Range(0, 2) == 0
                    ? characterAI.PathLeftPoint
                    : characterAI.PathRightPoint;

                Vector3 direction = (chosenPoint.position - startPos).normalized;

                paths.Add(new Vector3[] { startPos, chosenPoint.position - direction * _jumpDistance });
                characterAI.Mover.MoveAlongSequence(paths, (stageIndex) =>
                {
                    if (stageIndex == 0) characterAI.StateMachine.ChangeState(CharacterStateID.Jump);
                });
            }
            _pathStarted = true;
        }
    }
}