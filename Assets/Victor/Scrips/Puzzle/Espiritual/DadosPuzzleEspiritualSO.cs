
using System;
using System.Collections.Generic;
using UnityEngine;

public enum SimboloEspiritual
{
    Espiral,
    Estrela,
    Lua,
    Folha,
    Sol
}

public enum TipoRelacaoPista
{
    AntesDe,
    ImediatamenteAntesDe
}

[Serializable]
public class PistaEspiritualDados
{
    public SimboloEspiritual primeiroSimbolo;
    public SimboloEspiritual segundoSimbolo;
    public TipoRelacaoPista tipoRelacao;
}

[CreateAssetMenu(
    fileName = "NovoPuzzleEspiritual",
    menuName = "Puzzles/Puzzle Espiritual"
)]
public class DadosPuzzleEspiritualSO : ScriptableObject
{
    [Header("Identificação")]
    [SerializeField] private string _nomeDoPuzzle;

    [Header("Sequência correta")]
    [SerializeField]
    private List<SimboloEspiritual> _sequenciaCorreta = new();

    [Header("Pistas do ambiente")]
    [SerializeField]
    private List<PistaEspiritualDados> _pistas = new();

    public string NomeDoPuzzle => _nomeDoPuzzle;

    public IReadOnlyList<SimboloEspiritual> SequenciaCorreta =>
        _sequenciaCorreta;

    public IReadOnlyList<PistaEspiritualDados> Pistas => _pistas;

    private void OnValidate()
    {
        if (_sequenciaCorreta.Count != 5)
        {
            Debug.LogWarning(
                $"{name}: a sequência precisa conter exatamente cinco símbolos.",
                this
            );
        }

        if (_pistas.Count != 4)
        {
            Debug.LogWarning(
                $"{name}: o puzzle deve possuir exatamente quatro pistas.",
                this
            );
        }

        if (_sequenciaCorreta.Count != 0 &&
            new HashSet<SimboloEspiritual>(_sequenciaCorreta).Count !=
            _sequenciaCorreta.Count)
        {
            Debug.LogWarning(
                $"{name}: existem símbolos repetidos na sequência.",
                this
            );
        }
    }
}