using System;
using System.Data;

namespace DTO
{
    public class BillDetails
    {
        public int    Id        { get; set; }
        public int    IdBill    { get; set; }
        public int    IdService { get; set; }
        public int    Count     { get; set; }
        public string Service   { get; set; }
        public double Price     { get; set; }
        public double Total     { get; set; }

        public BillDetails() { }

        public BillDetails(DataRow row)
        {
            Id    = Convert.ToInt32(row["id"]);
            if (row.Table.Columns.Contains("IdBill") && row["IdBill"] != DBNull.Value)
                IdBill = Convert.ToInt32(row["IdBill"]);
            if (row.Table.Columns.Contains("IdService") && row["IdService"] != DBNull.Value)
                IdService = Convert.ToInt32(row["IdService"]);
            Count = row.Table.Columns.Contains("Count") && row["Count"] != DBNull.Value ? Convert.ToInt32(row["Count"]) : 0;
            Service = row.Table.Columns.Contains("Service") && row["Service"] != DBNull.Value ? row["Service"].ToString() : string.Empty;
            Price = row.Table.Columns.Contains("Price") && row["Price"] != DBNull.Value ? Convert.ToDouble(row["Price"]) : 0;
            Total = row.Table.Columns.Contains("Total") && row["Total"] != DBNull.Value ? Convert.ToDouble(row["Total"]) : 0;
        }
    }
}
