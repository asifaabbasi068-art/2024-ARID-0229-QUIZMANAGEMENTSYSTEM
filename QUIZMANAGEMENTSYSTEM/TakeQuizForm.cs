using System.Data;
using System.Data.SqlClient;

namespace QUIZMANAGEMENTSYSTEM
{
    public partial class TakeQuizForm : Form
    {
        DataTable questions;
        int index, score;

        public TakeQuizForm()
        {
            InitializeComponent();
            cmbQuiz.DropDownStyle = ComboBoxStyle.DropDownList;
            Label1.Text = "Select a quiz and click Start.";
            btnStart.Text = "Start";
            foreach (var r in Options()) r.Visible = false;

            Load += (s, e) =>
            {
                cmbQuiz.DisplayMember = "Title";
                cmbQuiz.ValueMember = "QuizID";
                cmbQuiz.DataSource = Db.Get("sp_SearchQuizzes");
            };
            btnStart.Click += (s, e) => Next();
        }

        RadioButton[] Options() => new[] { rbA, rbB, rbC, rbD };

        void Next()
        {
            if (questions == null)
            {
                if (cmbQuiz.SelectedValue == null) return;
                questions = Db.Get("sp_SearchQuestions",
                    new SqlParameter("@QuizID", cmbQuiz.SelectedValue));
                if (questions.Rows.Count == 0)
                {
                    MessageBox.Show("This quiz has no questions.");
                    questions = null;
                    return;
                }
                index = 0;
                score = 0;
                cmbQuiz.Enabled = false;
                ShowQuestion();
                return;
            }

            int chosen = Array.FindIndex(Options(), r => r.Checked);
            if (chosen < 0) { MessageBox.Show("Please select an answer."); return; }
            if ("ABCD"[chosen].ToString() == questions.Rows[index]["CorrectOption"].ToString()) score++;

            index++;
            if (index < questions.Rows.Count) { ShowQuestion(); return; }

            Db.Get("sp_SaveResult",
                new SqlParameter("@UserID", Session.UserID),
                new SqlParameter("@QuizID", cmbQuiz.SelectedValue),
                new SqlParameter("@Score", score),
                new SqlParameter("@TotalQuestions", questions.Rows.Count));
            MessageBox.Show("Your score: " + score + " / " + questions.Rows.Count);
            Close();
        }

        void ShowQuestion()
        {
            var row = questions.Rows[index];
            Label1.Text = (index + 1) + ". " + row["QuestionText"];
            var options = Options();
            for (int i = 0; i < 4; i++)
            {
                options[i].Text = row["Option" + "ABCD"[i]].ToString();
                options[i].Checked = false;
                options[i].Visible = true;
                options[i].AutoSize = true;
            }
            btnStart.Text = index == questions.Rows.Count - 1 ? "Finish" : "Next";
        }
    }
}