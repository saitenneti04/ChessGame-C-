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
    public bool IsCheckmate(PieceColor color)
    { 
        for (int row = 0; row < Board.Squares.GetLength(0); row++)
        {
            for (int col = 0; col < Board.Squares.GetLength(1); col++)
            {
                ChessPiece? piece = Board.Squares[row, col].OccupyingPiece;
                if (piece != null && piece.Color == color)
                {
                    // Check if any move by this piece results in escaping check
                    for (int toRow = 0; toRow < Board.Squares.GetLength(0); toRow++)
                    {
                        for (int toCol = 0; toCol < Board.Squares.GetLength(1); toCol++)
                        {
                            ChessPiece? capturedPiece = Board.Squares[toRow, toCol].OccupyingPiece;
                            if (capturedPiece != null && capturedPiece.Color == color) { continue; }
                            if (toCol == col && toRow == row || Board.GetPiece(toRow, toCol) != null && Board.GetPiece(toRow, toCol).Type == PieceType.King  ) { continue; }

                            if (piece.CanMove(Board, row, col, toRow, toCol))
                            {
                                // Temporarily make the move
                                Board.Squares[toRow, toCol].OccupyingPiece = piece;
                                Board.Squares[row, col].OccupyingPiece = null;

                                bool isInCheck = IsInCheck(color);

                                // Undo the move
                                Board.Squares[row, col].OccupyingPiece = piece;
                                Board.Squares[toRow, toCol].OccupyingPiece = capturedPiece;

                                if (!isInCheck)
                                {
                                    return false;
                                }
                            }
                        }
                    }
                }
            }
        }
        return true;
    }
}