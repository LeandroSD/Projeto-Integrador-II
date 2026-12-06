/*using System;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

/// <summary>Executa o teleporte no lado que possui autoridade sobre o NetworkTransform do jogador.</summary>
[RequireComponent(typeof(NetworkObject))]
public sealed class PlayerRespawnHandler : NetworkBehaviour
{
    private NetworkTransform _networkTransform;

    private void Awake()
    {
        _networkTransform = GetComponent<NetworkTransform>();
    }

    public void RespawnFromServer(Vector3 position, Quaternion rotation)
    {
        if (!IsServer || !IsSpawned) return;

        // Primeiro tenta no servidor (modo de autoridade padrão do NetworkTransform).
        if (TryApplyTeleport(position, rotation, true))
            return;

        // Se o jogador for autoridade do próprio transform, o dono executa o teleporte.
        ClientRpcParams targetOwner = new ClientRpcParams
        {
            Send = new ClientRpcSendParams
            {
                TargetClientIds = new[] { OwnerClientId }
            }
        };

        RespawnOwnerClientRpc(position, rotation, targetOwner);
    }

    [ClientRpc]
    private void RespawnOwnerClientRpc(Vector3 position, Quaternion rotation, ClientRpcParams rpcParams = default)
    {
        if (!IsOwner) return;

        if (!TryApplyTeleport(position, rotation, true))
        {
            Debug.LogError(
                $"[{nameof(PlayerRespawnHandler)}] Não foi possível sincronizar o teleporte de {name}. Verifique NetworkTransform no objeto raiz do jogador.",
                this);
        }
    }

    private bool TryApplyTeleport(Vector3 position, Quaternion rotation, bool requireNetworkTransform)
    {
        CharacterController[] controllers = GetComponentsInChildren<CharacterController>(true);
        foreach (CharacterController controller in controllers)
            controller.enabled = false;

        transform.SetPositionAndRotation(position, rotation);

        bool teleported = !requireNetworkTransform && _networkTransform == null;
        if (_networkTransform != null)
        {
            try
            {
                _networkTransform.Teleport(position, rotation, transform.localScale);
                teleported = true;
            }
            catch (Exception)
            {
                teleported = false;
            }
        }

        foreach (CharacterController controller in controllers)
            controller.enabled = true;

        return !requireNetworkTransform || teleported;
    }
}
*/