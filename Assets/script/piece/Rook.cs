using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
public class Rook: Pieces
    {
        public List<PiecePosition> piecePositions = new List<PiecePosition>( );
        public override void PossibleMove()
        {
            for (int i = 0; i < 8; i++)
            {
                piecePositions.Add(new PiecePosition(Pposition.x,Pposition.y+i));
                piecePositions.Add(new PiecePosition(Pposition.x,Pposition.y-i));
                piecePositions.Add(new PiecePosition(Pposition.x+i,Pposition.y));
                piecePositions.Add(new PiecePosition(Pposition.x-i,Pposition.y));
            }
            //piecePositions.Add(new PiecePosition(Pposition.x-2,Pposition.y));
            //piecePositions.Add(new PiecePosition(Pposition.x-3,Pposition.y));
        }
        
    }
