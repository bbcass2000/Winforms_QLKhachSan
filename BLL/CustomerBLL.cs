using System.Collections.Generic;
using System.Data;
using DAL;
using DTO;

namespace BLL
{
    public class CustomerBLL
    {
        private readonly CustomerDAL     _dal     = CustomerDAL.Instance;
        private readonly CustomerTypeDAL _typeDal = CustomerTypeDAL.Instance;

        public DataTable LoadFullCustomer() => _dal.LoadFullCustomer();

        public bool InsertCustomer(string name, string idCard, string phoneNumber, string address, int idCustomerType)
            => _dal.InsertCustomer(name, idCard, phoneNumber, address, idCustomerType);

        public bool UpdateCustomer(int id, string name, string idCard, string phoneNumber, string address, int idCustomerType)
            => _dal.UpdateCustomer(id, name, idCard, phoneNumber, address, idCustomerType);

        public bool DeleteCustomer(int id) => _dal.DeleteCustomer(id);

        public Customer GetByIdCard(string idCard) => _dal.GetByIdCard(idCard);

        public DataTable LoadFullCustomerType() => _typeDal.LoadFullCustomerType();
        public List<CustomerType> GetCustomerTypes() => _typeDal.GetAll();
    }
}
