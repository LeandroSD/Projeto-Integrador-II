using System.Collections.Generic;
using UnityEngine;

public sealed class CheckpointManager : MonoBehaviour
{
    [Header("Spawn / Respawn dos Players")]
    [SerializeField] private Transform[] _spawnOffsets;
    [SerializeField] private float _fallbackSpacing = 1.5f;

    [Header("Objetos Resetáveis da Área (Opcional)")]
    [SerializeField] private MonoBehaviour[] _resettableBehaviours;

    private readonly List<ISectionResettable> _resettableSections = new List<ISectionResettable>();

    private Transform _currentCheckpointPoint;
    private SavePointTrigger _currentCheckpointTrigger;
    private bool _currentSectionSolved;
    private bool _isRespawning;

    private void Awake()
    {
        if (_resettableBehaviours == null) return;

        foreach (MonoBehaviour behaviour in _resettableBehaviours)
        {
            if (behaviour is ISectionResettable resettable && !_resettableSections.Contains(resettable))
            {
                _resettableSections.Add(resettable);
            }
        }
    }

    public void RegisterCheckpoint(SavePointTrigger trigger, Transform checkpointTransform)
    {
        if (checkpointTransform == null) return;

        // Se já existia um checkpoint anterior e o player chegou a este próximo,
        // a área/seção anterior é considerada resolvida.
        if (_currentCheckpointTrigger != null && _currentCheckpointTrigger != trigger)
        {
            _currentSectionSolved = true;
        }

        _currentCheckpointTrigger = trigger;
        _currentCheckpointPoint = checkpointTransform;

        // Ao entrar na nova seção, ela começa como ainda não resolvida.
        _currentSectionSolved = false;
    }

    public void OnPlayerDied(PlayerController deadPlayer)
    {
        if (_isRespawning) return;
        _isRespawning = true;

        // Se a área atual ainda não foi resolvida (não chegou ao próximo save point),
        // reseta o puzzle e os elementos resetáveis da seção.
        if (!_currentSectionSolved)
        {
            ResetPuzzleAndMap();
        }

        // Reseta para AMBOS os players mesmo que apenas um tenha morrido.
        RespawnAllPlayers();

        _isRespawning = false;
    }

    private void ResetPuzzleAndMap()
    {
        foreach (ISectionResettable section in _resettableSections)
        {
            section?.ResetSectionState();
        }
    }

    private void RespawnAllPlayers()
    {
        if (_currentCheckpointPoint == null)
        {
            Debug.LogWarning("CheckpointManager: nenhum checkpoint registrado ainda.", this);
            return;
        }

        PlayerController[] players = FindObjectsByType<PlayerController>(FindObjectsSortMode.None);
        System.Array.Sort(players, (a, b) => a.GetInstanceID().CompareTo(b.GetInstanceID()));

        for (int i = 0; i < players.Length; i++)
        {
            PlayerController player = players[i];
            if (player == null) continue;

            Vector3 targetPos;
            Quaternion targetRot;

            if (_spawnOffsets != null && i < _spawnOffsets.Length && _spawnOffsets[i] != null)
            {
                targetPos = _spawnOffsets[i].position;
                targetRot = _spawnOffsets[i].rotation;
            }
            else
            {
                Vector3 rightOffset = _currentCheckpointPoint.right * (_fallbackSpacing * i);
                targetPos = _currentCheckpointPoint.position + rightOffset;
                targetRot = _currentCheckpointPoint.rotation;
            }

            if (!player.gameObject.activeSelf)
                player.gameObject.SetActive(true);

            CharacterController cc = player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            player.transform.SetPositionAndRotation(targetPos, targetRot);

            if (cc != null) cc.enabled = true;
        }
    }
}