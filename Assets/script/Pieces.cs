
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
    One,
    Two,
    Three,
    Four,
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
    [FormerlySerializedAs("position")] [SerializeField] protected PiecePosition Pposition;
    [SerializeField] bool _isWhite;
    [SerializeField] PieceType _pieceType;
    protected List<PiecePosition> PosibaleMove;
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
// Test 
}