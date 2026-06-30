namespace GUI
{
    partial class fReceiveRoom
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.txbRoom = new System.Windows.Forms.TextBox();
            this.txbCustomerType = new System.Windows.Forms.TextBox();
            this.lblRoom = new System.Windows.Forms.Label();
            this.lblIdCard = new System.Windows.Forms.Label();
            this.txbIdCard = new System.Windows.Forms.TextBox();
            this.btnFindCustomer = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.txbName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txbPhone = new System.Windows.Forms.TextBox();
            this.lblType = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txbAddress = new System.Windows.Forms.TextBox();
            this.btnReceive = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            this.grpInput.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(841, 52);
            this.panelTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(17, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(145, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "NHẬN PHÒNG";
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // grpInput
            // 
            this.grpInput.Controls.Add(this.txbRoom);
            this.grpInput.Controls.Add(this.txbCustomerType);
            this.grpInput.Controls.Add(this.lblRoom);
            this.grpInput.Controls.Add(this.lblIdCard);
            this.grpInput.Controls.Add(this.txbIdCard);
            this.grpInput.Controls.Add(this.btnFindCustomer);
            this.grpInput.Controls.Add(this.lblName);
            this.grpInput.Controls.Add(this.txbName);
            this.grpInput.Controls.Add(this.lblPhone);
            this.grpInput.Controls.Add(this.txbPhone);
            this.grpInput.Controls.Add(this.lblType);
            this.grpInput.Controls.Add(this.lblAddress);
            this.grpInput.Controls.Add(this.txbAddress);
            this.grpInput.Controls.Add(this.btnReceive);
            this.grpInput.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpInput.Location = new System.Drawing.Point(121, 122);
            this.grpInput.Name = "grpInput";
            this.grpInput.Size = new System.Drawing.Size(600, 243);
            this.grpInput.TabIndex = 1;
            this.grpInput.TabStop = false;
            this.grpInput.Text = " Thông tin nhận phòng ";
            // 
            // txbRoom
            // 
            this.txbRoom.Location = new System.Drawing.Point(103, 170);
            this.txbRoom.Name = "txbRoom";
            this.txbRoom.Size = new System.Drawing.Size(62, 25);
            this.txbRoom.TabIndex = 15;
            // 
            // txbCustomerType
            // 
            this.txbCustomerType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txbCustomerType.Location = new System.Drawing.Point(392, 99);
            this.txbCustomerType.Name = "txbCustomerType";
            this.txbCustomerType.Size = new System.Drawing.Size(174, 25);
            this.txbCustomerType.TabIndex = 14;
            // 
            // lblRoom
            // 
            this.lblRoom.AutoSize = true;
            this.lblRoom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRoom.Location = new System.Drawing.Point(17, 173);
            this.lblRoom.Name = "lblRoom";
            this.lblRoom.Size = new System.Drawing.Size(52, 19);
            this.lblRoom.TabIndex = 0;
            this.lblRoom.Text = "Phòng:";
            // 
            // lblIdCard
            // 
            this.lblIdCard.AutoSize = true;
            this.lblIdCard.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblIdCard.Location = new System.Drawing.Point(17, 37);
            this.lblIdCard.Name = "lblIdCard";
            this.lblIdCard.Size = new System.Drawing.Size(49, 19);
            this.lblIdCard.TabIndex = 2;
            this.lblIdCard.Text = "CCCD:";
            // 
            // txbIdCard
            // 
            this.txbIdCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbIdCard.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txbIdCard.Location = new System.Drawing.Point(103, 34);
            this.txbIdCard.Name = "txbIdCard";
            this.txbIdCard.Size = new System.Drawing.Size(240, 25);
            this.txbIdCard.TabIndex = 3;
            // 
            // btnFindCustomer
            // 
            this.btnFindCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnFindCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFindCustomer.FlatAppearance.BorderSize = 0;
            this.btnFindCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindCustomer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnFindCustomer.ForeColor = System.Drawing.Color.White;
            this.btnFindCustomer.Location = new System.Drawing.Point(351, 32);
            this.btnFindCustomer.Name = "btnFindCustomer";
            this.btnFindCustomer.Size = new System.Drawing.Size(111, 24);
            this.btnFindCustomer.TabIndex = 4;
            this.btnFindCustomer.Text = "Tìm khách";
            this.btnFindCustomer.UseVisualStyleBackColor = false;
            this.btnFindCustomer.Click += new System.EventHandler(this.btnFindCustomer_Click);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblName.Location = new System.Drawing.Point(17, 67);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(54, 19);
            this.lblName.TabIndex = 5;
            this.lblName.Text = "Họ tên:";
            // 
            // txbName
            // 
            this.txbName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txbName.Location = new System.Drawing.Point(103, 65);
            this.txbName.Name = "txbName";
            this.txbName.Size = new System.Drawing.Size(463, 25);
            this.txbName.TabIndex = 6;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPhone.Location = new System.Drawing.Point(17, 102);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(36, 19);
            this.lblPhone.TabIndex = 7;
            this.lblPhone.Text = "SĐT:";
            // 
            // txbPhone
            // 
            this.txbPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txbPhone.Location = new System.Drawing.Point(103, 99);
            this.txbPhone.Name = "txbPhone";
            this.txbPhone.Size = new System.Drawing.Size(172, 25);
            this.txbPhone.TabIndex = 8;
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblType.Location = new System.Drawing.Point(309, 102);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(77, 19);
            this.lblType.TabIndex = 9;
            this.lblType.Text = "Loại khách:";
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAddress.Location = new System.Drawing.Point(17, 137);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(53, 19);
            this.lblAddress.TabIndex = 11;
            this.lblAddress.Text = "Địa chỉ:";
            // 
            // txbAddress
            // 
            this.txbAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbAddress.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txbAddress.Location = new System.Drawing.Point(103, 134);
            this.txbAddress.Name = "txbAddress";
            this.txbAddress.Size = new System.Drawing.Size(463, 25);
            this.txbAddress.TabIndex = 12;
            // 
            // btnReceive
            // 
            this.btnReceive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnReceive.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReceive.FlatAppearance.BorderSize = 0;
            this.btnReceive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReceive.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnReceive.ForeColor = System.Drawing.Color.White;
            this.btnReceive.Location = new System.Drawing.Point(206, 204);
            this.btnReceive.Name = "btnReceive";
            this.btnReceive.Size = new System.Drawing.Size(189, 33);
            this.btnReceive.TabIndex = 13;
            this.btnReceive.Text = "NHẬN PHÒNG";
            this.btnReceive.UseVisualStyleBackColor = false;
            this.btnReceive.Click += new System.EventHandler(this.btnReceive_Click);
            // 
            // fReceiveRoom
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.ClientSize = new System.Drawing.Size(841, 490);
            this.Controls.Add(this.grpInput);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "fReceiveRoom";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nhận phòng";
            this.Load += new System.EventHandler(this.fReceiveRoom_Load_1);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.Label lblIdCard;
        private System.Windows.Forms.TextBox txbIdCard;
        private System.Windows.Forms.Button btnFindCustomer;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txbName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txbPhone;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txbAddress;
        private System.Windows.Forms.Button btnReceive;
        private System.Windows.Forms.TextBox txbCustomerType;
        private System.Windows.Forms.TextBox txbRoom;
    }
}
