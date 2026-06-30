using System.Data;
using DTO;

namespace DAL
{
    public class ParameterDAL
    {
        private static ParameterDAL _instance;
        public  static ParameterDAL Instance => _instance ?? (_instance = new ParameterDAL());
        private ParameterDAL() { }

        public Parameter Get()
        {
            DataTable data = DataProvider.Instance.ExecuteQuery("USP_GetParameter");
            return data.Rows.Count > 0 ? new Parameter(data.Rows[0]) : null;
        }

        public bool Update(int id, double surchargeRate, int maxCustomer, double foreignerRate, double vat)
            => DataProvider.Instance.ExecuteNonQuery(
                "USP_UpdateParameter @id , @surchargeRate , @maxCustomer , @foreignerRate , @vat",
                new object[] { id, surchargeRate, maxCustomer, foreignerRate, vat }) > 0;
    }
}
