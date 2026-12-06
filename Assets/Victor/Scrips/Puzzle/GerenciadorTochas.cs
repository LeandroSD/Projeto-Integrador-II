
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GerenciadorTochas : MonoBehaviour
{
    [Header("Configuração do Puzzle")]
    public DadosDoPuzzleSO gabarito;

    [Header("Referências")]
    public List<TochaBlocagem> todasAsTochas;

    [Header("Eventos")]
    public UnityEvent aoCompletarPuzzle;
    public UnityEvent aoErrarSequencia;

    private int _indiceAtual;
    private bool _puzzleResolvido;

    private void OnEnable()
    {
        if (todasAsTochas == null)
            return;

        foreach (TochaBlocagem tocha in todasAsTochas)
        {
            if (tocha == null)
                continue;

            tocha.AoSerAcesa += ValidarTochaAcesa;
        }
    }

    private void Start()
    {
        if (ValidarConfiguracao())
        {
            ReiniciarPuzzle();
        }
    }

    private void OnDisable()
    {
        if (todasAsTochas == null)
            return;

        foreach (TochaBlocagem tocha in todasAsTochas)
        {
            if (tocha == null)
                continue;

            tocha.AoSerAcesa -= ValidarTochaAcesa;
        }
    }

    private bool ValidarConfiguracao()
    {
        if (gabarito == null)
        {
            Debug.LogError("Gabarito do puzzle não configurado!");
            return false;
        }

        if (gabarito.sequenciaCorreta == null ||
            gabarito.sequenciaCorreta.Count != 5)
        {
            Debug.LogError("O gabarito precisa ter exatamente 5 símbolos.");
            return false;
        }

        if (todasAsTochas == null || todasAsTochas.Count != 5)
        {
            Debug.LogError("O puzzle precisa ter exatamente 5 tochas.");
            return false;
        }

        foreach (TochaBlocagem tocha in todasAsTochas)
        {
            if (tocha == null)
            {
                Debug.LogError("Existe uma referência de tocha vazia.");
                return false;
            }
        }

        return true;
    }

    private void ValidarTochaAcesa(TochaBlocagem tochaAcesa)
    {
        if (_puzzleResolvido || gabarito == null)
            return;

        if (_indiceAtual >= gabarito.sequenciaCorreta.Count)
            return;

        string esperado =
            gabarito.sequenciaCorreta[_indiceAtual]?.Trim();

        string recebido = tochaAcesa.simboloDaTocha?.Trim();

        if (string.Equals(
            esperado,
            recebido,
            StringComparison.OrdinalIgnoreCase))
        {
            _indiceAtual++;

            Debug.Log(
                $"Sequência correta! Faltam {5 - _indiceAtual} tochas."
            );

            if (_indiceAtual >= gabarito.sequenciaCorreta.Count)
            {
                PuzzleResolvido();
            }
        }
        else
        {
            Debug.Log("Sequência incorreta!");
            ReiniciarPuzzle();

            aoErrarSequencia?.Invoke();
        }
    }

    private void ReiniciarPuzzle()
    {
        _indiceAtual = 0;
        _puzzleResolvido = false;

        foreach (TochaBlocagem tocha in todasAsTochas)
        {
            if (tocha == null)
                continue;

            tocha.Apagar();
            tocha.DefinirInteracaoHabilitada(true);
        }

        Debug.Log("Puzzle reiniciado.");
    }

    private void PuzzleResolvido()
    {
        if (_puzzleResolvido)
            return;

        _puzzleResolvido = true;

        foreach (TochaBlocagem tocha in todasAsTochas)
        {
            if (tocha != null)
                tocha.DefinirInteracaoHabilitada(false);
        }

        Debug.Log("Puzzle das cinco tochas resolvido!");

        aoCompletarPuzzle?.Invoke();
    }
}
