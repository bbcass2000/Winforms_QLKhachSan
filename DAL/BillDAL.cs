using System;
using System.Data;
using DTO;

namespace DAL
{
    public class BillDAL
    {
        private static BillDAL _instance;
        public  static BillDAL Instance => _instance ?? (_instance = new BillDAL());
        private BillDAL() { }

        public DataTable LoadFullBill()
            => DataProvider.Instance.ExecuteQuery("USP_LoadFullBill");

        public int Insert(int idReceiveRoom, DateTime dateCheckIn)
        {
            object result = DataProvider.Instance.ExecuteScalar(
                "USP_InsertBill @idReceiveRoom , @dateCheckIn",
                new object[] { idReceiveRoom, dateCheckIn });
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }

        public bool Update(int id, DateTime dateCheckOut, double totalPrice)
            => DataProvider.Instance.ExecuteNonQuery(
                "USP_UpdateBill @id , @dateCheckOut , @totalPrice",
                new object[] { id, dateCheckOut, totalPrice }) > 0;

        public bool InsertDetails(int idBill, int idService, int count)
            => DataProvider.Instance.ExecuteNonQuery(
                "USP_InsertBillDetails @idBill , @idService , @count",
                new object[] { idBill, idService, count }) > 0;

        public DataTable LoadDetails(int idBill)
            => DataProvider.Instance.ExecuteQuery("USP_LoadBillDetails @idBill", new object[] { idBill });
    }
}
