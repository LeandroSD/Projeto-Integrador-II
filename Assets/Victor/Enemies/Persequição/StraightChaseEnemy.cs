using UnityEngine;

public sealed class StraightChaseEnemy : MonoBehaviour
{
    [Header("Aparição")]
    [SerializeField] private GameObject _visualRoot;
    [SerializeField, Min(0f)] private float _appearDelay = 0f;

    [Header("Trajeto em Linha Reta")]
    [SerializeField] private Transform _startPoint;
    [SerializeField] private Transform _endPoint;
    [SerializeField, Min(0.1f)] private float _moveSpeed = 8f;
    [SerializeField] private bool _faceMovementDirection = true;
    [SerializeField] private bool _lockYToStartPoint = true;

    [Header("Ataque / Destruição do Player")]
    [SerializeField, Min(0.1f)] private float _hitRadius = 3.5f;
    [SerializeField] private bool _stopAfterDestroyingPlayer = false;

    private bool _isActive;
    private bool _finished;
    private Vector3 _targetPosition;

    private void Awake()
    {
        _isActive = false;
        _finished = false;

        if (_visualRoot != null)
            _visualRoot.SetActive(false);
    }

    public void ActivateChase()
    {
        if (_isActive || _finished) return;

        if (_endPoint == null)
        {
            Debug.LogError("StraightChaseEnemy: configure o End Point no Inspector.", this);
            return;
        }

        if (_appearDelay > 0f)
            Invoke(nameof(StartMoving), _appearDelay);
        else
            StartMoving();
    }

    private void StartMoving()
    {
        if (_endPoint == null) return;

        if (_startPoint != null)
            transform.SetPositionAndRotation(_startPoint.position, _startPoint.rotation);

        _targetPosition = _endPoint.position;
        if (_lockYToStartPoint)
            _targetPosition.y = transform.position.y;

        Vector3 direction = _targetPosition - transform.position;
        direction.y = 0f;

        if (_faceMovementDirection && direction.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(direction.normalized);

        if (_visualRoot != null)
            _visualRoot.SetActive(true);

        _isActive = true;
    }

    private void Update()
    {
        if (!_isActive || _finished) return;

        CheckAndDestroyPlayersInRange();

        if (!_isActive || _finished) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            _targetPosition,
            _moveSpeed * Time.deltaTime
        );

        CheckAndDestroyPlayersInRange();

        if (Vector3.Distance(transform.position, _targetPosition) <= 0.05f)
        {
            transform.position = _targetPosition;
            _isActive = false;
            _finished = true;
        }
    }

    private void CheckAndDestroyPlayersInRange()
    {
        PlayerController[] players =
            FindObjectsByType<PlayerController>(FindObjectsSortMode.None);

        foreach (PlayerController player in players)
        {
            if (player == null) continue;

            float distance = Vector3.Distance(transform.position, player.transform.position);
            if (distance <= _hitRadius)
            {
                Destroy(player.gameObject);

                if (_stopAfterDestroyingPlayer)
                {
                    _isActive = false;
                    _finished = true;
                    break;
                }
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _hitRadius);

        if (_startPoint != null && _endPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(_startPoint.position, _endPoint.position);
        }
    }
}