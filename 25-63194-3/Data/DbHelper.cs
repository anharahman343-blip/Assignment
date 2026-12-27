using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BazaarHub.Data
{
    /// <summary>
    /// Centralized ADO.NET database helper.
    /// Reads the connection string from App.config once.
    /// </summary>
    public static class DbHelper
    {
        private static readonly string connectionString =
            ConfigurationManager.ConnectionStrings["BazaarHubDB"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static DataTable GetDataTable(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static bool TestConnection(out string message)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();
                    message = "Connected to database '" + con.Database +
                              "' on server '" + con.DataSource + "'.";
                    return true;
                }
            }
            catch (SqlException ex)
            {
                message = "Connection failed (SQL " + ex.Number + "): " + ex.Message;
                return false;
            }
        }
    }
}
