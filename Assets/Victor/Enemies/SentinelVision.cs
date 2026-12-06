using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

//Verifica se um jogador está dentro do cone e sem obstáculos no caminho.
public sealed class SentinelVision : MonoBehaviour
{
    [Header("Origem da visão")]
    [SerializeField] private Transform _eyePoint;

    [Header("Campo de visão")]
    [SerializeField, Min(0.1f)] private float _viewDistance = 12f;
    [SerializeField, Range(1f, 179f)] private float _viewAngle = 65f;
    [SerializeField] private LayerMask _playerLayers;
    [SerializeField] private LayerMask _obstacleLayers;

    private readonly Collider[] _overlapResults = new Collider[32];

    public bool TryDetectPlayer(out Transform playerRoot)
    {
        playerRoot = null;

        if (_eyePoint == null)
        {
            Debug.LogWarning($"[{nameof(SentinelVision)}] Configure o Eye Point no Inspector.", this);
            return false;
        }

        int count = Physics.OverlapSphereNonAlloc(
            _eyePoint.position,
            _viewDistance,
            _overlapResults,
            _playerLayers,
            QueryTriggerInteraction.Ignore);

        float halfAngle = _viewAngle * 0.5f;

        for (int i = 0; i < count; i++)
        {
            Collider candidate = _overlapResults[i];
            if (candidate == null) continue;

            Transform root = GetPlayerRoot(candidate);
            if (root == null) continue;

            Vector3 targetPoint = candidate.bounds.center;
            Vector3 toTarget = targetPoint - _eyePoint.position;
            float distance = toTarget.magnitude;
            if (distance <= 0.001f || distance > _viewDistance) continue;

            if (Vector3.Angle(_eyePoint.forward, toTarget / distance) > halfAngle)
                continue;

            // A máscara deve conter somente paredes, caixas e outros bloqueadores.
            if (Physics.Raycast(
                    _eyePoint.position,
                    toTarget / distance,
                    distance,
                    _obstacleLayers,
                    QueryTriggerInteraction.Ignore))
                continue;

            playerRoot = root;
            return true;
        }

        return false;
    }

    private static Transform GetPlayerRoot(Collider candidate)
    {
        PlayerInput playerInput = candidate.GetComponentInParent<PlayerInput>();
        if (playerInput != null)
            return playerInput.transform;

        NetworkObject networkObject = candidate.GetComponentInParent<NetworkObject>();
        if (networkObject != null && networkObject.IsPlayerObject)
            return networkObject.transform;

        return null;
    }

    private void OnDrawGizmosSelected()
    {
        Transform origin = _eyePoint != null ? _eyePoint : transform;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(origin.position, _viewDistance);

        Vector3 forward = origin.forward;
        Quaternion leftRotation = Quaternion.AngleAxis(-_viewAngle * 0.5f, Vector3.up);
        Quaternion rightRotation = Quaternion.AngleAxis(_viewAngle * 0.5f, Vector3.up);
        Gizmos.DrawRay(origin.position, leftRotation * forward * _viewDistance);
        Gizmos.DrawRay(origin.position, rightRotation * forward * _viewDistance);
    }
}
