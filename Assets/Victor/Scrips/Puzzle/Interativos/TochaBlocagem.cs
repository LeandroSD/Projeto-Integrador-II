
using System;
using UnityEngine;

public class TochaBlocagem : MonoBehaviour, IInterativo
{
    [Header("Configuração de Dados")]
    public AtributosDeObjetoSO atributos;

    [Header("Identificação do Puzzle")]
    public string simboloDaTocha;

    [Header("Aparência")]
    [SerializeField] private Color _corAcesa = Color.red;
    [SerializeField] private Color _corApagada = Color.white;

    private Renderer _meuRenderer;
    private bool _interacaoHabilitada = true;

    public bool estaAcesa { get; private set; }

    public event Action<TochaBlocagem> AoSerAcesa;

    private void Awake()
    {
        _meuRenderer = GetComponentInChildren<Renderer>();
    }

    private void Start()
    {
        Apagar();
    }

    public void Interagir(GameObject quemInteragiu)
    {
        if (!_interacaoHabilitada || estaAcesa)
            return;

        estaAcesa = true;
        AtualizarAparencia(_corAcesa);

        Debug.Log($"Tocha acesa: {simboloDaTocha}");

        AoSerAcesa?.Invoke(this);
    }

    public void Apagar()
    {
        estaAcesa = false;
        AtualizarAparencia(_corApagada);
    }

    public void DefinirInteracaoHabilitada(bool habilitada)
    {
        _interacaoHabilitada = habilitada;
    }

    private void AtualizarAparencia(Color cor)
    {
        if (_meuRenderer == null)
            return;

        _meuRenderer.material.color = cor;
    }
}
