using Chess.Board;
using UnityEditor;
using UnityEngine;

namespace DefaultNamespace
{
    public class BoardSquare:MonoBehaviour
    {
        public BoardSquare[] orderForOdd;// black -> whie 
        public BoardSquare[] orderForEven; // white black

        public GameObject parrent;

        private int xPos;

        private int yPos = 0;
        // black -> white 
        // white -black 
        public void SetBoardPieces()
        {
            for (int i = 0; i < 8; i++)
            {
                
                BoardSquare[] order = new BoardSquare[2];
                
                if (i%2==0)
                {
                    order = orderForOdd;

                }
                else
                {

                    order = orderForEven;
                }
                for (int j = 0; j < 8; j++)
                {
                    Instantiate( order[j%2],parrent.transform);
                    xPos += 10;
                }

                yPos += 10;
                xPos = 0;
            }
            PrefabUtility.SaveAsPrefabAsset(parrent, $"Assets/level2.prefab");

        }

    }
}