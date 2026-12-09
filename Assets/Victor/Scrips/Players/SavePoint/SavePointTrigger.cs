using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public sealed class SavePointTrigger : MonoBehaviour
{
    [SerializeField] private CheckpointManager _checkpointManager;
    [SerializeField] private Transform _respawnPoint;
    [SerializeField] private bool _triggerOnce = true;
    [SerializeField] private bool _requireAllPlayers = false;
    [SerializeField, Min(1)] private int _expectedPlayerCount = 2;

    private readonly HashSet<PlayerController> _playersInside = new HashSet<PlayerController>();
    private bool _activated;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
        if (_respawnPoint == null)
            _respawnPoint = transform;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_triggerOnce && _activated) return;

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null) return;

        _playersInside.Add(player);

        if (_requireAllPlayers && _playersInside.Count < _expectedPlayerCount)
            return;

        _activated = true;

        Transform targetPoint = _respawnPoint != null ? _respawnPoint : transform;
        _checkpointManager?.RegisterCheckpoint(this, targetPoint);
    }
}