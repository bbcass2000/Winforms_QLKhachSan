using System;
using System.Data;

namespace DTO
{
    public class RoomType
    {
        public int    Id    { get; set; }
        public string Name  { get; set; }
        public double Price { get; set; }

        public RoomType() { }

        public RoomType(DataRow row)
        {
            Id    = Convert.ToInt32(row["id"]);
            Name  = row["Name"].ToString();
            Price = Convert.ToDouble(row["Price"]);
        }

        public override string ToString() => Name;
    }
}
