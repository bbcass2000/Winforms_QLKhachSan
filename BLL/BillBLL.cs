using System;
using System.Data;
using DAL;
using DTO;

namespace BLL
{
    public class BillBLL
    {
        private readonly BillDAL      _dal       = BillDAL.Instance;
        private readonly ParameterDAL _paramDal  = ParameterDAL.Instance;

        public DataTable LoadFullBill() => _dal.LoadFullBill();

        public int Insert(int idReceiveRoom, DateTime dateCheckIn)
            => _dal.Insert(idReceiveRoom, dateCheckIn);

        public bool Update(int id, DateTime dateCheckOut, double totalPrice)
            => _dal.Update(id, dateCheckOut, totalPrice);

        public bool InsertDetails(int idBill, int idService, int count)
            => _dal.InsertDetails(idBill, idService, count);

        public DataTable LoadDetails(int idBill) => _dal.LoadDetails(idBill);

        public double CalculateTotal(double roomPrice, int days, double serviceTotal,
                                     int customerCount, bool isForeigner = false)
        {
            Parameter p = _paramDal.Get();
            if (p == null)
                p = new Parameter { SurchargeRate = 0.25, MaxCustomer = 3, ForeignerRate = 1.5, VAT = 0.1 };

            double rate = isForeigner ? p.ForeignerRate : 1.0;
            double rooms = roomPrice * days * rate;

            if (customerCount > p.MaxCustomer)
                rooms += rooms * p.SurchargeRate * (customerCount - p.MaxCustomer);

            double subtotal = rooms + serviceTotal;
            double vat      = subtotal * p.VAT;
            return subtotal + vat;
        }
    }
}
