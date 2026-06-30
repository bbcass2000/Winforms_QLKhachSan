using System;
using System.Drawing;
using System.Windows.Forms;
using BLL;

namespace GUI
{
    public partial class fReport : Form
    {
        private readonly ReportBLL _bll = new ReportBLL();

        public fReport()
        {
            InitializeComponent();
            for (int m = 1; m <= 12; m++) cbbMonth.Items.Add(m);
            int curYear = DateTime.Now.Year;
            for (int y = curYear - 5; y <= curYear + 1; y++) cbbYear.Items.Add(y);
            cbbMonth.SelectedItem = DateTime.Now.Month;
            cbbYear.SelectedItem  = curYear;
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (cbbMonth.SelectedItem == null || cbbYear.SelectedItem == null) return;
            int m = (int)cbbMonth.SelectedItem;
            int y = (int)cbbYear.SelectedItem;
            try
            {
                dgv.DataSource = _bll.GetRevenueByMonth(m, y);
                if (dgv.Columns.Contains("id"))           dgv.Columns["id"].HeaderText           = "Mã HĐ";
                if (dgv.Columns.Contains("Room"))         dgv.Columns["Room"].HeaderText         = "Phòng";
                if (dgv.Columns.Contains("DateCheckIn"))  dgv.Columns["DateCheckIn"].HeaderText  = "Nhận phòng";
                if (dgv.Columns.Contains("DateCheckOut")) dgv.Columns["DateCheckOut"].HeaderText = "Trả phòng";
                if (dgv.Columns.Contains("TotalPrice"))   dgv.Columns["TotalPrice"].HeaderText   = "Tổng tiền";
                double total = _bll.GetTotalRevenueByMonth(m, y);
                lblTotal.Text = $"Tổng doanh thu tháng {m}/{y}:  {total:N0} đ";
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgv.Rows.Count == 0) { MessageBox.Show("Không có dữ liệu."); return; }
            using (var sfd = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = "BaoCao.xlsx" })
            {
                if (sfd.ShowDialog() != DialogResult.OK) return;
                try
                {
                    if (_bll.ExportToExcel(dgv, sfd.FileName, ModeExportToExcelBLL.XLSX))
                        MessageBox.Show("Xuất file thành công!");
                }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
            }
        }
        private void lblTitle_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
