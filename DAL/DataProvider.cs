using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class DataProvider
    {
        private static DataProvider _instance;
        public  static DataProvider Instance => _instance ?? (_instance = new DataProvider());

        private readonly string _connectionStr;

        private DataProvider()
        {
            var setting = ConfigurationManager.ConnectionStrings["HotelManagement"];
            if (setting != null && !string.IsNullOrEmpty(setting.ConnectionString))
                _connectionStr = setting.ConnectionString;
            else
                _connectionStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=HotelManagement;Integrated Security=True;TrustServerCertificate=True";
        }

        public DataTable ExecuteQuery(string query, object[] parameter = null)
        {
            var data = new DataTable();
            using (var connection = new SqlConnection(_connectionStr))
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                {
                    AddParameter(query, parameter, command);
                    using (var adapter = new SqlDataAdapter(command))
                        adapter.Fill(data);
                }
            }
            return data;
        }

        public int ExecuteNonQuery(string query, object[] parameter = null)
        {
            using (var connection = new SqlConnection(_connectionStr))
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                {
                    AddParameter(query, parameter, command);
                    return command.ExecuteNonQuery();
                }
            }
        }

        public object ExecuteScalar(string query, object[] parameter = null)
        {
            using (var connection = new SqlConnection(_connectionStr))
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                {
                    AddParameter(query, parameter, command);
                    return command.ExecuteScalar();
                }
            }
        }

        private static void AddParameter(string query, object[] parameter, SqlCommand command)
        {
            if (parameter == null) return;

            string[] tokens = query.Split(new[] { ' ', ',', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            int i = 0;
            foreach (string token in tokens)
            {
                if (token.StartsWith("@") && i < parameter.Length)
                {
                    command.Parameters.AddWithValue(token.TrimEnd(',', ')', ';'), parameter[i] ?? DBNull.Value);
                    i++;
                }
            }
        }
    }
}
