using System;
using System.Drawing;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class fCustomer : Form
    {
        private readonly CustomerBLL _bll = new CustomerBLL();
        private int _selectedId = 0;

        public fCustomer()
        {
            InitializeComponent();
            LoadCustomerTypes();
            LoadData();
        }

        private void LoadCustomerTypes()
        {
            cbbType.DataSource    = _bll.GetCustomerTypes();
            cbbType.DisplayMember = "Name";
            cbbType.ValueMember   = "Id";
        }

        private void LoadData()
        {
            try
            {
                dgv.DataSource = _bll.LoadFullCustomer();
                if (dgv.Columns.Contains("id"))           dgv.Columns["id"].HeaderText           = "Mã";
                if (dgv.Columns.Contains("Name"))         dgv.Columns["Name"].HeaderText         = "Họ tên";
                if (dgv.Columns.Contains("IdCard"))       dgv.Columns["IdCard"].HeaderText       = "CCCD/CMND";
                if (dgv.Columns.Contains("PhoneNumber"))  dgv.Columns["PhoneNumber"].HeaderText  = "SĐT";
                if (dgv.Columns.Contains("Address"))      dgv.Columns["Address"].HeaderText      = "Địa chỉ";
                if (dgv.Columns.Contains("CustomerType")) dgv.Columns["CustomerType"].HeaderText = "Loại";
                ClearForm();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void ClearForm()
        {
            _selectedId = 0;
            txbName.Clear(); txbIdCard.Clear(); txbPhone.Clear(); txbAddress.Clear();
            if (cbbType.Items.Count > 0) cbbType.SelectedIndex = 0;
            txbName.Focus();
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            _selectedId     = Convert.ToInt32(row.Cells["id"].Value);
            txbName.Text    = row.Cells["Name"].Value?.ToString();
            txbIdCard.Text  = row.Cells["IdCard"].Value?.ToString();
            txbPhone.Text   = row.Cells["PhoneNumber"].Value?.ToString();
            txbAddress.Text = row.Cells["Address"].Value?.ToString();
            string typeName = row.Cells["CustomerType"].Value?.ToString();
            for (int i = 0; i < cbbType.Items.Count; i++)
                if (((CustomerType)cbbType.Items[i]).Name == typeName)
                { cbbType.SelectedIndex = i; break; }
        }

        private bool ValidateInput(out string n, out string idCard, out string phone,
                                   out string addr, out int type)
        {
            n      = txbName.Text.Trim();
            idCard = txbIdCard.Text.Trim();
            phone  = txbPhone.Text.Trim();
            addr   = txbAddress.Text.Trim();
            type = 0;
            if (string.IsNullOrEmpty(n))      { MessageBox.Show("Nhập họ tên."); return false; }
            if (string.IsNullOrEmpty(idCard)) { MessageBox.Show("Nhập CCCD/CMND."); return false; }
            if (cbbType.SelectedItem == null) { MessageBox.Show("Chọn loại khách."); return false; }
            type = ((CustomerType)cbbType.SelectedItem).Id;
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out string n, out string i, out string p, out string a, out int t)) return;
            try { if (_bll.InsertCustomer(n, i, p, a, t)) { MessageBox.Show("Thêm thành công!"); LoadData(); } }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) { MessageBox.Show("Chọn dòng cần sửa."); return; }
            if (!ValidateInput(out string n, out string i, out string p, out string a, out int t)) return;
            try { if (_bll.UpdateCustomer(_selectedId, n, i, p, a, t)) { MessageBox.Show("Cập nhật thành công!"); LoadData(); } }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) { MessageBox.Show("Chọn dòng cần xóa."); return; }
            if (MessageBox.Show("Xác nhận xóa?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try { if (_bll.DeleteCustomer(_selectedId)) { MessageBox.Show("Đã xóa!"); LoadData(); } }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadData();

        private void lblTitle_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
