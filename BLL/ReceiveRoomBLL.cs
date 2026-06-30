using DAL;
using DTO;

namespace BLL
{
    public class ReceiveRoomBLL
    {
        private readonly ReceiveRoomDAL _dal = ReceiveRoomDAL.Instance;

        public int Insert(int idRoom, string userName) => _dal.Insert(idRoom, userName);

        public bool InsertDetails(int idReceiveRoom, int idCustomer)
            => _dal.InsertDetails(idReceiveRoom, idCustomer);

        public ReceiveRoom GetActiveByRoom(int idRoom) => _dal.GetActiveByRoom(idRoom);

        public bool IsCustomerCheckedIn(int idCustomer)
    => _dal.IsCustomerCheckedIn(idCustomer);

        public string GetRoomNameByCustomer(int idCustomer)
            => _dal.GetRoomNameByCustomer(idCustomer);
    }
}
