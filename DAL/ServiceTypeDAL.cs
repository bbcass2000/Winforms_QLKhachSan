using System.Collections.Generic;
using System.Data;
using DTO;

namespace DAL
{
    public class ServiceTypeDAL
    {
        private static ServiceTypeDAL _instance;
        public  static ServiceTypeDAL Instance => _instance ?? (_instance = new ServiceTypeDAL());
        private ServiceTypeDAL() { }

        public DataTable LoadFullServiceType() => DataProvider.Instance.ExecuteQuery("USP_LoadFullServiceType");

        public List<ServiceType> GetServiceTypes()
        {
            var list = new List<ServiceType>();
            DataTable data = LoadFullServiceType();
            foreach (DataRow row in data.Rows) list.Add(new ServiceType(row));
            return list;
        }

        public bool InsertServiceType(string name)
            => DataProvider.Instance.ExecuteNonQuery("USP_InsertServiceType @name", new object[] { name }) > 0;

        public bool UpdateServiceType(int id, string name)
            => DataProvider.Instance.ExecuteNonQuery("USP_UpdateServiceType @id , @name",
                new object[] { id, name }) > 0;

        public bool DeleteServiceType(int id)
            => DataProvider.Instance.ExecuteNonQuery("USP_DeleteServiceType @id", new object[] { id }) > 0;
    }
}
