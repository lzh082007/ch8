using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;

namespace WebApplication1.Helpers
{
    public static class DbHelper
    {
        private static string Cnstr => ConfigurationManager.ConnectionStrings["ASP.NET MVC"].ConnectionString;

        // 查詢多筆資料並自動轉成 List<T>
        public static List<T> Query<T>(string sql, params SqlParameter[] parameters) where T : new()
        {
            var list = new List<T>();
            using (var conn = new SqlConnection(Cnstr))
            using (var cmd = CreateCommand(conn, sql, parameters))
            {
                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(Map<T>(dr));
                    }
                }
            }
            return list;
        }

        // 查詢單筆資料並自動轉成 T（查無資料回傳 null）
        public static T QueryFirstOrDefault<T>(string sql, params SqlParameter[] parameters) where T : new()
        {
            return Query<T>(sql, parameters).FirstOrDefault();
        }

        // 執行新增、修改、刪除
        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(Cnstr))
            using (var cmd = CreateCommand(conn, sql, parameters))
            {
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // 查詢單一值並轉型別（例如 COUNT(*)）
        public static T ExecuteScalar<T>(string sql, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(Cnstr))
            using (var cmd = CreateCommand(conn, sql, parameters))
            {
                conn.Open();
                return (T)ChangeType(cmd.ExecuteScalar(), typeof(T));
            }
        }

        // 將單筆資料列依欄位名稱自動轉型並對應至物件
        public static T Map<T>(IDataReader dr) where T : new()
        {
            var data = new T();
            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            for (int i = 0; i < dr.FieldCount; i++)
            {
                if (dr.IsDBNull(i)) continue;

                string colName = dr.GetName(i);
                var prop = props.FirstOrDefault(p => p.CanWrite && p.Name.Equals(colName, StringComparison.OrdinalIgnoreCase));
                if (prop != null)
                {
                    prop.SetValue(data, ChangeType(dr.GetValue(i), prop.PropertyType));
                }
            }
            return data;
        }

        // 安全轉型別（處理 null、DBNull 與 Nullable<T>）
        public static object ChangeType(object value, Type targetType)
        {
            if (value == null || value == DBNull.Value)
            {
                return targetType.IsValueType && Nullable.GetUnderlyingType(targetType) == null
                    ? Activator.CreateInstance(targetType)
                    : null;
            }

            Type type = Nullable.GetUnderlyingType(targetType) ?? targetType;
            return type.IsInstanceOfType(value) ? value : Convert.ChangeType(value, type);
        }

        private static SqlCommand CreateCommand(SqlConnection conn, string sql, SqlParameter[] parameters)
        {
            var cmd = new SqlCommand(sql, conn);
            if (parameters != null)
            {
                foreach (var p in parameters)
                {
                    if (p == null) continue;
                    p.Value = p.Value ?? DBNull.Value;
                    cmd.Parameters.Add(p);
                }
            }
            return cmd;
        }
    }
}
