namespace lab_6_op
{
    partial class Lab_6
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            FunctionGame = new Button();
            Author = new Button();
            ArraySort = new Button();
            ChessGame = new Button();
            ExitButton = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            SuspendLayout();
            // 
            // FunctionGame
            // 
            FunctionGame.Location = new Point(97, 61);
            FunctionGame.Name = "FunctionGame";
            FunctionGame.Size = new Size(188, 32);
            FunctionGame.TabIndex = 0;
            FunctionGame.Text = "Отгадай ответ";
            FunctionGame.UseVisualStyleBackColor = true;
            FunctionGame.Click += FunctionGame_Click;
            // 
            // Author
            // 
            Author.Location = new Point(97, 99);
            Author.Name = "Author";
            Author.Size = new Size(188, 32);
            Author.TabIndex = 1;
            Author.Text = "Об авторе";
            Author.UseVisualStyleBackColor = true;
            Author.Click += Author_Click;
            // 
            // ArraySort
            // 
            ArraySort.Location = new Point(97, 137);
            ArraySort.Name = "ArraySort";
            ArraySort.Size = new Size(188, 32);
            ArraySort.TabIndex = 3;
            ArraySort.Text = "Сортировка массивов";
            ArraySort.UseVisualStyleBackColor = true;
            ArraySort.Click += ArraySort_Click;
            // 
            // ChessGame
            // 
            ChessGame.Location = new Point(97, 175);
            ChessGame.Name = "ChessGame";
            ChessGame.Size = new Size(188, 32);
            ChessGame.TabIndex = 4;
            ChessGame.Text = "Шахматы";
            ChessGame.UseVisualStyleBackColor = true;
            ChessGame.Click += ChessGame_Click;
            // 
            // ExitButton
            // 
            ExitButton.Location = new Point(97, 252);
            ExitButton.Name = "ExitButton";
            ExitButton.Size = new Size(188, 32);
            ExitButton.TabIndex = 5;
            ExitButton.Text = "Выход";
            ExitButton.UseVisualStyleBackColor = true;
            ExitButton.Click += ExitButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(103, 9);
            label1.Name = "label1";
            label1.Size = new Size(176, 20);
            label1.TabIndex = 6;
            label1.Text = "Выберрите пункт меню.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(74, 67);
            label2.Name = "label2";
            label2.Size = new Size(17, 20);
            label2.TabIndex = 7;
            label2.Text = "1";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(74, 105);
            label3.Name = "label3";
            label3.Size = new Size(17, 20);
            label3.TabIndex = 8;
            label3.Text = "2";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(74, 143);
            label4.Name = "label4";
            label4.Size = new Size(17, 20);
            label4.TabIndex = 9;
            label4.Text = "3";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(74, 181);
            label5.Name = "label5";
            label5.Size = new Size(17, 20);
            label5.TabIndex = 10;
            label5.Text = "4";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(74, 257);
            label6.Name = "label6";
            label6.Size = new Size(17, 20);
            label6.TabIndex = 11;
            label6.Text = "5";
            // 
            // Lab_6
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 353);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(ExitButton);
            Controls.Add(ArraySort);
            Controls.Add(ChessGame);
            Controls.Add(Author);
            Controls.Add(FunctionGame);
            MaximizeBox = false;
            Name = "Lab_6";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lab_6";
            FormClosing += Lab_6_FormClosing;
            Load += Lab_6_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button FunctionGame;
        private Button Author;
        private TextBox textBox1;
        private Button ArraySort;
        private Button ChessGame;
        private Button ExitButton;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
    }
}
