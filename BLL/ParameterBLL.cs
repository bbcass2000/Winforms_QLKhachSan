using DAL;
using DTO;

namespace BLL
{
    public class ParameterBLL
    {
        private readonly ParameterDAL _dal = ParameterDAL.Instance;

        public Parameter Get() => _dal.Get();

        public bool Update(int id, double surchargeRate, int maxCustomer, double foreignerRate, double vat)
            => _dal.Update(id, surchargeRate, maxCustomer, foreignerRate, vat);
    }
}
