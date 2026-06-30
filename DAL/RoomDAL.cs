using System.Data;

namespace DAL
{
    public class RoomDAL
    {
        private static RoomDAL _instance;
        public  static RoomDAL Instance => _instance ?? (_instance = new RoomDAL());
        private RoomDAL() { }

        public DataTable LoadFullRoom() => DataProvider.Instance.ExecuteQuery("USP_LoadFullRoom");

        public bool InsertRoom(string name, int idRoomType, string note)
            => DataProvider.Instance.ExecuteNonQuery("USP_InsertRoom @name , @idRoomType , @note",
                new object[] { name, idRoomType, note ?? string.Empty }) > 0;

        public bool UpdateRoom(int id, string name, int idRoomType, string note)
            => DataProvider.Instance.ExecuteNonQuery("USP_UpdateRoom @id , @name , @idRoomType , @note",
                new object[] { id, name, idRoomType, note ?? string.Empty }) > 0;

        public bool DeleteRoom(int id)
            => DataProvider.Instance.ExecuteNonQuery("USP_DeleteRoom @id", new object[] { id }) > 0;

        public bool UpdateStatusRoom(int idRoom, int idStatusRoom)
            => DataProvider.Instance.ExecuteNonQuery("USP_UpdateStatusRoom @idRoom , @idStatusRoom",
                new object[] { idRoom, idStatusRoom }) > 0;
    }
}
