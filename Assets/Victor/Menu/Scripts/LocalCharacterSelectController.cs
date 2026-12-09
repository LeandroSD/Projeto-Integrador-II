using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public sealed class LocalCharacterSelectController : MonoBehaviour
{
    [Serializable]
    public struct CharacterSlotUI
    {
        public string displayName;
        public GameObject playerPrefab;
        public Button characterButton;
        public TMP_Text nameBelowText;
        public TMP_Text statusText;
    }

    [Header("Painel e Cena")]
    [SerializeField] private GameObject _characterSelectPanel;
    [SerializeField] private string _gameplaySceneName = "Gameplay";
    [SerializeField] private Button _startGameButton;

    [Header("Slots de Personagens (ex.: Sol e Lua lado a lado)")]
    [SerializeField] private CharacterSlotUI[] _slots;

    [Header("Jogador Ativo ao Mover para o Lado (0 = P1, 1 = P2)")]
    [SerializeField, Range(0, 1)] private int _activePlayerToMove = 0;

    private int _p1Index = -1;
    private int _p2Index = -1;
    private bool _p1Confirmed;
    private bool _p2Confirmed;

    private void Awake()
    {
        LocalMatchSelectionData.ResetSelection();
        SetupSlotListeners();
        RefreshAllUI();
    }

    private void SetupSlotListeners()
    {
        if (_slots == null) return;

        for (int i = 0; i < _slots.Length; i++)
        {
            int capturedIndex = i;
            if (_slots[i].characterButton != null)
            {
                _slots[i].characterButton.onClick.RemoveAllListeners();
                _slots[i].characterButton.onClick.AddListener(() => OnCharacterSlotClicked(capturedIndex));
            }
        }
    }

    public void SetActivePlayerToMove(int playerIndex)
    {
        _activePlayerToMove = Mathf.Clamp(playerIndex, 0, 1);
        RefreshAllUI();
    }

    public void OnCharacterSlotClicked(int slotIndex)
    {
        if (_slots == null || slotIndex < 0 || slotIndex >= _slots.Length)
            return;

        // Se o Player 1 já confirmou este mesmo slot, clicar de novo cancela a escolha dele
        if (_p1Confirmed && _p1Index == slotIndex)
        {
            _p1Confirmed = false;
            _p1Index = -1;
            SyncSelectionData();
            RefreshAllUI();
            return;
        }

        // Se o Player 2 já confirmou este mesmo slot, clicar de novo cancela a escolha dele
        if (_p2Confirmed && _p2Index == slotIndex)
        {
            _p2Confirmed = false;
            _p2Index = -1;
            SyncSelectionData();
            RefreshAllUI();
            return;
        }

        // Bloqueia selecionar um personagem que já está confirmado pelo outro jogador
        if ((_p1Confirmed && _p1Index == slotIndex) || (_p2Confirmed && _p2Index == slotIndex))
            return;

        // Define qual jogador assume este clique:
        // se P1 ainda não confirmou, P1 assume; senão, se P2 ainda não confirmou, P2 assume.
        if (!_p1Confirmed)
        {
            _p1Index = slotIndex;
            _p1Confirmed = true;
        }
        else if (!_p2Confirmed)
        {
            _p2Index = slotIndex;
            _p2Confirmed = true;
        }

        SyncSelectionData();
        RefreshAllUI();
    }

    // Use estes métodos nos botões de mover para o lado (Esquerda = -1, Direita = +1)
    public void MoveSelectionLeft() => MovePlayerSelection(_activePlayerToMove, -1);
    public void MoveSelectionRight() => MovePlayerSelection(_activePlayerToMove, 1);

    public void MovePlayer1Left() => MovePlayerSelection(0, -1);
    public void MovePlayer1Right() => MovePlayerSelection(0, 1);
    public void MovePlayer2Left() => MovePlayerSelection(1, -1);
    public void MovePlayer2Right() => MovePlayerSelection(1, 1);

    private void MovePlayerSelection(int playerNumber, int direction)
    {
        if (_slots == null || _slots.Length == 0) return;

        if (playerNumber == 0)
        {
            if (_p1Confirmed) return; // Se já confirmou, precisa clicar no personagem de novo para liberar
            int start = _p1Index < 0 ? 0 : _p1Index;
            _p1Index = GetNextAvailableIndex(start, direction, lockedIndex: _p2Confirmed ? _p2Index : -1);
        }
        else
        {
            if (_p2Confirmed) return; // Se já confirmou, precisa clicar no personagem de novo para liberar
            int start = _p2Index < 0 ? 0 : _p2Index;
            _p2Index = GetNextAvailableIndex(start, direction, lockedIndex: _p1Confirmed ? _p1Index : -1);
        }

        SyncSelectionData();
        RefreshAllUI();
    }

    private int GetNextAvailableIndex(int currentIndex, int step, int lockedIndex)
    {
        int count = _slots.Length;
        if (count <= 1) return 0;

        int next = currentIndex;
        for (int i = 0; i < count; i++)
        {
            next = (next + step + count) % count;
            if (next != lockedIndex)
                return next;
        }

        return currentIndex;
    }

    private void SyncSelectionData()
    {
        LocalMatchSelectionData.Player1Prefab =
            (_p1Index >= 0 && _p1Index < _slots.Length) ? _slots[_p1Index].playerPrefab : null;

        LocalMatchSelectionData.Player2Prefab =
            (_p2Index >= 0 && _p2Index < _slots.Length) ? _slots[_p2Index].playerPrefab : null;

        LocalMatchSelectionData.Player1Confirmed = _p1Confirmed;
        LocalMatchSelectionData.Player2Confirmed = _p2Confirmed;
    }

    private void RefreshAllUI()
    {
        if (_slots == null) return;

        for (int i = 0; i < _slots.Length; i++)
        {
            CharacterSlotUI slot = _slots[i];

            if (slot.nameBelowText != null && !string.IsNullOrWhiteSpace(slot.displayName))
                slot.nameBelowText.text = slot.displayName;

            bool isP1Here = (_p1Index == i);
            bool isP2Here = (_p2Index == i);

            bool lockedByP1 = _p1Confirmed && isP1Here;
            bool lockedByP2 = _p2Confirmed && isP2Here;

            if (slot.statusText != null)
            {
                if (lockedByP1)
                    slot.statusText.text = "P1 Confirmado (clique para cancelar)";
                else if (lockedByP2)
                    slot.statusText.text = "P2 Confirmado (clique para cancelar)";
                else if (isP1Here && isP2Here)
                    slot.statusText.text = "P1 / P2 Selecionando";
                else if (isP1Here)
                    slot.statusText.text = "P1 Selecionando";
                else if (isP2Here)
                    slot.statusText.text = "P2 Selecionando";
                else
                    slot.statusText.text = "Disponível";
            }

            if (slot.characterButton != null)
            {
                // Permite clicar se o slot não estiver bloqueado pelo outro jogador
                bool blockedForCurrentTurn =
                    (!_p1Confirmed && lockedByP2) ||
                    (_p1Confirmed && !_p2Confirmed && lockedByP1);

                slot.characterButton.interactable = !blockedForCurrentTurn;
            }
        }

        bool distinctAndConfirmed =
            _p1Confirmed && _p2Confirmed &&
            _p1Index >= 0 && _p2Index >= 0 &&
            _p1Index != _p2Index;

        if (_startGameButton != null)
            _startGameButton.interactable = distinctAndConfirmed;
    }

    public void StartMatch()
    {
        if (!_p1Confirmed || !_p2Confirmed || _p1Index < 0 || _p2Index < 0 || _p1Index == _p2Index)
            return;

        if (string.IsNullOrWhiteSpace(_gameplaySceneName))
            return;

        Time.timeScale = 1f;
        SceneManager.LoadScene(_gameplaySceneName);
    }
}