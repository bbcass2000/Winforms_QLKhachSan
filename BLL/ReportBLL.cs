using System.Data;
using System.Windows.Forms;
using DAL;

namespace BLL
{
    public class ReportBLL
    {
        private readonly ReportDAL _dal = ReportDAL.Instance;

        public DataTable GetRevenueByMonth(int month, int year)
            => _dal.GetRevenueByMonth(month, year);

        public double GetTotalRevenueByMonth(int month, int year)
            => _dal.GetTotalRevenueByMonth(month, year);

        public bool ExportToExcel(DataGridView dgv, string path, ModeExportToExcelBLL mode)
            => DAL.ExportToExcel.Instance.Export(dgv, path, (DAL.ModeExportToExcel)(int)mode);
    }
}
