using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
public class King:Pieces
    {
        public List<PiecePosition> piecePositions = new List<PiecePosition>( );
        public override void PossibleMove()
        {
            piecePositions.Add(new PiecePosition(Pposition.x+1,Pposition.y+1));
            piecePositions.Add(new PiecePosition(Pposition.x+1,Pposition.y-1));
            piecePositions.Add(new PiecePosition(Pposition.x-1,Pposition.y+1));
            piecePositions.Add(new PiecePosition(Pposition.x-1,Pposition.y-1));
            piecePositions.Add(new PiecePosition(Pposition.x,Pposition.y+1));
            piecePositions.Add(new PiecePosition(Pposition.x,Pposition.y-1));
            piecePositions.Add(new PiecePosition(Pposition.x+1,Pposition.y));
            piecePositions.Add(new PiecePosition(Pposition.x-1,Pposition.y));
            //piecePositions.Add(new PiecePosition(Pposition.x+2,Pposition.y));
            
        }
    }
