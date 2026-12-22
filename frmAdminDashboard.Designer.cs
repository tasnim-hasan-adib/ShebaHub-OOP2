namespace ShebaHub.UI
{
    public partial class frmAdminDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel sidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblRoleBadge;
        private System.Windows.Forms.Button btnNav0;
        private System.Windows.Forms.Button btnNav1;
        private System.Windows.Forms.Button btnNav2;
        private System.Windows.Forms.Button btnNav3;
        private System.Windows.Forms.Button btnNav4;
        private System.Windows.Forms.Button btnNav5;
        private System.Windows.Forms.Button btnNav6;
        private System.Windows.Forms.Button btnLogoutDesign;
        private System.Windows.Forms.Panel contentHost;
        private System.Windows.Forms.Label lblDesignTitle;
        private System.Windows.Forms.Label lblDesignSub;
        private System.Windows.Forms.Panel kpiCard0;
        private System.Windows.Forms.Label lblKpiTitle0;
        private System.Windows.Forms.Label lblKpiVal0;
        private System.Windows.Forms.Panel kpiCard1;
        private System.Windows.Forms.Label lblKpiTitle1;
        private System.Windows.Forms.Label lblKpiVal1;
        private System.Windows.Forms.Panel kpiCard2;
        private System.Windows.Forms.Label lblKpiTitle2;
        private System.Windows.Forms.Label lblKpiVal2;
        private System.Windows.Forms.Panel kpiCard3;
        private System.Windows.Forms.Label lblKpiTitle3;
        private System.Windows.Forms.Label lblKpiVal3;
        private System.Windows.Forms.Label lblPreviewGridTitle;
        private System.Windows.Forms.DataGridView dgvDesignPreview;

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
            this.sidebar = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblRoleBadge = new System.Windows.Forms.Label();
            this.btnNav0 = new System.Windows.Forms.Button();
            this.btnNav1 = new System.Windows.Forms.Button();
            this.btnNav2 = new System.Windows.Forms.Button();
            this.btnNav3 = new System.Windows.Forms.Button();
            this.btnNav4 = new System.Windows.Forms.Button();
            this.btnNav5 = new System.Windows.Forms.Button();
            this.btnNav6 = new System.Windows.Forms.Button();
            this.btnLogoutDesign = new System.Windows.Forms.Button();
            this.contentHost = new System.Windows.Forms.Panel();
            this.lblDesignTitle = new System.Windows.Forms.Label();
            this.lblDesignSub = new System.Windows.Forms.Label();
            this.kpiCard0 = new System.Windows.Forms.Panel();
            this.lblKpiTitle0 = new System.Windows.Forms.Label();
            this.lblKpiVal0 = new System.Windows.Forms.Label();
            this.kpiCard1 = new System.Windows.Forms.Panel();
            this.lblKpiTitle1 = new System.Windows.Forms.Label();
            this.lblKpiVal1 = new System.Windows.Forms.Label();
            this.kpiCard2 = new System.Windows.Forms.Panel();
            this.lblKpiTitle2 = new System.Windows.Forms.Label();
            this.lblKpiVal2 = new System.Windows.Forms.Label();
            this.kpiCard3 = new System.Windows.Forms.Panel();
            this.lblKpiTitle3 = new System.Windows.Forms.Label();
            this.lblKpiVal3 = new System.Windows.Forms.Label();
            this.lblPreviewGridTitle = new System.Windows.Forms.Label();
            this.dgvDesignPreview = new System.Windows.Forms.DataGridView();
            this.sidebar.SuspendLayout();
            this.contentHost.SuspendLayout();
            this.kpiCard0.SuspendLayout();
            this.kpiCard1.SuspendLayout();
            this.kpiCard2.SuspendLayout();
            this.kpiCard3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDesignPreview)).BeginInit();
            this.SuspendLayout();
           
            this.sidebar.AutoScroll = true;
            this.sidebar.AutoScrollMinSize = new System.Drawing.Size(200, 680);
            this.sidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(30)))), ((int)(((byte)(48)))));
            this.sidebar.Controls.Add(this.lblBrand);
            this.sidebar.Controls.Add(this.lblRoleBadge);
            this.sidebar.Controls.Add(this.btnNav0);
            this.sidebar.Controls.Add(this.btnNav1);
            this.sidebar.Controls.Add(this.btnNav2);
            this.sidebar.Controls.Add(this.btnNav3);
            this.sidebar.Controls.Add(this.btnNav4);
            this.sidebar.Controls.Add(this.btnNav5);
            this.sidebar.Controls.Add(this.btnNav6);
            this.sidebar.Controls.Add(this.btnLogoutDesign);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Location = new System.Drawing.Point(0, 0);
            this.sidebar.Margin = new System.Windows.Forms.Padding(4);
            this.sidebar.Name = "sidebar";
            this.sidebar.Padding = new System.Windows.Forms.Padding(19, 17, 19, 17);
            this.sidebar.Size = new System.Drawing.Size(307, 863);
            this.sidebar.TabIndex = 0;
            
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(21, 22);
            this.lblBrand.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(184, 46);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "ShebaHub";
          
            this.lblRoleBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.lblRoleBadge.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblRoleBadge.ForeColor = System.Drawing.Color.White;
            this.lblRoleBadge.Location = new System.Drawing.Point(24, 71);
            this.lblRoleBadge.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRoleBadge.Name = "lblRoleBadge";
            this.lblRoleBadge.Size = new System.Drawing.Size(229, 30);
            this.lblRoleBadge.TabIndex = 1;
            this.lblRoleBadge.Text = "ADMIN (PROVIDER)";
            this.lblRoleBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblRoleBadge.Click += new System.EventHandler(this.lblRoleBadge_Click);
            
            this.btnNav0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnNav0.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNav0.FlatAppearance.BorderSize = 0;
            this.btnNav0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNav0.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNav0.ForeColor = System.Drawing.Color.White;
            this.btnNav0.Location = new System.Drawing.Point(16, 126);
            this.btnNav0.Margin = new System.Windows.Forms.Padding(4);
            this.btnNav0.Name = "btnNav0";
            this.btnNav0.Size = new System.Drawing.Size(275, 47);
            this.btnNav0.TabIndex = 2;
            this.btnNav0.Text = "  Dashboard";
            this.btnNav0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNav0.UseVisualStyleBackColor = false;
            
            this.btnNav1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(30)))), ((int)(((byte)(48)))));
            this.btnNav1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNav1.FlatAppearance.BorderSize = 0;
            this.btnNav1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNav1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNav1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnNav1.Location = new System.Drawing.Point(16, 180);
            this.btnNav1.Margin = new System.Windows.Forms.Padding(4);
            this.btnNav1.Name = "btnNav1";
            this.btnNav1.Size = new System.Drawing.Size(275, 47);
            this.btnNav1.TabIndex = 3;
            this.btnNav1.Text = "  Service CRUD";
            this.btnNav1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNav1.UseVisualStyleBackColor = false;
            this.btnNav1.Click += new System.EventHandler(this.btnNav1_Click);
           
            this.btnNav2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(30)))), ((int)(((byte)(48)))));
            this.btnNav2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNav2.FlatAppearance.BorderSize = 0;
            this.btnNav2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNav2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNav2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnNav2.Location = new System.Drawing.Point(16, 234);
            this.btnNav2.Margin = new System.Windows.Forms.Padding(4);
            this.btnNav2.Name = "btnNav2";
            this.btnNav2.Size = new System.Drawing.Size(275, 47);
            this.btnNav2.TabIndex = 4;
            this.btnNav2.Text = "  Open Jobs & Bids";
            this.btnNav2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNav2.UseVisualStyleBackColor = false;
            this.btnNav2.Click += new System.EventHandler(this.btnNav2_Click);
           
            this.btnNav3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(30)))), ((int)(((byte)(48)))));
            this.btnNav3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNav3.FlatAppearance.BorderSize = 0;
            this.btnNav3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNav3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNav3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnNav3.Location = new System.Drawing.Point(16, 288);
            this.btnNav3.Margin = new System.Windows.Forms.Padding(4);
            this.btnNav3.Name = "btnNav3";
            this.btnNav3.Size = new System.Drawing.Size(275, 47);
            this.btnNav3.TabIndex = 5;
            this.btnNav3.Text = "  Slot Capacity";
            this.btnNav3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNav3.UseVisualStyleBackColor = false;
            
            this.btnNav4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(30)))), ((int)(((byte)(48)))));
            this.btnNav4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNav4.FlatAppearance.BorderSize = 0;
            this.btnNav4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNav4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNav4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnNav4.Location = new System.Drawing.Point(16, 342);
            this.btnNav4.Margin = new System.Windows.Forms.Padding(4);
            this.btnNav4.Name = "btnNav4";
            this.btnNav4.Size = new System.Drawing.Size(275, 47);
            this.btnNav4.TabIndex = 6;
            this.btnNav4.Text = "  Earnings & Offers";
            this.btnNav4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNav4.UseVisualStyleBackColor = false;
            
            this.btnNav5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(30)))), ((int)(((byte)(48)))));
            this.btnNav5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNav5.FlatAppearance.BorderSize = 0;
            this.btnNav5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNav5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNav5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnNav5.Location = new System.Drawing.Point(16, 396);
            this.btnNav5.Margin = new System.Windows.Forms.Padding(4);
            this.btnNav5.Name = "btnNav5";
            this.btnNav5.Size = new System.Drawing.Size(275, 47);
            this.btnNav5.TabIndex = 7;
            this.btnNav5.Text = "  Customer Reviews";
            this.btnNav5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNav5.UseVisualStyleBackColor = false;
            
            this.btnNav6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(30)))), ((int)(((byte)(48)))));
            this.btnNav6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNav6.FlatAppearance.BorderSize = 0;
            this.btnNav6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNav6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNav6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnNav6.Location = new System.Drawing.Point(16, 450);
            this.btnNav6.Margin = new System.Windows.Forms.Padding(4);
            this.btnNav6.Name = "btnNav6";
            this.btnNav6.Size = new System.Drawing.Size(275, 47);
            this.btnNav6.TabIndex = 8;
            this.btnNav6.Text = "  My Profile";
            this.btnNav6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNav6.UseVisualStyleBackColor = false;
            this.btnNav6.Click += new System.EventHandler(this.btnNav6_Click);
           
            this.btnLogoutDesign.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLogoutDesign.BackColor = System.Drawing.Color.White;
            this.btnLogoutDesign.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogoutDesign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogoutDesign.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLogoutDesign.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnLogoutDesign.Location = new System.Drawing.Point(19, 790);
            this.btnLogoutDesign.Margin = new System.Windows.Forms.Padding(4);
            this.btnLogoutDesign.Name = "btnLogoutDesign";
            this.btnLogoutDesign.Size = new System.Drawing.Size(269, 47);
            this.btnLogoutDesign.TabIndex = 99;
            this.btnLogoutDesign.Text = "Logout (Reset)";
            this.btnLogoutDesign.UseVisualStyleBackColor = false;
            
            this.contentHost.AutoScroll = true;
            this.contentHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.contentHost.Controls.Add(this.lblDesignTitle);
            this.contentHost.Controls.Add(this.lblDesignSub);
            this.contentHost.Controls.Add(this.kpiCard0);
            this.contentHost.Controls.Add(this.kpiCard1);
            this.contentHost.Controls.Add(this.kpiCard2);
            this.contentHost.Controls.Add(this.kpiCard3);
            this.contentHost.Controls.Add(this.lblPreviewGridTitle);
            this.contentHost.Controls.Add(this.dgvDesignPreview);
            this.contentHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentHost.Location = new System.Drawing.Point(307, 0);
            this.contentHost.Margin = new System.Windows.Forms.Padding(4);
            this.contentHost.Name = "contentHost";
            this.contentHost.Padding = new System.Windows.Forms.Padding(27, 25, 27, 25);
            this.contentHost.Size = new System.Drawing.Size(1272, 863);
            this.contentHost.TabIndex = 1;
            
            this.lblDesignTitle.AutoSize = true;
            this.lblDesignTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblDesignTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblDesignTitle.Location = new System.Drawing.Point(27, 22);
            this.lblDesignTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDesignTitle.Name = "lblDesignTitle";
            this.lblDesignTitle.Size = new System.Drawing.Size(375, 37);
            this.lblDesignTitle.TabIndex = 0;
            this.lblDesignTitle.Text = "Service Provider Dashboard";
            
            this.lblDesignSub.AutoSize = true;
            this.lblDesignSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDesignSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDesignSub.Location = new System.Drawing.Point(29, 62);
            this.lblDesignSub.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDesignSub.Name = "lblDesignSub";
            this.lblDesignSub.Size = new System.Drawing.Size(645, 21);
            this.lblDesignSub.TabIndex = 1;
            this.lblDesignSub.Text = "Data Isolated by ProviderId — Manage services, bid on open jobs, daily slots, off" +
    "ers & payouts";
          
            this.kpiCard0.BackColor = System.Drawing.Color.White;
            this.kpiCard0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.kpiCard0.Controls.Add(this.lblKpiTitle0);
            this.kpiCard0.Controls.Add(this.lblKpiVal0);
            this.kpiCard0.Location = new System.Drawing.Point(27, 106);
            this.kpiCard0.Margin = new System.Windows.Forms.Padding(4);
            this.kpiCard0.Name = "kpiCard0";
            this.kpiCard0.Size = new System.Drawing.Size(285, 118);
            this.kpiCard0.TabIndex = 2;
            
            this.lblKpiTitle0.AutoSize = true;
            this.lblKpiTitle0.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiTitle0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblKpiTitle0.Location = new System.Drawing.Point(19, 17);
            this.lblKpiTitle0.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKpiTitle0.Name = "lblKpiTitle0";
            this.lblKpiTitle0.Size = new System.Drawing.Size(131, 20);
            this.lblKpiTitle0.TabIndex = 0;
            this.lblKpiTitle0.Text = "ACTIVE SERVICES";
          
            this.lblKpiVal0.AutoSize = true;
            this.lblKpiVal0.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblKpiVal0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblKpiVal0.Location = new System.Drawing.Point(16, 52);
            this.lblKpiVal0.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKpiVal0.Name = "lblKpiVal0";
            this.lblKpiVal0.Size = new System.Drawing.Size(38, 45);
            this.lblKpiVal0.TabIndex = 1;
            this.lblKpiVal0.Text = "0";
           
            this.kpiCard1.BackColor = System.Drawing.Color.White;
            this.kpiCard1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.kpiCard1.Controls.Add(this.lblKpiTitle1);
            this.kpiCard1.Controls.Add(this.lblKpiVal1);
            this.kpiCard1.Location = new System.Drawing.Point(331, 106);
            this.kpiCard1.Margin = new System.Windows.Forms.Padding(4);
            this.kpiCard1.Name = "kpiCard1";
            this.kpiCard1.Size = new System.Drawing.Size(285, 118);
            this.kpiCard1.TabIndex = 3;
            
            this.lblKpiTitle1.AutoSize = true;
            this.lblKpiTitle1.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiTitle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblKpiTitle1.Location = new System.Drawing.Point(19, 17);
            this.lblKpiTitle1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKpiTitle1.Name = "lblKpiTitle1";
            this.lblKpiTitle1.Size = new System.Drawing.Size(89, 20);
            this.lblKpiTitle1.TabIndex = 0;
            this.lblKpiTitle1.Text = "OPEN JOBS";
            
            this.lblKpiVal1.AutoSize = true;
            this.lblKpiVal1.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblKpiVal1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.lblKpiVal1.Location = new System.Drawing.Point(16, 52);
            this.lblKpiVal1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKpiVal1.Name = "lblKpiVal1";
            this.lblKpiVal1.Size = new System.Drawing.Size(38, 45);
            this.lblKpiVal1.TabIndex = 1;
            this.lblKpiVal1.Text = "0";
            
            this.kpiCard2.BackColor = System.Drawing.Color.White;
            this.kpiCard2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.kpiCard2.Controls.Add(this.lblKpiTitle2);
            this.kpiCard2.Controls.Add(this.lblKpiVal2);
            this.kpiCard2.Location = new System.Drawing.Point(635, 106);
            this.kpiCard2.Margin = new System.Windows.Forms.Padding(4);
            this.kpiCard2.Name = "kpiCard2";
            this.kpiCard2.Size = new System.Drawing.Size(285, 118);
            this.kpiCard2.TabIndex = 4;
            this.kpiCard2.Paint += new System.Windows.Forms.PaintEventHandler(this.kpiCard2_Paint);
           
            this.lblKpiTitle2.AutoSize = true;
            this.lblKpiTitle2.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiTitle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblKpiTitle2.Location = new System.Drawing.Point(19, 17);
            this.lblKpiTitle2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKpiTitle2.Name = "lblKpiTitle2";
            this.lblKpiTitle2.Size = new System.Drawing.Size(142, 20);
            this.lblKpiTitle2.TabIndex = 0;
            this.lblKpiTitle2.Text = "LOW-SLOT ALERTS";
            
            this.lblKpiVal2.AutoSize = true;
            this.lblKpiVal2.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblKpiVal2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblKpiVal2.Location = new System.Drawing.Point(16, 52);
            this.lblKpiVal2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKpiVal2.Name = "lblKpiVal2";
            this.lblKpiVal2.Size = new System.Drawing.Size(38, 45);
            this.lblKpiVal2.TabIndex = 1;
            this.lblKpiVal2.Text = "0";
            this.lblKpiVal2.Click += new System.EventHandler(this.lblKpiVal2_Click);
            
            this.kpiCard3.BackColor = System.Drawing.Color.White;
            this.kpiCard3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.kpiCard3.Controls.Add(this.lblKpiTitle3);
            this.kpiCard3.Controls.Add(this.lblKpiVal3);
            this.kpiCard3.Location = new System.Drawing.Point(939, 106);
            this.kpiCard3.Margin = new System.Windows.Forms.Padding(4);
            this.kpiCard3.Name = "kpiCard3";
            this.kpiCard3.Size = new System.Drawing.Size(285, 118);
            this.kpiCard3.TabIndex = 5;
            
            this.lblKpiTitle3.AutoSize = true;
            this.lblKpiTitle3.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiTitle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblKpiTitle3.Location = new System.Drawing.Point(19, 17);
            this.lblKpiTitle3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKpiTitle3.Name = "lblKpiTitle3";
            this.lblKpiTitle3.Size = new System.Drawing.Size(119, 20);
            this.lblKpiTitle3.TabIndex = 0;
            this.lblKpiTitle3.Text = "NET EARNINGS";
            
            this.lblKpiVal3.AutoSize = true;
            this.lblKpiVal3.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblKpiVal3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblKpiVal3.Location = new System.Drawing.Point(16, 52);
            this.lblKpiVal3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKpiVal3.Name = "lblKpiVal3";
            this.lblKpiVal3.Size = new System.Drawing.Size(155, 45);
            this.lblKpiVal3.TabIndex = 1;
            this.lblKpiVal3.Text = "BDT 0.00";
          
            this.lblPreviewGridTitle.AutoSize = true;
            this.lblPreviewGridTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPreviewGridTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblPreviewGridTitle.Location = new System.Drawing.Point(27, 254);
            this.lblPreviewGridTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPreviewGridTitle.Name = "lblPreviewGridTitle";
            this.lblPreviewGridTitle.Size = new System.Drawing.Size(646, 25);
            this.lblPreviewGridTitle.TabIndex = 6;
            this.lblPreviewGridTitle.Text = "My Listed Services (Filtered strictly by logged-in ProviderId at Runtime)";
            
            this.dgvDesignPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDesignPreview.BackgroundColor = System.Drawing.Color.White;
            this.dgvDesignPreview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDesignPreview.Location = new System.Drawing.Point(27, 290);
            this.dgvDesignPreview.Margin = new System.Windows.Forms.Padding(4);
            this.dgvDesignPreview.Name = "dgvDesignPreview";
            this.dgvDesignPreview.RowHeadersWidth = 51;
            this.dgvDesignPreview.Size = new System.Drawing.Size(1200, 517);
            this.dgvDesignPreview.TabIndex = 10;
            
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1579, 863);
            this.Controls.Add(this.contentHost);
            this.Controls.Add(this.sidebar);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1167, 678);
            this.Name = "frmAdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ShebaHub (.NET Framework 4.8) — frmAdminDashboard";
            this.sidebar.ResumeLayout(false);
            this.sidebar.PerformLayout();
            this.contentHost.ResumeLayout(false);
            this.contentHost.PerformLayout();
            this.kpiCard0.ResumeLayout(false);
            this.kpiCard0.PerformLayout();
            this.kpiCard1.ResumeLayout(false);
            this.kpiCard1.PerformLayout();
            this.kpiCard2.ResumeLayout(false);
            this.kpiCard2.PerformLayout();
            this.kpiCard3.ResumeLayout(false);
            this.kpiCard3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDesignPreview)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
