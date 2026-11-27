using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace lab_6_op
{
    public partial class ArraySorterForm : Form
    {
        public ArraySorterForm()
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

        private void buttonSort_Click(object sender, EventArgs e)
        {
            string startMass;
            string shakeSortMasa;
            string gnomSortMass;
            string time;

            int a;
            while (!int.TryParse(textBoxArrayRasm.Text, out a) && !checkBox1.Checked)
            {
                MessageBox.Show("Ошибка неверно введён размер.");
            }

            if (checkBox1.Checked)
            {
                ArraySorter sorterDefault = new ArraySorter();
                sorterDefault.MassivSort(out startMass, out gnomSortMass, out shakeSortMasa, out time);
            }
            else
            {
                ArraySorter sorterCustom = new ArraySorter(a);
                sorterCustom.MassivSort(out startMass, out gnomSortMass, out shakeSortMasa, out time);
            }

            if (a <= 10 || checkBox1.Checked)
            {
                textBoxStandartArr.Text = startMass;
                textBoxGnomSort.Text = gnomSortMass;
                textBoxShakeSort.Text = shakeSortMasa;
                textBoxTimeRes.Text = time;
            }
            else
            {
                textBoxStandartArr.Text = "Размер массива больше 10 вывода не будет.";
                textBoxGnomSort.Text = "";
                textBoxShakeSort.Text = "";
                textBoxTimeRes.Text = time;
            }

        }
    }
}
