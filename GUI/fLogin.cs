using System;
using System.Windows.Forms;
using BLL;

namespace GUI
{
    public partial class fLogin : Form
    {
        private readonly AccountBLL _bll = new AccountBLL();

        public string UserName { get; private set; }

        public fLogin()
        {
            InitializeComponent();
        }

        public bool Login()
        {
            try
            {
                return _bll.Login(txbUserName.Text.Trim(), txbPassWord.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể kết nối CSDL.\n\n" + ex.Message,
                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            if (Login())
            {
                string userName = txbUserName.Text.Trim();

                this.Hide();

                fManagement f = new fManagement(userName);
                f.ShowDialog();
                if (this.IsDisposed || this.Disposing) return;
                if (f.IsLogout)
                {
                    txbUserName.Text = "";
                    txbPassWord.Text = "";
                    txbUserName.Focus();
                    this.Show();
                }
                else
                {
      
                    Application.Exit();
                }
            }
            else
            {
                MessageBox.Show(
                    "Tên Đăng Nhập không tồn tại hoặc Mật Khẩu không đúng.\nVui lòng nhập lại!",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                txbPassWord.Text = string.Empty;
                txbPassWord.Focus();
            }
        }

        private void btnExit__Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txbPassWord_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
                btnLogin_Click_1(sender, null);
        }
    }
}