
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

[RequireComponent(typeof(NetworkObject), typeof(NetworkTransform))]
public sealed class SentinelEnemy : NetworkBehaviour
{
    [Header("Modo de teste")]
    [SerializeField] private bool _runWithoutNetcode = true;
    [SerializeField] private bool _destroyPlayerOnDetectionForTest = true;

    [Header("Patrulha")]
    [SerializeField, Min(0f)] private float _rotationSpeed = 35f;

    [Tooltip("Limite de rotação para cada lado da direção inicial.")]
    [SerializeField, Range(0f, 180f)]
    private float _rotationLimit = 60f;

    [SerializeField] private bool _rotateClockwise = true;

    [Header("Detecção")]
    [SerializeField] private SentinelVision _vision;

    private Quaternion _initialRotation;
    private NetworkTransform _networkTransform;

    private float _currentAngle;
    private float _rotationDirection = 1f;

    private bool _patrolEnabled = true;

    private void Awake()
    {
        _initialRotation = transform.localRotation;
        _networkTransform = GetComponent<NetworkTransform>();

        if (_vision == null)
            _vision = GetComponentInChildren<SentinelVision>();

        _rotationDirection = _rotateClockwise ? 1f : -1f;
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
            _initialRotation = transform.localRotation;
    }

    private void Update()
    {
        bool canRun = IsSpawned
            ? IsServer
            : _runWithoutNetcode;

        if (!canRun || !_patrolEnabled)
            return;

        UpdatePatrol();
        CheckPlayerDetection();
    }

    private void UpdatePatrol()
    {
        if (_rotationLimit <= 0f)
            return;

        _currentAngle +=
            _rotationDirection *
            _rotationSpeed *
            Time.deltaTime;

        if (_currentAngle >= _rotationLimit)
        {
            _currentAngle = _rotationLimit;
            _rotationDirection = -1f;
        }
        else if (_currentAngle <= -_rotationLimit)
        {
            _currentAngle = -_rotationLimit;
            _rotationDirection = 1f;
        }

        transform.localRotation =
            _initialRotation *
            Quaternion.Euler(0f, _currentAngle, 0f);
    }

    private void CheckPlayerDetection()
    {
        if (_vision == null)
            return;

        if (!_vision.TryDetectPlayer(out Transform player))
            return;

        if (_runWithoutNetcode &&
            !IsSpawned &&
            _destroyPlayerOnDetectionForTest)
        {
            Debug.Log($"Jogador detectado e destruído para teste: {player.name}");

            Destroy(player.gameObject);
        }
    }

    public void ResetPatrolServer()
    {
        if (IsSpawned && !IsServer)
            return;

        _currentAngle = 0f;
        _rotationDirection = _rotateClockwise ? 1f : -1f;

        transform.localRotation = _initialRotation;

        if (IsSpawned && _networkTransform != null)
        {
            _networkTransform.Teleport(
                transform.position,
                transform.rotation,
                transform.localScale
            );
        }
    }

    public void SetPatrolEnabledServer(bool enabled)
    {
        if (!IsSpawned || IsServer)
            _patrolEnabled = enabled;
    }
}
