using System.Data.SqlClient;
using static System.Collections.Specialized.BitVector32;
namespace QUIZMANAGEMENTSYSTEM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        
        private void btnLogin_Click(object sender, EventArgs e)
        
            
            {
                if (txtUser.Text.Trim() == "" || txtPass.Text == "")
                {
                    MessageBox.Show("Please enter username and password.");
                    return;
                }
                try
                {
                    var user = Db.Get("sp_Login",
                        new SqlParameter("@Username", txtUser.Text.Trim()),
                        new SqlParameter("@Password", txtPass.Text));

                    if (user.Rows.Count == 0)
                    {
                        MessageBox.Show("Invalid username or password.");
                        return;
                    }
                    Session.UserID = (int)user.Rows[0]["UserID"];
                    Session.FullName = user.Rows[0]["FullName"].ToString();
                    Session.Role = user.Rows[0]["Role"].ToString();
                txtPass.Clear();
                Hide();
                using (var menu = new MainForm()) menu.ShowDialog();
                Show();
            }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            }
        }
    }

