using System;
using System.Data;

namespace DAL
{
    public class ReportDAL
    {
        private static ReportDAL _instance;
        public  static ReportDAL Instance => _instance ?? (_instance = new ReportDAL());
        private ReportDAL() { }

        public DataTable GetRevenueByMonth(int month, int year)
            => DataProvider.Instance.ExecuteQuery("USP_GetRevenueByMonth @month , @year",
                new object[] { month, year });

        public double GetTotalRevenueByMonth(int month, int year)
        {
            object result = DataProvider.Instance.ExecuteScalar(
                "USP_GetTotalRevenueByMonth @month , @year",
                new object[] { month, year });
            return result == null || result == DBNull.Value ? 0 : Convert.ToDouble(result);
        }
    }
}
