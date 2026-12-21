namespace ShebaHub.UI
{
    partial class frmLogin
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblTag;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.Label lblQuick;
        private System.Windows.Forms.Button btnDemoSA;
        private System.Windows.Forms.Button btnDemoAdm;
        private System.Windows.Forms.Button btnDemoCus;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkShow;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnSignUp;
        private System.Windows.Forms.Panel routePill;
        private System.Windows.Forms.Label lblRouteInfo;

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
            this.leftPanel = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblTag = new System.Windows.Forms.Label();
            this.lblDesc = new System.Windows.Forms.Label();
            this.lblQuick = new System.Windows.Forms.Label();
            this.btnDemoSA = new System.Windows.Forms.Button();
            this.btnDemoAdm = new System.Windows.Forms.Button();
            this.btnDemoCus = new System.Windows.Forms.Button();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkShow = new System.Windows.Forms.CheckBox();
            this.lblError = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnSignUp = new System.Windows.Forms.Button();
            this.routePill = new System.Windows.Forms.Panel();
            this.lblRouteInfo = new System.Windows.Forms.Label();
            this.leftPanel.SuspendLayout();
            this.rightPanel.SuspendLayout();
            this.routePill.SuspendLayout();
            this.SuspendLayout();
            
            this.leftPanel.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.leftPanel.Controls.Add(this.lblBrand);
            this.leftPanel.Controls.Add(this.lblTag);
            this.leftPanel.Controls.Add(this.lblDesc);
            this.leftPanel.Controls.Add(this.lblQuick);
            this.leftPanel.Controls.Add(this.btnDemoSA);
            this.leftPanel.Controls.Add(this.btnDemoAdm);
            this.leftPanel.Controls.Add(this.btnDemoCus);
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.leftPanel.Location = new System.Drawing.Point(0, 0);
            this.leftPanel.Name = "leftPanel";
            this.leftPanel.Padding = new System.Windows.Forms.Padding(34);
            this.leftPanel.Size = new System.Drawing.Size(390, 521);
            this.leftPanel.TabIndex = 0;
           
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(36, 70);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(201, 50);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "ShebaHub";
           
            this.lblTag.AutoSize = true;
            this.lblTag.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblTag.ForeColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.lblTag.Location = new System.Drawing.Point(38, 126);
            this.lblTag.Name = "lblTag";
            this.lblTag.Size = new System.Drawing.Size(310, 21);
            this.lblTag.TabIndex = 1;
            this.lblTag.Text = "Freelancers & Open Jobs Service Marketplace";
            
            this.lblDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDesc.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblDesc.Location = new System.Drawing.Point(38, 170);
            this.lblDesc.Name = "lblDesc";
            this.lblDesc.Size = new System.Drawing.Size(320, 170);
            this.lblDesc.TabIndex = 2;
            this.lblDesc.Text = "Connect verified home-service providers & skilled freelancers with customers across Dhaka.\r\n\r\n✓ Role-Based Access (SuperAdmin / Admin / Customer)\r\n✓ Live Open-Job Bidding & Instant Checkout\r\n✓ Strict ProviderId Data Isolation & Slot Alerts";
          
            this.lblQuick.AutoSize = true;
            this.lblQuick.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblQuick.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblQuick.Location = new System.Drawing.Point(38, 355);
            this.lblQuick.Name = "lblQuick";
            this.lblQuick.Size = new System.Drawing.Size(145, 15);
            this.lblQuick.TabIndex = 3;
            this.lblQuick.Text = "ONE-CLICK DEMO LOGIN:";
            
            this.btnDemoSA.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnDemoSA.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDemoSA.FlatAppearance.BorderSize = 0;
            this.btnDemoSA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDemoSA.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDemoSA.ForeColor = System.Drawing.Color.White;
            this.btnDemoSA.Location = new System.Drawing.Point(38, 382);
            this.btnDemoSA.Name = "btnDemoSA";
            this.btnDemoSA.Size = new System.Drawing.Size(150, 32);
            this.btnDemoSA.TabIndex = 4;
            this.btnDemoSA.Text = "Super Admin (Dev)";
            this.btnDemoSA.UseVisualStyleBackColor = false;
            this.btnDemoSA.Click += new System.EventHandler(this.BtnDemoSA_Click);
           
            this.btnDemoAdm.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnDemoAdm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDemoAdm.FlatAppearance.BorderSize = 0;
            this.btnDemoAdm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDemoAdm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDemoAdm.ForeColor = System.Drawing.Color.White;
            this.btnDemoAdm.Location = new System.Drawing.Point(198, 382);
            this.btnDemoAdm.Name = "btnDemoAdm";
            this.btnDemoAdm.Size = new System.Drawing.Size(150, 32);
            this.btnDemoAdm.TabIndex = 5;
            this.btnDemoAdm.Text = "Admin (DhakaCool)";
            this.btnDemoAdm.UseVisualStyleBackColor = false;
            this.btnDemoAdm.Click += new System.EventHandler(this.BtnDemoAdm_Click);
           
            this.btnDemoCus.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnDemoCus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDemoCus.FlatAppearance.BorderSize = 0;
            this.btnDemoCus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDemoCus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDemoCus.ForeColor = System.Drawing.Color.White;
            this.btnDemoCus.Location = new System.Drawing.Point(38, 424);
            this.btnDemoCus.Name = "btnDemoCus";
            this.btnDemoCus.Size = new System.Drawing.Size(310, 32);
            this.btnDemoCus.TabIndex = 6;
            this.btnDemoCus.Text = "Customer (Tanvir)";
            this.btnDemoCus.UseVisualStyleBackColor = false;
            this.btnDemoCus.Click += new System.EventHandler(this.BtnDemoCus_Click);
            
            this.rightPanel.BackColor = System.Drawing.Color.White;
            this.rightPanel.Controls.Add(this.lblHeading);
            this.rightPanel.Controls.Add(this.lblSub);
            this.rightPanel.Controls.Add(this.lblEmail);
            this.rightPanel.Controls.Add(this.txtEmail);
            this.rightPanel.Controls.Add(this.lblPass);
            this.rightPanel.Controls.Add(this.txtPassword);
            this.rightPanel.Controls.Add(this.chkShow);
            this.rightPanel.Controls.Add(this.lblError);
            this.rightPanel.Controls.Add(this.btnLogin);
            this.rightPanel.Controls.Add(this.btnSignUp);
            this.rightPanel.Controls.Add(this.routePill);
            this.rightPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightPanel.Location = new System.Drawing.Point(390, 0);
            this.rightPanel.Name = "rightPanel";
            this.rightPanel.Size = new System.Drawing.Size(534, 521);
            this.rightPanel.TabIndex = 1;
            
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblHeading.Location = new System.Drawing.Point(56, 72);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(270, 32);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "Sign In to Your Account";
            
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSub.Location = new System.Drawing.Point(58, 110);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(390, 17);
            this.lblSub.TabIndex = 1;
            this.lblSub.Text = "Enter your registered Email and Password to route to your dashboard.";
            
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblEmail.Location = new System.Drawing.Point(58, 154);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(87, 15);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Text = "Email Address";
            
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtEmail.Location = new System.Drawing.Point(58, 178);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(410, 26);
            this.txtEmail.TabIndex = 3;
            this.txtEmail.Text = "rafiq@dhakacool.bd";
           
            this.lblPass.AutoSize = true;
            this.lblPass.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPass.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblPass.Location = new System.Drawing.Point(58, 224);
            this.lblPass.Name = "lblPass";
            this.lblPass.Size = new System.Drawing.Size(60, 15);
            this.lblPass.TabIndex = 4;
            this.lblPass.Text = "Password";
            
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtPassword.Location = new System.Drawing.Point(58, 248);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(410, 26);
            this.txtPassword.TabIndex = 5;
            this.txtPassword.Text = "hash_adm_101";
            this.txtPassword.UseSystemPasswordChar = true;
           
            this.chkShow.AutoSize = true;
            this.chkShow.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.chkShow.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.chkShow.Location = new System.Drawing.Point(58, 282);
            this.chkShow.Name = "chkShow";
            this.chkShow.Size = new System.Drawing.Size(102, 19);
            this.chkShow.TabIndex = 6;
            this.chkShow.Text = "Show password";
            this.chkShow.UseVisualStyleBackColor = true;
            this.chkShow.CheckedChanged += new System.EventHandler(this.ChkShow_CheckedChanged);
            
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblError.Location = new System.Drawing.Point(58, 308);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(410, 34);
            this.lblError.TabIndex = 7;
            
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(58, 348);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(200, 42);
            this.btnLogin.TabIndex = 8;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.BtnLogin_Click);
            
            this.btnSignUp.BackColor = System.Drawing.Color.White;
            this.btnSignUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignUp.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnSignUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignUp.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSignUp.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnSignUp.Location = new System.Drawing.Point(270, 348);
            this.btnSignUp.Name = "btnSignUp";
            this.btnSignUp.Size = new System.Drawing.Size(198, 42);
            this.btnSignUp.TabIndex = 9;
            this.btnSignUp.Text = "Create Account (Sign Up)";
            this.btnSignUp.UseVisualStyleBackColor = false;
            this.btnSignUp.Click += new System.EventHandler(this.BtnSignUp_Click);
            
            this.routePill.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.routePill.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.routePill.Controls.Add(this.lblRouteInfo);
            this.routePill.Location = new System.Drawing.Point(58, 412);
            this.routePill.Name = "routePill";
            this.routePill.Size = new System.Drawing.Size(410, 48);
            this.routePill.TabIndex = 10;
            this.lblRouteInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRouteInfo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblRouteInfo.Location = new System.Drawing.Point(10, 7);
            this.lblRouteInfo.Name = "lblRouteInfo";
            this.lblRouteInfo.Size = new System.Drawing.Size(386, 34);
            this.lblRouteInfo.TabIndex = 0;
            this.lblRouteInfo.Text = "Routing: SuperAdmin → Platform Control | Admin → Provider Portal\r\nCustomer → Marketplace Home";
            
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(924, 521);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.leftPanel);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ShebaHub (.NET Framework 4.8) — frmLogin";
            this.leftPanel.ResumeLayout(false);
            this.leftPanel.PerformLayout();
            this.rightPanel.ResumeLayout(false);
            this.rightPanel.PerformLayout();
            this.routePill.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
