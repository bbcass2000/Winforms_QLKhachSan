using System;
using System.Data;

namespace DTO
{
    public class BookRoom
    {
        public int      Id           { get; set; }
        public int      IdRoom       { get; set; }
        public int      IdCustomer   { get; set; }
        public DateTime DateBook     { get; set; }
        public DateTime DateCheckIn  { get; set; }
        public DateTime DateCheckOut { get; set; }
        public string   Room         { get; set; }
        public string   Customer     { get; set; }

        public BookRoom() { }

        public BookRoom(DataRow row)
        {
            Id           = Convert.ToInt32(row["id"]);
            IdRoom       = row.Table.Columns.Contains("IdRoom")     && row["IdRoom"]     != DBNull.Value ? Convert.ToInt32(row["IdRoom"])     : 0;
            IdCustomer   = row.Table.Columns.Contains("IdCustomer") && row["IdCustomer"] != DBNull.Value ? Convert.ToInt32(row["IdCustomer"]) : 0;
            DateBook     = row.Table.Columns.Contains("DateBook")     && row["DateBook"]     != DBNull.Value ? Convert.ToDateTime(row["DateBook"])     : DateTime.MinValue;
            DateCheckIn  = row.Table.Columns.Contains("DateCheckIn")  && row["DateCheckIn"]  != DBNull.Value ? Convert.ToDateTime(row["DateCheckIn"])  : DateTime.MinValue;
            DateCheckOut = row.Table.Columns.Contains("DateCheckOut") && row["DateCheckOut"] != DBNull.Value ? Convert.ToDateTime(row["DateCheckOut"]) : DateTime.MinValue;
            Room         = row.Table.Columns.Contains("Room")     && row["Room"]     != DBNull.Value ? row["Room"].ToString()     : string.Empty;
            Customer     = row.Table.Columns.Contains("Customer") && row["Customer"] != DBNull.Value ? row["Customer"].ToString() : string.Empty;
        }
    }
}
