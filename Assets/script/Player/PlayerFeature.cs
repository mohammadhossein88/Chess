using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerFeature:MonoBehaviour
{
    private PlayerTakeTurn _playerTakeTurn;
    public Dictionary<List<Pieces>, List<Pieces>> WhitePieces = new ();
    public Dictionary<List<Pieces>, List<Pieces>> BlackPieces = new ();
     

    private void Start()
    {
        ChangeStatePlayer(new WhitePlayer(this));
    }


    public void ChangeStatePlayer(PlayerTakeTurn playerTakeTurn)
        {
            if(_playerTakeTurn!=null)
                _playerTakeTurn.PlayerChangeTurn();
            _playerTakeTurn = playerTakeTurn;
            _playerTakeTurn.PlayerChoosePieces();
        
        
        }   
    }
