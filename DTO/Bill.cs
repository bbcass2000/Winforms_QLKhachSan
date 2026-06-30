using System;
using System.Data;

namespace DTO
{
    public class Bill
    {
        public int      Id            { get; set; }
        public int      IdReceiveRoom { get; set; }
        public DateTime DateCheckIn   { get; set; }
        public DateTime? DateCheckOut { get; set; }
        public double   TotalPrice    { get; set; }
        public int      Status        { get; set; }
        public string   Room          { get; set; }
        public string   StatusName    { get; set; }

        public Bill() { }

        public Bill(DataRow row)
        {
            Id            = Convert.ToInt32(row["id"]);
            if (row.Table.Columns.Contains("IdReceiveRoom") && row["IdReceiveRoom"] != DBNull.Value)
                IdReceiveRoom = Convert.ToInt32(row["IdReceiveRoom"]);
            DateCheckIn = row.Table.Columns.Contains("DateCheckIn") && row["DateCheckIn"] != DBNull.Value ? Convert.ToDateTime(row["DateCheckIn"]) : DateTime.MinValue;
            if (row.Table.Columns.Contains("DateCheckOut") && row["DateCheckOut"] != DBNull.Value)
                DateCheckOut = Convert.ToDateTime(row["DateCheckOut"]);
            TotalPrice = row.Table.Columns.Contains("TotalPrice") && row["TotalPrice"] != DBNull.Value ? Convert.ToDouble(row["TotalPrice"]) : 0;
            if (row.Table.Columns.Contains("Status") && row["Status"] != DBNull.Value)
            {
                if (row["Status"] is int || row["Status"] is short || row["Status"] is long || row["Status"] is byte)
                    Status = Convert.ToInt32(row["Status"]);
                else
                    StatusName = row["Status"].ToString();
            }
            Room = row.Table.Columns.Contains("Room") && row["Room"] != DBNull.Value ? row["Room"].ToString() : string.Empty;
        }
    }
}
