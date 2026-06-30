using System.Data;
using DTO;

namespace DAL
{
    public class CustomerDAL
    {
        private static CustomerDAL _instance;
        public  static CustomerDAL Instance => _instance ?? (_instance = new CustomerDAL());
        private CustomerDAL() { }

        public DataTable LoadFullCustomer() => DataProvider.Instance.ExecuteQuery("USP_LoadFullCustomer");

        public bool InsertCustomer(string name, string idCard, string phoneNumber, string address, int idCustomerType)
            => DataProvider.Instance.ExecuteNonQuery(
                "USP_InsertCustomer @name , @idCard , @phoneNumber , @address , @idCustomerType",
                new object[] { name, idCard, phoneNumber ?? string.Empty, address ?? string.Empty, idCustomerType }) > 0;

        public bool UpdateCustomer(int id, string name, string idCard, string phoneNumber, string address, int idCustomerType)
            => DataProvider.Instance.ExecuteNonQuery(
                "USP_UpdateCustomer @id , @name , @idCard , @phoneNumber , @address , @idCustomerType",
                new object[] { id, name, idCard, phoneNumber ?? string.Empty, address ?? string.Empty, idCustomerType }) > 0;

        public bool DeleteCustomer(int id)
            => DataProvider.Instance.ExecuteNonQuery("USP_DeleteCustomer @id", new object[] { id }) > 0;

        public Customer GetByIdCard(string idCard)
        {
            DataTable data = DataProvider.Instance.ExecuteQuery("USP_GetCustomerByIdCard @idCard", new object[] { idCard });
            return data.Rows.Count > 0 ? new Customer(data.Rows[0]) : null;
        }
    }
}
