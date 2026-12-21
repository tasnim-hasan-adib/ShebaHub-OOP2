using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ShebaHub.DAL
{
    public static class DbConnection
    {
        private static string _resolvedConnStr;

        private static string ResolveConnectionString()
        {
            if (!string.IsNullOrEmpty(_resolvedConnStr))
                return _resolvedConnStr;

            string configConn = ConfigurationManager.ConnectionStrings["ShebaHubConn"]?.ConnectionString;
            string[] candidates = new[]
            {
                configConn,
                @"Data Source=localhost;Initial Catalog=ShebaHubDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=3;",
                @"Data Source=localhost\SQLEXPRESS;Initial Catalog=ShebaHubDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=3;",
                @"Data Source=.\SQLEXPRESS;Initial Catalog=ShebaHubDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=3;",
                @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ShebaHubDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=3;"
            };

            Exception lastEx = null;
            foreach (var cs in candidates)
            {
                if (string.IsNullOrWhiteSpace(cs)) continue;
                try
                {
                    using (var testConn = new SqlConnection(cs))
                    {
                        testConn.Open();
                        _resolvedConnStr = cs;
                        return _resolvedConnStr;
                    }
                }
                catch (Exception ex)
                {
                    lastEx = ex;
                }
            }

            throw new InvalidOperationException(
                "Could not connect to ShebaHubDB on localhost, localhost\\SQLEXPRESS, or (localdb)\\MSSQLLocalDB. " +
                "Verify your SSMS Server Name in App.config. Details: " + lastEx?.Message, lastEx);
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ResolveConnectionString());
        }

        public static DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                using (var adapter = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
