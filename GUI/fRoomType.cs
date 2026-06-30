using System;
using System.Drawing;
using System.Windows.Forms;
using BLL;

namespace GUI
{
    public partial class fRoomType : Form
    {
        private readonly RoomBLL _bll = new RoomBLL();
        private int _selectedId = 0;

        public fRoomType()
        {
            InitializeComponent();
            UI.StyleGrid(this.dgv);
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                dgv.DataSource = _bll.LoadFullRoomType();
                if (dgv.Columns.Contains("id"))    dgv.Columns["id"].HeaderText    = "Mã";
                if (dgv.Columns.Contains("Name"))  dgv.Columns["Name"].HeaderText  = "Tên loại phòng";
                if (dgv.Columns.Contains("Price")) dgv.Columns["Price"].HeaderText = "Đơn giá / ngày";
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void ClearForm()
        {
            _selectedId = 0;
            txbName.Clear();
            txbPrice.Clear();
            txbName.Focus();
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            _selectedId   = Convert.ToInt32(row.Cells["id"].Value);
            txbName.Text  = row.Cells["Name"].Value?.ToString();
            txbPrice.Text = row.Cells["Price"].Value?.ToString();
        }

        private bool ValidateInput(out string name, out double price)
        {
            name = txbName.Text.Trim();
            price = 0;
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Vui lòng nhập tên loại phòng.");
                return false;
            }
            if (!double.TryParse(txbPrice.Text, out price) || price < 0)
            {
                MessageBox.Show("Đơn giá không hợp lệ.");
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out string n, out double p)) return;
            try
            {
                if (_bll.InsertRoomType(n, p))
                {
                    MessageBox.Show("Thêm thành công!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa.");
                return;
            }
            if (!ValidateInput(out string n, out double p)) return;
            try
            {
                if (_bll.UpdateRoomType(_selectedId, n, p))
                {
                    MessageBox.Show("Cập nhật thành công!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa.");
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa loại phòng này?", "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                if (_bll.DeleteRoomType(_selectedId))
                {
                    MessageBox.Show("Đã xóa!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message + "\n(Có thể loại phòng đang được dùng)");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadData();

        private void lblTitle_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
