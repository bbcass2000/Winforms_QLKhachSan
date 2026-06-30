using System;
using System.Drawing;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class fBookRoom : Form
    {
        private readonly BookRoomBLL _bll = new BookRoomBLL();
        private readonly RoomBLL _roomBll = new RoomBLL();
        private readonly CustomerBLL _custBll = new CustomerBLL();
        private int _selectedId = 0;
        private int _selectedRoom = 0;

        public fBookRoom()
        {
            InitializeComponent();
            LoadCombos();
            LoadData();
            dtpCheckIn.Value = DateTime.Now.Date.AddHours(14);
            dtpCheckOut.Value = DateTime.Now.Date.AddDays(1).AddHours(12);
        }

        private void LoadCombos()
        {
            var rooms = new System.Data.DataView(_roomBll.LoadFullRoom())
            {
                RowFilter = "Status = 'Trống'"
            }.ToTable();
            cbbRoom.DataSource = rooms;
            cbbRoom.DisplayMember = "Name";
            cbbRoom.ValueMember = "id";

            cbbCustomerType.DataSource = _bll.GetCustomerTypes();
            cbbCustomerType.DisplayMember = "Name";
            cbbCustomerType.ValueMember = "Id";
        }

        private void LoadData()
        {
            try
            {
                dgv.DataSource = _bll.LoadFullBookRoom();
                if (dgv.Columns.Contains("id")) dgv.Columns["id"].HeaderText = "Mã";
                if (dgv.Columns.Contains("Room")) dgv.Columns["Room"].HeaderText = "Phòng";
                if (dgv.Columns.Contains("Customer")) dgv.Columns["Customer"].HeaderText = "Khách hàng";
                if (dgv.Columns.Contains("DateBook")) dgv.Columns["DateBook"].HeaderText = "Ngày đặt";
                if (dgv.Columns.Contains("DateCheckIn")) dgv.Columns["DateCheckIn"].HeaderText = "Nhận phòng";
                if (dgv.Columns.Contains("DateCheckOut")) dgv.Columns["DateCheckOut"].HeaderText = "Trả phòng";
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            _selectedId = Convert.ToInt32(row.Cells["id"].Value);
            string roomName = row.Cells["Room"].Value?.ToString();
            var dvRoom = (System.Data.DataTable)cbbRoom.DataSource;
            foreach (System.Data.DataRow r in _roomBll.LoadFullRoom().Rows)
                if (r["Name"].ToString() == roomName)
                { _selectedRoom = Convert.ToInt32(r["id"]); break; }
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            string idCard = txbIdCard.Text.Trim();
            string name = txbName.Text.Trim();
            string phone = txbPhone.Text.Trim();
            string addr = txbAddress.Text.Trim();

            if (cbbRoom.SelectedValue == null) { MessageBox.Show("Chọn phòng."); return; }
            if (string.IsNullOrEmpty(idCard) || string.IsNullOrEmpty(name))
            { MessageBox.Show("Nhập tên & CCCD khách."); return; }
            if (cbbCustomerType.SelectedItem == null) { MessageBox.Show("Chọn loại khách."); return; }

            int idRoom = Convert.ToInt32(cbbRoom.SelectedValue);
            int idCustomerType = ((CustomerType)cbbCustomerType.SelectedItem).Id;

            try
            {
                var existing = _custBll.GetByIdCard(idCard);
                int idCustomer;
                if (existing != null)
                {
                    idCustomer = existing.Id;
                    bool needUpdate =
                        existing.IdCustomerType != idCustomerType ||
                        (existing.Name ?? "") != name ||
                        (existing.PhoneNumber ?? "") != phone ||
                        (existing.Address ?? "") != addr;

                    if (needUpdate)
                    {
                        _custBll.UpdateCustomer(idCustomer, name, idCard, phone, addr, idCustomerType);
                    }
                }
                else
                {
                    if (!_custBll.InsertCustomer(name, idCard, phone, addr, idCustomerType))
                    { MessageBox.Show("Không thể thêm khách."); return; }
                    var added = _custBll.GetByIdCard(idCard);
                    idCustomer = added.Id;
                }

                if (_bll.Book(idRoom, idCustomer, dtpCheckIn.Value, dtpCheckOut.Value))
                {
                    MessageBox.Show("Đặt phòng thành công!");
                    LoadCombos();
                    LoadData();
                    txbIdCard.Clear(); txbName.Clear(); txbPhone.Clear(); txbAddress.Clear();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) { MessageBox.Show("Chọn phiếu cần hủy."); return; }
            if (MessageBox.Show("Hủy phiếu đặt phòng này?", "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                if (_bll.Cancel(_selectedId, _selectedRoom))
                {
                    MessageBox.Show("Đã hủy!");
                    LoadCombos(); LoadData();
                    _selectedId = 0; _selectedRoom = 0;
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnFindCustomer_Click(object sender, EventArgs e)
        {
            string idCard = txbIdCard.Text.Trim();
            if (string.IsNullOrEmpty(idCard)) return;
            var c = _custBll.GetByIdCard(idCard);
            if (c == null) { MessageBox.Show("Không tìm thấy. Sẽ tạo khách mới khi đặt."); return; }
            txbName.Text = c.Name;
            txbPhone.Text = c.PhoneNumber;
            txbAddress.Text = c.Address;
            for (int i = 0; i < cbbCustomerType.Items.Count; i++)
                if (((CustomerType)cbbCustomerType.Items[i]).Id == c.IdCustomerType)
                { cbbCustomerType.SelectedIndex = i; break; }
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}