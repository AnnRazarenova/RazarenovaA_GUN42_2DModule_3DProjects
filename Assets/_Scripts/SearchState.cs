using UnityEngine;
using UnityEngine.AI;
public class SearchState : CharacterState
{
    private float _timer;
    private Vector3 _randomDestination;

    private Vector3 _lastPosition;
    private float _stuckTimer;

    public CharacterStateID GetID()
    {
        return CharacterStateID.Search;
    }

    public void Enter(CharacterAI characterAI)
    {
        characterAI.Animator.SetInteger("state", 1);

        _timer = 0;

        characterAI.NavMeshAgent.isStopped = false;

        _lastPosition = characterAI.CharacterTransform.position;
        _stuckTimer = 0;

        RandomPathPoint(characterAI);
        characterAI.NavMeshAgent.SetDestination(_randomDestination);
    }

    public void Exit(CharacterAI characterAI)
    {
        characterAI.NavMeshAgent.ResetPath();
    }

    public void Update(CharacterAI characterAI)
    {
         _timer -= Time.deltaTime;

        if (_timer < 0)
        {
            _timer = characterAI.Config.maxSearchTime;

            foreach (Collectible item in characterAI.Treasures)
            {
                float distance = Vector3.Distance(characterAI.CharacterTransform.position, item.transform.position);

                if (distance < characterAI.Config.findDistant)
                {
                    characterAI.Target = item;
                    
                    characterAI.stateMachine.ChangeState(CharacterStateID.Collect);

                    return;
                }
            }
        }

        CheckStuck(characterAI);

        //if (!characterAI.NavMeshAgent.hasPath)
        //{
        //    RandomPathPoint(characterAI);
        //    characterAI.NavMeshAgent.SetDestination(_randomDestination);
        //}
    }

    private void RandomPathPoint(CharacterAI characterAI)
    {
        float randomX = Random.Range(characterAI.Config.minRandPoint, characterAI.Config.maxRandPoint);
        float randomZ = Random.Range(characterAI.Config.minRandPoint, characterAI.Config.maxRandPoint);

        Vector3 coord = characterAI.CharacterTransform.position + new Vector3(randomX, 0, randomZ);

        Debug.Log(coord);

        if(NavMesh.SamplePosition(coord, out NavMeshHit hit, 2f, NavMesh.AllAreas))
        {
            if(Vector3.Distance(hit.position, characterAI.CharacterTransform.position) > 1f)
            {
                _randomDestination = hit.position;
                return;
            }
        }        
    }

    private void CheckStuck(CharacterAI characterAI)
    {
        Vector3 currentPos = characterAI.CharacterTransform.position;

        if(Vector3.Distance(currentPos, _lastPosition) > characterAI.Config.stuckMove)
        {
            _lastPosition = currentPos;
            _stuckTimer = 0;
            return;
        }

        _stuckTimer += Time.deltaTime;

        if (_stuckTimer > characterAI.Config.stuckTime)
        {
            _stuckTimer = 0;
            _lastPosition = currentPos;

            RandomPathPoint(characterAI);
            characterAI.NavMeshAgent.SetDestination(_randomDestination);
        }
    }
}
