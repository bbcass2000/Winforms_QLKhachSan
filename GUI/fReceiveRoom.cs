 using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class fReceiveRoom : Form
    {
        private readonly ReceiveRoomBLL _recvBll = new ReceiveRoomBLL();
        private readonly RoomBLL        _roomBll = new RoomBLL();
        private readonly CustomerBLL    _custBll = new CustomerBLL();
        private readonly BillBLL        _billBll = new BillBLL();
        private readonly BookRoomBLL    _bookBll = new BookRoomBLL();
        private readonly string _userName;
        private DataRow _currentBooking = null;
        private int     _currentIdRoom = 0;
        private int     _currentIdCustomer = 0;

        public fReceiveRoom(string userName)
        {
            InitializeComponent();
            _userName = userName;
            SetupForm();
            
        }
        private void SetupForm()
        {
            txbRoom.ReadOnly = true;
            txbRoom.Enabled = false;
            SetReadOnly(txbName, true);
            SetReadOnly(txbPhone, true);
            SetReadOnly(txbAddress, true);
            txbCustomerType.Enabled = true;
            btnReceive.Enabled = false;
            btnReceive.BackColor = Color.LightGray;
            txbIdCard.Focus();
            txbIdCard.KeyPress += TxbIdCard_KeyPress;
            btnFindCustomer.Text = "Tìm phiếu đặt";
        }        
        private static void SetReadOnly(TextBox tb, bool ro)
        {
            tb.ReadOnly = ro;
            tb.BackColor = ro ? Color.FromArgb(245, 247, 250) : Color.White;
        }
        private void TxbIdCard_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                btnFindCustomer_Click(sender, EventArgs.Empty);
            }
        }
        private void btnFindCustomer_Click(object sender, EventArgs e)
        {
            ResetBookingDisplay();

            string idCard = txbIdCard.Text.Trim();
            if (string.IsNullOrEmpty(idCard))
            {
                MessageBox.Show("Vui lòng nhập số CCCD/CMND của khách.",
                    "Cần nhập CCCD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txbIdCard.Focus();
                return;
            }

            try
            {
                Customer cust = _custBll.GetByIdCard(idCard);
                if (cust != null && _recvBll.IsCustomerCheckedIn(cust.Id))
                {
                    string info = _recvBll.GetRoomNameByCustomer(cust.Id);
                    string[] parts = info?.Split('|');
                    string tenPhong = parts != null && parts.Length > 0 ? parts[0] : "?";
                    string ngayNhan = parts != null && parts.Length > 1 ? parts[1] : "?";

                    MessageBox.Show(
                        $"Khách này đang lưu trú!\n\n" +
                        $"Họ tên     : {cust.Name}\n" +
                        $"Phòng      : {tenPhong}\n" +
                        $"Nhận phòng : {ngayNhan}\n\n" +
                        $"Không thể nhận phòng mới khi khách đang ở phòng khác.",
                        "Khách đang lưu trú", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txbIdCard.SelectAll();
                    txbIdCard.Focus();
                    return;
                }

                DataRow booking = _bookBll.GetBookingByIdCard(idCard);
                if (booking == null)
                {
                    MessageBox.Show(
                        "Không tìm thấy phiếu đặt phòng cho CCCD: " + idCard +
                        "\n\nVui lòng đặt phòng trước (vào mục 'Đặt phòng').",
                        "Chưa có phiếu đặt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txbIdCard.SelectAll();
                    txbIdCard.Focus();
                    return;
                }

                _currentBooking = booking;
                _currentIdRoom = Convert.ToInt32(booking["IdRoom"]);
                _currentIdCustomer = Convert.ToInt32(booking["IdCustomer"]);
                DisplayBookingInfo(booking);
                btnReceive.Enabled = true;
                btnReceive.BackColor = Color.FromArgb(39, 174, 96);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi truy vấn: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void DisplayBookingInfo(DataRow booking)
        {
            txbRoom.Text = booking["RoomName"].ToString();
            txbRoom.ReadOnly = true;
            txbName.Text = booking["CustomerName"].ToString();
            txbPhone.Text = booking["PhoneNumber"].ToString();
            txbAddress.Text = booking["Address"].ToString();
            txbCustomerType.Text = booking["CustomerTypeName"].ToString();
        }
        private void ResetBookingDisplay()
        {
            _currentBooking = null;
            _currentIdRoom = 0;
            _currentIdCustomer = 0;

            txbRoom.Clear();  
            txbName.Clear();
            txbPhone.Clear();
            txbAddress.Clear();
            txbCustomerType.Clear();

            btnReceive.Enabled = false;
            btnReceive.BackColor = Color.LightGray;
        }

        private void btnReceive_Click(object sender, EventArgs e)
        {
            if (_currentBooking == null || _currentIdRoom == 0 || _currentIdCustomer == 0)
            {
                MessageBox.Show("Vui lòng tìm phiếu đặt phòng trước.",
                    "Chưa có phiếu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Xác nhận nhận phòng {txbRoom.Text} cho khách {txbName.Text}?",
                "Xác nhận nhận phòng",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                int idReceive = _recvBll.Insert(_currentIdRoom, _userName);
                if (idReceive == 0)
                {
                    MessageBox.Show("Tạo phiếu nhận phòng thất bại.",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _recvBll.InsertDetails(idReceive, _currentIdCustomer);
                _billBll.Insert(idReceive, DateTime.Now);

                MessageBox.Show(
                    "Nhận phòng thành công!\n\n" +
                    "Đã tạo hóa đơn chờ. Khách có thể sử dụng dịch vụ\n" +
                    "trong suốt thời gian lưu trú và thanh toán 1 lần khi check-out.",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txbIdCard.Clear();
                ResetBookingDisplay();
                txbIdCard.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblTitle_Click(object sender, EventArgs e) {this.Close(); }
        private void panelTop_Paint(object sender, PaintEventArgs e) { }
        private void grpInput_Enter(object sender, EventArgs e) { }
        private void fReceiveRoom_Load(object sender, EventArgs e) { }
        private void cbbRoom_SelectedIndexChanged(object sender, EventArgs e) { }
        private void txbIdCard_TextChanged(object sender, EventArgs e) { }
        private void txbName_TextChanged(object sender, EventArgs e) { }
        private void txbPhone_TextChanged(object sender, EventArgs e) { }
        private void txbAddress_TextChanged(object sender, EventArgs e) { }
        private void cbbCustomerType_SelectedIndexChanged(object sender, EventArgs e) { }

        private void fReceiveRoom_Load_1(object sender, EventArgs e)
        {

        }
    }
}
