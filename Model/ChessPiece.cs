using System;
using System.Collections.Generic;
using System.Text;

namespace ChessGame;

public class ChessPiece
{
    public PieceType Type { get; set; }
    public PieceColor Color { get; set; }
    public ChessPiece(PieceType type, PieceColor color)
    {
        Type = type;
        Color = color;
    }
    public virtual bool CanMove(IBoard board,int startRow, int startCol, int destRow, int destCol)
    {
        return true;
    }
}
public enum PieceType
{
    Pawn,
    Rook,
    Knight,
    Bishop,
    Queen,
    King
}

public enum PieceColor
{
    White,
    Black
}

public class Pawn : ChessPiece
{
    public Pawn(PieceColor colour)
        : base(PieceType.Pawn, colour) { }

    public override bool CanMove(IBoard board, int startRow, int startCol, int destRow, int destCol)
    {
        int direction = Color == PieceColor.White ? -1 : 1;

        if (board.GetPiece(destRow, destCol) != null)
        {
            if (destRow == startRow + direction && Math.Abs(destCol - startCol) == 1)
            {
                return true;
            }
            return false;
        }
        else
        {
            int startingRow = Color == PieceColor.White ? 6 : 1;

            if (startingRow == startRow && (destRow == startRow + 2 * direction || destRow == startRow + direction) && startCol == destCol)
            {
                if (board.GetPiece(startRow + direction, startCol) == null) { return true; }
            }
            else if (destRow == startRow + direction && startCol == destCol)
            {
                return true;
            }
            return false;
        }
    }
}

public class Rook : ChessPiece
{
    public Rook(PieceColor colour)
        : base(PieceType.Rook, colour) { }
    public override bool CanMove(IBoard board, int startRow, int startCol, int destRow, int destCol)
    {
        if (startRow != destRow && startCol != destCol)
        {
            return false;
        }
        int rowStep = startRow == destRow ? 0 : (destRow > startRow ? 1 : -1);
        int colStep = startCol == destCol ? 0 : (destCol > startCol ? 1 : -1);
        int currentRow = startRow + rowStep;
        int currentCol = startCol + colStep;
        while (currentRow != destRow || currentCol != destCol)
        {
            if (board.GetPiece(currentRow, currentCol) != null)
            {
                return false;
            }
            currentRow += rowStep;
            currentCol += colStep;
        }
        return true;
    }
}

public class Bishop : ChessPiece
{
    public Bishop(PieceColor colour)
        : base(PieceType.Bishop, colour) { }
    public override bool CanMove(IBoard board, int startRow, int startCol, int destRow, int destCol)
    {
        if (Math.Abs(destRow - startRow) != Math.Abs(destCol - startCol))
        {
            return false;
        }
        int rowStep = destRow > startRow ? 1 : -1;
        int colStep = destCol > startCol ? 1 : -1;
        int currentRow = startRow + rowStep;
        int currentCol = startCol + colStep;
        while (currentRow != destRow && currentCol != destCol)
        {
            if (board.GetPiece(currentRow, currentCol) != null) { return false; }

            currentRow += rowStep;
            currentCol += colStep;
        }
        return true;
    }
}

public class Queen : ChessPiece
{
    public Queen(PieceColor colour)
        : base(PieceType.Queen, colour) { }
    public override bool CanMove(IBoard board, int startRow, int startCol, int destRow, int destCol)
    {
        Rook rook = new Rook(Color);
        Bishop bishop = new Bishop(Color);
        return rook.CanMove(board, startRow, startCol, destRow, destCol) || bishop.CanMove(board, startRow, startCol, destRow, destCol);
    }
}

public class Knight : ChessPiece
{
    public Knight(PieceColor color)
        : base(PieceType.Knight, color) { }

    public override bool CanMove(IBoard board, int startRow, int startCol, int destRow, int destCol)
    {
        if ( (!(Math.Abs(destRow - startRow) == 2 && Math.Abs(destCol - startCol) == 1))
             && (!(Math.Abs(destRow - startRow) == 1 && Math.Abs(destCol - startCol) == 2)))
        { return false; }

        return true;
    }
}

public class King : ChessPiece
{
    public King(PieceColor color)
        : base(PieceType.King, color) { }
    public override bool CanMove(IBoard board, int startRow, int startCol, int destRow, int destCol)
    {
        if (Math.Abs(destRow - startRow) <= 1 && Math.Abs(destCol - startCol) <= 1)
        {
            return true;
        }
        return false;
    }
}