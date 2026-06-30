using System.Drawing;
using System.Windows.Forms;

namespace GUI
{
    /// <summary>Bảng màu chung và các helper tạo control với style đồng nhất</summary>
    internal static class UI
    {
        // Bảng màu chuẩn dùng trong toàn bộ GUI
        public static readonly Color Primary = Color.FromArgb(41, 128, 185);
        public static readonly Color Success = Color.FromArgb(39, 174, 96);
        public static readonly Color Warning = Color.FromArgb(230, 126, 34);
        public static readonly Color Danger = Color.FromArgb(192, 57, 43);
        public static readonly Color Background = Color.FromArgb(236, 240, 241);
        public static readonly Color Header = Color.FromArgb(44, 62, 80);

        /// <summary>Tạo Button kiểu flat với style đồng nhất.</summary>
        public static Button MakeBtn(string text, Color back, int x, int y, int w = 110, int h = 35)
        {
            var b = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BackColor = back,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Location = new Point(x, y),
                Size = new Size(w, h),
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        /// <summary>Tạo Label đơn giản (Segoe UI 10pt, AutoSize).</summary>
        public static Label MakeLbl(string text, int x, int y, bool bold = false)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 10F, bold ? FontStyle.Bold : FontStyle.Regular),
                AutoSize = true,
                Location = new Point(x, y)
            };
        }

        /// <summary>Tạo TextBox với style đồng nhất.</summary>
        public static TextBox MakeTxb(int x, int y, int w = 200)
        {
            return new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(x, y),
                Size = new Size(w, 25)
            };
        }

        /// <summary>Tạo ComboBox dạng DropDownList.</summary>
        public static ComboBox MakeCbb(int x, int y, int w = 200)
        {
            return new ComboBox
            {
                Font = new Font("Segoe UI", 10F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(x, y),
                Size = new Size(w, 25)
            };
        }

        /// <summary>Áp dụng style đồng nhất cho DataGridView.</summary>
        public static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowTemplate.Height = 30;
            dgv.ColumnHeadersHeight = 36;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Header;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        }
    }
}