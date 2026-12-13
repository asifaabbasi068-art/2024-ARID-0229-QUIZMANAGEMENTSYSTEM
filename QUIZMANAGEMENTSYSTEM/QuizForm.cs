using System.Data.SqlClient;

namespace QUIZMANAGEMENTSYSTEM
{
    public partial class QuizForm : Form
    {
        int id, subjectId, minutes;

        public QuizForm()
        {
            InitializeComponent();
            txtName.PlaceholderText = "Quiz title";
            txtSearch.PlaceholderText = "Search";
            dgvSubjects.AllowUserToAddRows = false;
            Load += (s, e) => LoadData();
            txtSearch.TextChanged += (s, e) => LoadData();

            btnAdd.Click += (s, e) =>
            {
                var subjects = Db.Get("sp_SearchSubjects");
                if (txtName.Text.Trim() == "" || subjects.Rows.Count == 0)
                {
                    MessageBox.Show("Enter a quiz title.");
                    return;
                }
                Db.Get("sp_AddQuiz",
                    new SqlParameter("@SubjectID", subjects.Rows[0]["SubjectID"]),
                    new SqlParameter("@Title", txtName.Text.Trim()),
                    new SqlParameter("@DurationMinutes", 10));
                Done("Quiz added.");
            };

            btnUpdate.Click += (s, e) =>
            {
                if (id == 0 || txtName.Text.Trim() == "")
                {
                    MessageBox.Show("Select a quiz and enter a title.");
                    return;
                }
                Db.Get("sp_UpdateQuiz",
                    new SqlParameter("@QuizID", id),
                    new SqlParameter("@SubjectID", subjectId),
                    new SqlParameter("@Title", txtName.Text.Trim()),
                    new SqlParameter("@DurationMinutes", minutes));
                Done("Quiz updated.");
            };

            btnDelete.Click += (s, e) =>
            {
                if (id == 0)
                {
                    MessageBox.Show("Select a quiz first.");
                    return;
                }
                try
                {
                    Db.Get("sp_DeleteQuiz", new SqlParameter("@QuizID", id));
                    Done("Quiz deleted.");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message);
                }
            };

            dgvSubjects.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgvSubjects.Rows[e.RowIndex];
                id = (int)row.Cells["QuizID"].Value;
                subjectId = (int)row.Cells["SubjectID"].Value;
                minutes = (int)row.Cells["DurationMinutes"].Value;
                txtName.Text = row.Cells["Title"].Value.ToString();
            };
        }

        void LoadData()
        {
            dgvSubjects.DataSource = Db.Get("sp_SearchQuizzes",
                new SqlParameter("@Search", txtSearch.Text));
        }

        void Done(string message)
        {
            MessageBox.Show(message);
            id = 0;
            txtName.Clear();
            LoadData();
        }

        private void dgvSubjects_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
