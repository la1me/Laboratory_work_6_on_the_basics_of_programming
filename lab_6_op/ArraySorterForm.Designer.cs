namespace lab_6_op
{
    partial class ArraySorterForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            textBoxArrayRasm = new TextBox();
            buttonSort = new Button();
            labelGeneratetArr = new Label();
            label4 = new Label();
            label5 = new Label();
            lable6 = new Label();
            labelStandartArray = new Label();
            label3 = new Label();
            textBoxStandartArr = new TextBox();
            textBoxGnomSort = new TextBox();
            textBoxShakeSort = new TextBox();
            textBoxTimeRes = new TextBox();
            checkBox1 = new CheckBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(361, 20);
            label1.TabIndex = 0;
            label1.Text = "Задайте размер массива или оставте поле пустым";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 48);
            label2.Name = "label2";
            label2.Size = new Size(125, 20);
            label2.TabIndex = 1;
            label2.Text = "Размер массива:";
            // 
            // textBoxArrayRasm
            // 
            textBoxArrayRasm.Location = new Point(143, 48);
            textBoxArrayRasm.Name = "textBoxArrayRasm";
            textBoxArrayRasm.Size = new Size(125, 27);
            textBoxArrayRasm.TabIndex = 2;
            // 
            // buttonSort
            // 
            buttonSort.Location = new Point(12, 87);
            buttonSort.Name = "buttonSort";
            buttonSort.Size = new Size(110, 29);
            buttonSort.TabIndex = 3;
            buttonSort.Text = "Сортировать";
            buttonSort.UseVisualStyleBackColor = true;
            buttonSort.Click += buttonSort_Click;
            // 
            // labelGeneratetArr
            // 
            labelGeneratetArr.AutoSize = true;
            labelGeneratetArr.Location = new Point(12, 129);
            labelGeneratetArr.Name = "labelGeneratetArr";
            labelGeneratetArr.Size = new Size(189, 20);
            labelGeneratetArr.TabIndex = 4;
            labelGeneratetArr.Text = "Сгенерированый Массив:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 204);
            label4.Name = "label4";
            label4.Size = new Size(64, 20);
            label4.TabIndex = 5;
            label4.Text = "Гномья:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 260);
            label5.Name = "label5";
            label5.Size = new Size(50, 20);
            label5.TabIndex = 6;
            label5.Text = "Шейк:";
            // 
            // lable6
            // 
            lable6.AutoSize = true;
            lable6.Location = new Point(12, 309);
            lable6.Name = "lable6";
            lable6.Size = new Size(91, 20);
            lable6.TabIndex = 7;
            lable6.Text = "TimeResults:";
            // 
            // labelStandartArray
            // 
            labelStandartArray.AutoSize = true;
            labelStandartArray.Location = new Point(207, 129);
            labelStandartArray.Name = "labelStandartArray";
            labelStandartArray.Size = new Size(0, 20);
            labelStandartArray.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 165);
            label3.Name = "label3";
            label3.Size = new Size(202, 20);
            label3.TabIndex = 9;
            label3.Text = "Отсортированные массивы";
            // 
            // textBoxStandartArr
            // 
            textBoxStandartArr.Location = new Point(207, 126);
            textBoxStandartArr.Name = "textBoxStandartArr";
            textBoxStandartArr.ReadOnly = true;
            textBoxStandartArr.Size = new Size(797, 27);
            textBoxStandartArr.TabIndex = 10;
            // 
            // textBoxGnomSort
            // 
            textBoxGnomSort.Location = new Point(109, 201);
            textBoxGnomSort.Name = "textBoxGnomSort";
            textBoxGnomSort.ReadOnly = true;
            textBoxGnomSort.Size = new Size(895, 27);
            textBoxGnomSort.TabIndex = 11;
            // 
            // textBoxShakeSort
            // 
            textBoxShakeSort.Location = new Point(109, 257);
            textBoxShakeSort.Name = "textBoxShakeSort";
            textBoxShakeSort.ReadOnly = true;
            textBoxShakeSort.Size = new Size(895, 27);
            textBoxShakeSort.TabIndex = 12;
            // 
            // textBoxTimeRes
            // 
            textBoxTimeRes.Location = new Point(109, 302);
            textBoxTimeRes.Name = "textBoxTimeRes";
            textBoxTimeRes.ReadOnly = true;
            textBoxTimeRes.Size = new Size(895, 27);
            textBoxTimeRes.TabIndex = 13;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(274, 51);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(144, 24);
            checkBox1.TabIndex = 14;
            checkBox1.Text = "Без параметров";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // ArraySorterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1016, 450);
            Controls.Add(checkBox1);
            Controls.Add(textBoxTimeRes);
            Controls.Add(textBoxShakeSort);
            Controls.Add(textBoxGnomSort);
            Controls.Add(textBoxStandartArr);
            Controls.Add(label3);
            Controls.Add(labelStandartArray);
            Controls.Add(lable6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(labelGeneratetArr);
            Controls.Add(buttonSort);
            Controls.Add(textBoxArrayRasm);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ArraySorterForm";
            Text = "ArraySorterForm";
            FormClosing += Lab_6_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBoxArrayRasm;
        private Button buttonSort;
        private Label labelGeneratetArr;
        private Label label4;
        private Label label5;
        private Label lable6;
        private Label labelStandartArray;
        private Label label3;
        private TextBox textBoxStandartArr;
        private TextBox textBoxGnomSort;
        private TextBox textBoxShakeSort;
        private TextBox textBoxTimeRes;
        private CheckBox checkBox1;
    }
}