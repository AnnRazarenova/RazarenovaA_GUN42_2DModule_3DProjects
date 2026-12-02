using UnityEngine;

public class CharacterAnimator : MonoBehaviour
{
    private Animator _animator;

    private static readonly int SStateHash = Animator.StringToHash("State");

    public void Initialize()
    {
        _animator = GetComponent<Animator>();
    }

    public void SetState(int stateId)
    {
        _animator.SetInteger(SStateHash, stateId);
    }
}
