
using System.Collections;
using UnityEngine;

public class PortaPuzzle : MonoBehaviour
{
    [Header("Referência")]
    [SerializeField] private Transform _folhaDaPorta;

    [Header("Configuração")]
    [SerializeField] private float _anguloAbertura = 90f;
    [SerializeField] private float _duracaoAbertura = 2f;

    private Quaternion _rotacaoFechada;
    private Quaternion _rotacaoAberta;
    private bool _estaAberta;
    private Coroutine _animacaoAtual;

    private void Awake()
    {
        if (_folhaDaPorta == null)
            _folhaDaPorta = transform;

        _rotacaoFechada = _folhaDaPorta.localRotation;

        _rotacaoAberta =
            _rotacaoFechada * Quaternion.Euler(0f, _anguloAbertura, 0f);
    }

    public void Abrir()
    {
        if (_estaAberta)
            return;

        _estaAberta = true;

        if (_animacaoAtual != null)
            StopCoroutine(_animacaoAtual);

        _animacaoAtual = StartCoroutine(AnimarAbertura());
    }

    private IEnumerator AnimarAbertura()
    {
        Quaternion rotacaoInicial = _folhaDaPorta.localRotation;
        float tempo = 0f;

        while (tempo < _duracaoAbertura)
        {
            tempo += Time.deltaTime;

            float progresso = Mathf.Clamp01(tempo / _duracaoAbertura);
            progresso = Mathf.SmoothStep(0f, 1f, progresso);

            _folhaDaPorta.localRotation = Quaternion.Slerp(
                rotacaoInicial,
                _rotacaoAberta,
                progresso
            );

            yield return null;
        }

        _folhaDaPorta.localRotation = _rotacaoAberta;
        _animacaoAtual = null;
    }
}
