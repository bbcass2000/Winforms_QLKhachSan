using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BLL;

namespace GUI
{
    public partial class fBill : Form
    {
        private readonly BillBLL  _bll       = new BillBLL();
        private readonly RoomBLL  _roomBll   = new RoomBLL();
        private int _selectedId = 0;
        private string _selectedStatus = "";
        private string _selectedRoom = "";
        private DateTime _selectedCheckIn = DateTime.MinValue;

        public fBill()
        {
            InitializeComponent();
            LoadData();
            dgv.RowPrePaint += dgv_RowPrePaint;
        }

        private void LoadData()
        {
            try
            {
                DataTable dt = _bll.LoadFullBill();
                DataView dv = new DataView(dt);
                dv.Sort = "Status ASC";
                dgv.DataSource = dv.ToTable();

                if (dgv.Columns.Contains("id")) dgv.Columns["id"].HeaderText = "Mã";
                if (dgv.Columns.Contains("Room")) dgv.Columns["Room"].HeaderText = "Phòng";
                if (dgv.Columns.Contains("DateCheckIn")) dgv.Columns["DateCheckIn"].HeaderText = "Nhận phòng";
                if (dgv.Columns.Contains("DateCheckOut")) dgv.Columns["DateCheckOut"].HeaderText = "Trả phòng";
                if (dgv.Columns.Contains("TotalPrice")) dgv.Columns["TotalPrice"].HeaderText = "Tổng tiền";
                if (dgv.Columns.Contains("Status")) dgv.Columns["Status"].HeaderText = "Trạng thái";

                dgvDetails.DataSource = null;
                lblTotal.Text = "0 đ";
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }
        private void dgv_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgv.Rows.Count) return;
            if (!dgv.Columns.Contains("Status")) return;

            var row = dgv.Rows[e.RowIndex];
            string status = row.Cells["Status"].Value?.ToString();

            if (status == "Chưa thanh toán")
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 220);
                row.DefaultCellStyle.ForeColor = Color.DarkRed;
                row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 150, 150);
            }
            else if (status == "Đã thanh toán")
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(220, 255, 220);
                row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(150, 210, 150);
            }
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            _selectedId       = Convert.ToInt32(row.Cells["id"].Value);
            _selectedStatus   = row.Cells["Status"].Value?.ToString();
            _selectedRoom     = row.Cells["Room"].Value?.ToString();
            _selectedCheckIn  = row.Cells["DateCheckIn"].Value != null && row.Cells["DateCheckIn"].Value != DBNull.Value
                                ? Convert.ToDateTime(row.Cells["DateCheckIn"].Value) : DateTime.Now;

            DataTable dt = _bll.LoadDetails(_selectedId);
            dgvDetails.DataSource = dt;
            if (dgvDetails.Columns.Contains("id"))      dgvDetails.Columns["id"].HeaderText      = "Mã";
            if (dgvDetails.Columns.Contains("Service")) dgvDetails.Columns["Service"].HeaderText = "Dịch vụ";
            if (dgvDetails.Columns.Contains("Count"))   dgvDetails.Columns["Count"].HeaderText   = "SL";
            if (dgvDetails.Columns.Contains("Price"))   dgvDetails.Columns["Price"].HeaderText   = "Đơn giá";
            if (dgvDetails.Columns.Contains("Total"))   dgvDetails.Columns["Total"].HeaderText   = "Thành tiền";

            double svcTotal = 0;
            foreach (DataRow r in dt.Rows) svcTotal += Convert.ToDouble(r["Total"]);
            lblTotal.Text = svcTotal.ToString("N0") + " đ (chưa gồm tiền phòng)";
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) { MessageBox.Show("Chọn hóa đơn cần thanh toán."); return; }
            if (_selectedStatus == "Đã thanh toán") { MessageBox.Show("Hóa đơn đã được thanh toán rồi."); return; }

            DataTable rooms = _roomBll.LoadFullRoom();
            double roomPrice = 0;
            foreach (DataRow r in rooms.Rows)
                if (r["Name"].ToString() == _selectedRoom)
                { roomPrice = Convert.ToDouble(r["Price"]); break; }

            DateTime now = DateTime.Now;
            int days = Math.Max(1, (int)Math.Ceiling((now - _selectedCheckIn).TotalDays));

            double svcTotal = 0;
            DataTable dt = _bll.LoadDetails(_selectedId);
            foreach (DataRow r in dt.Rows) svcTotal += Convert.ToDouble(r["Total"]);

            double total = _bll.CalculateTotal(roomPrice, days, svcTotal, 1, false);

            if (MessageBox.Show(
                $"Phòng: {_selectedRoom}\nSố ngày: {days}\nGiá phòng: {roomPrice:N0}đ/ngày\nDịch vụ: {svcTotal:N0}đ\n\n" +
                $"=> TỔNG (đã gồm VAT): {total:N0} đ\n\nXác nhận thanh toán?",
                "Xác nhận thanh toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (_bll.Update(_selectedId, now, total))
                {
                    MessageBox.Show("Thanh toán thành công! Phòng đã được trả.");
                    LoadData();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadData();

        private void lblTitle_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
