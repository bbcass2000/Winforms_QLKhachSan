using System;
using System.Collections.Generic;
using DAL;
using DTO;

namespace BLL
{
    public class AccountBLL
    {
        private readonly AccountDAL _dal = AccountDAL.Instance;

        public bool Login(string userName, string passWord)
            => _dal.Login(userName, passWord);

        public Account GetAccountByUserName(string userName)
            => _dal.GetAccountByUserName(userName);

        public bool IsAdmin(string userName)
            => _dal.IsAdmin(userName);

        public bool UpdateDisplayName(string userName, string displayName)
            => _dal.UpdateDisplayName(userName, displayName);

        public bool UpdatePassword(string userName, string newPassword)
            => _dal.UpdatePassword(userName, newPassword);

        public bool CheckAccess(string userName, string formName)
        {
            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(formName))
                return false;

            if (IsAdmin(userName)) return true;

            string key = formName.Trim().ToLowerInvariant();
            if (key.StartsWith("f")) key = key.Substring(1);

 
            var restricted = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "report",      
                "parameter",   
                "roomtype",    
                "service",     
                "servicetype", 
                "access",
                "staff"
            };

            return !restricted.Contains(key);
        }

        public string HashPass(string text) => AccountDAL.HashPass(text);
    }
}