using UnityEngine;

public class MovimentoPontoAB : MonoBehaviour
{
    [Header("Pontos de patrulha")]
    [SerializeField] private Transform pontoA;
    [SerializeField] private Transform pontoB;

    [Header("Movimento")]
    [SerializeField, Min(0f)] private float velocidade = 2f;

    private bool indoParaB = true;

    private void Update()
    {
        if (pontoA == null || pontoB == null)
            return;

        float destinoZ = indoParaB ? pontoB.position.z : pontoA.position.z;
        Vector3 posicao = transform.position;
        posicao.z = Mathf.MoveTowards(posicao.z, destinoZ, velocidade * Time.deltaTime);
        transform.position = posicao;

        if (Mathf.Approximately(posicao.z, destinoZ))
            indoParaB = !indoParaB;
    }
}
