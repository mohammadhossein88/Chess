using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
public class Knight: Pieces
    {
        public List<PiecePosition> piecePositions = new List<PiecePosition>( );
        public override void PossibleMove()
        {
            PosibaleMove.Add(new PiecePosition(Pposition.x+1,Pposition.y+2));
            PosibaleMove.Add(new PiecePosition(Pposition.x-1,Pposition.y+2));
            PosibaleMove.Add(new PiecePosition(Pposition.x+2,Pposition.y+1));
            PosibaleMove.Add(new PiecePosition(Pposition.x+2,Pposition.y-1));
            PosibaleMove.Add(new PiecePosition(Pposition.x-2,Pposition.y+1));
            PosibaleMove.Add(new PiecePosition(Pposition.x-2,Pposition.y-1));
            PosibaleMove.Add(new PiecePosition(Pposition.x-1,Pposition.y-2));
            PosibaleMove.Add(new PiecePosition(Pposition.x+1,Pposition.y-2));
        }
    }
