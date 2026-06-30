using System;
using System.Data;

namespace DTO
{
    public class Room
    {
        public int    Id           { get; set; }
        public string Name         { get; set; }
        public int    IdRoomType   { get; set; }
        public int    IdStatusRoom { get; set; }
        public string Note         { get; set; }
        public string RoomType     { get; set; }
        public string Status       { get; set; }
        public double Price        { get; set; }

        public Room() { }

        public Room(DataRow row)
        {
            Id           = row.Table.Columns.Contains("id") && row["id"] != DBNull.Value ? Convert.ToInt32(row["id"]) : 0;
            Name         = row.Table.Columns.Contains("Name") && row["Name"] != DBNull.Value ? row["Name"].ToString() : string.Empty;
            IdRoomType   = row.Table.Columns.Contains("IdRoomType")   && row["IdRoomType"]   != DBNull.Value ? Convert.ToInt32(row["IdRoomType"])   : 0;
            IdStatusRoom = row.Table.Columns.Contains("IdStatusRoom") && row["IdStatusRoom"] != DBNull.Value ? Convert.ToInt32(row["IdStatusRoom"]) : 0;
            Note     = row.Table.Columns.Contains("Note")     && row["Note"]     != DBNull.Value ? row["Note"].ToString()     : string.Empty;
            RoomType = row.Table.Columns.Contains("RoomType") && row["RoomType"] != DBNull.Value ? row["RoomType"].ToString() : string.Empty;
            Status   = row.Table.Columns.Contains("Status")   && row["Status"]   != DBNull.Value ? row["Status"].ToString()   : string.Empty;
            Price    = row.Table.Columns.Contains("Price")    && row["Price"]    != DBNull.Value ? Convert.ToDouble(row["Price"]) : 0;
        }
    }
}
