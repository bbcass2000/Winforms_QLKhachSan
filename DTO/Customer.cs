using System;
using System.Data;

namespace DTO
{
    public class Customer
    {
        public int    Id             { get; set; }
        public string Name           { get; set; }
        public string IdCard         { get; set; }
        public string PhoneNumber    { get; set; }
        public string Address        { get; set; }
        public int    IdCustomerType { get; set; }
        public string CustomerType   { get; set; }

        public Customer() { }

        public Customer(DataRow row)
        {
            Id             = row.Table.Columns.Contains("id") && row["id"] != DBNull.Value ? Convert.ToInt32(row["id"]) : 0;
            Name           = row.Table.Columns.Contains("Name") && row["Name"] != DBNull.Value ? row["Name"].ToString() : string.Empty;
            IdCard         = row.Table.Columns.Contains("IdCard") && row["IdCard"] != DBNull.Value ? row["IdCard"].ToString() : string.Empty;
            PhoneNumber    = row.Table.Columns.Contains("PhoneNumber") && row["PhoneNumber"] != DBNull.Value ? row["PhoneNumber"].ToString() : string.Empty;
            Address        = row.Table.Columns.Contains("Address") && row["Address"] != DBNull.Value ? row["Address"].ToString() : string.Empty;
            IdCustomerType = row.Table.Columns.Contains("IdCustomerType") && row["IdCustomerType"] != DBNull.Value ? Convert.ToInt32(row["IdCustomerType"]) : 0;
            CustomerType   = row.Table.Columns.Contains("CustomerType") && row["CustomerType"] != DBNull.Value ? row["CustomerType"].ToString() : string.Empty;
        }
    }
}
