using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Chess.Board;
using Chess.Core.Enums;
using Unity.VisualScripting;
using UnityEngine;
public class BoardSquareSetup : MonoBehaviour
{
    public List<BoardSquare> squares = new List<BoardSquare>();
    public List<BoardSquare> blackSquare = new List<BoardSquare>();
    public List<BoardSquare> whiteSquare = new List<BoardSquare>();
    public GameObject white;
    public GameObject black;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        var rankArray=   Enum.GetValues(typeof(Rank));
        var fileArray = Enum.GetValues(typeof(File));
        squares = gameObject.transform.GetComponentsInChildren<BoardSquare>().ToList();
        int boardSquareCounter = 0;
        foreach (Rank rank in rankArray)
        {
           
            int counter = 2;
            foreach (File file in fileArray)
            {
                
                counter++;
                var square = squares[boardSquareCounter];
                square.file = file;
                square.rank = rank;
                square.isWhiteSquare = (counter % 2 == 1);
                square.name = $"{file}{rank}";
    
                if (  square.isWhiteSquare)
                {
                    whiteSquare.Add(square);
                    square.isWhiteSquare = (counter % 2 == 1);
                    
                }
                else
                {
                    blackSquare.Add(square);

                }
                boardSquareCounter++;
            }
        }
        
   
    }

    public void SetBoardPieces()
    {
        for (int i = 0; i < 8; i++)
        {
            if (i%2==0)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (j%2==0)
                    {
                        Instantiate(black);
                    }
                    else
                    {
                        Instantiate(white);
                    }
                
                
                }   
            }
            else
            {
                for (int j = 0; j < 8; j++)
                {
                    if (j%2==0)
                    {
                        Instantiate(white);
                    }
                    else
                    {
                        Instantiate(black);
                    }
                
                
                }   
                
            }
           
            
        }
    }

    
}
