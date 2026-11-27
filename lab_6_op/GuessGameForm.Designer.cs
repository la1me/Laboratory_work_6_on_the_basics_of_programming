namespace lab_6_op
{
    partial class GuessGameForm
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
            label3 = new Label();
            textBoxA = new TextBox();
            textBoxB = new TextBox();
            buttonCheck = new Button();
            label4 = new Label();
            textBoxGuessAns = new TextBox();
            label5 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 67);
            label1.Name = "label1";
            label1.Size = new Size(347, 20);
            label1.TabIndex = 0;
            label1.Text = "Введите  значения a и b, предпологаемый ответ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 105);
            label2.Name = "label2";
            label2.Size = new Size(20, 20);
            label2.TabIndex = 1;
            label2.Text = "a:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 152);
            label3.Name = "label3";
            label3.Size = new Size(21, 20);
            label3.TabIndex = 2;
            label3.Text = "b:";
            // 
            // textBoxA
            // 
            textBoxA.Location = new Point(36, 102);
            textBoxA.Name = "textBoxA";
            textBoxA.Size = new Size(125, 27);
            textBoxA.TabIndex = 1;
            // 
            // textBoxB
            // 
            textBoxB.Location = new Point(36, 152);
            textBoxB.Name = "textBoxB";
            textBoxB.Size = new Size(125, 27);
            textBoxB.TabIndex = 2;
            // 
            // buttonCheck
            // 
            buttonCheck.Location = new Point(36, 254);
            buttonCheck.Name = "buttonCheck";
            buttonCheck.Size = new Size(184, 29);
            buttonCheck.TabIndex = 5;
            buttonCheck.Text = "Проверить значения";
            buttonCheck.UseVisualStyleBackColor = true;
            buttonCheck.Click += buttonCheck_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 191);
            label4.Name = "label4";
            label4.Size = new Size(175, 20);
            label4.TabIndex = 6;
            label4.Text = "предпологаемый ответ:";
            // 
            // textBoxGuessAns
            // 
            textBoxGuessAns.Location = new Point(193, 191);
            textBoxGuessAns.Name = "textBoxGuessAns";
            textBoxGuessAns.Size = new Size(125, 27);
            textBoxGuessAns.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 9);
            label5.Name = "label5";
            label5.Size = new Size(285, 20);
            label5.TabIndex = 7;
            label5.Text = "sin^2( (3 * p / 4) + (a / 3) ) + cos(b)^(1/2)";
            // 
            // GuessGameForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 453);
            Controls.Add(label5);
            Controls.Add(textBoxGuessAns);
            Controls.Add(label4);
            Controls.Add(buttonCheck);
            Controls.Add(textBoxB);
            Controls.Add(textBoxA);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "GuessGameForm";
            Text = "GuessGameForm";
            FormClosing += Lab_6_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBoxA;
        private TextBox textBoxB;
        private Button buttonCheck;
        private Label label4;
        private TextBox textBoxGuessAns;
        private Label label5;
    }
}