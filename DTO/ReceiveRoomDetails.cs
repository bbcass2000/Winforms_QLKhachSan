using System;
using System.Data;

namespace DTO
{
    public class ReceiveRoomDetails
    {
        public int Id            { get; set; }
        public int IdReceiveRoom { get; set; }
        public int IdCustomer    { get; set; }

        public ReceiveRoomDetails() { }

        public ReceiveRoomDetails(DataRow row)
        {
            Id            = Convert.ToInt32(row["id"]);
            IdReceiveRoom = Convert.ToInt32(row["IdReceiveRoom"]);
            IdCustomer    = Convert.ToInt32(row["IdCustomer"]);
        }
    }
}
