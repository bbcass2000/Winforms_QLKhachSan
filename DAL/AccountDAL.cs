using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using DTO;

namespace DAL
{
    public class AccountDAL
    {
        private static AccountDAL _instance;
        public  static AccountDAL Instance => _instance ?? (_instance = new AccountDAL());
        private AccountDAL() { }

        public static string HashPass(string text)
        {
            using (var md5 = MD5.Create())
            {
                byte[] bytes = Encoding.ASCII.GetBytes(text ?? string.Empty);
                byte[] hash  = md5.ComputeHash(bytes);
                var sb = new StringBuilder();
                foreach (byte b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        public bool Login(string userName, string passWord)
        {
            const string query = "USP_Login @userName , @passWord";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { userName, passWord });
            return data.Rows.Count > 0;
        }

        public Account GetAccountByUserName(string userName)
        {
            const string query = "USP_GetAccountByUserName @userName";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { userName });
            return data.Rows.Count > 0 ? new Account(data.Rows[0]) : null;
        }

        public bool IsAdmin(string userName)
        {
            const string query = "USP_IsAdmin @userName";
            object result = DataProvider.Instance.ExecuteScalar(query, new object[] { userName });
            return result != null && result != DBNull.Value && Convert.ToInt32(result) == 1;
        }

        public bool UpdateDisplayName(string userName, string displayName)
        {
            const string query = "USP_UpdateDisplayName @userName , @displayName";
            return DataProvider.Instance.ExecuteNonQuery(query, new object[] { userName, displayName }) > 0;
        }

        public bool UpdatePassword(string userName, string newPassword)
        {
            const string query = "USP_UpdatePassword @userName , @passWord";
            return DataProvider.Instance.ExecuteNonQuery(query, new object[] { userName, HashPass(newPassword) }) > 0;
        }
    }
}
