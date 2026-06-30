namespace GUI
{
    partial class fManagement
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fManagement));
            this.bunifuDragControl1 = new Bunifu.Framework.UI.BunifuDragControl(this.components);
            this.panelRight = new System.Windows.Forms.Panel();
            this.bunifuSeparator1 = new Bunifu.Framework.UI.BunifuSeparator();
            this.titleCustomer = new MetroFramework.Controls.MetroTile();
            this.titleBill = new MetroFramework.Controls.MetroTile();
            this.titleParameter = new MetroFramework.Controls.MetroTile();
            this.titleReport = new MetroFramework.Controls.MetroTile();
            this.titleManageRoom = new MetroFramework.Controls.MetroTile();
            this.titleServiceType = new MetroFramework.Controls.MetroTile();
            this.titleService = new MetroFramework.Controls.MetroTile();
            this.titleRecieveRoom = new MetroFramework.Controls.MetroTile();
            this.label2 = new System.Windows.Forms.Label();
            this.btnClose = new Bunifu.Framework.UI.BunifuImageButton();
            this.titleBookRoom = new MetroFramework.Controls.MetroTile();
            this.panelLeft = new Bunifu.Framework.UI.BunifuGradientPanel();
            this.btnLogOut = new Bunifu.Framework.UI.BunifuFlatButton();
            this.btnNavigationPanel = new Bunifu.Framework.UI.BunifuFlatButton();
            this.btnAccountProfile = new Bunifu.Framework.UI.BunifuFlatButton();
            this.btnIntroduce = new Bunifu.Framework.UI.BunifuFlatButton();
            this.bunifuFlatButton1 = new Bunifu.Framework.UI.BunifuFlatButton();
            this.panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            this.panelLeft.SuspendLayout();
            this.SuspendLayout();
            // 
            // bunifuDragControl1
            // 
            this.bunifuDragControl1.Fixed = true;
            this.bunifuDragControl1.Horizontal = true;
            this.bunifuDragControl1.TargetControl = this.panelRight;
            this.bunifuDragControl1.Vertical = true;
            // 
            // panelRight
            // 
            this.panelRight.BackColor = System.Drawing.Color.White;
            this.panelRight.Controls.Add(this.bunifuSeparator1);
            this.panelRight.Controls.Add(this.titleCustomer);
            this.panelRight.Controls.Add(this.titleBill);
            this.panelRight.Controls.Add(this.titleParameter);
            this.panelRight.Controls.Add(this.titleReport);
            this.panelRight.Controls.Add(this.titleManageRoom);
            this.panelRight.Controls.Add(this.titleServiceType);
            this.panelRight.Controls.Add(this.titleService);
            this.panelRight.Controls.Add(this.titleRecieveRoom);
            this.panelRight.Controls.Add(this.label2);
            this.panelRight.Controls.Add(this.btnClose);
            this.panelRight.Controls.Add(this.titleBookRoom);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Location = new System.Drawing.Point(177, 0);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(939, 583);
            this.panelRight.TabIndex = 1;
            // 
            // bunifuSeparator1
            // 
            this.bunifuSeparator1.BackColor = System.Drawing.Color.Transparent;
            this.bunifuSeparator1.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.bunifuSeparator1.LineThickness = 1;
            this.bunifuSeparator1.Location = new System.Drawing.Point(29, 42);
            this.bunifuSeparator1.Name = "bunifuSeparator1";
            this.bunifuSeparator1.Size = new System.Drawing.Size(879, 10);
            this.bunifuSeparator1.TabIndex = 54;
            this.bunifuSeparator1.Transparency = 255;
            this.bunifuSeparator1.Vertical = false;
            // 
            // titleCustomer
            // 
            this.titleCustomer.ActiveControl = null;
            this.titleCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.titleCustomer.ForeColor = System.Drawing.Color.Black;
            this.titleCustomer.Location = new System.Drawing.Point(330, 73);
            this.titleCustomer.Name = "titleCustomer";
            this.titleCustomer.Size = new System.Drawing.Size(276, 135);
            this.titleCustomer.TabIndex = 47;
            this.titleCustomer.Text = "Quản Lí Khách Hàng";
            this.titleCustomer.TileImage = ((System.Drawing.Image)(resources.GetObject("titleCustomer.TileImage")));
            this.titleCustomer.TileImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.titleCustomer.UseCustomBackColor = true;
            this.titleCustomer.UseCustomForeColor = true;
            this.titleCustomer.UseSelectable = true;
            this.titleCustomer.UseStyleColors = true;
            this.titleCustomer.UseTileImage = true;
            this.titleCustomer.Click += new System.EventHandler(this.titleCustomer_Click);
            // 
            // titleBill
            // 
            this.titleBill.ActiveControl = null;
            this.titleBill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.titleBill.ForeColor = System.Drawing.Color.Black;
            this.titleBill.Location = new System.Drawing.Point(29, 377);
            this.titleBill.Name = "titleBill";
            this.titleBill.Size = new System.Drawing.Size(276, 135);
            this.titleBill.TabIndex = 44;
            this.titleBill.Text = "Quản Lí Hóa Đơn";
            this.titleBill.TileImage = ((System.Drawing.Image)(resources.GetObject("titleBill.TileImage")));
            this.titleBill.TileImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.titleBill.UseCustomBackColor = true;
            this.titleBill.UseCustomForeColor = true;
            this.titleBill.UseSelectable = true;
            this.titleBill.UseStyleColors = true;
            this.titleBill.UseTileImage = true;
            this.titleBill.Click += new System.EventHandler(this.titleBill_Click);
            // 
            // titleParameter
            // 
            this.titleParameter.ActiveControl = null;
            this.titleParameter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.titleParameter.ForeColor = System.Drawing.Color.Black;
            this.titleParameter.Location = new System.Drawing.Point(632, 377);
            this.titleParameter.Name = "titleParameter";
            this.titleParameter.Size = new System.Drawing.Size(276, 135);
            this.titleParameter.TabIndex = 41;
            this.titleParameter.Text = "Quy Định";
            this.titleParameter.TileImage = ((System.Drawing.Image)(resources.GetObject("titleParameter.TileImage")));
            this.titleParameter.TileImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.titleParameter.UseCustomBackColor = true;
            this.titleParameter.UseCustomForeColor = true;
            this.titleParameter.UseSelectable = true;
            this.titleParameter.UseStyleColors = true;
            this.titleParameter.UseTileImage = true;
            this.titleParameter.Click += new System.EventHandler(this.titleParameter_Click);
            // 
            // titleReport
            // 
            this.titleReport.ActiveControl = null;
            this.titleReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.titleReport.ForeColor = System.Drawing.Color.Black;
            this.titleReport.Location = new System.Drawing.Point(330, 377);
            this.titleReport.Name = "titleReport";
            this.titleReport.Size = new System.Drawing.Size(276, 135);
            this.titleReport.TabIndex = 36;
            this.titleReport.Text = "Thống kê doanh thu";
            this.titleReport.TileImage = ((System.Drawing.Image)(resources.GetObject("titleReport.TileImage")));
            this.titleReport.TileImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.titleReport.UseCustomBackColor = true;
            this.titleReport.UseCustomForeColor = true;
            this.titleReport.UseSelectable = true;
            this.titleReport.UseStyleColors = true;
            this.titleReport.UseTileImage = true;
            this.titleReport.Click += new System.EventHandler(this.titleReport_Click);
            // 
            // titleManageRoom
            // 
            this.titleManageRoom.ActiveControl = null;
            this.titleManageRoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.titleManageRoom.ForeColor = System.Drawing.Color.Black;
            this.titleManageRoom.Location = new System.Drawing.Point(330, 214);
            this.titleManageRoom.Name = "titleManageRoom";
            this.titleManageRoom.Size = new System.Drawing.Size(276, 135);
            this.titleManageRoom.TabIndex = 34;
            this.titleManageRoom.Text = "Quản Lí Phòng";
            this.titleManageRoom.TileImage = ((System.Drawing.Image)(resources.GetObject("titleManageRoom.TileImage")));
            this.titleManageRoom.TileImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.titleManageRoom.UseCustomBackColor = true;
            this.titleManageRoom.UseCustomForeColor = true;
            this.titleManageRoom.UseSelectable = true;
            this.titleManageRoom.UseStyleColors = true;
            this.titleManageRoom.UseTileImage = true;
            this.titleManageRoom.Click += new System.EventHandler(this.titleManageRoom_Click);
            // 
            // titleServiceType
            // 
            this.titleServiceType.ActiveControl = null;
            this.titleServiceType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.titleServiceType.ForeColor = System.Drawing.Color.Black;
            this.titleServiceType.Location = new System.Drawing.Point(773, 73);
            this.titleServiceType.Name = "titleServiceType";
            this.titleServiceType.Size = new System.Drawing.Size(135, 276);
            this.titleServiceType.TabIndex = 32;
            this.titleServiceType.Text = "Quản Lí Dịch Vụ";
            this.titleServiceType.TileImage = ((System.Drawing.Image)(resources.GetObject("titleServiceType.TileImage")));
            this.titleServiceType.TileImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.titleServiceType.UseCustomBackColor = true;
            this.titleServiceType.UseCustomForeColor = true;
            this.titleServiceType.UseSelectable = true;
            this.titleServiceType.UseStyleColors = true;
            this.titleServiceType.UseTileImage = true;
            this.titleServiceType.Click += new System.EventHandler(this.titleServiceType_Click);
            // 
            // titleService
            // 
            this.titleService.ActiveControl = null;
            this.titleService.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.titleService.ForeColor = System.Drawing.Color.Black;
            this.titleService.Location = new System.Drawing.Point(632, 73);
            this.titleService.Name = "titleService";
            this.titleService.Size = new System.Drawing.Size(135, 276);
            this.titleService.TabIndex = 27;
            this.titleService.Text = "Sử Dụng Dịch Vụ";
            this.titleService.TileImage = ((System.Drawing.Image)(resources.GetObject("titleService.TileImage")));
            this.titleService.TileImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.titleService.UseCustomBackColor = true;
            this.titleService.UseCustomForeColor = true;
            this.titleService.UseSelectable = true;
            this.titleService.UseStyleColors = true;
            this.titleService.UseTileImage = true;
            this.titleService.Click += new System.EventHandler(this.titleService_Click);
            // 
            // titleRecieveRoom
            // 
            this.titleRecieveRoom.ActiveControl = null;
            this.titleRecieveRoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.titleRecieveRoom.ForeColor = System.Drawing.Color.Black;
            this.titleRecieveRoom.Location = new System.Drawing.Point(170, 73);
            this.titleRecieveRoom.Name = "titleRecieveRoom";
            this.titleRecieveRoom.Size = new System.Drawing.Size(135, 276);
            this.titleRecieveRoom.TabIndex = 25;
            this.titleRecieveRoom.Text = "Nhận Phòng";
            this.titleRecieveRoom.TileImage = ((System.Drawing.Image)(resources.GetObject("titleRecieveRoom.TileImage")));
            this.titleRecieveRoom.TileImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.titleRecieveRoom.UseCustomBackColor = true;
            this.titleRecieveRoom.UseCustomForeColor = true;
            this.titleRecieveRoom.UseSelectable = true;
            this.titleRecieveRoom.UseStyleColors = true;
            this.titleRecieveRoom.UseTileImage = true;
            this.titleRecieveRoom.Click += new System.EventHandler(this.titleRecieveRoom_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.SeaGreen;
            this.label2.Location = new System.Drawing.Point(21, 7);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(237, 37);
            this.label2.TabIndex = 21;
            this.label2.Text = "Quản Lí Khách Sạn";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageActive = null;
            this.btnClose.Location = new System.Drawing.Point(916, 7);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(16, 16);
            this.btnClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btnClose.TabIndex = 20;
            this.btnClose.TabStop = false;
            this.btnClose.Zoom = 10;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // titleBookRoom
            // 
            this.titleBookRoom.ActiveControl = null;
            this.titleBookRoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.titleBookRoom.ForeColor = System.Drawing.Color.Black;
            this.titleBookRoom.Location = new System.Drawing.Point(29, 73);
            this.titleBookRoom.Name = "titleBookRoom";
            this.titleBookRoom.Size = new System.Drawing.Size(135, 276);
            this.titleBookRoom.TabIndex = 17;
            this.titleBookRoom.Text = "Đặt Phòng";
            this.titleBookRoom.TileImage = ((System.Drawing.Image)(resources.GetObject("titleBookRoom.TileImage")));
            this.titleBookRoom.TileImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.titleBookRoom.UseCustomBackColor = true;
            this.titleBookRoom.UseCustomForeColor = true;
            this.titleBookRoom.UseSelectable = true;
            this.titleBookRoom.UseStyleColors = true;
            this.titleBookRoom.UseTileImage = true;
            this.titleBookRoom.Click += new System.EventHandler(this.titleBookRoom_Click);
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panelLeft.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panelLeft.BackgroundImage")));
            this.panelLeft.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panelLeft.Controls.Add(this.btnLogOut);
            this.panelLeft.Controls.Add(this.btnNavigationPanel);
            this.panelLeft.Controls.Add(this.btnAccountProfile);
            this.panelLeft.Controls.Add(this.btnIntroduce);
            this.panelLeft.Controls.Add(this.bunifuFlatButton1);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.GradientBottomLeft = System.Drawing.Color.SeaGreen;
            this.panelLeft.GradientBottomRight = System.Drawing.Color.SeaGreen;
            this.panelLeft.GradientTopLeft = System.Drawing.Color.SeaGreen;
            this.panelLeft.GradientTopRight = System.Drawing.Color.SeaGreen;
            this.panelLeft.Location = new System.Drawing.Point(0, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Quality = 10;
            this.panelLeft.Size = new System.Drawing.Size(177, 583);
            this.panelLeft.TabIndex = 0;
            // 
            // btnLogOut
            // 
            this.btnLogOut.Activecolor = System.Drawing.Color.SeaGreen;
            this.btnLogOut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLogOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnLogOut.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLogOut.BorderRadius = 0;
            this.btnLogOut.ButtonText = "    Đăng Xuất";
            this.btnLogOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogOut.DisabledColor = System.Drawing.Color.Gray;
            this.btnLogOut.Iconcolor = System.Drawing.Color.Transparent;
            this.btnLogOut.Iconimage = ((System.Drawing.Image)(resources.GetObject("btnLogOut.Iconimage")));
            this.btnLogOut.Iconimage_right = null;
            this.btnLogOut.Iconimage_right_Selected = null;
            this.btnLogOut.Iconimage_Selected = null;
            this.btnLogOut.IconMarginLeft = 0;
            this.btnLogOut.IconMarginRight = 0;
            this.btnLogOut.IconRightVisible = true;
            this.btnLogOut.IconRightZoom = 0D;
            this.btnLogOut.IconVisible = true;
            this.btnLogOut.IconZoom = 50D;
            this.btnLogOut.IsTab = false;
            this.btnLogOut.Location = new System.Drawing.Point(0, 497);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnLogOut.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(129)))), ((int)(((byte)(77)))));
            this.btnLogOut.OnHoverTextColor = System.Drawing.Color.White;
            this.btnLogOut.selected = false;
            this.btnLogOut.Size = new System.Drawing.Size(177, 40);
            this.btnLogOut.TabIndex = 7;
            this.btnLogOut.Text = "    Đăng Xuất";
            this.btnLogOut.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogOut.Textcolor = System.Drawing.Color.White;
            this.btnLogOut.TextFont = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click);
            // 
            // btnNavigationPanel
            // 
            this.btnNavigationPanel.Activecolor = System.Drawing.Color.SeaGreen;
            this.btnNavigationPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnNavigationPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnNavigationPanel.BorderRadius = 0;
            this.btnNavigationPanel.ButtonText = "";
            this.btnNavigationPanel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavigationPanel.DisabledColor = System.Drawing.Color.Gray;
            this.btnNavigationPanel.Iconcolor = System.Drawing.Color.Transparent;
            this.btnNavigationPanel.Iconimage = ((System.Drawing.Image)(resources.GetObject("btnNavigationPanel.Iconimage")));
            this.btnNavigationPanel.Iconimage_right = null;
            this.btnNavigationPanel.Iconimage_right_Selected = null;
            this.btnNavigationPanel.Iconimage_Selected = null;
            this.btnNavigationPanel.IconMarginLeft = 0;
            this.btnNavigationPanel.IconMarginRight = 0;
            this.btnNavigationPanel.IconRightVisible = true;
            this.btnNavigationPanel.IconRightZoom = 0D;
            this.btnNavigationPanel.IconVisible = true;
            this.btnNavigationPanel.IconZoom = 50D;
            this.btnNavigationPanel.IsTab = false;
            this.btnNavigationPanel.Location = new System.Drawing.Point(0, 0);
            this.btnNavigationPanel.Name = "btnNavigationPanel";
            this.btnNavigationPanel.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnNavigationPanel.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(129)))), ((int)(((byte)(77)))));
            this.btnNavigationPanel.OnHoverTextColor = System.Drawing.Color.White;
            this.btnNavigationPanel.selected = false;
            this.btnNavigationPanel.Size = new System.Drawing.Size(177, 40);
            this.btnNavigationPanel.TabIndex = 6;
            this.btnNavigationPanel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavigationPanel.Textcolor = System.Drawing.Color.White;
            this.btnNavigationPanel.TextFont = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavigationPanel.Click += new System.EventHandler(this.btnNavigationPanel_Click);
            // 
            // btnAccountProfile
            // 
            this.btnAccountProfile.Activecolor = System.Drawing.Color.SeaGreen;
            this.btnAccountProfile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAccountProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnAccountProfile.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAccountProfile.BorderRadius = 0;
            this.btnAccountProfile.ButtonText = "    Thông Tin Cá Nhân";
            this.btnAccountProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccountProfile.DisabledColor = System.Drawing.Color.Gray;
            this.btnAccountProfile.Iconcolor = System.Drawing.Color.Transparent;
            this.btnAccountProfile.Iconimage = ((System.Drawing.Image)(resources.GetObject("btnAccountProfile.Iconimage")));
            this.btnAccountProfile.Iconimage_right = null;
            this.btnAccountProfile.Iconimage_right_Selected = null;
            this.btnAccountProfile.Iconimage_Selected = null;
            this.btnAccountProfile.IconMarginLeft = 0;
            this.btnAccountProfile.IconMarginRight = 0;
            this.btnAccountProfile.IconRightVisible = true;
            this.btnAccountProfile.IconRightZoom = 0D;
            this.btnAccountProfile.IconVisible = true;
            this.btnAccountProfile.IconZoom = 50D;
            this.btnAccountProfile.IsTab = false;
            this.btnAccountProfile.Location = new System.Drawing.Point(3, 451);
            this.btnAccountProfile.Name = "btnAccountProfile";
            this.btnAccountProfile.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnAccountProfile.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(129)))), ((int)(((byte)(77)))));
            this.btnAccountProfile.OnHoverTextColor = System.Drawing.Color.White;
            this.btnAccountProfile.selected = false;
            this.btnAccountProfile.Size = new System.Drawing.Size(177, 40);
            this.btnAccountProfile.TabIndex = 5;
            this.btnAccountProfile.Text = "    Thông Tin Cá Nhân";
            this.btnAccountProfile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAccountProfile.Textcolor = System.Drawing.Color.White;
            this.btnAccountProfile.TextFont = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAccountProfile.Click += new System.EventHandler(this.btnAccountProfile_Click);
            // 
            // btnIntroduce
            // 
            this.btnIntroduce.Activecolor = System.Drawing.Color.SeaGreen;
            this.btnIntroduce.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnIntroduce.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnIntroduce.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnIntroduce.BorderRadius = 0;
            this.btnIntroduce.ButtonText = "    Giới Thiệu";
            this.btnIntroduce.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIntroduce.DisabledColor = System.Drawing.Color.Gray;
            this.btnIntroduce.Iconcolor = System.Drawing.Color.Transparent;
            this.btnIntroduce.Iconimage = ((System.Drawing.Image)(resources.GetObject("btnIntroduce.Iconimage")));
            this.btnIntroduce.Iconimage_right = null;
            this.btnIntroduce.Iconimage_right_Selected = null;
            this.btnIntroduce.Iconimage_Selected = null;
            this.btnIntroduce.IconMarginLeft = 0;
            this.btnIntroduce.IconMarginRight = 0;
            this.btnIntroduce.IconRightVisible = true;
            this.btnIntroduce.IconRightZoom = 0D;
            this.btnIntroduce.IconVisible = true;
            this.btnIntroduce.IconZoom = 50D;
            this.btnIntroduce.IsTab = false;
            this.btnIntroduce.Location = new System.Drawing.Point(0, 543);
            this.btnIntroduce.Name = "btnIntroduce";
            this.btnIntroduce.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnIntroduce.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(129)))), ((int)(((byte)(77)))));
            this.btnIntroduce.OnHoverTextColor = System.Drawing.Color.White;
            this.btnIntroduce.selected = false;
            this.btnIntroduce.Size = new System.Drawing.Size(177, 40);
            this.btnIntroduce.TabIndex = 2;
            this.btnIntroduce.Text = "    Giới Thiệu";
            this.btnIntroduce.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIntroduce.Textcolor = System.Drawing.Color.White;
            this.btnIntroduce.TextFont = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnIntroduce.Click += new System.EventHandler(this.btnIntroduce_Click);
            // 
            // bunifuFlatButton1
            // 
            this.bunifuFlatButton1.Activecolor = System.Drawing.Color.Maroon;
            this.bunifuFlatButton1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.bunifuFlatButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bunifuFlatButton1.BorderRadius = 0;
            this.bunifuFlatButton1.ButtonText = "Giới Thiệu";
            this.bunifuFlatButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bunifuFlatButton1.DisabledColor = System.Drawing.Color.Gray;
            this.bunifuFlatButton1.Iconcolor = System.Drawing.Color.Transparent;
            this.bunifuFlatButton1.Iconimage = ((System.Drawing.Image)(resources.GetObject("bunifuFlatButton1.Iconimage")));
            this.bunifuFlatButton1.Iconimage_right = null;
            this.bunifuFlatButton1.Iconimage_right_Selected = null;
            this.bunifuFlatButton1.Iconimage_Selected = null;
            this.bunifuFlatButton1.IconMarginLeft = 0;
            this.bunifuFlatButton1.IconMarginRight = 0;
            this.bunifuFlatButton1.IconRightVisible = true;
            this.bunifuFlatButton1.IconRightZoom = 0D;
            this.bunifuFlatButton1.IconVisible = true;
            this.bunifuFlatButton1.IconZoom = 90D;
            this.bunifuFlatButton1.IsTab = false;
            this.bunifuFlatButton1.Location = new System.Drawing.Point(0, 670);
            this.bunifuFlatButton1.Name = "bunifuFlatButton1";
            this.bunifuFlatButton1.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.bunifuFlatButton1.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(129)))), ((int)(((byte)(77)))));
            this.bunifuFlatButton1.OnHoverTextColor = System.Drawing.Color.White;
            this.bunifuFlatButton1.selected = false;
            this.bunifuFlatButton1.Size = new System.Drawing.Size(206, 46);
            this.bunifuFlatButton1.TabIndex = 1;
            this.bunifuFlatButton1.Text = "Giới Thiệu";
            this.bunifuFlatButton1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bunifuFlatButton1.Textcolor = System.Drawing.Color.White;
            this.bunifuFlatButton1.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            // 
            // fManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1116, 583);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "fManagement";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lí khách sạn";
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            this.panelLeft.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Bunifu.Framework.UI.BunifuDragControl bunifuDragControl1;
        private Bunifu.Framework.UI.BunifuGradientPanel panelLeft;
        private System.Windows.Forms.Panel panelRight;
        private MetroFramework.Controls.MetroTile titleBookRoom;
        private Bunifu.Framework.UI.BunifuImageButton btnClose;
        private System.Windows.Forms.Label label2;
        private MetroFramework.Controls.MetroTile titleManageRoom;
        private MetroFramework.Controls.MetroTile titleServiceType;
        private MetroFramework.Controls.MetroTile titleService;
        private MetroFramework.Controls.MetroTile titleRecieveRoom;
        private MetroFramework.Controls.MetroTile titleReport;
        private MetroFramework.Controls.MetroTile titleBill;
        private MetroFramework.Controls.MetroTile titleParameter;
        private MetroFramework.Controls.MetroTile titleCustomer;
        private Bunifu.Framework.UI.BunifuFlatButton bunifuFlatButton1;
        private Bunifu.Framework.UI.BunifuFlatButton btnAccountProfile;
        private Bunifu.Framework.UI.BunifuFlatButton btnIntroduce;
        private Bunifu.Framework.UI.BunifuFlatButton btnNavigationPanel;
        private Bunifu.Framework.UI.BunifuSeparator bunifuSeparator1;
        private Bunifu.Framework.UI.BunifuFlatButton btnLogOut;
    }
}