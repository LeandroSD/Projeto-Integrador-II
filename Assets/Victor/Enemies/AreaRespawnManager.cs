/*using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Ao capturar alguém, retorna todos os jogadores ao início da área sem reiniciar seu progresso.</summary>
[RequireComponent(typeof(NetworkObject))]
public sealed class AreaRespawnManager : NetworkBehaviour
{
    [Header("Pontos de início da área")]
    [SerializeField] private Transform[] _playerSpawnPoints;

    [Header("Guards desta área")]
    [SerializeField] private SentinelEnemy[] _sentinels;

    [Header("Tempos")]
    [SerializeField, Min(0f)] private float _capturePauseSeconds = 0.75f;
    [SerializeField, Min(0f)] private float _protectionAfterRespawnSeconds = 1.5f;

    private bool _captureInProgress;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        if (_sentinels == null || _sentinels.Length == 0)
            _sentinels = FindObjectsByType<SentinelEnemy>(FindObjectsSortMode.None);
    }

    /// <summary>Deve ser chamado apenas pelo servidor quando um guarda detectar um jogador.</summary>
    public void CaptureAllPlayersServer()
    {
        if (!IsServer || _captureInProgress)
            return;

        if (_playerSpawnPoints == null || _playerSpawnPoints.Length == 0)
        {
            Debug.LogError($"[{nameof(AreaRespawnManager)}] Configure ao menos um ponto inicial da área.", this);
            return;
        }

        _captureInProgress = true;
        SetGuardsEnabled(false);
        ResetGuards();
        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        if (_capturePauseSeconds > 0f)
            yield return new WaitForSeconds(_capturePauseSeconds);

        List<PlayerEntry> players = FindPlayers();
        if (players.Count == 0)
        {
            Debug.LogWarning($"[{nameof(AreaRespawnManager)}] Nenhum jogador foi encontrado para reposicionar.", this);
        }
        else
        {
            for (int i = 0; i < players.Count; i++)
            {
                Transform spawnPoint = _playerSpawnPoints[Mathf.Min(i, _playerSpawnPoints.Length - 1)];
                TeleportPlayer(players[i].Root, spawnPoint);
            }

            if (players.Count > _playerSpawnPoints.Length)
            {
                Debug.LogWarning(
                    $"[{nameof(AreaRespawnManager)}] Existem {players.Count} jogadores e apenas {_playerSpawnPoints.Length} pontos iniciais. Alguns jogadores compartilharão um ponto.",
                    this);
            }
        }

        // Os objetivos, portas, itens e objetos da área não são reiniciados.
        ResetGuards();

        if (_protectionAfterRespawnSeconds > 0f)
            yield return new WaitForSeconds(_protectionAfterRespawnSeconds);

        SetGuardsEnabled(true);
        _captureInProgress = false;
    }

    private List<PlayerEntry> FindPlayers()
    {
        var entries = new List<PlayerEntry>();
        var seenRoots = new HashSet<Transform>();

        // PlayerInput permite também reunir jogadores locais que não sejam PlayerObject do NGO.
        PlayerInput[] localPlayers = FindObjectsByType<PlayerInput>(FindObjectsSortMode.None);
        foreach (PlayerInput input in localPlayers)
        {
            NetworkObject networkObject = input.GetComponentInParent<NetworkObject>();
            Transform root = networkObject != null ? networkObject.transform : input.transform;
            if (!seenRoots.Add(root)) continue;

            ulong ownerId = networkObject != null && networkObject.IsSpawned
                ? networkObject.OwnerClientId
                : NetworkManager.ServerClientId;
            ulong networkId = networkObject != null && networkObject.IsSpawned
                ? networkObject.NetworkObjectId
                : (ulong)root.GetInstanceID();

            entries.Add(new PlayerEntry(root, ownerId, input.playerIndex, networkId));
        }

        // Fallback para prefabs de jogador que não usam PlayerInput.
        NetworkObject[] networkObjects = FindObjectsByType<NetworkObject>(FindObjectsSortMode.None);
        foreach (NetworkObject networkObject in networkObjects)
        {
            if (!networkObject.IsSpawned || !networkObject.IsPlayerObject)
                continue;
            if (!seenRoots.Add(networkObject.transform))
                continue;

            entries.Add(new PlayerEntry(
                networkObject.transform,
                networkObject.OwnerClientId,
                int.MaxValue,
                networkObject.NetworkObjectId));
        }

        return entries
            .OrderBy(entry => entry.OwnerClientId)
            .ThenBy(entry => entry.LocalPlayerIndex)
            .ThenBy(entry => entry.NetworkObjectId)
            .ToList();
    }

    private static void TeleportPlayer(Transform playerRoot, Transform spawnPoint)
    {
        if (playerRoot == null || spawnPoint == null) return;

        NetworkObject networkObject = playerRoot.GetComponent<NetworkObject>();
        PlayerRespawnHandler respawnHandler = playerRoot.GetComponent<PlayerRespawnHandler>();

        if (networkObject != null && networkObject.IsSpawned && respawnHandler != null)
        {
            respawnHandler.RespawnFromServer(spawnPoint.position, spawnPoint.rotation);
            return;
        }

        CharacterController[] controllers = playerRoot.GetComponentsInChildren<CharacterController>(true);
        foreach (CharacterController controller in controllers)
            controller.enabled = false;

        playerRoot.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);

        NetworkTransform networkTransform = playerRoot.GetComponent<NetworkTransform>();
        if (networkObject != null && networkObject.IsSpawned && networkTransform != null)
        {
            try
            {
                networkTransform.Teleport(spawnPoint.position, spawnPoint.rotation, playerRoot.localScale);
            }
            catch (System.Exception exception)
            {
                Debug.LogError(
                    $"[{nameof(AreaRespawnManager)}] O teleporte de {playerRoot.name} precisa de PlayerRespawnHandler no prefab quando o NetworkTransform pertence ao cliente. {exception.Message}");
            }
        }

        foreach (CharacterController controller in controllers)
            controller.enabled = true;
    }

    private void ResetGuards()
    {
        if (_sentinels == null) return;

        foreach (SentinelEnemy sentinel in _sentinels)
        {
            if (sentinel != null && sentinel.IsSpawned)
                sentinel.ResetPatrolServer();
        }
    }

    private void SetGuardsEnabled(bool enabled)
    {
        if (_sentinels == null) return;

        foreach (SentinelEnemy sentinel in _sentinels)
        {
            if (sentinel != null && sentinel.IsSpawned)
                sentinel.SetPatrolEnabledServer(enabled);
        }
    }

    private readonly struct PlayerEntry
    {
        public readonly Transform Root;
        public readonly ulong OwnerClientId;
        public readonly int LocalPlayerIndex;
        public readonly ulong NetworkObjectId;

        public PlayerEntry(Transform root, ulong ownerClientId, int localPlayerIndex, ulong networkObjectId)
        {
            Root = root;
            OwnerClientId = ownerClientId;
            LocalPlayerIndex = localPlayerIndex;
            NetworkObjectId = networkObjectId;
        }
    }
}
*/