using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
public class Queen:Pieces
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
                piecePositions.Add(new PiecePosition(Pposition.x+i,Pposition.y+i));
                piecePositions.Add(new PiecePosition(Pposition.x+i,Pposition.y-i));
                piecePositions.Add(new PiecePosition(Pposition.x-i,Pposition.y+i));
                piecePositions.Add(new PiecePosition(Pposition.x-i,Pposition.y-i));
            }
        }
    }
