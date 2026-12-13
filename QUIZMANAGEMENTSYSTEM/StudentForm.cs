using System.Data.SqlClient;

namespace QUIZMANAGEMENTSYSTEM
{
    public partial class StudentForm : Form
    {
        int id;

        public StudentForm()
        {
            InitializeComponent();
            txtName.PlaceholderText = "Full name";
            txtUsername.PlaceholderText = "Username";
            txtPassword.PlaceholderText = "Password (new student)";
            txtPassword.UseSystemPasswordChar = true;
            txtSearch.PlaceholderText = "Search";
            dgvSubjects.AllowUserToAddRows = false;

            Load += (s, e) => LoadData();
            txtSearch.TextChanged += (s, e) => LoadData();
            btnAdd.Click += (s, e) => Run("sp_AddStudent", "Student added.");
            btnUpdate.Click += (s, e) => Run("sp_UpdateStudent", "Student updated.");
            btnDelete.Click += (s, e) => Run("sp_DeleteStudent", "Student deleted.");

            dgvSubjects.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgvSubjects.Rows[e.RowIndex];
                id = (int)row.Cells["UserID"].Value;
                txtName.Text = row.Cells["FullName"].Value.ToString();
                txtUsername.Text = row.Cells["Username"].Value.ToString();
            };
        }

        void LoadData()
        {
            dgvSubjects.DataSource = Db.Get("sp_SearchStudents",
                new SqlParameter("@Search", txtSearch.Text));
        }

        void Run(string proc, string message)
        {
            bool add = proc == "sp_AddStudent", delete = proc == "sp_DeleteStudent";

            if (!add && id == 0) { MessageBox.Show("Select a student first."); return; }
            if (!delete && (txtName.Text.Trim() == "" || txtUsername.Text.Trim() == ""
                || (add && txtPassword.Text == "")))
            { MessageBox.Show("Please fill in all fields."); return; }

            var p = new List<SqlParameter>();
            if (!add) p.Add(new SqlParameter("@UserID", id));
            if (!delete)
            {
                p.Add(new SqlParameter("@FullName", txtName.Text.Trim()));
                p.Add(new SqlParameter("@Username", txtUsername.Text.Trim()));
            }
            if (add) p.Add(new SqlParameter("@Password", txtPassword.Text));
            try
            {
                Db.Get(proc, p.ToArray());
                MessageBox.Show(message);
                id = 0;
                txtName.Clear();
                txtUsername.Clear();
                txtPassword.Clear();
                LoadData();
            }
            catch (SqlException ex) { MessageBox.Show(ex.Message); }
        }
    }
}
