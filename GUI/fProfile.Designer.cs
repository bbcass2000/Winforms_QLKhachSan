namespace GUI
{
    partial class fProfile
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpInfo;
        private System.Windows.Forms.Label lblUserNameLabel;
        private System.Windows.Forms.TextBox txbUserName;
        private System.Windows.Forms.Label lblDisplayNameLabel;
        private System.Windows.Forms.TextBox txbDisplayName;
        private System.Windows.Forms.Label lblTypeLabel;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Button btnUpdateName;
        private System.Windows.Forms.GroupBox grpPass;
        private System.Windows.Forms.Label lblOldPassLabel;
        private System.Windows.Forms.TextBox txbOldPass;
        private System.Windows.Forms.Label lblNewPassLabel;
        private System.Windows.Forms.TextBox txbNewPass;
        private System.Windows.Forms.Label lblConPassLabel;
        private System.Windows.Forms.TextBox txbConPass;
        private System.Windows.Forms.Button btnChangePass;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpInfo = new System.Windows.Forms.GroupBox();
            this.lblUserNameLabel = new System.Windows.Forms.Label();
            this.txbUserName = new System.Windows.Forms.TextBox();
            this.lblDisplayNameLabel = new System.Windows.Forms.Label();
            this.txbDisplayName = new System.Windows.Forms.TextBox();
            this.lblTypeLabel = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.btnUpdateName = new System.Windows.Forms.Button();
            this.grpPass = new System.Windows.Forms.GroupBox();
            this.lblOldPassLabel = new System.Windows.Forms.Label();
            this.txbOldPass = new System.Windows.Forms.TextBox();
            this.lblNewPassLabel = new System.Windows.Forms.Label();
            this.txbNewPass = new System.Windows.Forms.TextBox();
            this.lblConPassLabel = new System.Windows.Forms.Label();
            this.txbConPass = new System.Windows.Forms.TextBox();
            this.btnChangePass = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            this.grpInfo.SuspendLayout();
            this.grpPass.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(429, 52);
            this.panelTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(17, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(254, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "👤  THÔNG TIN TÀI KHOẢN";
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // grpInfo
            // 
            this.grpInfo.Controls.Add(this.lblUserNameLabel);
            this.grpInfo.Controls.Add(this.txbUserName);
            this.grpInfo.Controls.Add(this.lblDisplayNameLabel);
            this.grpInfo.Controls.Add(this.txbDisplayName);
            this.grpInfo.Controls.Add(this.lblTypeLabel);
            this.grpInfo.Controls.Add(this.lblType);
            this.grpInfo.Controls.Add(this.btnUpdateName);
            this.grpInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpInfo.Location = new System.Drawing.Point(26, 69);
            this.grpInfo.Name = "grpInfo";
            this.grpInfo.Size = new System.Drawing.Size(377, 173);
            this.grpInfo.TabIndex = 1;
            this.grpInfo.TabStop = false;
            this.grpInfo.Text = " Thông tin chung ";
            // 
            // lblUserNameLabel
            // 
            this.lblUserNameLabel.AutoSize = true;
            this.lblUserNameLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblUserNameLabel.Location = new System.Drawing.Point(17, 30);
            this.lblUserNameLabel.Name = "lblUserNameLabel";
            this.lblUserNameLabel.Size = new System.Drawing.Size(103, 19);
            this.lblUserNameLabel.TabIndex = 0;
            this.lblUserNameLabel.Text = "Tên đăng nhập:";
            // 
            // txbUserName
            // 
            this.txbUserName.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txbUserName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbUserName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txbUserName.Location = new System.Drawing.Point(137, 28);
            this.txbUserName.Name = "txbUserName";
            this.txbUserName.ReadOnly = true;
            this.txbUserName.Size = new System.Drawing.Size(215, 25);
            this.txbUserName.TabIndex = 1;
            // 
            // lblDisplayNameLabel
            // 
            this.lblDisplayNameLabel.AutoSize = true;
            this.lblDisplayNameLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDisplayNameLabel.Location = new System.Drawing.Point(17, 65);
            this.lblDisplayNameLabel.Name = "lblDisplayNameLabel";
            this.lblDisplayNameLabel.Size = new System.Drawing.Size(83, 19);
            this.lblDisplayNameLabel.TabIndex = 2;
            this.lblDisplayNameLabel.Text = "Tên hiển thị:";
            // 
            // txbDisplayName
            // 
            this.txbDisplayName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbDisplayName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txbDisplayName.Location = new System.Drawing.Point(137, 62);
            this.txbDisplayName.Name = "txbDisplayName";
            this.txbDisplayName.Size = new System.Drawing.Size(215, 25);
            this.txbDisplayName.TabIndex = 3;
            // 
            // lblTypeLabel
            // 
            this.lblTypeLabel.AutoSize = true;
            this.lblTypeLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTypeLabel.Location = new System.Drawing.Point(17, 100);
            this.lblTypeLabel.Name = "lblTypeLabel";
            this.lblTypeLabel.Size = new System.Drawing.Size(98, 19);
            this.lblTypeLabel.TabIndex = 4;
            this.lblTypeLabel.Text = "Loại tài khoản:";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lblType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblType.Location = new System.Drawing.Point(137, 100);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(18, 19);
            this.lblType.TabIndex = 5;
            this.lblType.Text = "...";
            // 
            // btnUpdateName
            // 
            this.btnUpdateName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnUpdateName.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateName.FlatAppearance.BorderSize = 0;
            this.btnUpdateName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdateName.ForeColor = System.Drawing.Color.White;
            this.btnUpdateName.Location = new System.Drawing.Point(240, 130);
            this.btnUpdateName.Name = "btnUpdateName";
            this.btnUpdateName.Size = new System.Drawing.Size(111, 30);
            this.btnUpdateName.TabIndex = 6;
            this.btnUpdateName.Text = "Cập nhật tên";
            this.btnUpdateName.UseVisualStyleBackColor = false;
            this.btnUpdateName.Click += new System.EventHandler(this.btnUpdateName_Click);
            // 
            // grpPass
            // 
            this.grpPass.Controls.Add(this.lblOldPassLabel);
            this.grpPass.Controls.Add(this.txbOldPass);
            this.grpPass.Controls.Add(this.lblNewPassLabel);
            this.grpPass.Controls.Add(this.txbNewPass);
            this.grpPass.Controls.Add(this.lblConPassLabel);
            this.grpPass.Controls.Add(this.txbConPass);
            this.grpPass.Controls.Add(this.btnChangePass);
            this.grpPass.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpPass.Location = new System.Drawing.Point(26, 256);
            this.grpPass.Name = "grpPass";
            this.grpPass.Size = new System.Drawing.Size(377, 199);
            this.grpPass.TabIndex = 2;
            this.grpPass.TabStop = false;
            this.grpPass.Text = " Đổi mật khẩu ";
            // 
            // lblOldPassLabel
            // 
            this.lblOldPassLabel.AutoSize = true;
            this.lblOldPassLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblOldPassLabel.Location = new System.Drawing.Point(17, 30);
            this.lblOldPassLabel.Name = "lblOldPassLabel";
            this.lblOldPassLabel.Size = new System.Drawing.Size(89, 19);
            this.lblOldPassLabel.TabIndex = 0;
            this.lblOldPassLabel.Text = "Mật khẩu cũ:";
            // 
            // txbOldPass
            // 
            this.txbOldPass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbOldPass.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txbOldPass.Location = new System.Drawing.Point(137, 28);
            this.txbOldPass.Name = "txbOldPass";
            this.txbOldPass.Size = new System.Drawing.Size(215, 25);
            this.txbOldPass.TabIndex = 1;
            this.txbOldPass.UseSystemPasswordChar = true;
            // 
            // lblNewPassLabel
            // 
            this.lblNewPassLabel.AutoSize = true;
            this.lblNewPassLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNewPassLabel.Location = new System.Drawing.Point(17, 65);
            this.lblNewPassLabel.Name = "lblNewPassLabel";
            this.lblNewPassLabel.Size = new System.Drawing.Size(98, 19);
            this.lblNewPassLabel.TabIndex = 2;
            this.lblNewPassLabel.Text = "Mật khẩu mới:";
            // 
            // txbNewPass
            // 
            this.txbNewPass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbNewPass.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txbNewPass.Location = new System.Drawing.Point(137, 62);
            this.txbNewPass.Name = "txbNewPass";
            this.txbNewPass.Size = new System.Drawing.Size(215, 25);
            this.txbNewPass.TabIndex = 3;
            this.txbNewPass.UseSystemPasswordChar = true;
            // 
            // lblConPassLabel
            // 
            this.lblConPassLabel.AutoSize = true;
            this.lblConPassLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblConPassLabel.Location = new System.Drawing.Point(17, 100);
            this.lblConPassLabel.Name = "lblConPassLabel";
            this.lblConPassLabel.Size = new System.Drawing.Size(68, 19);
            this.lblConPassLabel.TabIndex = 4;
            this.lblConPassLabel.Text = "Xác nhận:";
            // 
            // txbConPass
            // 
            this.txbConPass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbConPass.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txbConPass.Location = new System.Drawing.Point(137, 97);
            this.txbConPass.Name = "txbConPass";
            this.txbConPass.Size = new System.Drawing.Size(215, 25);
            this.txbConPass.TabIndex = 5;
            this.txbConPass.UseSystemPasswordChar = true;
            // 
            // btnChangePass
            // 
            this.btnChangePass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnChangePass.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChangePass.FlatAppearance.BorderSize = 0;
            this.btnChangePass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangePass.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnChangePass.ForeColor = System.Drawing.Color.White;
            this.btnChangePass.Location = new System.Drawing.Point(240, 152);
            this.btnChangePass.Name = "btnChangePass";
            this.btnChangePass.Size = new System.Drawing.Size(111, 30);
            this.btnChangePass.TabIndex = 6;
            this.btnChangePass.Text = "Đổi mật khẩu";
            this.btnChangePass.UseVisualStyleBackColor = false;
            this.btnChangePass.Click += new System.EventHandler(this.btnChangePass_Click);
            // 
            // fProfile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.ClientSize = new System.Drawing.Size(429, 481);
            this.Controls.Add(this.grpPass);
            this.Controls.Add(this.grpInfo);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "fProfile";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thông tin tài khoản";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.grpInfo.ResumeLayout(false);
            this.grpInfo.PerformLayout();
            this.grpPass.ResumeLayout(false);
            this.grpPass.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
