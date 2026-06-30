namespace GUI
{
    partial class fParameter
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.lblSurcharge = new System.Windows.Forms.Label();
            this.txbSurcharge = new System.Windows.Forms.TextBox();
            this.lblMaxCustomer = new System.Windows.Forms.Label();
            this.txbMaxCustomer = new System.Windows.Forms.TextBox();
            this.lblForeigner = new System.Windows.Forms.Label();
            this.txbForeigner = new System.Windows.Forms.TextBox();
            this.lblVAT = new System.Windows.Forms.Label();
            this.txbVAT = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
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
            this.panelTop.Size = new System.Drawing.Size(480, 52);
            this.panelTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(17, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(211, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "QUY ĐỊNH HỆ THỐNG";
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // grpInput
            // 
            this.grpInput.Controls.Add(this.lblSurcharge);
            this.grpInput.Controls.Add(this.txbSurcharge);
            this.grpInput.Controls.Add(this.lblMaxCustomer);
            this.grpInput.Controls.Add(this.txbMaxCustomer);
            this.grpInput.Controls.Add(this.lblForeigner);
            this.grpInput.Controls.Add(this.txbForeigner);
            this.grpInput.Controls.Add(this.lblVAT);
            this.grpInput.Controls.Add(this.txbVAT);
            this.grpInput.Controls.Add(this.btnSave);
            this.grpInput.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpInput.Location = new System.Drawing.Point(26, 78);
            this.grpInput.Name = "grpInput";
            this.grpInput.Size = new System.Drawing.Size(429, 243);
            this.grpInput.TabIndex = 1;
            this.grpInput.TabStop = false;
            this.grpInput.Text = " Tham số ";
            // 
            // lblSurcharge
            // 
            this.lblSurcharge.AutoSize = true;
            this.lblSurcharge.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSurcharge.Location = new System.Drawing.Point(17, 33);
            this.lblSurcharge.Name = "lblSurcharge";
            this.lblSurcharge.Size = new System.Drawing.Size(196, 19);
            this.lblSurcharge.TabIndex = 0;
            this.lblSurcharge.Text = "Tỷ lệ phụ thu (vd 0.25 = 25%):";
            // 
            // txbSurcharge
            // 
            this.txbSurcharge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbSurcharge.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txbSurcharge.Location = new System.Drawing.Point(240, 30);
            this.txbSurcharge.Name = "txbSurcharge";
            this.txbSurcharge.Size = new System.Drawing.Size(155, 25);
            this.txbSurcharge.TabIndex = 1;
            // 
            // lblMaxCustomer
            // 
            this.lblMaxCustomer.AutoSize = true;
            this.lblMaxCustomer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMaxCustomer.Location = new System.Drawing.Point(17, 76);
            this.lblMaxCustomer.Name = "lblMaxCustomer";
            this.lblMaxCustomer.Size = new System.Drawing.Size(159, 19);
            this.lblMaxCustomer.TabIndex = 2;
            this.lblMaxCustomer.Text = "Số khách tối đa / phòng:";
            // 
            // txbMaxCustomer
            // 
            this.txbMaxCustomer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbMaxCustomer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txbMaxCustomer.Location = new System.Drawing.Point(240, 74);
            this.txbMaxCustomer.Name = "txbMaxCustomer";
            this.txbMaxCustomer.Size = new System.Drawing.Size(155, 25);
            this.txbMaxCustomer.TabIndex = 3;
            // 
            // lblForeigner
            // 
            this.lblForeigner.AutoSize = true;
            this.lblForeigner.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblForeigner.Location = new System.Drawing.Point(17, 120);
            this.lblForeigner.Name = "lblForeigner";
            this.lblForeigner.Size = new System.Drawing.Size(159, 19);
            this.lblForeigner.TabIndex = 4;
            this.lblForeigner.Text = "Hệ số khách nước ngoài:";
            // 
            // txbForeigner
            // 
            this.txbForeigner.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbForeigner.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txbForeigner.Location = new System.Drawing.Point(240, 117);
            this.txbForeigner.Name = "txbForeigner";
            this.txbForeigner.Size = new System.Drawing.Size(155, 25);
            this.txbForeigner.TabIndex = 5;
            // 
            // lblVAT
            // 
            this.lblVAT.AutoSize = true;
            this.lblVAT.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblVAT.Location = new System.Drawing.Point(17, 163);
            this.lblVAT.Name = "lblVAT";
            this.lblVAT.Size = new System.Drawing.Size(130, 19);
            this.lblVAT.TabIndex = 6;
            this.lblVAT.Text = "VAT (vd 0.1 = 10%):";
            // 
            // txbVAT
            // 
            this.txbVAT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbVAT.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txbVAT.Location = new System.Drawing.Point(240, 160);
            this.txbVAT.Name = "txbVAT";
            this.txbVAT.Size = new System.Drawing.Size(155, 25);
            this.txbVAT.TabIndex = 7;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(240, 199);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(154, 33);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Lưu thay đổi";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // fParameter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.ClientSize = new System.Drawing.Size(480, 347);
            this.Controls.Add(this.grpInput);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "fParameter";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quy định hệ thống";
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
        private System.Windows.Forms.Label lblSurcharge;
        private System.Windows.Forms.TextBox txbSurcharge;
        private System.Windows.Forms.Label lblMaxCustomer;
        private System.Windows.Forms.TextBox txbMaxCustomer;
        private System.Windows.Forms.Label lblForeigner;
        private System.Windows.Forms.TextBox txbForeigner;
        private System.Windows.Forms.Label lblVAT;
        private System.Windows.Forms.TextBox txbVAT;
        private System.Windows.Forms.Button btnSave;
    }
}
