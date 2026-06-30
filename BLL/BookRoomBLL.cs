using System;
using System.Collections.Generic;
using System.Data;
using DAL;
using DTO;

namespace BLL
{
    public class BookRoomBLL
    {
        private readonly BookRoomDAL     _dal      = BookRoomDAL.Instance;
        private readonly CustomerTypeDAL _ctDal    = CustomerTypeDAL.Instance;

        public DataTable LoadFullBookRoom() => _dal.LoadFullBookRoom();

        public bool Book(int idRoom, int idCustomer, DateTime checkIn, DateTime checkOut)
            => _dal.Insert(idRoom, idCustomer, checkIn, checkOut);

        public bool Cancel(int id, int idRoom) => _dal.Delete(id, idRoom);

        public DataRow GetBookingByIdCard(string idCard)
        {
            if (string.IsNullOrWhiteSpace(idCard)) return null;
            return _dal.GetByIdCard(idCard.Trim());
        }

        public DataTable GetFullCustomerType() => _ctDal.LoadFullCustomerType();
        public List<CustomerType> GetCustomerTypes() => _ctDal.GetAll();
    }
}
