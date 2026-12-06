using UnityEngine;

public sealed class ChaseSequenceManager : MonoBehaviour
{
    [Header("Inimigo")]
    [SerializeField] private ChaseEnemyController _enemy;

    [Header("Início da área")]
    [SerializeField] private Transform[] _playerStartPoints;
    [SerializeField] private float _fallbackPlayerSpacing = 1.2f;

    private bool _resetting;

    public void BeginChase()
    {
        if (_enemy != null)
            _enemy.BeginChase();
    }

    public void PlayerReachedSafeCave()
    {
        if (_enemy != null)
            _enemy.PassSafePoint();
    }

    public void ResetArea()
    {
        if (_resetting)
            return;

        _resetting = true;

        PlayerController[] players =
            FindObjectsByType<PlayerController>(FindObjectsSortMode.None);

        // Ordem estável durante esta execução para associar jogadores aos pontos.
        System.Array.Sort(players, (a, b) =>
            a.GetInstanceID().CompareTo(b.GetInstanceID()));

        for (int i = 0; i < players.Length; i++)
        {
            PlayerController player = players[i];
            if (player == null) continue;

            Vector3 position;
            Quaternion rotation;

            if (_playerStartPoints != null &&
                i < _playerStartPoints.Length &&
                _playerStartPoints[i] != null)
            {
                position = _playerStartPoints[i].position;
                rotation = _playerStartPoints[i].rotation;
            }
            else if (_playerStartPoints != null &&
                     _playerStartPoints.Length > 0 &&
                     _playerStartPoints[0] != null)
            {
                position = _playerStartPoints[0].position +
                           Vector3.right * (_fallbackPlayerSpacing * i);
                rotation = _playerStartPoints[0].rotation;
            }
            else
            {
                Debug.LogError("Configure os pontos iniciais dos jogadores.", this);
                break;
            }

            CharacterController characterController =
                player.GetComponent<CharacterController>();

            if (characterController != null)
                characterController.enabled = false;

            player.transform.SetPositionAndRotation(position, rotation);
            player.ResetVerticalVelocity();

            if (characterController != null)
                characterController.enabled = true;
        }

        // Não altera objetivos, portas ou itens: apenas reposiciona os jogadores
        // e reinicia o inimigo para uma nova tentativa.
        if (_enemy != null)
            _enemy.ResetChase();

        _resetting = false;
    }
}
