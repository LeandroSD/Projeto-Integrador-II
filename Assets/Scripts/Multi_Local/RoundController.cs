using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class RoundController : MonoBehaviour
{
    [SerializeField] private List<Transform> _spawnPositions;
    [SerializeField] private List<GameObject> _players;
    private int _contagemPlayers;

    private void Awake()
    {
        _contagemPlayers = _players.Count;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InicializarPlayers();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void InicializarPlayers()
    {
        for(int i = 0; i < _contagemPlayers; i++)
        {
            GameObject novoJogador = Instantiate(_players[i],_spawnPositions[i].position,  Quaternion.identity);
           
        }
    }
}
