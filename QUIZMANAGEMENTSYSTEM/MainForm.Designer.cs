namespace QUIZMANAGEMENTSYSTEM
{
    partial class MainForm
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
            lblWelcome = new Label();
            btnSubjects = new Button();
            btnQuizzes = new Button();
            btnQuestions = new Button();
            btnStudents = new Button();
            btnTakeQuiz = new Button();
            btnResults = new Button();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.Location = new Point(276, 24);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(173, 38);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "WELLCOME";
            // 
            // btnSubjects
            // 
            btnSubjects.Location = new Point(63, 103);
            btnSubjects.Name = "btnSubjects";
            btnSubjects.Size = new Size(167, 34);
            btnSubjects.TabIndex = 1;
            btnSubjects.Text = "Manage subjects";
            btnSubjects.UseVisualStyleBackColor = true;
            // 
            // btnQuizzes
            // 
            btnQuizzes.Location = new Point(280, 103);
            btnQuizzes.Name = "btnQuizzes";
            btnQuizzes.Size = new Size(169, 34);
            btnQuizzes.TabIndex = 2;
            btnQuizzes.Text = "Manage Quizzes";
            btnQuizzes.UseVisualStyleBackColor = true;
            // 
            // btnQuestions
            // 
            btnQuestions.Location = new Point(41, 200);
            btnQuestions.Name = "btnQuestions";
            btnQuestions.Size = new Size(177, 34);
            btnQuestions.TabIndex = 3;
            btnQuestions.Text = "Manage Questions";
            btnQuestions.UseVisualStyleBackColor = true;
            // 
            // btnStudents
            // 
            btnStudents.Location = new Point(295, 200);
            btnStudents.Name = "btnStudents";
            btnStudents.Size = new Size(195, 34);
            btnStudents.TabIndex = 4;
            btnStudents.Text = "Manage students";
            btnStudents.UseVisualStyleBackColor = true;
            // 
            // btnTakeQuiz
            // 
            btnTakeQuiz.Location = new Point(63, 320);
            btnTakeQuiz.Name = "btnTakeQuiz";
            btnTakeQuiz.Size = new Size(112, 34);
            btnTakeQuiz.TabIndex = 5;
            btnTakeQuiz.Text = "TakeQuiz";
            btnTakeQuiz.UseVisualStyleBackColor = true;
            // 
            // btnResults
            // 
            btnResults.Location = new Point(295, 320);
            btnResults.Name = "btnResults";
            btnResults.Size = new Size(112, 34);
            btnResults.TabIndex = 6;
            btnResults.Text = "View Result";
            btnResults.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(568, 395);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(112, 34);
            btnLogout.TabIndex = 7;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogout);
            Controls.Add(btnResults);
            Controls.Add(btnTakeQuiz);
            Controls.Add(btnStudents);
            Controls.Add(btnQuestions);
            Controls.Add(btnQuizzes);
            Controls.Add(btnSubjects);
            Controls.Add(lblWelcome);
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private Button btnSubjects;
        private Button btnQuizzes;
        private Button btnQuestions;
        private Button btnStudents;
        private Button btnTakeQuiz;
        private Button btnResults;
        private Button btnLogout;
    }
}