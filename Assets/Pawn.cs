using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class Pawn :Pieces
{


    public override void PossibleMove()
    {
        List<PiecePosition> piecePositions = new List<PiecePosition>( );
        piecePositions.Add(new PiecePosition(Pposition.x,Pposition.y+1));
        piecePositions.Add(new PiecePosition(Pposition.x,Pposition.y+2));
        // piecePositions.Add(new PiecePosition(Pposition.x+1,Pposition.y+1));


    }
}
