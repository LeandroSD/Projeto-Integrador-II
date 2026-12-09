using UnityEngine;

public sealed class LocalPlayersSpawner : MonoBehaviour
{
    [Header("Pontos Iniciais (Player 1 e Player 2)")]
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private float _fallbackSpacing = 1.5f;

    [Header("Fallback se abrir a cena direto no Editor")]
    [SerializeField] private GameObject _defaultPlayer1Prefab;
    [SerializeField] private GameObject _defaultPlayer2Prefab;

    private void Awake()
    {
        GameObject p1Prefab = LocalMatchSelectionData.Player1Prefab != null
            ? LocalMatchSelectionData.Player1Prefab
            : _defaultPlayer1Prefab;

        GameObject p2Prefab = LocalMatchSelectionData.Player2Prefab != null
            ? LocalMatchSelectionData.Player2Prefab
            : _defaultPlayer2Prefab;

        SpawnAtIndex(p1Prefab, 0);
        SpawnAtIndex(p2Prefab, 1);
    }

    private void SpawnAtIndex(GameObject prefab, int index)
    {
        if (prefab == null) return;

        Vector3 pos = transform.position + Vector3.right * (_fallbackSpacing * index);
        Quaternion rot = transform.rotation;

        if (_spawnPoints != null && index < _spawnPoints.Length && _spawnPoints[index] != null)
        {
            pos = _spawnPoints[index].position;
            rot = _spawnPoints[index].rotation;
        }

        Instantiate(prefab, pos, rot);
    }
}