using System;
using System.Drawing;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class fService : Form
    {
        private readonly ServiceBLL _bll = new ServiceBLL();
        private int _selectedId = 0;

        public fService()
        {
            InitializeComponent();
            LoadServiceTypes();
            LoadData();
        }

        private void LoadServiceTypes()
        {
            cbbServiceType.DataSource    = _bll.GetServiceTypes();
            cbbServiceType.DisplayMember = "Name";
            cbbServiceType.ValueMember   = "Id";
        }

        private void LoadData()
        {
            try
            {
                dgv.DataSource = _bll.LoadFullService();
                if (dgv.Columns.Contains("id"))          dgv.Columns["id"].HeaderText          = "Mã";
                if (dgv.Columns.Contains("Name"))        dgv.Columns["Name"].HeaderText        = "Tên dịch vụ";
                if (dgv.Columns.Contains("ServiceType")) dgv.Columns["ServiceType"].HeaderText = "Loại";
                if (dgv.Columns.Contains("Price"))       dgv.Columns["Price"].HeaderText       = "Giá";
                ClearForm();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void ClearForm()
        {
            _selectedId = 0; txbName.Clear(); txbPrice.Clear();
            if (cbbServiceType.Items.Count > 0) cbbServiceType.SelectedIndex = 0;
            txbName.Focus();
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            _selectedId   = Convert.ToInt32(row.Cells["id"].Value);
            txbName.Text  = row.Cells["Name"].Value?.ToString();
            txbPrice.Text = row.Cells["Price"].Value?.ToString();
            string typeName = row.Cells["ServiceType"].Value?.ToString();
            for (int i = 0; i < cbbServiceType.Items.Count; i++)
                if (((ServiceType)cbbServiceType.Items[i]).Name == typeName)
                { cbbServiceType.SelectedIndex = i; break; }
        }

        private bool ValidateInput(out string n, out int t, out double p)
        {
            n = txbName.Text.Trim(); t = 0; p = 0;
            if (string.IsNullOrEmpty(n)) { MessageBox.Show("Nhập tên dịch vụ."); return false; }
            if (cbbServiceType.SelectedItem == null) { MessageBox.Show("Chọn loại."); return false; }
            t = ((ServiceType)cbbServiceType.SelectedItem).Id;
            if (!double.TryParse(txbPrice.Text, out p) || p < 0) { MessageBox.Show("Giá không hợp lệ."); return false; }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out string n, out int t, out double p)) return;
            try { if (_bll.InsertService(n, t, p)) { MessageBox.Show("Thêm thành công!"); LoadData(); } }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) { MessageBox.Show("Chọn dòng cần sửa."); return; }
            if (!ValidateInput(out string n, out int t, out double p)) return;
            try { if (_bll.UpdateService(_selectedId, n, t, p)) { MessageBox.Show("Cập nhật thành công!"); LoadData(); } }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) { MessageBox.Show("Chọn dòng cần xóa."); return; }
            if (MessageBox.Show("Xác nhận xóa?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try { if (_bll.DeleteService(_selectedId)) { MessageBox.Show("Đã xóa!"); LoadData(); } }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadData();

        private void lblTitle_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void bntServiceType_Click(object sender, EventArgs e)
        {
            fServiceType f = new fServiceType();
            f.Show();
        }
    }
}
