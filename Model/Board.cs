using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ChessGame;

public class Board : IBoard
{
    public Square[,] Squares { get; set; }
    public Board()
    {
        Squares = new Square[8, 8];
        for (int row = 0; row < 8; row++)
        {
            for (int col = 0; col < 8; col++)
            {
                Squares[row, col] = new Square(row, col);
                if (row == 1 || row == 6)
                {
                    Squares[row, col].OccupyingPiece = new Pawn(row == 1 ? PieceColor.Black : PieceColor.White);
                }

                if (row == 0 || row == 7)
                {
                    PieceColor color = row == 0 ? PieceColor.Black : PieceColor.White;
                    if (col == 0 || col == 7)
                    {
                        Squares[row, col].OccupyingPiece = new Rook(color);
                    }
                    else if (col == 1 || col == 6)
                    {
                        Squares[row, col].OccupyingPiece = new Knight(color);
                    }
                    else if (col == 2 || col == 5)
                    {
                        Squares[row, col].OccupyingPiece = new Bishop(color);
                    }
                    else if (col == 3)
                    {
                        Squares[row, col].OccupyingPiece = new Queen(color);
                    }
                    else if (col == 4)
                    {
                        Squares[row, col].OccupyingPiece = new King(color);
                    }
                }
            }
        }
    }

    public ChessPiece? GetPiece(int row, int col)
    {
        return Squares[row, col].OccupyingPiece;
    }

    public Square GetKingLocation(PieceColor color)
    {
        for (int row = 0; row < Squares.GetLength(0); row++)
        {
            for (int col = 0; col < Squares.GetLength(1); col++)
            {
                ChessPiece? piece = Squares[row, col].OccupyingPiece;
                if (piece is King && piece.Color == color)
                {
                    return Squares[row, col];
                }
            }
        }
        throw new InvalidOperationException("King not found");
    }
}

public interface IBoard
{
    ChessPiece? GetPiece(int row, int col);
}