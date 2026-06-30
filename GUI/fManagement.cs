using System;
using System.Drawing;
using System.Windows.Forms;
using BLL;

namespace GUI
{
    public partial class fManagement : Form
    {
        private readonly AccountBLL _accountBLL = new AccountBLL();
        private readonly string userName;

        public bool IsLogout { get; set; } = false;

        private int _panelLeftFullWidth;
        private const int PANEL_LEFT_COLLAPSED = 60;

        public fManagement(string userName)
        {
            this.userName = userName;

            InitializeComponent();

            _panelLeftFullWidth = panelLeft.Width;
        }

        public bool IsAdmin()
        {
            return _accountBLL.IsAdmin(userName);
        }

        private bool CheckAccess(string nameform)
        {
            return _accountBLL.CheckAccess(userName, nameform);
        }

        private void btnRoomType_Click(object sender, EventArgs e)
            => OpenForm(() => new fRoomType(), "fRoomType");

        private void btnServiceType_Click(object sender, EventArgs e)
            => OpenForm(() => new fServiceType(), "fServiceType");

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (
                MessageBox.Show
                (
                    "Bạn có muốn thoát không?",
                    "Thông báo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                ) == DialogResult.Yes
            )
            {
                Application.Exit();
            }
        }

        private void btnNavigationPanel_Click(object sender, EventArgs e)
        {
            if (panelLeft.Width > PANEL_LEFT_COLLAPSED + 10)
            {
                panelLeft.Width = PANEL_LEFT_COLLAPSED;
            }
            else
            {
                panelLeft.Width = _panelLeftFullWidth;
            }
        }

        private void OpenForm(Func<Form> factory, string formName)
        {
            if (!CheckAccess(formName))
            {
                MessageBox.Show
                (
                    "Không có quyền truy cập !",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                Hide();

                Form f = factory();

                f.ShowDialog();

                Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show
                (
                    "Lỗi:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                Show();
            }
        }

        private void titleBookRoom_Click(object sender, EventArgs e)
            => OpenForm(() => new fBookRoom(), "fBookRoom");

        private void titleRecieveRoom_Click(object sender, EventArgs e)
            => OpenForm(() => new fReceiveRoom(userName), "fReceiveRoom");

        private void titleService_Click(object sender, EventArgs e)
            => OpenForm(() => new fUseService(), "fUseService");

        private void titleManageRoom_Click(object sender, EventArgs e)
            => OpenForm(() => new fRoom(userName), "froom");

        private void btnAccountProfile_Click(object sender, EventArgs e)
        {
            try
            {
                Hide();

                new fProfile(userName).ShowDialog();

                Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show
                (
                    "Lỗi:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                Show();
            }
        }

        private void titleCustomer_Click(object sender, EventArgs e)
            => OpenForm(() => new fCustomer(), "fcustomer");

        private void titleParameter_Click(object sender, EventArgs e)
            => OpenForm(() => new fParameter(), "fparameter");

        private void btnIntroduce_Click(object sender, EventArgs e)
        {
            MessageBox.Show
            (
                "QUẢN LÝ KHÁCH SẠN\n\n" +
                "Ứng dụng quản lý đặt phòng, dịch vụ và hóa đơn.\n" +
                "Phát triển theo kiến trúc 4 tầng (DTO/DAL/BLL/GUI).\n" +
                "Nhóm 15: Đặng Hữu Danh - Nguyễn Hữu Hạnh",

                "Giới thiệu",

                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void titleReport_Click(object sender, EventArgs e)
            => OpenForm(() => new fReport(), "freport");

        private void titleBill_Click(object sender, EventArgs e)
            => OpenForm(() => new fBill(), "fBill");

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            IsLogout = true;

            this.Close();
        }

        private void titleServiceType_Click(object sender, EventArgs e)
            => OpenForm(() => new fServiceType(), "fServiceType");

    }
}