using Zenject;
using UnityEngine;

public class CharacterAI : MonoBehaviour
{
    [Inject] private StateMachine _stateMachine;
    [Inject] private ICharacterState[] _states;
    [Inject] private DOTweenMover _mover;
    [Inject] private CharacterAnimator _animator;
    [Inject] private DOTweenEffects _effects;

    [SerializeField] private CharacterStateID _initialStateID = CharacterStateID.Idle;

    [Header("Точки пути")]
    [SerializeField] private Transform _housePoint;
    [SerializeField] private Transform _pathLeftPoint;
    [SerializeField] private Transform _pathRightPoint;

    public Transform HousePoint => _housePoint;
    public Transform PathLeftPoint => _pathLeftPoint;
    public Transform PathRightPoint => _pathRightPoint;
    public Vector3 StartPosition { get; private set; }

    public StateMachine StateMachine => _stateMachine;
    public DOTweenMover Mover => _mover;
    public CharacterAnimator Animator => _animator;
    public DOTweenEffects Effects => _effects;

    public bool HasJumped { get; set; }
    public bool IsReturning { get; set; }

    private void Start()
    {
        StartPosition = transform.position;
        HasJumped = false;
        IsReturning = false;

        _animator.Initialize();
        _stateMachine.Initialize(this, _states);
        _stateMachine.ChangeState(_initialStateID);
    }

    private void Update()
    {
        _stateMachine.Update();
    }
}
