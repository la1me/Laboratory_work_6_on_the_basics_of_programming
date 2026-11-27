namespace lab_6_op
{
    public partial class Lab_6 : Form
    {
        public Lab_6()
        {
            InitializeComponent();
        }

        private void Lab_6_Load(object sender, EventArgs e)
        {

        }

        private void FunctionGame_Click(object sender, EventArgs e)
        {
            GuessGameForm form = new GuessGameForm();
            form.ShowDialog();
        }

        private void Author_Click(object sender, EventArgs e)
        {
            AuthorForm form = new AuthorForm();
            form.ShowDialog();
        }

        private void ArraySort_Click(object sender, EventArgs e)
        {
            ArraySorterForm form = new ArraySorterForm();
            form.ShowDialog();
        }

        private void ChessGame_Click(object sender, EventArgs e)
        {
            ChessGameForm form = new ChessGameForm();
            form.ShowDialog();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Lab_6_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Вы действительно хотите выйти из программы?",
                "Подтверждение выхода",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
