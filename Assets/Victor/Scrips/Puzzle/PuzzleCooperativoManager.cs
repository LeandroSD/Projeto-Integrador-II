
using UnityEngine;
using UnityEngine.Events;

public class PuzzleCooperativoManager : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private TotemMeditacao _totemPrincipal;

    [Header("Eventos")]
    [SerializeField] private UnityEvent aoConcluirPuzzleCooperativo;

    private bool _puzzleFisicoConcluido;
    private bool _puzzleEspiritualConcluido;
    private bool _puzzleCooperativoConcluido;

    public bool PuzzleCooperativoConcluido => _puzzleCooperativoConcluido;

    public void RegistrarConclusaoMundoFisico()
    {
        if (_puzzleCooperativoConcluido || _puzzleFisicoConcluido)
            return;

        _puzzleFisicoConcluido = true;
        VerificarConclusao();
    }

    public void RegistrarConclusaoMundoEspiritual()
    {
        if (_puzzleCooperativoConcluido || _puzzleEspiritualConcluido)
            return;

        _puzzleEspiritualConcluido = true;
        VerificarConclusao();
    }

    private void VerificarConclusao()
    {
        if (!_puzzleFisicoConcluido || !_puzzleEspiritualConcluido)
            return;

        _puzzleCooperativoConcluido = true;

        if (_totemPrincipal == null)
        {
            Debug.LogError("PuzzleCooperativoManager: Totem principal não foi configurado.");
            return;
        }

        _totemPrincipal.LiberarRetornoAoMundoFisico();
        aoConcluirPuzzleCooperativo?.Invoke();

        Debug.Log("Puzzle cooperativo concluído! O retorno ao mundo físico foi liberado.");
    }

    public void ReiniciarPuzzleCooperativo()
    {
        _puzzleFisicoConcluido = false;
        _puzzleEspiritualConcluido = false;
        _puzzleCooperativoConcluido = false;

        if (_totemPrincipal != null)
            _totemPrincipal.BloquearRetornoAoMundoFisico();
    }
}
