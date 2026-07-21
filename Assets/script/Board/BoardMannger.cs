using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class BoardMannger : MonoBehaviour
{
    public GameObject boardPeace;
    public List<Pieces> whitePieces = new List<Pieces>();
    public List<Pieces> blackPieces = new List<Pieces>();
    public List<BoardSquares> squaresList = new (); 
    public List<Pieces> _elementsList = new List<Pieces>();
    private List<PiecePosition> _possibleMoves=new List<PiecePosition>();
    private Pieces _playerSelectedPiece; 
   
    public PieceSelectionView pieceSelectionView;

    public void Awake()
    {
        for (int i = 0; i < boardPeace.transform.childCount; i++)
        {
            var square = boardPeace.transform.GetChild(i).gameObject;
            squaresList.Add(square.GetComponent<BoardSquares>());
        }
    }

    public void PlayerClickOnPiece(GameObject selectedPiece)
    {
        Debug.Log(selectedPiece.name);
        if (pieceSelectionView.isWhiteTurn)
        {
            foreach (var piece in whitePieces)
            {
                Debug.Log(piece.name);
                if (piece.gameObject.Equals(selectedPiece))
                {
                    _playerSelectedPiece = piece;
                    _playerSelectedPiece.PossibleMove();
                    _possibleMoves = _playerSelectedPiece.GetPossibleMove();
                    ActivePossibleMoves(_possibleMoves);
                    piece.gameObject.transform.position =
                        pieceSelectionView.GetPlayerSelectedPieceNewPosition().position;
                }
            }
        }else
        {
            foreach (var piece in blackPieces)
            {
                selectedPiece = pieceSelectionView.GetSelectedPiece();
                if (piece.gameObject == selectedPiece)
                {
                    _playerSelectedPiece = piece;
                    _playerSelectedPiece.PossibleMove();
                    _possibleMoves = _playerSelectedPiece.GetPossibleMove();
                    ActivePossibleMoves(_possibleMoves);
                    piece.gameObject.transform.position =
                        pieceSelectionView.GetPlayerSelectedPieceNewPosition().position;
                }
            }
        }
        
    }

    public void ActivePossibleMoves(List<PiecePosition > positions)
    {
        for (int i = 0; i < positions.Count; i++)
        {
            var position=positions[i];
            Debug.Log($" X {position.x}  Y {position.y}");
            // Sorting Algorithms 
            var square = FindBoardSquare(position);
            
            Debug.Log(square);
            square.AcitveSqure(true);
        }
    }

    private BoardSquares FindBoardSquare(PiecePosition position)
    {
        foreach (var squre in squaresList)
        {
            if (squre.horizontal == position.x)
            {
                if(squre.vertical == position.y)
                {
                    return squre;
                }
                
            }
        }
        throw new Exception("Square Not Found");
    }
   
}
