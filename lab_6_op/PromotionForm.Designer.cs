namespace lab_6_op
{
    partial class PromotionForm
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
            btnQueen = new Button();
            btnRook = new Button();
            btnBishop = new Button();
            btnKnight = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnQueen
            // 
            btnQueen.Location = new Point(113, 48);
            btnQueen.Name = "btnQueen";
            btnQueen.Size = new Size(94, 29);
            btnQueen.TabIndex = 0;
            btnQueen.Text = "Ферзь";
            btnQueen.UseVisualStyleBackColor = true;
            // 
            // btnRook
            // 
            btnRook.Location = new Point(113, 83);
            btnRook.Name = "btnRook";
            btnRook.Size = new Size(94, 29);
            btnRook.TabIndex = 1;
            btnRook.Text = "Ладья";
            btnRook.UseVisualStyleBackColor = true;
            // 
            // btnBishop
            // 
            btnBishop.Location = new Point(113, 118);
            btnBishop.Name = "btnBishop";
            btnBishop.Size = new Size(94, 29);
            btnBishop.TabIndex = 2;
            btnBishop.Text = "Слон";
            btnBishop.UseVisualStyleBackColor = true;
            // 
            // btnKnight
            // 
            btnKnight.Location = new Point(113, 153);
            btnKnight.Name = "btnKnight";
            btnKnight.Size = new Size(94, 29);
            btnKnight.TabIndex = 3;
            btnKnight.Text = "Конь";
            btnKnight.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 9);
            label1.Name = "label1";
            label1.Size = new Size(259, 20);
            label1.TabIndex = 4;
            label1.Text = "Выберите фигуру для превращения";
            // 
            // PromotionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 231);
            Controls.Add(label1);
            Controls.Add(btnKnight);
            Controls.Add(btnBishop);
            Controls.Add(btnRook);
            Controls.Add(btnQueen);
            Name = "PromotionForm";
            Text = "PromotionForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnQueen;
        private Button btnRook;
        private Button btnBishop;
        private Button btnKnight;
        private Label label1;
    }
}