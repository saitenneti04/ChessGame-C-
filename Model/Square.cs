using System;
using System.Collections.Generic;
using System.Text;

namespace ChessGame;

public class Square
{
    public int Row { get; set; }
    public int Column { get; set; }
    public ChessPiece? OccupyingPiece { get; set; }
    public Square(int row, int column)
    {
        Row = row;
        Column = column;
        OccupyingPiece = null;
    }
}