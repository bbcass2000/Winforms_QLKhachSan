using System;
using System.Data;

namespace DTO
{
    public class StatusRoom
    {
        public int    Id   { get; set; }
        public string Name { get; set; }

        public StatusRoom() { }

        public StatusRoom(DataRow row)
        {
            Id   = Convert.ToInt32(row["id"]);
            Name = row["Name"].ToString();
        }

        public override string ToString() => Name;
    }
}
