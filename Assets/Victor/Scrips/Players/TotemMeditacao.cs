
using UnityEngine;
using UnityEngine.Events;

public class TotemMeditacao : MonoBehaviour, IInterativo
{
    [Header("Permissão")]
    [SerializeField] private string _tagPermitida = "PlayerSol";

    [Header("Referências")]
    [SerializeField] private Transform _pontoDaReplica;
    [SerializeField] private Transform _pontoEntradaEspiritual;
    [SerializeField] private Transform _pontoRetornoFisico;
    [SerializeField] private GameObject _prefabReplicaVisual;
    private bool _retornoLiberado;

    [Header("Eventos")]
    public UnityEvent aoEntrarMundoEspiritual;
    public UnityEvent aoSairMundoEspiritual;

    private GameObject _jogadorAtual;
    private GameObject _replicaInstanciada;
    private bool _jogadorNoMundoEspiritual;

    public bool JogadorNoMundoEspiritual => _jogadorNoMundoEspiritual;


    public void Interagir(GameObject quemInteragiu)
    {
        if (quemInteragiu == null)
            return;

        Transform atual = quemInteragiu.transform;
        GameObject jogadorEncontrado = null;

        // Procura a tag no objeto que interagiu e nos seus pais.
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
                $"Totem: jogador não autorizado. Objeto recebido: {quemInteragiu.name}"
            );
            return;
        }

        if (_jogadorNoMundoEspiritual)
        {
            if (jogadorEncontrado == _jogadorAtual)
                RetornarAoMundoFisico();

            return;
        }

        EntrarNoMundoEspiritual(jogadorEncontrado);
    }


    private void EntrarNoMundoEspiritual(GameObject jogador)
    {
        if (_jogadorNoMundoEspiritual)
            return;

        if (_pontoDaReplica == null ||
            _pontoEntradaEspiritual == null ||
            _prefabReplicaVisual == null)
        {
            Debug.LogError("Configure os pontos e o prefab visual do Totem.");
            return;
        }

        _jogadorAtual = jogador;

        // Cria uma cópia visual no local onde o jogador estava.
        _replicaInstanciada = Instantiate(
            _prefabReplicaVisual,
            _pontoDaReplica.position,
            _pontoDaReplica.rotation
        );

        _jogadorNoMundoEspiritual = true;

        TransportarJogador(jogador, _pontoEntradaEspiritual);

        aoEntrarMundoEspiritual?.Invoke();

        Debug.Log("Jogador entrou no Mundo Espiritual.");
    }

    public void RetornarAoMundoFisico()
    {
        if (!_jogadorNoMundoEspiritual || _jogadorAtual == null)
            return;

        if (_pontoRetornoFisico == null)
        {
            Debug.LogError("Ponto de retorno físico não configurado.");
            return;
        }

        TransportarJogador(_jogadorAtual, _pontoRetornoFisico);

        if (_replicaInstanciada != null)
            Destroy(_replicaInstanciada);

        _replicaInstanciada = null;
        _jogadorAtual = null;
        _jogadorNoMundoEspiritual = false;

        aoSairMundoEspiritual?.Invoke();

        Debug.Log("Jogador retornou ao Mundo Físico.");
    }

    
    public void RetornarAoMundoFisico(GameObject quemInteragiu)
    {
        if (!_retornoLiberado)
        {
            Debug.Log("O jogador ainda precisa concluir o puzzle cooperativo.");
            return;
        }

        if (quemInteragiu != _jogadorAtual)
            return;

        RetornarAoMundoFisico();
    }


    private void TransportarJogador(GameObject jogador, Transform destino)
    {
        CharacterController controlador =
            jogador.GetComponent<CharacterController>();

        if (controlador != null)
            controlador.enabled = false;

        jogador.transform.SetPositionAndRotation(
            destino.position,
            destino.rotation
        );

        if (controlador != null)
            controlador.enabled = true;
    }

    private void OnDestroy()
    {
        if (_replicaInstanciada != null)
            Destroy(_replicaInstanciada);
    }

    public void LiberarRetornoAoMundoFisico()
    {
        _retornoLiberado = true;
        Debug.Log("O retorno ao mundo físico foi liberado.");
    }

    public void BloquearRetornoAoMundoFisico()
    {
        _retornoLiberado = false;
    }
}
