using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Настройки движения")]
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _acceleration = 10f;
    [SerializeField] private float _deceleration = 15f;

    [Header("Поворот")]
    [SerializeField] private Transform _cameraPivot;
    [SerializeField] private float _mouseSensitivity = 0.15f;



    private Vector3 _currentMoveVelocity;
    private Vector2 _moveInput;
    private Vector2 _lookInput;
    
    private PlayerControls _playerControls;
    private CharacterController _characterController;
    
    private float _xRotation = 0;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        _playerControls = new PlayerControls();
    }

    private void OnEnable() => _playerControls.Enable();
    private void OnDisable() => _playerControls.Disable();

    private void Update()
    {
        HandleCamera();
        HandleMovement();
    }

    private void HandleCamera()
    {
        if (_cameraPivot == null) return;

        _lookInput = _playerControls.Player.Look.ReadValue<Vector2>();
        float mouseX = _lookInput.x * _mouseSensitivity;
        transform.Rotate(Vector3.up * mouseX);
        float mouseY = _lookInput.y * _mouseSensitivity;
        _xRotation -= mouseY;
        _xRotation = Mathf.Clamp(_xRotation, -90f, 90f);
        _cameraPivot.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
    }

    private void HandleMovement()
    {
        _moveInput = _playerControls.Player.Move.ReadValue<Vector2>();

        Vector3 move = (transform.forward * _moveInput.y + transform.right * _moveInput.x).normalized;

        float currentAccel = move.magnitude > 0.1f ? _acceleration : _deceleration;

        _currentMoveVelocity = Vector3.Lerp(_currentMoveVelocity, move * _moveSpeed, currentAccel * Time.deltaTime);
        
        _characterController.Move(_currentMoveVelocity * Time.deltaTime);
    }
}