/*using System;
using System.Collections.Generic;
using UnityEngine;

public enum PapelJogador
{
    JogadorA,
    JogadorB
}

public enum TipoCooperacao
{
    [Tooltip("Espiritual abre a raiz (energia começa a fluir); físico gira o mecanismo antes da energia acabar.")]
    RaizEMecanismo,

    [Tooltip("Espiritual direciona a corrente de vento; físico posiciona a proteção de pedra.")]
    VentoEProtecao,

    [Tooltip("Espiritual vê os símbolos, físico vê as tochas. Só comunicação: sem mecanismo extra.")]
    EcoDosSimbolos,

    [Tooltip("As duas ações (selo espiritual + preparo físico) precisam acontecer dentro de uma janela de tempo.")]
    SincronizacaoFinal
}

[Serializable]
public class EtapaDoPuzzle
{
    [Tooltip("Símbolo da tocha que deve ser acesa nesta etapa")]
    public string simbolo;

    public TipoCooperacao tipo;

    [Tooltip("Quem está na dimensão espiritual nesta etapa (só um jogador por vez)")]
    public PapelJogador jogadorEspiritual;

    [Min(0.5f)]
    [Tooltip("RaizEMecanismo / VentoEProtecao: tempo que a energia dura até o físico estabilizar.\n" +
             "SincronizacaoFinal: janela máxima entre as duas ações (deixe generosa por causa da latência).\n" +
             "EcoDosSimbolos: ignorado.")]
    public float tempoLimite = 10f;
}

[CreateAssetMenu(fileName = "NovoGabaritoPuzzle", menuName = "Puzzles")]
public class DadosDoPuzzleSO : ScriptableObject
{
    [Tooltip("Nome apenas para organização")]
    public string nomeDoPuzzle;

    [Tooltip("Etapas do ritual, na ordem. Cada etapa corresponde a uma tocha.")]
    public List<EtapaDoPuzzle> etapas = new List<EtapaDoPuzzle>();

    [Header("Legado")]
    [Tooltip("Lista antiga de símbolos. Use o menu de contexto do asset para converter em etapas.")]
    public List<string> sequenciaCorreta;

    private static readonly TipoCooperacao[] TiposDoRitual =
    {
        TipoCooperacao.RaizEMecanismo,
        TipoCooperacao.VentoEProtecao,
        TipoCooperacao.EcoDosSimbolos,
        TipoCooperacao.SincronizacaoFinal
    };

    [ContextMenu("Gerar etapas a partir da sequência antiga")]
    private void GerarEtapasDaSequenciaAntiga()
    {
        if (sequenciaCorreta == null || sequenciaCorreta.Count == 0)
        {
            Debug.LogWarning("A sequência antiga está vazia; não há o que converter.", this);
            return;
        }

        // Com 4 símbolos, monta o ritual completo (A espiritual nas 2 primeiras, B nas 2 últimas).
        // Com outra quantidade, vira sequência pura (comportamento antigo).
        bool ritual = sequenciaCorreta.Count == TiposDoRitual.Length;

        etapas.Clear();
        for (int i = 0; i < sequenciaCorreta.Count; i++)
        {
            etapas.Add(new EtapaDoPuzzle
            {
                simbolo = sequenciaCorreta[i],
                tipo = ritual ? TiposDoRitual[i] : TipoCooperacao.EcoDosSimbolos,
                jogadorEspiritual = ritual && i >= 2 ? PapelJogador.JogadorB : PapelJogador.JogadorA,
                tempoLimite = ritual && i == 3 ? 4f : 10f
            });
        }

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }
}
*/