using System;
using System.Windows.Forms;

namespace lab_6_op
{
    public partial class PromotionForm : Form
    {
        public char SelectedFigure { get; private set; } = 'Q';

        public PromotionForm()
        {
            InitializeComponent();
            btnQueen.Click += btnQueen_Click;
            btnRook.Click += btnRook_Click;
            btnBishop.Click += btnBishop_Click;
            btnKnight.Click += btnKnight_Click;
        }


        private void btnQueen_Click(object sender, EventArgs e)
        {
            SelectedFigure = 'Q';
            this.Close();
        }

        private void btnRook_Click(object sender, EventArgs e)
        {
            SelectedFigure = 'R';
            this.Close();
        }

        private void btnBishop_Click(object sender, EventArgs e)
        {
            SelectedFigure = 'B';
            this.Close();
        }

        private void btnKnight_Click(object sender, EventArgs e)
        {
            SelectedFigure = 'N';
            this.Close();
        }
    }
}