using UnityEngine;

public sealed class ChaseEnemyController : MonoBehaviour
{
    private enum ChaseState { Dormant, Chasing, PassingSafePoint, Finished }

    [Header("Aparição")]
    [SerializeField, Min(0f)] private float _spawnDelay = 2.5f;
    [SerializeField] private GameObject _visualRoot;

    [Header("Movimento Direto (Sem NavMesh)")]
    [SerializeField, Min(0.1f)] private float _moveSpeed = 8f;
    [SerializeField, Min(1f)] private float _turnSpeed = 720f;
    [SerializeField] private bool _lockVerticalMovement = true;

    [Header("Perseguição")]
    [SerializeField] private float _captureDistance = 3.5f;

    [Header("Depois da caverna")]
    [SerializeField] private Transform _pointBeyondCave;
    [SerializeField, Min(0.1f)] private float _stopDistanceBeyondCave = 1.2f;

    [Header("Referências")]
    [SerializeField] private ChaseSequenceManager _sequenceManager;

    private ChaseState _state = ChaseState.Dormant;
    private Vector3 _initialPosition;
    private Quaternion _initialRotation;
    private bool _chaseScheduled;

    private void Awake()
    {
        _initialPosition = transform.position;
        _initialRotation = transform.rotation;

        if (_visualRoot != null)
            _visualRoot.SetActive(false);
    }

    public void BeginChase()
    {
        if (_state != ChaseState.Dormant || _chaseScheduled)
            return;

        _chaseScheduled = true;
        Invoke(nameof(StartChasing), _spawnDelay);
    }

    private void StartChasing()
    {
        _chaseScheduled = false;

        if (_visualRoot != null)
            _visualRoot.SetActive(true);

        _state = ChaseState.Chasing;
    }

    private void Update()
    {
        if (_state == ChaseState.Chasing)
            UpdateChasing();
        else if (_state == ChaseState.PassingSafePoint)
            UpdatePassingSafePoint();
    }

    private void UpdateChasing()
    {
        PlayerController target = FindNearestPlayer();
        if (target != null)
        {
            MoveToward(target.transform.position);

            float distance = Vector3.Distance(
                transform.position, target.transform.position);

            if (distance <= _captureDistance)
            {
                if (_sequenceManager != null)
                    _sequenceManager.ResetArea();
                else
                    Debug.LogWarning("ChaseEnemy: Sequence Manager não configurado.", this);
            }
        }
    }

    private PlayerController FindNearestPlayer()
    {
        PlayerController[] players =
            FindObjectsByType<PlayerController>(FindObjectsSortMode.None);

        PlayerController nearest = null;
        float nearestDistance = float.MaxValue;

        foreach (PlayerController player in players)
        {
            if (player == null) continue;

            float distance = (player.transform.position - transform.position).sqrMagnitude;
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = player;
            }
        }

        return nearest;
    }

    public void PassSafePoint()
    {
        if (_state != ChaseState.Chasing)
            return;

        if (_pointBeyondCave == null)
        {
            Debug.LogError("Configure Point Beyond Cave no ChaseEnemy.", this);
            return;
        }

        _state = ChaseState.PassingSafePoint;
    }

    private void UpdatePassingSafePoint()
    {
        Vector3 destination = _pointBeyondCave.position;
        MoveToward(destination);

        Vector3 currentPos = _lockVerticalMovement
            ? new Vector3(transform.position.x, destination.y, transform.position.z)
            : transform.position;

        if (Vector3.Distance(currentPos, destination) <= _stopDistanceBeyondCave)
        {
            _state = ChaseState.Finished;
        }
    }

    private void MoveToward(Vector3 worldTarget)
    {
        Vector3 targetPos = worldTarget;
        if (_lockVerticalMovement)
            targetPos.y = transform.position.y;

        Vector3 direction = targetPos - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.0001f)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction.normalized);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, lookRotation, _turnSpeed * Time.deltaTime);
        }

        transform.position = Vector3.MoveTowards(
            transform.position, targetPos, _moveSpeed * Time.deltaTime);
    }

    public void ResetChase()
    {
        CancelInvoke(nameof(StartChasing));
        _chaseScheduled = false;
        _state = ChaseState.Dormant;

        transform.SetPositionAndRotation(_initialPosition, _initialRotation);

        if (_visualRoot != null)
            _visualRoot.SetActive(false);
    }
}