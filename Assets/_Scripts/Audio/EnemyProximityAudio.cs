using UnityEngine;

public class EnemyProximityAudio : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;

    [Header("Поиск врага")]
    [SerializeField] private float _searchInterval = 0.25f;

    [Header("Дистанции")]
    [Tooltip("Ближе этого расстояния — максимальный эффект.")]
    [SerializeField] private float _minDistance = 2f;
    [Tooltip("Дальше этого расстояния — эффекта нет.")]
    [SerializeField] private float _maxDistance = 15f;

    [Header("Громкость")]
    [SerializeField] private float _minVolume = 0.3f;
    [SerializeField] private float _maxVolume = 0.8f;

    [Header("Питч")]
    [SerializeField] private float _minPitch = 0.85f;
    [SerializeField] private float _maxPitch = 1.15f;

    private Transform _nearestEnemy;
    private float _searchTimer;
    private float _baseVolume;
    private float _basePitch;

    private void Awake()
    {
        if( _audioSource == null )
            _audioSource = GetComponent<AudioSource>();

        if( _audioSource != null )
        {
            _baseVolume = _audioSource.volume;
            _basePitch = _audioSource.pitch;
        }
    }

    private void Update()
    {
        if (_audioSource == null ) return;

        UpdateNearestEnemy();
        ApplyDynamics();
    }

    private void UpdateNearestEnemy()
    {
        _searchTimer -= Time.deltaTime;

        if ( _searchTimer > 0 ) return;

        _searchTimer = _searchInterval;

        float  bestSqr = float.MaxValue;
        Transform best = null;

        var enemies = EnemyRegistry.Enemies;
        for (int i = 0; i < enemies.Count; i++)
        {
            Transform e = enemies[i];

            if ( e == null ) continue;

            float sqr = (e.position - transform.position).sqrMagnitude;
            if (sqr < bestSqr)
            {
                bestSqr = sqr;
                best = e;
            }
        }
        _nearestEnemy = best;
    }

    private void ApplyDynamics()
    {
        if (_nearestEnemy == null )
        {
            _audioSource.volume = _baseVolume;
            _audioSource.pitch = _basePitch;
            return;
        }

        float dist = Vector3.Distance(transform.position, _nearestEnemy.position);

        float t = Mathf.Clamp01(Mathf.InverseLerp(_maxDistance, _minDistance, dist));

        t = Mathf.SmoothStep(0, 1, t);

        _audioSource.volume = Mathf.Lerp(_minVolume, _maxVolume, t);
        _audioSource.pitch = Mathf.Lerp(_minPitch, _maxPitch, t);
    }

    private void OnDisable()
    {
        if (_audioSource != null)
        {
            _audioSource.volume = _baseVolume;
            _audioSource.pitch = _basePitch;
        }
    }
}
