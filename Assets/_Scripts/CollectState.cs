using UnityEngine;

public class CollectState : CharacterState
{
    private bool _isPickingUp;
    private float _pickupTimer;

    public CharacterStateID GetID()
    {
        return CharacterStateID.Collect;
    }

    public void Enter(CharacterAI characterAI)
    {
        if (characterAI.Target == null)
        {
            characterAI.stateMachine.ChangeState(CharacterStateID.Search);
        }

        _isPickingUp = false;
        _pickupTimer = 0;
        
        characterAI.NavMeshAgent.stoppingDistance = 0.8f;

        characterAI.NavMeshAgent.isStopped = false;

        characterAI.NavMeshAgent.SetDestination(characterAI.Target.transform.position);
    }

    public void Exit(CharacterAI characterAI)
    {
        characterAI.NavMeshAgent.isStopped = false;
        characterAI.Target = null;
    }

    public void Update(CharacterAI characterAI)
    {
        float distance = Vector3.Distance(characterAI.CharacterTransform.position, characterAI.Target.transform.position);

        if (!_isPickingUp)
        {
            if (distance < characterAI.NavMeshAgent.stoppingDistance + 0.1f)
            {
                _isPickingUp = true;
                _pickupTimer = 0;

                characterAI.NavMeshAgent.isStopped = true;
                characterAI.NavMeshAgent.velocity = Vector3.zero;
                characterAI.NavMeshAgent.ResetPath();

                characterAI.Animator.SetInteger("state", 2);
            }
        }
        else
        {
            _pickupTimer += Time.deltaTime;

            if (_pickupTimer >= 1.24f)
            {

                characterAI.AddScore();
                characterAI.RemoveTreasure(characterAI.Target);
                characterAI.Target.Collect();

                characterAI.stateMachine.ChangeState(CharacterStateID.Idle);
            }
        }
    }
}
