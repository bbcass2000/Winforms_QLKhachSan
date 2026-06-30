using BLL;
using DTO;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace GUI
{
    public partial class fRoom : Form
    {
        private readonly RoomBLL _bll = new RoomBLL();
        private int _selectedId = 0;
        private readonly AccountBLL _accountBLL = new AccountBLL();
        private readonly string _userName;

        public fRoom() : this(string.Empty) { }

        public fRoom(string userName)
        {
            _userName = userName ?? string.Empty;
            InitializeComponent();
            UI.StyleGrid(this.dgv);
            LoadRoomTypes();
            LoadData();
        }
        private void LoadRoomTypes()
        {
            cbbRoomType.DataSource    = _bll.GetRoomTypes();
            cbbRoomType.DisplayMember = "Name";
            cbbRoomType.ValueMember   = "Id";
        }

        private void LoadData()
        {
            try
            {
                DataTable dt = _bll.LoadFullRoom();
                DataView dv = new DataView(dt);
                dv.Sort = "Name ASC";
                dgv.DataSource = dv.ToTable();
                if (dgv.Columns.Contains("id"))       dgv.Columns["id"].HeaderText       = "Mã";
                if (dgv.Columns.Contains("Name"))     dgv.Columns["Name"].HeaderText     = "Tên phòng";
                if (dgv.Columns.Contains("RoomType")) dgv.Columns["RoomType"].HeaderText = "Loại";
                if (dgv.Columns.Contains("Status"))   dgv.Columns["Status"].HeaderText   = "Trạng thái";
                if (dgv.Columns.Contains("Price"))    dgv.Columns["Price"].HeaderText    = "Đơn giá";
                if (dgv.Columns.Contains("Note"))     dgv.Columns["Note"].HeaderText     = "Ghi chú";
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
            txbNote.Clear();
            if (cbbRoomType.Items.Count > 0) cbbRoomType.SelectedIndex = 0;
            txbName.Focus();
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            _selectedId  = Convert.ToInt32(row.Cells["id"].Value);
            txbName.Text = row.Cells["Name"].Value?.ToString();
            txbNote.Text = row.Cells["Note"].Value?.ToString();
            string typeName = row.Cells["RoomType"].Value?.ToString();
            for (int i = 0; i < cbbRoomType.Items.Count; i++)
            {
                if (((RoomType)cbbRoomType.Items[i]).Name == typeName)
                {
                    cbbRoomType.SelectedIndex = i;
                    break;
                }
            }
        }
        private bool ValidateInput(out string name, out int idType, out string note)
        {
            name  = txbName.Text.Trim();
            note  = txbNote.Text.Trim();
            idType = 0;
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Vui lòng nhập tên phòng.");
                return false;
            }
            if (cbbRoomType.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn loại phòng.");
                return false;
            }
            idType = ((RoomType)cbbRoomType.SelectedItem).Id;
            return true;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out string n, out int t, out string nt)) return;
            try
            {
                if (_bll.InsertRoom(n, t, nt))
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
            if (!ValidateInput(out string n, out int t, out string nt)) return;
            try
            {
                if (_bll.UpdateRoom(_selectedId, n, t, nt))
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
            if (MessageBox.Show("Bạn có chắc muốn xóa phòng này?", "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                if (_bll.DeleteRoom(_selectedId))
                {
                    MessageBox.Show("Đã xóa!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message + "\n(Phòng có thể đang được dùng)");
            }
        }
        private void btnRefresh_Click(object sender, EventArgs e) => LoadData();
        private void lblTitle_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void bntRoomType_Click(object sender, EventArgs e)
        {
            if (!_accountBLL.CheckAccess(_userName, "fRoomType"))
            {
                MessageBox.Show("Không có quyền truy cập !", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            fRoomType f = new fRoomType();
            f.ShowDialog();
            LoadRoomTypes();
        }
       
        }

    }
    

