using System;
using System.Drawing;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class fProfile : Form
    {
        private readonly AccountBLL _bll = new AccountBLL();
        private readonly string _userName;
        private Account _account;

        public fProfile(string userName)
        {
            InitializeComponent();
            _userName = userName;
            LoadAccount();
        }

        private void LoadAccount()
        {
            _account = _bll.GetAccountByUserName(_userName);
            if (_account == null) return;
            txbUserName.Text    = _account.UserName;
            txbDisplayName.Text = _account.DisplayName;
            lblType.Text        = _account.IsAdmin ? "Quản trị viên (Admin)" : "Người dùng (User)";

            // Chỉ Admin được đổi mật khẩu — vô hiệu hóa UI đổi mật khẩu với tài khoản còn lại
            if (!_account.IsAdmin)
            {
                txbOldPass.Enabled  = false;
                txbNewPass.Enabled  = false;
                txbConPass.Enabled  = false;
                btnChangePass.Enabled = false;
                grpPass.Text = " Đổi mật khẩu (chỉ dành cho Admin) ";
            }
        }

        private void btnUpdateName_Click(object sender, EventArgs e)
        {
            string newName = txbDisplayName.Text.Trim();
            if (string.IsNullOrEmpty(newName))
            {
                MessageBox.Show("Tên hiển thị không được trống.", "Cảnh báo");
                return;
            }
            try
            {
                if (_bll.UpdateDisplayName(_userName, newName))
                    MessageBox.Show("Cập nhật tên hiển thị thành công!", "Thành công");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnChangePass_Click(object sender, EventArgs e)
        {
            if (_account == null || !_account.IsAdmin)
            {
                MessageBox.Show("Không có quyền truy cập !", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string oldPass = txbOldPass.Text;
            string newPass = txbNewPass.Text;
            string conPass = txbConPass.Text;

            if (string.IsNullOrEmpty(oldPass) || string.IsNullOrEmpty(newPass))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ mật khẩu.", "Cảnh báo"); return;
            }
            if (newPass != conPass)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!", "Cảnh báo"); return;
            }
            if (!_bll.Login(_userName, oldPass))
            {
                MessageBox.Show("Mật khẩu cũ không đúng!", "Cảnh báo"); return;
            }
            try
            {
                if (_bll.UpdatePassword(_userName, newPass))
                {
                    MessageBox.Show("Đổi mật khẩu thành công!", "Thành công");
                    txbOldPass.Clear(); txbNewPass.Clear(); txbConPass.Clear();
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
