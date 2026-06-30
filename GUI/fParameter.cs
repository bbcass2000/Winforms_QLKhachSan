using System;
using System.Drawing;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class fParameter : Form
    {
        private readonly ParameterBLL _bll = new ParameterBLL();
        private Parameter _param;

        public fParameter()
        {
            InitializeComponent();
            LoadParam();
        }

        private void LoadParam()
        {
            try
            {
                _param = _bll.Get();
                if (_param == null) { MessageBox.Show("Không tìm thấy bản ghi tham số."); return; }
                txbSurcharge.Text = _param.SurchargeRate.ToString();
                txbMaxCustomer.Text = _param.MaxCustomer.ToString();
                txbForeigner.Text = _param.ForeignerRate.ToString();
                txbVAT.Text = _param.VAT.ToString();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_param == null) return;
            if (!double.TryParse(txbSurcharge.Text, out double s) ||
                !int.TryParse(txbMaxCustomer.Text, out int m) ||
                !double.TryParse(txbForeigner.Text, out double f) ||
                !double.TryParse(txbVAT.Text, out double v))
            {
                MessageBox.Show("Giá trị nhập không hợp lệ."); return;
            }
            try
            {
                if (_bll.Update(_param.Id, s, m, f, v))
                {
                    MessageBox.Show("Cập nhật thành công!");
                    LoadParam();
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
