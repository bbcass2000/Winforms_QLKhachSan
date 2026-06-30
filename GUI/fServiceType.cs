using System;
using System.Drawing;
using System.Windows.Forms;
using BLL;

namespace GUI
{
    public partial class fServiceType : Form
    {
        private readonly ServiceBLL _bll = new ServiceBLL();
        private int _selectedId = 0;

        public fServiceType()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                dgv.DataSource = _bll.LoadFullServiceType();
                if (dgv.Columns.Contains("id"))   dgv.Columns["id"].HeaderText   = "Mã";
                if (dgv.Columns.Contains("Name")) dgv.Columns["Name"].HeaderText = "Tên loại dịch vụ";
                ClearForm();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void ClearForm()
        {
            _selectedId = 0; txbName.Clear(); txbName.Focus();
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            _selectedId  = Convert.ToInt32(row.Cells["id"].Value);
            txbName.Text = row.Cells["Name"].Value?.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string n = txbName.Text.Trim();
            if (string.IsNullOrEmpty(n)) { MessageBox.Show("Nhập tên!"); return; }
            try { if (_bll.InsertServiceType(n)) { MessageBox.Show("Thêm thành công!"); LoadData(); } }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) { MessageBox.Show("Chọn dòng cần sửa."); return; }
            string n = txbName.Text.Trim();
            if (string.IsNullOrEmpty(n)) { MessageBox.Show("Nhập tên!"); return; }
            try { if (_bll.UpdateServiceType(_selectedId, n)) { MessageBox.Show("Cập nhật thành công!"); LoadData(); } }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) { MessageBox.Show("Chọn dòng cần xóa."); return; }
            if (MessageBox.Show("Xác nhận xóa?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try { if (_bll.DeleteServiceType(_selectedId)) { MessageBox.Show("Đã xóa!"); LoadData(); } }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadData();

        private void lblTitle_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
