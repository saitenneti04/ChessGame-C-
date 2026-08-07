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
    {
        ChessPiece? movingPiece = Board.GetPiece(fromRow, fromCol);
        if (!movingPiece.CanMove(Board, fromRow, fromCol, toRow, toCol))
        {
            return false;
        }
            
        ChessPiece? capturedPiece = Board.GetPiece(toRow, toCol);
        Board.Squares[toRow, toCol].OccupyingPiece = movingPiece;
        Board.Squares[fromRow, fromCol].OccupyingPiece = null;

        bool isInCheck = IsInCheck(CurrentTurn);

        if (isInCheck)
        {
            // Undo the move
            Board.Squares[fromRow, fromCol].OccupyingPiece = movingPiece;
            Board.Squares[toRow, toCol].OccupyingPiece = capturedPiece;
            return false;
        }

        CurrentTurn = CurrentTurn == PieceColor.White ? PieceColor.Black : PieceColor.White;
        return true;

    }

    public bool IsInCheck(PieceColor color)
    {
        Square kingLocation = Board.GetKingLocation(color);
        for (int row = 0; row < Board.Squares.GetLength(0); row++)
        {
            for (int col = 0; col < Board.Squares.GetLength(1); col++)
            {
                ChessPiece? piece = Board.Squares[row, col].OccupyingPiece;
                if (piece != null && piece.Color != color)
                {
                    if (piece.CanMove(Board, row, col, kingLocation.Row, kingLocation.Column))
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }
}