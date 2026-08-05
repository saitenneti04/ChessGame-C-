using System;
using System.Collections.Generic;
using System.Text;
namespace ChessGame;
public class Game
{
    public Board Board { get; }
    public PieceColor CurrentTurn { get; private set; }
    public Game()
    {
        Board = new Board();
        CurrentTurn = PieceColor.White;
    }
    public bool MovePiece(int fromRow, int fromCol, int toRow, int toCol)
    { if (Board.MovePiece(fromRow, fromCol, toRow, toCol))
        {
            CurrentTurn = CurrentTurn == PieceColor.White ? PieceColor.Black : PieceColor.White;
            return true;
        }
        return false;
    }
}