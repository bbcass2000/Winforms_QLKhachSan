using System;
using System.Data;

namespace DTO
{
    public class Parameter
    {
        public int    Id            { get; set; }
        public double SurchargeRate { get; set; }
        public int    MaxCustomer   { get; set; }
        public double ForeignerRate { get; set; }
        public double VAT           { get; set; }

        public Parameter() { }

        public Parameter(DataRow row)
        {
            Id            = Convert.ToInt32(row["id"]);
            SurchargeRate = Convert.ToDouble(row["SurchargeRate"]);
            MaxCustomer   = Convert.ToInt32(row["MaxCustomer"]);
            ForeignerRate = Convert.ToDouble(row["ForeignerRate"]);
            VAT           = Convert.ToDouble(row["VAT"]);
        }
    }
}
