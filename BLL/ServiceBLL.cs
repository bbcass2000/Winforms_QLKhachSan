using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using DAL;
using DTO;

namespace BLL
{
    public class ServiceBLL
    {
        private readonly ServiceDAL     _dal     = ServiceDAL.Instance;
        private readonly ServiceTypeDAL _typeDal = ServiceTypeDAL.Instance;

        public DataTable LoadFullService() => _dal.LoadFullService();
        public List<Service> GetServicesByType(int idServiceType) => _dal.GetServicesByType(idServiceType);

        public bool InsertService(string name, int idServiceType, double price)
            => _dal.InsertService(name, idServiceType, price);

        public bool UpdateService(int id, string name, int idServiceType, double price)
            => _dal.UpdateService(id, name, idServiceType, price);

        public bool DeleteService(int id) => _dal.DeleteService(id);

        public DataTable LoadFullServiceType() => _typeDal.LoadFullServiceType();
        public List<ServiceType> GetServiceTypes() => _typeDal.GetServiceTypes();

        public bool InsertServiceType(string name) => _typeDal.InsertServiceType(name);
        public bool UpdateServiceType(int id, string name) => _typeDal.UpdateServiceType(id, name);
        public bool DeleteServiceType(int id) => _typeDal.DeleteServiceType(id);

        public bool ExportToExcel(DataGridView dgv, string path, ModeExportToExcelBLL mode)
            => DAL.ExportToExcel.Instance.Export(dgv, path, (DAL.ModeExportToExcel)(int)mode);
    }
}
