using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace lab_6_op
{
    public partial class GuessGameForm : Form
    {
        public GuessGameForm()
        {
            InitializeComponent();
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

        private void buttonCheck_Click(object sender, EventArgs e)
        {
            double a = 0;
            double b = 0;
            double ans = 0;

            if (!double.TryParse(textBoxA.Text, out a) || !double.TryParse(textBoxB.Text, out b) || !double.TryParse(textBoxGuessAns.Text, out ans))
            {
                MessageBox.Show("Ошибка ввода!");
            }
            else
            {
                GuessGame.StartGame(a, b, ans);
            }
        }
    }
}
