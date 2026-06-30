using System.Collections.Generic;
using System.Data;
using DTO;

namespace DAL
{
    public class StatusRoomDAL
    {
        private static StatusRoomDAL _instance;
        public  static StatusRoomDAL Instance => _instance ?? (_instance = new StatusRoomDAL());
        private StatusRoomDAL() { }

        public List<StatusRoom> GetAll()
        {
            var list = new List<StatusRoom>();
            DataTable data = DataProvider.Instance.ExecuteQuery("SELECT * FROM StatusRoom");
            foreach (DataRow row in data.Rows) list.Add(new StatusRoom(row));
            return list;
        }
    }
}
