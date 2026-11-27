using Microsoft.Data.SqlClient;
using System.Data;

namespace ClinicManagementSystem.Data
{
    public static class DatabaseHelper
    {
        private static readonly string connectionString = @"Server=localhost\SQLEXPRESS;Database=ClinicDB;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static bool TestConnection(out string error)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                }
                error = "";
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        public static SqlParameter Param(string name, SqlDbType type, int size, object? value)
        {
            SqlParameter p = size > 0 ? new SqlParameter(name, type, size) : new SqlParameter(name, type);
            p.Value = value ?? DBNull.Value;
            return p;
        }

        public static DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                return ExecuteQuery(sql, conn, null, parameters);
            }
        }

        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                return ExecuteNonQuery(sql, conn, null, parameters);
            }
        }

        public static object? ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                return ExecuteScalar(sql, conn, null, parameters);
            }
        }

        public static DataTable ExecuteQuery(string sql, SqlConnection conn, SqlTransaction? tran, params SqlParameter[] parameters)
        {
            using (SqlCommand cmd = CreateCommand(sql, conn, tran, parameters))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static int ExecuteNonQuery(string sql, SqlConnection conn, SqlTransaction? tran, params SqlParameter[] parameters)
        {
            using (SqlCommand cmd = CreateCommand(sql, conn, tran, parameters))
            {
                return cmd.ExecuteNonQuery();
            }
        }

        public static object? ExecuteScalar(string sql, SqlConnection conn, SqlTransaction? tran, params SqlParameter[] parameters)
        {
            using (SqlCommand cmd = CreateCommand(sql, conn, tran, parameters))
            {
                object? result = cmd.ExecuteScalar();
                return result == DBNull.Value ? null : result;
            }
        }

        public static T RunInTransaction<T>(Func<SqlConnection, SqlTransaction, T> work,
                                            IsolationLevel level = IsolationLevel.ReadCommitted)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction(level))
                {
                    try
                    {
                        T result = work(conn, tran);
                        tran.Commit();
                        return result;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        public static string GetErrorMessage(Exception ex)
        {
            if (ex is SqlException sqlEx)
            {
                switch (sqlEx.Number)
                {
                    case 2601:
                    case 2627:
                        return "That number already exists (duplicate Patient No., Doctor No., License No. or schedule).";
                    case 547:
                        return "This action conflicts with related records (invalid reference or record still in use).";
                    case 1205:
                        return "The database was busy. Please try again.";
                    case -1:
                    case 53:
                    case 18456:
                        return "Cannot connect to the database. Check the server name, user and password in DatabaseHelper.cs.";
                }
                return "Database error: " + sqlEx.Message;
            }
            return ex.Message;
        }

        private static SqlCommand CreateCommand(string sql, SqlConnection conn, SqlTransaction? tran, SqlParameter[] parameters)
        {
            if (conn.State != ConnectionState.Open)
                conn.Open();

            SqlCommand cmd = new SqlCommand(sql, conn, tran);
            cmd.Parameters.AddRange(parameters);
            return cmd;
        }
    }
}
