using System;
using System.Data;
using System.Windows.Forms;
using BLL;

namespace GUI
{
    public partial class fUseService : Form
    {
        private readonly RoomBLL _roomBll = new RoomBLL();
        private readonly ServiceBLL _svcBll = new ServiceBLL();
        private readonly ReceiveRoomBLL _recvBll = new ReceiveRoomBLL();
        private readonly BillBLL _billBll = new BillBLL();

        private int _currentBillId = 0;

        public fUseService()
        {
            InitializeComponent();
            LoadRooms();
            LoadServices();
        }

        private void LoadRooms()
        {
            var dt = _roomBll.LoadFullRoom();
            var view = new DataView(dt) { RowFilter = "Status = 'Đang sử dụng'" };
            cbbRoom.DataSource = view.ToTable();
            cbbRoom.DisplayMember = "Name";
            cbbRoom.ValueMember = "id";
        }

        private void LoadServices()
        {
            cbbService.DataSource = _svcBll.LoadFullService();
            cbbService.DisplayMember = "Name";
            cbbService.ValueMember = "id";
        }

        private void cbbRoom_SelectedIndexChanged(object sender, EventArgs e)
        {
            _currentBillId = 0;
            lblBillId.Text = "Chưa có hóa đơn";
            dgv.DataSource = null;

            if (cbbRoom.SelectedValue == null) return;
            if (!int.TryParse(cbbRoom.SelectedValue.ToString(), out int idRoom)) return;

            string tenPhong = "";
            if (cbbRoom.SelectedItem is DataRowView drv)
                tenPhong = drv["Name"].ToString();

            var recv = _recvBll.GetActiveByRoom(idRoom);
            if (recv == null)
            {
                lblBillId.Text = "Phòng chưa nhận khách";
                return;
            }

            DataTable bills = _billBll.LoadFullBill();
            foreach (DataRow r in bills.Rows)
            {
                if (r["Room"].ToString() == tenPhong &&
                    r["Status"].ToString() == "Chưa thanh toán")
                {
                    _currentBillId = Convert.ToInt32(r["id"]);
                    lblBillId.Text = "Hóa đơn #" + _currentBillId;
                    LoadDetails();
                    return;
                }
            }

            lblBillId.Text = "Không tìm thấy hóa đơn chờ";
        }

        private void LoadDetails()
        {
            if (_currentBillId == 0) { dgv.DataSource = null; return; }
            dgv.DataSource = _billBll.LoadDetails(_currentBillId);
            if (dgv.Columns.Contains("id")) dgv.Columns["id"].HeaderText = "Mã";
            if (dgv.Columns.Contains("Service")) dgv.Columns["Service"].HeaderText = "Dịch vụ";
            if (dgv.Columns.Contains("Count")) dgv.Columns["Count"].HeaderText = "Số lượng";
            if (dgv.Columns.Contains("Price")) dgv.Columns["Price"].HeaderText = "Đơn giá";
            if (dgv.Columns.Contains("Total")) dgv.Columns["Total"].HeaderText = "Thành tiền";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (_currentBillId == 0) { MessageBox.Show("Hãy chọn phòng có hóa đơn chờ."); return; }
            if (cbbService.SelectedValue == null) { MessageBox.Show("Chọn dịch vụ."); return; }
            if (!int.TryParse(txbCount.Text, out int count) || count <= 0)
            { MessageBox.Show("Số lượng không hợp lệ."); return; }

            int idService = Convert.ToInt32(cbbService.SelectedValue);
            try
            {
                if (_billBll.InsertDetails(_currentBillId, idService, count))
                {
                    MessageBox.Show("Đã thêm dịch vụ!");
                    LoadDetails();
                    txbCount.Text = "1";
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}