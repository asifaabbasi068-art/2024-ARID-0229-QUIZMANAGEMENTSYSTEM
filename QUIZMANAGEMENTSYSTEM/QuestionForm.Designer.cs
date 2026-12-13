namespace QUIZMANAGEMENTSYSTEM
{
    partial class QuestionForm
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
            txtName = new TextBox();
            txtA = new TextBox();
            txtB = new TextBox();
            txtC = new TextBox();
            txtD = new TextBox();
            txtCorrect = new TextBox();
            txtSearch = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dgvSubjects = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvSubjects).BeginInit();
            SuspendLayout();
            // 
            // cmbQuiz
            // 
            cmbQuiz.FormattingEnabled = true;
            cmbQuiz.Location = new Point(180, 12);
            cmbQuiz.Name = "cmbQuiz";
            cmbQuiz.Size = new Size(182, 33);
            cmbQuiz.TabIndex = 0;
            cmbQuiz.Text = "new";
            // 
            // txtName
            // 
            txtName.Location = new Point(212, 51);
            txtName.Name = "txtName";
            txtName.Size = new Size(150, 31);
            txtName.TabIndex = 1;
            txtName.Text = "question";
            // 
            // txtA
            // 
            txtA.Location = new Point(212, 107);
            txtA.Name = "txtA";
            txtA.Size = new Size(150, 31);
            txtA.TabIndex = 2;
            txtA.Text = "new";
            // 
            // txtB
            // 
            txtB.Location = new Point(212, 169);
            txtB.Name = "txtB";
            txtB.Size = new Size(150, 31);
            txtB.TabIndex = 3;
            txtB.Text = "new";
            // 
            // txtC
            // 
            txtC.Location = new Point(212, 228);
            txtC.Name = "txtC";
            txtC.Size = new Size(150, 31);
            txtC.TabIndex = 4;
            txtC.Text = "new";
            // 
            // txtD
            // 
            txtD.Location = new Point(212, 288);
            txtD.Name = "txtD";
            txtD.Size = new Size(150, 31);
            txtD.TabIndex = 5;
            txtD.Text = "new";
            // 
            // txtCorrect
            // 
            txtCorrect.Location = new Point(212, 351);
            txtCorrect.Name = "txtCorrect";
            txtCorrect.Size = new Size(150, 31);
            txtCorrect.TabIndex = 6;
            txtCorrect.Text = "new";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(212, 408);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(150, 31);
            txtSearch.TabIndex = 7;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(458, 429);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(470, 507);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(458, 582);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // dgvSubjects
            // 
            dgvSubjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSubjects.Location = new Point(706, 157);
            dgvSubjects.Name = "dgvSubjects";
            dgvSubjects.RowHeadersWidth = 62;
            dgvSubjects.Size = new Size(360, 225);
            dgvSubjects.TabIndex = 11;
            dgvSubjects.CellContentClick += dgvSubjects_CellContentClick;
            // 
            // QuestionForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(1234, 638);
            Controls.Add(dgvSubjects);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtSearch);
            Controls.Add(txtCorrect);
            Controls.Add(txtD);
            Controls.Add(txtC);
            Controls.Add(txtB);
            Controls.Add(txtA);
            Controls.Add(txtName);
            Controls.Add(cmbQuiz);
            Name = "QuestionForm";
            Text = "QuestionForm";
            ((System.ComponentModel.ISupportInitialize)dgvSubjects).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbQuiz;
        private TextBox txtName;
        private TextBox txtA;
        private TextBox txtB;
        private TextBox txtC;
        private TextBox txtD;
        private TextBox txtCorrect;
        private TextBox txtSearch;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dgvSubjects;
    }
}