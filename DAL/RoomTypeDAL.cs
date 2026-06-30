using System.Collections.Generic;
using System.Data;
using DTO;

namespace DAL
{
    public class RoomTypeDAL
    {
        private static RoomTypeDAL _instance;
        public  static RoomTypeDAL Instance => _instance ?? (_instance = new RoomTypeDAL());
        private RoomTypeDAL() { }

        public DataTable LoadFullRoomType() => DataProvider.Instance.ExecuteQuery("USP_LoadFullRoomType");

        public List<RoomType> GetRoomTypes()
        {
            var list = new List<RoomType>();
            DataTable data = LoadFullRoomType();
            foreach (DataRow row in data.Rows) list.Add(new RoomType(row));
            return list;
        }

        public bool InsertRoomType(string name, double price)
            => DataProvider.Instance.ExecuteNonQuery("USP_InsertRoomType @name , @price",
                new object[] { name, price }) > 0;

        public bool UpdateRoomType(int id, string name, double price)
            => DataProvider.Instance.ExecuteNonQuery("USP_UpdateRoomType @id , @name , @price",
                new object[] { id, name, price }) > 0;

        public bool DeleteRoomType(int id)
            => DataProvider.Instance.ExecuteNonQuery("USP_DeleteRoomType @id", new object[] { id }) > 0;
    }
}
