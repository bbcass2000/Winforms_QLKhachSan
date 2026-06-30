using System.Collections.Generic;
using System.Data;
using DTO;

namespace DAL
{
    public class ServiceDAL
    {
        private static ServiceDAL _instance;
        public  static ServiceDAL Instance => _instance ?? (_instance = new ServiceDAL());
        private ServiceDAL() { }

        public DataTable LoadFullService() => DataProvider.Instance.ExecuteQuery("USP_LoadFullService");

        public List<Service> GetServicesByType(int idServiceType)
        {
            var list = new List<Service>();
            DataTable data = DataProvider.Instance.ExecuteQuery(
                "SELECT * FROM Service WHERE IdServiceType = @idServiceType",
                new object[] { idServiceType });
            foreach (DataRow row in data.Rows) list.Add(new Service(row));
            return list;
        }

        public bool InsertService(string name, int idServiceType, double price)
            => DataProvider.Instance.ExecuteNonQuery("USP_InsertService @name , @idServiceType , @price",
                new object[] { name, idServiceType, price }) > 0;

        public bool UpdateService(int id, string name, int idServiceType, double price)
            => DataProvider.Instance.ExecuteNonQuery("USP_UpdateService @id , @name , @idServiceType , @price",
                new object[] { id, name, idServiceType, price }) > 0;

        public bool DeleteService(int id)
            => DataProvider.Instance.ExecuteNonQuery("USP_DeleteService @id", new object[] { id }) > 0;
    }
}
