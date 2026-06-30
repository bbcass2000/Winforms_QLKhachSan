using System.Collections.Generic;
using System.Data;
using DAL;
using DTO;

namespace BLL
{
    public class RoomBLL
    {
        private readonly RoomDAL       _dal     = RoomDAL.Instance;
        private readonly RoomTypeDAL   _typeDal = RoomTypeDAL.Instance;
        private readonly StatusRoomDAL _stsDal  = StatusRoomDAL.Instance;


        public DataTable LoadFullRoom() => _dal.LoadFullRoom();

        public bool InsertRoom(string name, int idRoomType, string note)
            => _dal.InsertRoom(name, idRoomType, note);

        public bool UpdateRoom(int id, string name, int idRoomType, string note)
            => _dal.UpdateRoom(id, name, idRoomType, note);

        public bool DeleteRoom(int id) => _dal.DeleteRoom(id);

        public bool UpdateStatusRoom(int idRoom, int idStatusRoom)
            => _dal.UpdateStatusRoom(idRoom, idStatusRoom);

        public DataTable LoadFullRoomType() => _typeDal.LoadFullRoomType();
        public List<RoomType> GetRoomTypes() => _typeDal.GetRoomTypes();

        public bool InsertRoomType(string name, double price)  => _typeDal.InsertRoomType(name, price);
        public bool UpdateRoomType(int id, string name, double price) => _typeDal.UpdateRoomType(id, name, price);
        public bool DeleteRoomType(int id) => _typeDal.DeleteRoomType(id);

        public List<StatusRoom> GetStatusRooms() => _stsDal.GetAll();
    }
}
