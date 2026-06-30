using System;
using System.Data;

namespace DTO
{
    public class Service
    {
        public int    Id            { get; set; }
        public string Name          { get; set; }
        public int    IdServiceType { get; set; }
        public double Price         { get; set; }
        public string ServiceType   { get; set; }

        public Service() { }

        public Service(DataRow row)
        {
            Id   = Convert.ToInt32(row["id"]);
            Name = row["Name"].ToString();
            IdServiceType = row.Table.Columns.Contains("IdServiceType") && row["IdServiceType"] != DBNull.Value ? Convert.ToInt32(row["IdServiceType"]) : 0;
            Price       = Convert.ToDouble(row["Price"]);
            ServiceType = row.Table.Columns.Contains("ServiceType") && row["ServiceType"] != DBNull.Value ? row["ServiceType"].ToString() : string.Empty;
        }
    }
}
