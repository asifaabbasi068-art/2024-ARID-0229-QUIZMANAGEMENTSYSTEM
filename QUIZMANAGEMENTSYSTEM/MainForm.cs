using System;
using System.Windows.Forms;

namespace QUIZMANAGEMENTSYSTEM
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            lblWelcome.Text = "Welcome, " + Session.FullName;
            bool isAdmin = Session.Role == "Admin";
            btnSubjects.Visible = isAdmin;
            btnQuizzes.Visible = isAdmin;
            btnQuestions.Visible = isAdmin;
            btnStudents.Visible = isAdmin;
            btnTakeQuiz.Visible = !isAdmin;
            btnLogout.Click += (s, e) => Close();
            btnSubjects.Click += (s, e) => { using (var f = new SubjectForm()) f.ShowDialog(); };
            btnQuizzes.Click += (s, e) => { using (var f = new QuizForm()) f.ShowDialog(); };
            btnQuestions.Click += (s, e) => { using (var f = new QuestionForm()) f.ShowDialog(); };
            btnStudents.Click += (s, e) => { using (var f = new StudentForm()) f.ShowDialog(); };
            btnTakeQuiz.Click += (s, e) => { using (var f = new TakeQuizForm()) f.ShowDialog(); };
            btnResults.Click += (s, e) => { using (var f = new ResultForm()) f.ShowDialog(); };
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {

        }
    }
}
