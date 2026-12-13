using System.Data;
using System.Data.SqlClient;

namespace QUIZMANAGEMENTSYSTEM
{
    public static class Db
    {
        const string ConnectionString =
            @"Data Source=DESKTOP-IFVF07V\SQLEXPRESS;Initial Catalog=QuizManagementDB;Integrated Security=True";

        public static DataTable Get(string procedure, params SqlParameter[] parameters)
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(procedure, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddRange(parameters);
                var table = new DataTable();
                new SqlDataAdapter(cmd).Fill(table);
                return table;
            }
        }
    }

    public static class Session
    {
        public static int UserID;
        public static string FullName;
        public static string Role;
    }
}