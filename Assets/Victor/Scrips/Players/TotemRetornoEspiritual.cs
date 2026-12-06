
using UnityEngine;

public class TotemRetornoEspiritual : MonoBehaviour, IInterativo
{
    [SerializeField] private TotemMeditacao _totemPrincipal;
    [SerializeField] private string _tagPermitida = "PlayerSol";

    public void Interagir(GameObject quemInteragiu)
    {
        if (quemInteragiu == null)
            return;

        Transform atual = quemInteragiu.transform;
        GameObject jogadorEncontrado = null;

        while (atual != null)
        {
            if (atual.CompareTag(_tagPermitida))
            {
                jogadorEncontrado = atual.gameObject;
                break;
            }

            atual = atual.parent;
        }

        if (jogadorEncontrado == null)
        {
            Debug.LogWarning(
                $"Retorno: jogador não autorizado. Objeto: {quemInteragiu.name}"
            );
            return;
        }

        if (_totemPrincipal == null)
        {
            Debug.LogError("Totem principal não foi atribuído!");
            return;
        }

        _totemPrincipal.RetornarAoMundoFisico(jogadorEncontrado);
    }
}
