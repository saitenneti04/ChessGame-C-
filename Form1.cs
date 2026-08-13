namespace ChessGame
{
    public partial class Form1 : Form
    {
        private Game _game;
        private int? _selectedRow;
        private int? _selectedColumn;
        private Label _checkStatusLabel;

        public Form1(Game game)
        {
            _game = game;
            InitializeComponent();
            ClientSize = new Size(512, 552);
            tableLayoutPanel1.Dock = DockStyle.None;
            tableLayoutPanel1.Size = new Size(512, 512);
            tableLayoutPanel1.Location = new Point(0, 0);
            _checkStatusLabel = new Label();
            _checkStatusLabel.Location = new Point(0, 512);
            _checkStatusLabel.Size = new Size(512, 40);
            _checkStatusLabel.AutoSize = false;
            _checkStatusLabel.Text = "";
            _checkStatusLabel.Font = new Font("Arial", 16);
            _checkStatusLabel.TextAlign = ContentAlignment.MiddleCenter;
            Controls.Add(_checkStatusLabel);
            CreateBoard();
            RenderPieces();
        }


        private void RenderPieces()
        {
            for (int row = 0; row < _game.Board.Squares.GetLength(0); row++)
            {
                for (int col = 0; col < _game.Board.Squares.GetLength(1); col++)
                {
                    Square square = _game.Board.Squares[row, col];
                    Button button = (Button)tableLayoutPanel1.GetControlFromPosition(col, row);
                    if (square.OccupyingPiece != null)
                    {
                        Image image = GetPieceImage(square.OccupyingPiece);
                        Image resizedImage = new Bitmap(image, button.Width, button.Height);
                        button.Image = resizedImage;
                    }
                    else { button.Image = null; }
                }
            }
        }

        private Image GetPieceImage(ChessPiece piece)
        {
            if (piece.Type == PieceType.Pawn && piece.Color == PieceColor.White)
            {
                return Properties.Resources.WhitePawn;
            }
            else if (piece.Type == PieceType.Pawn && piece.Color == PieceColor.Black)
            {
                return Properties.Resources.BlackPawn;
            }
            else if (piece.Type == PieceType.Rook && piece.Color == PieceColor.White)
            {
                return Properties.Resources.WhiteRook;
            }
            else if (piece.Type == PieceType.Rook && piece.Color == PieceColor.Black)
            {
                return Properties.Resources.BlackRook;
            }
            else if (piece.Type == PieceType.Knight && piece.Color == PieceColor.White)
            {
                return Properties.Resources.WhiteHorse;
            }
            else if (piece.Type == PieceType.Knight && piece.Color == PieceColor.Black)
            {
                return Properties.Resources.BlackHorse;
            }
            else if (piece.Type == PieceType.Bishop && piece.Color == PieceColor.White)
            {
                return Properties.Resources.WhiteBishop;
            }
            else if (piece.Type == PieceType.Bishop && piece.Color == PieceColor.Black)
            {
                return Properties.Resources.BlackBishop;
            }
            else if (piece.Type == PieceType.Queen && piece.Color == PieceColor.White)
            {
                return Properties.Resources.WhiteQueen;
            }
            else if (piece.Type == PieceType.Queen && piece.Color == PieceColor.Black)
            {
                return Properties.Resources.BlackQueen;
            }
            else if (piece.Type == PieceType.King && piece.Color == PieceColor.White)
            {
                return Properties.Resources.WhiteKing;
            }
            else if (piece.Type == PieceType.King && piece.Color == PieceColor.Black)
            {
                return Properties.Resources.BlackKing;
            }
            throw new InvalidOperationException($"No image found for piece type {piece.Type} and color {piece.Color}"); 
        }
        private void CreateBoard()
        {
            for (int row = 0; row < tableLayoutPanel1.RowCount; row++)
            {
                for (int col = 0; col < tableLayoutPanel1.ColumnCount; col++)
                {
                    Button button = new Button();
                    button.Tag = (row, col);
                    button.Click += BoardButtonClick;
                    button.Dock = DockStyle.Fill;
                    button.Margin = Padding.Empty;
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderSize = 0;

                    if ((row + col) % 2 == 0) { button.BackColor = Color.White; }
                    else { button.BackColor = Color.Gray; }
                    tableLayoutPanel1.Controls.Add(button, col, row);
                }
            }
        }

        private void BoardButtonClick(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;
            
            var (row, col) = ((int, int))clickedButton.Tag;

            if (_selectedRow == null || _selectedColumn == null)
            {
                if (_game.Board.Squares[row, col].OccupyingPiece == null)
                {
                    return;
                }

                if (_game.Board.GetPiece(row, col).Color != _game.CurrentTurn)
                {
                    return;
                }

                _selectedRow = row;
                _selectedColumn = col;
                clickedButton.FlatAppearance.BorderSize = 3;
                clickedButton.FlatAppearance.BorderColor = Color.Red;
              
                return;
            }

            int fromRow = _selectedRow.Value;
            int fromCol = _selectedColumn.Value;

            ChessPiece? selectedPiece =
                _game.Board.Squares[fromRow, fromCol].OccupyingPiece;

            ChessPiece? clickedPiece =
                _game.Board.Squares[row, col].OccupyingPiece;

            // Clicking another piece of the same colour:
            // switch selection
            if (clickedPiece != null &&
                selectedPiece != null &&
                clickedPiece.Color == selectedPiece.Color)
            {
                Button previousButton =
                    (Button)tableLayoutPanel1.GetControlFromPosition(fromCol, fromRow);

                previousButton.FlatAppearance.BorderSize = 0;

                _selectedRow = row;
                _selectedColumn = col;

                clickedButton.FlatAppearance.BorderSize = 3;
                clickedButton.FlatAppearance.BorderColor = Color.Red;

                return;
            }

            if (_game.MovePiece(fromRow, fromCol, row, col))
            { 
                RenderPieces();
                UpdateGameStatus();
                Button previousButton = (Button)tableLayoutPanel1.GetControlFromPosition(fromCol, fromRow);
                previousButton.FlatAppearance.BorderSize = 0;
                _selectedRow = null;
                _selectedColumn = null;
            }

        }

        private void UpdateGameStatus()
        {
            if (_game.IsInCheck(_game.CurrentTurn))
            {
                if (_game.IsCheckmate(_game.CurrentTurn))
                { _checkStatusLabel.Text = $"CHECKMATE! {_game.CurrentTurn}  has lost!"; }
                else
                { _checkStatusLabel.Text = $"{_game.CurrentTurn} is in check!"; }
                
            }
            else
            {
                _checkStatusLabel.Text = "";
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }


    }
}
