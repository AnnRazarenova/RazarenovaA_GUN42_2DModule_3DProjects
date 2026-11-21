using UnityEngine;

public class FootstepController : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private CharacterController _characterController;

    [SerializeField] private float _moveThreshold = 0.5f;

    private void Awake()
    {
        if (_audioSource == null)
            _audioSource = GetComponent<AudioSource>();

        if (_characterController == null)
            _characterController = GetComponentInParent<CharacterController>();

        if (_audioSource != null)
        {
            _audioSource.loop = true;
            _audioSource.playOnAwake = false;
        }
    }

    private void Update()
    {
        if (_audioSource == null) return;

        bool isMoving = IsPlayerMoving();

        if (isMoving && !_audioSource.isPlaying)
        {
            _audioSource.Play();
        }
        else if (!isMoving && _audioSource.isPlaying)
        {
            _audioSource.Stop();
        }
    }

    private bool IsPlayerMoving()
    {
        if (_characterController == null) return false;

        Vector3 veloc = _characterController.velocity;

        float horizontalSpeed = new Vector3(veloc.x, 0, veloc.z).magnitude;

        return horizontalSpeed > _moveThreshold;
    }

    private void OnDisable()
    {
        if (_audioSource != null && _audioSource.isPlaying)
        {
            _audioSource.Stop();
        }
    }
}