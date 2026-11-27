using lab_6_op.lab_6_op;
namespace lab_6_op
{
    public partial class ChessGameForm : Form
    {
        private ChessGame game = new ChessGame();
        private int selectedRow = -1;
        private int selectedCol = -1;

        public ChessGameForm()
        {
            InitializeComponent();
            SetupBoard();
            DrawBoard();
            lblStatus.Text = game.GetGameStatus();
        }
        private void SetupBoard()
        {
            int cellSize = 55;

            dataGridView1.ColumnCount = 8;
            dataGridView1.RowCount = 8;
            dataGridView1.Location = new Point(15, 15);
            dataGridView1.Size = new Size(cellSize * 8 + 4, cellSize * 8 + 4);
            dataGridView1.ScrollBars = ScrollBars.None;

            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            dataGridView1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI Symbol", 20F, FontStyle.Regular);
            dataGridView1.DefaultCellStyle.Padding = new Padding(0);
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.False;

            for (int i = 0; i < 8; i++)
            {
                dataGridView1.Columns[i].Width = cellSize;
                dataGridView1.Rows[i].Height = cellSize;
            }
        }
        private void DrawBoard()
        {
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    char fig = game.Pole[r, c];
                    dataGridView1.Rows[r].Cells[c].Value = game.GetFigureSymbol(fig);
                    if (r == selectedRow && c == selectedCol)
                        dataGridView1.Rows[r].Cells[c].Style.BackColor = Color.Yellow;
                    else if ((r + c) % 2 == 0)
                        dataGridView1.Rows[r].Cells[c].Style.BackColor = Color.Beige;
                    else
                        dataGridView1.Rows[r].Cells[c].Style.BackColor = Color.SandyBrown;
                }
            }
            dataGridView1.ClearSelection();
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || game.IsGameOver)
                return;

            int r = e.RowIndex;
            int c = e.ColumnIndex;
            if (selectedRow == -1)
            {
                if (game.IsOwnFigure(r, c))
                {
                    selectedRow = r;
                    selectedCol = c;
                    DrawBoard();
                }
                else
                {
                    lblStatus.Text = "Выберите свою фигуру!";
                }
            }
            else
            {
                if (game.IsOwnFigure(r, c))
                {
                    selectedRow = r;
                    selectedCol = c;
                    DrawBoard();
                    return;
                }
                string status = game.MakeMove(selectedRow, selectedCol, r, c, out bool needPromotion);

                if (needPromotion)
                {
                    PromotionForm promoForm = new PromotionForm();
                    promoForm.ShowDialog();

                    game.PromotePawn(r, c, promoForm.SelectedFigure);
                    status = game.GetGameStatus();
                }

                selectedRow = -1;
                selectedCol = -1;
                DrawBoard();
                lblStatus.Text = status;
            }
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            game.ResetGame();
            selectedRow = -1;
            selectedCol = -1;
            DrawBoard();
            lblStatus.Text = game.GetGameStatus();
        }

        private void lblStatus_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
