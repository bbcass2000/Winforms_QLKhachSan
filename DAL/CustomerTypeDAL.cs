using System.Collections.Generic;
using System.Data;
using DTO;

namespace DAL
{
    public class CustomerTypeDAL
    {
        private static CustomerTypeDAL _instance;
        public  static CustomerTypeDAL Instance => _instance ?? (_instance = new CustomerTypeDAL());
        private CustomerTypeDAL() { }

        public DataTable LoadFullCustomerType() => DataProvider.Instance.ExecuteQuery("USP_LoadFullCustomerType");

        public List<CustomerType> GetAll()
        {
            var list = new List<CustomerType>();
            DataTable data = LoadFullCustomerType();
            foreach (DataRow row in data.Rows) list.Add(new CustomerType(row));
            return list;
        }
    }
}
