using System;
using System.Data;
using DTO;

namespace DAL
{
    public class ReceiveRoomDAL
    {
        private static ReceiveRoomDAL _instance;
        public  static ReceiveRoomDAL Instance => _instance ?? (_instance = new ReceiveRoomDAL());
        private ReceiveRoomDAL() { }
        public int Insert(int idRoom, string userName)
        {
            object result = DataProvider.Instance.ExecuteScalar(
                "USP_InsertReceiveRoom @idRoom , @userName",
                new object[] { idRoom, userName });
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }

        public bool InsertDetails(int idReceiveRoom, int idCustomer)
            => DataProvider.Instance.ExecuteNonQuery(
                "USP_InsertReceiveRoomDetails @idReceiveRoom , @idCustomer",
                new object[] { idReceiveRoom, idCustomer }) > 0;

        public ReceiveRoom GetActiveByRoom(int idRoom)
        {
            DataTable data = DataProvider.Instance.ExecuteQuery(
                "USP_GetReceiveRoomByIdRoom @idRoom", new object[] { idRoom });
            return data.Rows.Count > 0 ? new ReceiveRoom(data.Rows[0]) : null;
        }

        public bool IsCustomerCheckedIn(int idCustomer)
        {
            DataTable dt = DataProvider.Instance.ExecuteQuery(
                @"SELECT TOP 1 rrd.id
          FROM ReceiveRoomDetails rrd
          INNER JOIN ReceiveRoom rr ON rrd.IdReceiveRoom = rr.id
          WHERE rrd.IdCustomer = @idCustomer
            AND rr.DateCheckOut IS NULL",
                new object[] { idCustomer });
            return dt.Rows.Count > 0;
        }

        public string GetRoomNameByCustomer(int idCustomer)
        {
            DataTable dt = DataProvider.Instance.ExecuteQuery(
                @"SELECT TOP 1 r.Name AS RoomName, rr.DateCheckIn
          FROM ReceiveRoomDetails rrd
          INNER JOIN ReceiveRoom rr ON rrd.IdReceiveRoom = rr.id
          INNER JOIN Room r         ON rr.IdRoom = r.id
          WHERE rrd.IdCustomer = @idCustomer
            AND rr.DateCheckOut IS NULL",
                new object[] { idCustomer });
            if (dt.Rows.Count == 0) return null;
            return dt.Rows[0]["RoomName"].ToString() + "|" +
                   Convert.ToDateTime(dt.Rows[0]["DateCheckIn"]).ToString("dd/MM/yyyy HH:mm");
        }
    }
}
