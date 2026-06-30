using System;
using System.Data;

namespace DAL
{
    public class BookRoomDAL
    {
        private static BookRoomDAL _instance;
        public  static BookRoomDAL Instance => _instance ?? (_instance = new BookRoomDAL());
        private BookRoomDAL() { }

        public DataTable LoadFullBookRoom()
            => DataProvider.Instance.ExecuteQuery("USP_LoadFullBookRoom");

        public bool Insert(int idRoom, int idCustomer, DateTime dateCheckIn, DateTime dateCheckOut)
            => DataProvider.Instance.ExecuteNonQuery(
                "USP_InsertBookRoom @idRoom , @idCustomer , @dateCheckIn , @dateCheckOut",
                new object[] { idRoom, idCustomer, dateCheckIn, dateCheckOut }) > 0;

        public bool Delete(int id, int idRoom)
            => DataProvider.Instance.ExecuteNonQuery("USP_DeleteBookRoom @id , @idRoom",
                new object[] { id, idRoom }) > 0;

        public DataRow GetByIdCard(string idCard)
        {
            string query = "SELECT " +
               "b.IdRoom, r.Name AS RoomName, c.Id AS IdCustomer, " +
               "c.Name AS CustomerName, c.PhoneNumber, c.Address, " +
               "c.IdCustomerType, ct.Name AS CustomerTypeName " +
               "FROM BookRoom b " +
               "JOIN Customer c ON b.IdCustomer = c.Id " +
               "JOIN Room r ON b.IdRoom = r.Id " +
               "JOIN CustomerType ct ON c.IdCustomerType = ct.Id " +
               "WHERE c.IdCard = @idCard";

            DataTable dt = DataProvider.Instance.ExecuteQuery(query, new object[] { idCard });

            return (dt != null && dt.Rows.Count > 0) ? dt.Rows[0] : null;
        }
    }
}
