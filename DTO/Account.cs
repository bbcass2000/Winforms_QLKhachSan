using System;
using System.Data;

namespace DTO
{
    public class Account
    {
        #region Properties
        public string UserName    { get; set; }
        public string DisplayName { get; set; }
        public string PassWord    { get; set; }
        public int    Type        { get; set; }
        #endregion

        #region Constructor
        public Account() { }

        public Account(string userName, string displayName, string passWord, int type)
        {
            UserName    = userName;
            DisplayName = displayName;
            PassWord    = passWord;
            Type        = type;
        }

        public Account(DataRow row)
        {
            UserName    = row["UserName"]    != DBNull.Value ? row["UserName"].ToString()    : string.Empty;
            DisplayName = row["DisplayName"] != DBNull.Value ? row["DisplayName"].ToString() : string.Empty;
            PassWord    = row["PassWord"]    != DBNull.Value ? row["PassWord"].ToString()    : string.Empty;
            Type        = row["Type"]        != DBNull.Value ? Convert.ToInt32(row["Type"])  : 0;
        }
        #endregion

        public bool IsAdmin => Type == 1;
    }
}
