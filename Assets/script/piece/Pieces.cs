
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public enum PieceType
{
    Knight,
    Bishop,
    Rook,
    Queen,
    King,
    Pawn
}

public enum Horizontal
{
    One=1,
    Two=2,
    Three=3,
    Four=4,
    Five,
    Six,
    Seven,
    Eight
}

public enum Vertical
{
    A,
    B,
    C,
    D,
    E,
    F,
    G,
    H
}
[Serializable]
public class PiecePosition
{
    public Horizontal x;
    public Vertical y;

    public PiecePosition(Horizontal h, Vertical v)
    {
        x = h;
        y = v;
    }
}

public abstract class Pieces:MonoBehaviour
{
    [SerializeField] protected PiecePosition Pposition;
    public PieceSelectionView pieceSelectionView;
    [SerializeField] PieceType _pieceType;
    protected List<PiecePosition> PosibaleMove = new List<PiecePosition>();
    public abstract void  PossibleMove();

    public void SetPosition(Horizontal x, Vertical y)
    {
        Pposition.x = x;
        Pposition.y = y;
    }

    public bool Move(Horizontal x, Vertical y)
    {
        foreach (var position in PosibaleMove)
        {
            if (position.x == x && position.y == y)
            {
                return true;
            } 
        }

        return false;
    }
    public List<PiecePosition> GetPossibleMove() => PosibaleMove;
// Test 
   
    public void ChangePiesPosition(Pieces selectedPieces , GameObject selectedPlace )
    {
        
        var newPos= pieceSelectionView.GetPlayerSelectedPieceNewPosition();
        var selectedPiece = pieceSelectionView.GetSelectedPiece();
        for (int i = 0; i < 7; i++)
        {
            if (selectedPieces.gameObject.CompareTag(((int)_pieceType).ToString()))
            {
               
            }
        }


    }
}