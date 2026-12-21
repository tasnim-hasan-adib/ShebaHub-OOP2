namespace ShebaHub.UI
{
    partial class frmSuperAdminDashboard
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
            this.components = new System.ComponentModel.Container();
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvDesignPreview)).BeginInit();
            this.SuspendLayout();
           
            this.sidebar.AutoScroll = true;
            this.sidebar.AutoScrollMinSize = new System.Drawing.Size(200, 680);
            this.sidebar.BackColor = System.Drawing.Color.FromArgb(20, 30, 48);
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
            this.sidebar.Name = "sidebar";
            this.sidebar.Padding = new System.Windows.Forms.Padding(14);
            this.sidebar.Size = new System.Drawing.Size(230, 701);
            this.sidebar.TabIndex = 0;
            
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(16, 18);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(148, 37);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "ShebaHub";
            
            this.lblRoleBadge.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblRoleBadge.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblRoleBadge.ForeColor = System.Drawing.Color.White;
            this.lblRoleBadge.Location = new System.Drawing.Point(18, 58);
            this.lblRoleBadge.Name = "lblRoleBadge";
            this.lblRoleBadge.Size = new System.Drawing.Size(172, 24);
            this.lblRoleBadge.TabIndex = 1;
            this.lblRoleBadge.Text = "SUPER ADMIN (DEV)";
            this.lblRoleBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            
            this.btnNav0.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnNav0.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNav0.FlatAppearance.BorderSize = 0;
            this.btnNav0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNav0.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNav0.ForeColor = System.Drawing.Color.White;
            this.btnNav0.Location = new System.Drawing.Point(12, 102);
            this.btnNav0.Name = "btnNav0";
            this.btnNav0.Size = new System.Drawing.Size(206, 38);
            this.btnNav0.TabIndex = 2;
            this.btnNav0.Text = "  Dashboard";
            this.btnNav0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNav0.UseVisualStyleBackColor = false;
            
            this.btnNav1.BackColor = System.Drawing.Color.FromArgb(20, 30, 48);
            this.btnNav1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNav1.FlatAppearance.BorderSize = 0;
            this.btnNav1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNav1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNav1.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnNav1.Location = new System.Drawing.Point(12, 146);
            this.btnNav1.Name = "btnNav1";
            this.btnNav1.Size = new System.Drawing.Size(206, 38);
            this.btnNav1.TabIndex = 3;
            this.btnNav1.Text = "  Manage Providers";
            this.btnNav1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNav1.UseVisualStyleBackColor = false;
           
            this.btnNav2.BackColor = System.Drawing.Color.FromArgb(20, 30, 48);
            this.btnNav2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNav2.FlatAppearance.BorderSize = 0;
            this.btnNav2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNav2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNav2.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnNav2.Location = new System.Drawing.Point(12, 190);
            this.btnNav2.Name = "btnNav2";
            this.btnNav2.Size = new System.Drawing.Size(206, 38);
            this.btnNav2.TabIndex = 4;
            this.btnNav2.Text = "  All Users";
            this.btnNav2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNav2.UseVisualStyleBackColor = false;
            
            this.btnNav3.BackColor = System.Drawing.Color.FromArgb(20, 30, 48);
            this.btnNav3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNav3.FlatAppearance.BorderSize = 0;
            this.btnNav3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNav3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNav3.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnNav3.Location = new System.Drawing.Point(12, 234);
            this.btnNav3.Name = "btnNav3";
            this.btnNav3.Size = new System.Drawing.Size(206, 38);
            this.btnNav3.TabIndex = 5;
            this.btnNav3.Text = "  Sales & Commission";
            this.btnNav3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNav3.UseVisualStyleBackColor = false;
           
            this.btnNav4.BackColor = System.Drawing.Color.FromArgb(20, 30, 48);
            this.btnNav4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNav4.FlatAppearance.BorderSize = 0;
            this.btnNav4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNav4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNav4.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnNav4.Location = new System.Drawing.Point(12, 278);
            this.btnNav4.Name = "btnNav4";
            this.btnNav4.Size = new System.Drawing.Size(206, 38);
            this.btnNav4.TabIndex = 6;
            this.btnNav4.Text = "  Low-Rated Alerts";
            this.btnNav4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNav4.UseVisualStyleBackColor = false;
            
            this.btnNav5.BackColor = System.Drawing.Color.FromArgb(20, 30, 48);
            this.btnNav5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNav5.FlatAppearance.BorderSize = 0;
            this.btnNav5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNav5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNav5.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnNav5.Location = new System.Drawing.Point(12, 322);
            this.btnNav5.Name = "btnNav5";
            this.btnNav5.Size = new System.Drawing.Size(206, 38);
            this.btnNav5.TabIndex = 7;
            this.btnNav5.Text = "  Categories";
            this.btnNav5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNav5.UseVisualStyleBackColor = false;
           
            this.btnNav6.BackColor = System.Drawing.Color.FromArgb(20, 30, 48);
            this.btnNav6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNav6.FlatAppearance.BorderSize = 0;
            this.btnNav6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNav6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNav6.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnNav6.Location = new System.Drawing.Point(12, 366);
            this.btnNav6.Name = "btnNav6";
            this.btnNav6.Size = new System.Drawing.Size(206, 38);
            this.btnNav6.TabIndex = 8;
            this.btnNav6.Text = "  Review Moderation";
            this.btnNav6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNav6.UseVisualStyleBackColor = false;
            
            this.btnLogoutDesign.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLogoutDesign.BackColor = System.Drawing.Color.White;
            this.btnLogoutDesign.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogoutDesign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogoutDesign.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLogoutDesign.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnLogoutDesign.Location = new System.Drawing.Point(14, 642);
            this.btnLogoutDesign.Name = "btnLogoutDesign";
            this.btnLogoutDesign.Size = new System.Drawing.Size(202, 38);
            this.btnLogoutDesign.TabIndex = 99;
            this.btnLogoutDesign.Text = "Logout (Reset)";
            this.btnLogoutDesign.UseVisualStyleBackColor = false;
            
            this.contentHost.AutoScroll = true;
            this.contentHost.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.contentHost.Controls.Add(this.lblDesignTitle);
            this.contentHost.Controls.Add(this.lblDesignSub);
            this.contentHost.Controls.Add(this.kpiCard0);
            this.contentHost.Controls.Add(this.kpiCard1);
            this.contentHost.Controls.Add(this.kpiCard2);
            this.contentHost.Controls.Add(this.kpiCard3);
            this.contentHost.Controls.Add(this.lblPreviewGridTitle);
            this.contentHost.Controls.Add(this.dgvDesignPreview);
            this.contentHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentHost.Location = new System.Drawing.Point(230, 0);
            this.contentHost.Name = "contentHost";
            this.contentHost.Padding = new System.Windows.Forms.Padding(20);
            this.contentHost.Size = new System.Drawing.Size(954, 701);
            this.contentHost.TabIndex = 1;
            
            this.lblDesignTitle.AutoSize = true;
            this.lblDesignTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblDesignTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblDesignTitle.Location = new System.Drawing.Point(20, 18);
            this.lblDesignTitle.Name = "lblDesignTitle";
            this.lblDesignTitle.Text = "Super Admin Governance Dashboard";
            
            this.lblDesignSub.AutoSize = true;
            this.lblDesignSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDesignSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblDesignSub.Location = new System.Drawing.Point(22, 50);
            this.lblDesignSub.Name = "lblDesignSub";
            this.lblDesignSub.Text = "Platform-wide provider approvals, user control, commissions, low-rated alerts & review moderation";
            
            this.kpiCard0.BackColor = System.Drawing.Color.White;
            this.kpiCard0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.kpiCard0.Controls.Add(this.lblKpiTitle0);
            this.kpiCard0.Controls.Add(this.lblKpiVal0);
            this.kpiCard0.Location = new System.Drawing.Point(20, 86);
            this.kpiCard0.Name = "kpiCard0";
            this.kpiCard0.Size = new System.Drawing.Size(214, 96);
            this.lblKpiTitle0.AutoSize = true;
            this.lblKpiTitle0.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiTitle0.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKpiTitle0.Location = new System.Drawing.Point(14, 14);
            this.lblKpiTitle0.Text = "PLATFORM REVENUE";
            this.lblKpiVal0.AutoSize = true;
            this.lblKpiVal0.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblKpiVal0.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblKpiVal0.Location = new System.Drawing.Point(12, 42);
            this.lblKpiVal0.Text = "BDT 0.00";
            
            this.kpiCard1.BackColor = System.Drawing.Color.White;
            this.kpiCard1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.kpiCard1.Controls.Add(this.lblKpiTitle1);
            this.kpiCard1.Controls.Add(this.lblKpiVal1);
            this.kpiCard1.Location = new System.Drawing.Point(248, 86);
            this.kpiCard1.Name = "kpiCard1";
            this.kpiCard1.Size = new System.Drawing.Size(214, 96);
            this.lblKpiTitle1.AutoSize = true;
            this.lblKpiTitle1.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiTitle1.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKpiTitle1.Location = new System.Drawing.Point(14, 14);
            this.lblKpiTitle1.Text = "COMMISSION EARNED";
            this.lblKpiVal1.AutoSize = true;
            this.lblKpiVal1.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblKpiVal1.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblKpiVal1.Location = new System.Drawing.Point(12, 42);
            this.lblKpiVal1.Text = "BDT 0.00";
            
            this.kpiCard2.BackColor = System.Drawing.Color.White;
            this.kpiCard2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.kpiCard2.Controls.Add(this.lblKpiTitle2);
            this.kpiCard2.Controls.Add(this.lblKpiVal2);
            this.kpiCard2.Location = new System.Drawing.Point(476, 86);
            this.kpiCard2.Name = "kpiCard2";
            this.kpiCard2.Size = new System.Drawing.Size(214, 96);
            this.lblKpiTitle2.AutoSize = true;
            this.lblKpiTitle2.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiTitle2.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKpiTitle2.Location = new System.Drawing.Point(14, 14);
            this.lblKpiTitle2.Text = "PENDING PROVIDERS";
            this.lblKpiVal2.AutoSize = true;
            this.lblKpiVal2.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblKpiVal2.ForeColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.lblKpiVal2.Location = new System.Drawing.Point(12, 42);
            this.lblKpiVal2.Text = "0";
            
            this.kpiCard3.BackColor = System.Drawing.Color.White;
            this.kpiCard3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.kpiCard3.Controls.Add(this.lblKpiTitle3);
            this.kpiCard3.Controls.Add(this.lblKpiVal3);
            this.kpiCard3.Location = new System.Drawing.Point(704, 86);
            this.kpiCard3.Name = "kpiCard3";
            this.kpiCard3.Size = new System.Drawing.Size(214, 96);
            this.lblKpiTitle3.AutoSize = true;
            this.lblKpiTitle3.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiTitle3.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKpiTitle3.Location = new System.Drawing.Point(14, 14);
            this.lblKpiTitle3.Text = "LOW-RATED ALERTS";
            this.lblKpiVal3.AutoSize = true;
            this.lblKpiVal3.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblKpiVal3.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblKpiVal3.Location = new System.Drawing.Point(12, 42);
            this.lblKpiVal3.Text = "0";
            
            this.lblPreviewGridTitle.AutoSize = true;
            this.lblPreviewGridTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPreviewGridTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblPreviewGridTitle.Location = new System.Drawing.Point(20, 206);
            this.lblPreviewGridTitle.Name = "lblPreviewGridTitle";
            this.lblPreviewGridTitle.Text = "Recent Orders & Platform Activity (Loaded from SQL Server at Runtime)";
            
            this.dgvDesignPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDesignPreview.BackgroundColor = System.Drawing.Color.White;
            this.dgvDesignPreview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDesignPreview.Location = new System.Drawing.Point(20, 236);
            this.dgvDesignPreview.Name = "dgvDesignPreview";
            this.dgvDesignPreview.Size = new System.Drawing.Size(900, 420);
            this.dgvDesignPreview.TabIndex = 10;
            
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1184, 701);
            this.Controls.Add(this.contentHost);
            this.Controls.Add(this.sidebar);
            this.DoubleBuffered = true;
            this.MinimumSize = new System.Drawing.Size(880, 560);
            this.Name = "frmSuperAdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ShebaHub (.NET Framework 4.8) — frmSuperAdminDashboard";
            this.sidebar.ResumeLayout(false);
            this.sidebar.PerformLayout();
            this.contentHost.ResumeLayout(false);
            this.contentHost.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDesignPreview)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
