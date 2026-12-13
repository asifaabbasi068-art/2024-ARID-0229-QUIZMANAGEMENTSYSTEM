namespace QUIZMANAGEMENTSYSTEM
{
    partial class TakeQuizForm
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
            cmbQuiz = new ComboBox();
            Label1 = new Label();
            rbA = new RadioButton();
            rbB = new RadioButton();
            rbC = new RadioButton();
            rbD = new RadioButton();
            btnStart = new Button();
            SuspendLayout();
            // 
            // cmbQuiz
            // 
            cmbQuiz.FormattingEnabled = true;
            cmbQuiz.Location = new Point(296, 57);
            cmbQuiz.Name = "cmbQuiz";
            cmbQuiz.Size = new Size(182, 33);
            cmbQuiz.TabIndex = 0;
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.Location = new Point(248, 129);
            Label1.Name = "Label1";
            Label1.Size = new Size(100, 25);
            Label1.TabIndex = 1;
            Label1.Tag = "lblQuestion";
            Label1.Text = "lblquestion";
            // 
            // rbA
            // 
            rbA.AutoSize = true;
            rbA.Location = new Point(306, 168);
            rbA.Name = "rbA";
            rbA.Size = new Size(66, 29);
            rbA.TabIndex = 2;
            rbA.TabStop = true;
            rbA.Tag = "rbA";
            rbA.Text = "rbA";
            rbA.UseVisualStyleBackColor = true;
            // 
            // rbB
            // 
            rbB.AutoSize = true;
            rbB.Location = new Point(306, 213);
            rbB.Name = "rbB";
            rbB.Size = new Size(64, 29);
            rbB.TabIndex = 3;
            rbB.TabStop = true;
            rbB.Text = "rbB";
            rbB.UseVisualStyleBackColor = true;
            // 
            // rbC
            // 
            rbC.AutoSize = true;
            rbC.Location = new Point(306, 257);
            rbC.Name = "rbC";
            rbC.Size = new Size(65, 29);
            rbC.TabIndex = 4;
            rbC.TabStop = true;
            rbC.Text = "rbC";
            rbC.UseVisualStyleBackColor = true;
            // 
            // rbD
            // 
            rbD.AutoSize = true;
            rbD.Location = new Point(306, 307);
            rbD.Name = "rbD";
            rbD.Size = new Size(67, 29);
            rbD.TabIndex = 5;
            rbD.TabStop = true;
            rbD.Text = "rbD";
            rbD.UseVisualStyleBackColor = true;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(382, 390);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(112, 34);
            btnStart.TabIndex = 6;
            btnStart.Text = "start";
            btnStart.UseVisualStyleBackColor = true;
            // 
            // TakeQuizForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(1273, 566);
            Controls.Add(btnStart);
            Controls.Add(rbD);
            Controls.Add(rbC);
            Controls.Add(rbB);
            Controls.Add(rbA);
            Controls.Add(Label1);
            Controls.Add(cmbQuiz);
            Name = "TakeQuizForm";
            Text = "TakeQuizForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbQuiz;
        private Label Label1;
        private RadioButton rbA;
        private RadioButton rbB;
        private RadioButton rbC;
        private RadioButton rbD;
        private Button btnStart;
    }
}