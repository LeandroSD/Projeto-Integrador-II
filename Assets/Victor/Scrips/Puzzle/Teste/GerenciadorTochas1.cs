/*using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public enum EstadoEtapa
{
    AguardandoTroca,       // jogadores precisam voltar ao altar e trocar de papel
    AguardandoRaiz,        // nada em andamento; espera o jogador espiritual agir
    AguardandoAcaoFisica,  // energia fluindo; espera o parceiro (na etapa de sincronização: espera a "outra" ação)
    ValidandoCooperacao,   // cooperação satisfeita; a tocha correta já pode ser acesa
    RitualCompleto
}

public class GerenciadorTochas : MonoBehaviour
{
    [Header("Configuração do Puzzle")]
    public DadosDoPuzzleSO gabarito;

    [Header("Referências")]
    public List<TochaBlocagem> todasAsTochas;

    [Header("Regras")]
    [Tooltip("Ligado: errar a tocha reinicia o ritual inteiro (comportamento antigo).\n" +
             "Desligado: reinicia apenas a etapa atual e as tochas já concluídas continuam acesas.")]
    public bool resetarTudoAoErrar = false;

    [Header("Eventos")]
    public UnityEvent aoCompletarPuzzle;
    public UnityEvent aoErrarSequencia;          // tocha errada
    public UnityEvent aoEnergiaEsgotada;         // a energia acabou antes da cooperação (mecanismos devem se resetar)
    public UnityEvent aoAcenderSemCooperacao;    // tocha certa acesa sem a cooperação necessária
    public UnityEvent aoPrecisarTrocarPapeis;    // mostrar ao jogadores que devem voltar ao altar e trocar
    public UnityEvent<int> aoIniciarEtapa;
    public UnityEvent<int> aoConcluirEtapa;

    /// <summary>Notifica mudança de estado (útil para UI e para a camada de rede).</summary>
    public event Action<EstadoEtapa> AoMudarEstado;

    /// <summary>Energia restante da etapa atual, de 0 a 1. Emitido a cada frame enquanto o relógio corre.</summary>
    public event Action<float> AoEnergiaMudar;

    /// <summary>
    /// Em multiplayer, apenas o host/servidor deve ter autoridade. Quem integra a rede
    /// define isto (ex.: TemAutoridade = IsServer) e replica o estado para os clientes.
    /// </summary>
    public bool TemAutoridade { get; set; } = true;

    public int IndiceAtual => indiceAtual;
    public EstadoEtapa Estado => estado;
    public EtapaDoPuzzle EtapaAtual => EtapaValida(indiceAtual) ? gabarito.etapas[indiceAtual] : null;
    public PapelJogador JogadorEspiritualAtual => papelEspiritualEmVigor;

    /// <summary>Símbolo esperado. Mostrar apenas para quem está na dimensão espiritual.</summary>
    public string SimboloEsperado => EtapaAtual?.simbolo;

    public float EnergiaNormalizada =>
        relogioAtivo && duracaoRelogio > 0f ? Mathf.Clamp01(tempoRestante / duracaoRelogio) : 1f;

    private int indiceAtual;
    private EstadoEtapa estado = EstadoEtapa.AguardandoRaiz;
    private PapelJogador papelEspiritualEmVigor;

    private bool acaoEspiritual;
    private bool acaoFisica;

    private bool relogioAtivo;
    private float duracaoRelogio;
    private float tempoRestante;

    // ───────────────────────── Ciclo de vida ─────────────────────────

    private void OnEnable()
    {
        foreach (TochaBlocagem tocha in todasAsTochas)
        {
            if (tocha != null) tocha.AoSerAcesa += ValidarTochaAcesa;
        }
    }

    private void OnDisable()
    {
        foreach (TochaBlocagem tocha in todasAsTochas)
        {
            if (tocha != null) tocha.AoSerAcesa -= ValidarTochaAcesa;
        }
    }

    private void Start()
    {
        if (!ConfigValida()) return;

        papelEspiritualEmVigor = gabarito.etapas[0].jogadorEspiritual;
        IniciarEtapa(0, false);
    }

    private void Update()
    {
        if (!relogioAtivo || !TemAutoridade) return;

        tempoRestante -= Time.deltaTime;
        AoEnergiaMudar?.Invoke(EnergiaNormalizada);

        if (tempoRestante <= 0f)
        {
            Debug.Log("Energia esgotada! A etapa recomeça.");
            aoEnergiaEsgotada?.Invoke();
            ReiniciarEtapaAtual();
        }
    }

    // ───────────────────── API para os mecanismos ─────────────────────

    /// <summary>
    /// Ação do jogador espiritual (abrir a raiz, direcionar o vento, manter o selo).
    /// Use ativa = false quando ele soltar/interromper. Retorna false se foi rejeitada.
    /// </summary>
    public bool DefinirAcaoEspiritual(PapelJogador quem, bool ativa)
    {
        if (!PodeReceberAcao() || quem != papelEspiritualEmVigor) return false;

        acaoEspiritual = ativa;
        Reavaliar();
        return true;
    }

    /// <summary>
    /// Ação do jogador físico (girar a pedra, posicionar a proteção, preparar a chama).
    /// Use ativa = false quando ele soltar/interromper. Retorna false se foi rejeitada.
    /// </summary>
    public bool DefinirAcaoFisica(PapelJogador quem, bool ativa)
    {
        if (!PodeReceberAcao() || quem == papelEspiritualEmVigor) return false;

        acaoFisica = ativa;
        Reavaliar();
        return true;
    }

    /// <summary>Chamado pela interação do altar quando os dois jogadores trocam de papel.</summary>
    public void ConfirmarTrocaDePapeis()
    {
        if (!TemAutoridade || estado != EstadoEtapa.AguardandoTroca) return;

        papelEspiritualEmVigor = EtapaAtual.jogadorEspiritual;
        ComecarEtapaLiberada();
    }

    /// <summary>Reinicia o ritual inteiro, apagando todas as tochas.</summary>
    public void ResetarPuzzle()
    {
        if (!TemAutoridade) return;

        Debug.Log("Ritual reiniciado!");
        foreach (TochaBlocagem tocha in todasAsTochas)
        {
            if (tocha != null) tocha.Apagar();
        }

        if (ConfigValida()) IniciarEtapa(0, true);
    }

    // ───────────────────────── Validação da tocha ─────────────────────────

    private void ValidarTochaAcesa(TochaBlocagem tochaAcesa)
    {
        if (!TemAutoridade || !ConfigValida() || estado == EstadoEtapa.RitualCompleto) return;

        // Entre etapas, os jogadores ainda precisam trocar de papel no altar.
        if (estado == EstadoEtapa.AguardandoTroca)
        {
            tochaAcesa.Apagar();
            aoAcenderSemCooperacao?.Invoke();
            return;
        }

        EtapaDoPuzzle etapa = EtapaAtual;
        bool simboloCorreto = string.Equals(
            tochaAcesa.simboloDaTocha, etapa.simbolo, StringComparison.OrdinalIgnoreCase);

        if (!simboloCorreto)
        {
            ErrouTocha(tochaAcesa);
            return;
        }

        // Tocha certa, mas sem a cooperação exigida: a chama não pega.
        if (estado != EstadoEtapa.ValidandoCooperacao)
        {
            tochaAcesa.Apagar();
            aoAcenderSemCooperacao?.Invoke();
            return;
        }

        ConcluirEtapa();
    }

    private void ErrouTocha(TochaBlocagem tochaErrada)
    {
        Debug.Log("Tocha incorreta!");
        aoErrarSequencia?.Invoke();

        if (resetarTudoAoErrar)
        {
            ResetarPuzzle();
        }
        else
        {
            tochaErrada.Apagar();
            ReiniciarEtapaAtual();
        }
    }

    // ───────────────────────── Fluxo das etapas ─────────────────────────

    private void IniciarEtapa(int indice, bool verificarTroca)
    {
        indiceAtual = indice;
        acaoEspiritual = false;
        acaoFisica = false;
        PararRelogio();

        if (verificarTroca && gabarito.etapas[indice].jogadorEspiritual != papelEspiritualEmVigor)
        {
            MudarEstado(EstadoEtapa.AguardandoTroca);
            aoPrecisarTrocarPapeis?.Invoke();
            return;
        }

        ComecarEtapaLiberada();
    }

    private void ComecarEtapaLiberada()
    {
        aoIniciarEtapa?.Invoke(indiceAtual);
        Reavaliar();
    }

    private void ConcluirEtapa()
    {
        int concluida = indiceAtual;
        Debug.Log($"Tocha {concluida + 1} acesa! Faltam {gabarito.etapas.Count - concluida - 1}");
        aoConcluirEtapa?.Invoke(concluida);

        if (concluida + 1 >= gabarito.etapas.Count)
        {
            PararRelogio();
            MudarEstado(EstadoEtapa.RitualCompleto);
            Debug.Log("Puzzle das Tochas Resolvido!");
            aoCompletarPuzzle?.Invoke();
            return;
        }

        IniciarEtapa(concluida + 1, true);
    }

    /// <summary>Energia volta ao início da etapa atual; tochas já concluídas permanecem acesas.</summary>
    private void ReiniciarEtapaAtual()
    {
        acaoEspiritual = false;
        acaoFisica = false;
        PararRelogio();
        Reavaliar();
    }

    /// <summary>Recalcula o estado da etapa a partir das ações dos dois jogadores.</summary>
    private void Reavaliar()
    {
        EtapaDoPuzzle etapa = EtapaAtual;

        // Eco dos símbolos: só comunicação. A tocha já pode ser acesa.
        if (etapa.tipo == TipoCooperacao.EcoDosSimbolos)
        {
            MudarEstado(EstadoEtapa.ValidandoCooperacao);
            return;
        }

        // As duas ações ativas ao mesmo tempo: energia estabilizada.
        if (acaoEspiritual && acaoFisica)
        {
            PararRelogio();
            MudarEstado(EstadoEtapa.ValidandoCooperacao);
            return;
        }

        // Nas etapas de raiz/vento a energia só corre depois que o espiritual age.
        // Na sincronização final, qualquer das duas ações abre a janela de tempo.
        bool sincronizacao = etapa.tipo == TipoCooperacao.SincronizacaoFinal;
        bool comecou = sincronizacao ? (acaoEspiritual || acaoFisica) : acaoEspiritual;

        if (comecou)
        {
            IniciarRelogioSeParado(etapa.tempoLimite);
            MudarEstado(EstadoEtapa.AguardandoAcaoFisica);
        }
        else
        {
            PararRelogio(); // se alguém parou, a energia volta ao início
            MudarEstado(EstadoEtapa.AguardandoRaiz);
        }
    }

    // ───────────────────────── Utilitários ─────────────────────────

    private void IniciarRelogioSeParado(float duracao)
    {
        if (relogioAtivo) return;

        duracaoRelogio = duracao;
        tempoRestante = duracao;
        relogioAtivo = true;
    }

    private void PararRelogio()
    {
        if (!relogioAtivo) return;

        relogioAtivo = false;
        AoEnergiaMudar?.Invoke(1f);
    }

    private void MudarEstado(EstadoEtapa novo)
    {
        if (estado == novo) return;

        estado = novo;
        AoMudarEstado?.Invoke(novo);
    }

    private bool PodeReceberAcao()
    {
        return TemAutoridade
            && ConfigValida()
            && estado != EstadoEtapa.RitualCompleto
            && estado != EstadoEtapa.AguardandoTroca;
    }

    private bool EtapaValida(int indice)
    {
        return gabarito != null && gabarito.etapas != null
            && indice >= 0 && indice < gabarito.etapas.Count;
    }

    private bool ConfigValida()
    {
        if (gabarito == null)
        {
            Debug.LogError("O ScriptableObject de Gabarito não foi colocado no Inspector!", this);
            return false;
        }

        if (gabarito.etapas == null || gabarito.etapas.Count == 0)
        {
            Debug.LogError("O Gabarito não tem etapas. Preencha a lista ou converta a sequência antiga.", this);
            return false;
        }

        return true;
    }
}
*/