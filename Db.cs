using Microsoft.Data.SqlClient;
using System.Data;
namespace IntegraçãoCatalogo
{
    public static class Db
    {
        public static SqlConnection Local() => new SqlConnection(Properties.Settings.Default.LocalDb);
        public static SqlConnection Cloud() => new SqlConnection(Properties.Settings.Default.CloudDb);

        public static int ExecNonQuery(SqlConnection cn, string sql, params SqlParameter[] ps)
        {
            using var cmd = new SqlCommand(sql, cn);
            if (ps?.Length > 0) cmd.Parameters.AddRange(ps);
            if (cn.State != ConnectionState.Open) cn.Open();
            return cmd.ExecuteNonQuery();
        }

        public static object ExecScalar(SqlConnection cn, string sql, params SqlParameter[] ps)
        {
            using var cmd = new SqlCommand(sql, cn);
            if (ps?.Length > 0) cmd.Parameters.AddRange(ps);
            if (cn.State != ConnectionState.Open) cn.Open();
            return cmd.ExecuteScalar();
        }
    }
}
