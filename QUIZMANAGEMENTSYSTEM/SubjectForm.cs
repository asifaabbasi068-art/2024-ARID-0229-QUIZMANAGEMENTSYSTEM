using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Data.SqlClient;

namespace QUIZMANAGEMENTSYSTEM
{
    public partial class SubjectForm : Form
    {
        int id = 0;

        public SubjectForm()
        {
            InitializeComponent();
            txtName.PlaceholderText = "Subject name";
            txtSearch.PlaceholderText = "Search";
            Load += (s, e) => LoadData();
            txtSearch.TextChanged += (s, e) => LoadData();
            btnAdd.Click += (s, e) => Run("sp_AddSubject", "Subject added.", Name_());
            btnUpdate.Click += (s, e) => Run("sp_UpdateSubject", "Subject updated.", Id_(), Name_());
            btnDelete.Click += (s, e) => Run("sp_DeleteSubject", "Subject deleted.", Id_());
            dgvSubjects.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                id = (int)dgvSubjects.Rows[e.RowIndex].Cells["SubjectID"].Value;
                txtName.Text = dgvSubjects.Rows[e.RowIndex].Cells["SubjectName"].Value.ToString();
            };
        }

        SqlParameter Id_() => new SqlParameter("@SubjectID", id);
        SqlParameter Name_() => new SqlParameter("@SubjectName", txtName.Text.Trim());

        void LoadData() => dgvSubjects.DataSource =
            Db.Get("sp_SearchSubjects", new SqlParameter("@Search", txtSearch.Text.Trim()));

        void Run(string procedure, string message, params SqlParameter[] p)
        {
            if (procedure != "sp_AddSubject" && id == 0) { MessageBox.Show("Select a subject first."); return; }
            if (procedure != "sp_DeleteSubject" && txtName.Text.Trim() == "") { MessageBox.Show("Enter a subject name."); return; }
            try
            {
                Db.Get(procedure, p);
                MessageBox.Show(message);
                id = 0;
                txtName.Clear();
                LoadData();
            }
            catch (SqlException ex) { MessageBox.Show("Database error: " + ex.Message); }
        }
   
    private void dgvSubjects_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
