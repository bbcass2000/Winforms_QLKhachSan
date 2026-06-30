using System;
using System.Data;

namespace DTO
{
    public class ReceiveRoom
    {
        public int      Id           { get; set; }
        public int      IdRoom       { get; set; }
        public DateTime DateCheckIn  { get; set; }
        public DateTime? DateCheckOut { get; set; }
        public string   UserName     { get; set; }

        public ReceiveRoom() { }

        public ReceiveRoom(DataRow row)
        {
            Id          = Convert.ToInt32(row["id"]);
            IdRoom      = row.Table.Columns.Contains("IdRoom") && row["IdRoom"] != DBNull.Value ? Convert.ToInt32(row["IdRoom"]) : 0;
            DateCheckIn = row.Table.Columns.Contains("DateCheckIn") && row["DateCheckIn"] != DBNull.Value ? Convert.ToDateTime(row["DateCheckIn"]) : DateTime.MinValue;
            if (row.Table.Columns.Contains("DateCheckOut") && row["DateCheckOut"] != DBNull.Value)
                DateCheckOut = Convert.ToDateTime(row["DateCheckOut"]);
            else
                DateCheckOut = null;
            UserName    = row.Table.Columns.Contains("UserName") && row["UserName"] != DBNull.Value ? row["UserName"].ToString() : string.Empty;
        }
    }
}
