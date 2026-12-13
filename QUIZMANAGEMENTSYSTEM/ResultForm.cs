using System.Data.SqlClient;

namespace QUIZMANAGEMENTSYSTEM
{
    public partial class ResultForm : Form
    {
        public ResultForm()
        {
            InitializeComponent();
            dgvSubjects.ReadOnly = true;
            dgvSubjects.AllowUserToAddRows = false;
            dgvSubjects.Dock = DockStyle.Fill;
            dgvSubjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            Load += (s, e) =>
            {
                object userId = Session.Role == "Admin" ? DBNull.Value : (object)Session.UserID;
                dgvSubjects.DataSource = Db.Get("sp_GetResults",
                    new SqlParameter("@UserID", userId));
            };
        }
    }
}