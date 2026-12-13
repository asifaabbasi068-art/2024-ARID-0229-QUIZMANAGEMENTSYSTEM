using System.Data.SqlClient;

namespace QUIZMANAGEMENTSYSTEM
{
    public partial class QuestionForm : Form
    {
        int id;

        public QuestionForm()
        {
            InitializeComponent();
            txtName.PlaceholderText = "Question";
            txtA.PlaceholderText = "Option A";
            txtB.PlaceholderText = "Option B";
            txtC.PlaceholderText = "Option C";
            txtD.PlaceholderText = "Option D";
            txtCorrect.PlaceholderText = "Correct (A, B, C or D)";
            txtSearch.PlaceholderText = "Search";
            cmbQuiz.DropDownStyle = ComboBoxStyle.DropDownList;
            dgvSubjects.AllowUserToAddRows = false;

            Load += (s, e) =>
            {
                cmbQuiz.DisplayMember = "Title";
                cmbQuiz.ValueMember = "QuizID";
                cmbQuiz.DataSource = Db.Get("sp_SearchQuizzes");
                LoadData();
            };
            cmbQuiz.SelectionChangeCommitted += (s, e) => { id = 0; LoadData(); };
            txtSearch.TextChanged += (s, e) => LoadData();
            btnAdd.Click += (s, e) => Run("sp_AddQuestion", "Question added.");
            btnUpdate.Click += (s, e) => Run("sp_UpdateQuestion", "Question updated.");
            btnDelete.Click += (s, e) => Run("sp_DeleteQuestion", "Question deleted.");

            dgvSubjects.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgvSubjects.Rows[e.RowIndex];
                id = (int)row.Cells["QuestionID"].Value;
                txtName.Text = row.Cells["QuestionText"].Value.ToString();
                txtA.Text = row.Cells["OptionA"].Value.ToString();
                txtB.Text = row.Cells["OptionB"].Value.ToString();
                txtC.Text = row.Cells["OptionC"].Value.ToString();
                txtD.Text = row.Cells["OptionD"].Value.ToString();
                txtCorrect.Text = row.Cells["CorrectOption"].Value.ToString();
            };
        }

        void LoadData()
        {
            if (cmbQuiz.SelectedValue == null) return;
            dgvSubjects.DataSource = Db.Get("sp_SearchQuestions",
                new SqlParameter("@QuizID", cmbQuiz.SelectedValue),
                new SqlParameter("@Search", txtSearch.Text));
        }

        void Run(string proc, string message)
        {
            bool add = proc == "sp_AddQuestion", delete = proc == "sp_DeleteQuestion";
            string correct = txtCorrect.Text.Trim().ToUpper();

            if (!add && id == 0) { MessageBox.Show("Select a question first."); return; }
            if (!delete && (cmbQuiz.SelectedValue == null || txtName.Text.Trim() == ""
                || txtA.Text.Trim() == "" || txtB.Text.Trim() == ""
                || txtC.Text.Trim() == "" || txtD.Text.Trim() == ""))
            { MessageBox.Show("Please fill in all fields."); return; }
            if (!delete && correct != "A" && correct != "B" && correct != "C" && correct != "D")
            { MessageBox.Show("Correct answer must be A, B, C or D."); return; }

            var p = new List<SqlParameter>();
            if (!add) p.Add(new SqlParameter("@QuestionID", id));
            if (!delete)
            {
                p.Add(new SqlParameter("@QuizID", cmbQuiz.SelectedValue));
                p.Add(new SqlParameter("@QuestionText", txtName.Text.Trim()));
                p.Add(new SqlParameter("@OptionA", txtA.Text.Trim()));
                p.Add(new SqlParameter("@OptionB", txtB.Text.Trim()));
                p.Add(new SqlParameter("@OptionC", txtC.Text.Trim()));
                p.Add(new SqlParameter("@OptionD", txtD.Text.Trim()));
                p.Add(new SqlParameter("@CorrectOption", correct));
            }
            try
            {
                Db.Get(proc, p.ToArray());
                MessageBox.Show(message);
                id = 0;
                foreach (var box in new[] { txtName, txtA, txtB, txtC, txtD, txtCorrect }) box.Clear();
                LoadData();
            }
            catch (SqlException ex) { MessageBox.Show(ex.Message); }
        }

        private void dgvSubjects_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
