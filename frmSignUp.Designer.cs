namespace ShebaHub.UI
{
    public partial class frmSignUp
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel card;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblArea;
        private System.Windows.Forms.ComboBox cmbArea;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblBizName;
        private System.Windows.Forms.TextBox txtBizName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Label lblValidation;
        private System.Windows.Forms.Button btnRegister;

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
            this.card = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblArea = new System.Windows.Forms.Label();
            this.cmbArea = new System.Windows.Forms.ComboBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblBizName = new System.Windows.Forms.Label();
            this.txtBizName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.lblValidation = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.card.SuspendLayout();
            this.SuspendLayout();
          
            this.card.BackColor = System.Drawing.Color.White;
            this.card.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.card.Controls.Add(this.lblTitle);
            this.card.Controls.Add(this.btnBack);
            this.card.Controls.Add(this.lblName);
            this.card.Controls.Add(this.txtName);
            this.card.Controls.Add(this.lblRole);
            this.card.Controls.Add(this.cmbRole);
            this.card.Controls.Add(this.lblEmail);
            this.card.Controls.Add(this.txtEmail);
            this.card.Controls.Add(this.lblPass);
            this.card.Controls.Add(this.txtPass);
            this.card.Controls.Add(this.lblPhone);
            this.card.Controls.Add(this.txtPhone);
            this.card.Controls.Add(this.lblArea);
            this.card.Controls.Add(this.cmbArea);
            this.card.Controls.Add(this.lblAddress);
            this.card.Controls.Add(this.txtAddress);
            this.card.Controls.Add(this.lblBizName);
            this.card.Controls.Add(this.txtBizName);
            this.card.Controls.Add(this.lblCategory);
            this.card.Controls.Add(this.cmbCategory);
            this.card.Controls.Add(this.lblNote);
            this.card.Controls.Add(this.lblValidation);
            this.card.Controls.Add(this.btnRegister);
            this.card.Location = new System.Drawing.Point(28, 24);
            this.card.Name = "card";
            this.card.Size = new System.Drawing.Size(728, 535);
            this.card.TabIndex = 0;
          
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTitle.Location = new System.Drawing.Point(28, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(320, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Create New ShebaHub Account";
           
            this.btnBack.BackColor = System.Drawing.Color.White;
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnBack.Location = new System.Drawing.Point(555, 22);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(145, 34);
            this.btnBack.TabIndex = 1;
            this.btnBack.Text = "← Back to Login";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.BtnBack_Click);
            
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblName.Location = new System.Drawing.Point(28, 78);
            this.lblName.Name = "lblName";
            this.lblName.Text = "Full Name *";
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtName.Location = new System.Drawing.Point(28, 100);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(320, 24);
            
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRole.Location = new System.Drawing.Point(376, 78);
            this.lblRole.Name = "lblRole";
            this.lblRole.Text = "Account Role (UserType) *";
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbRole.Items.AddRange(new object[] { "Customer", "Admin" });
            this.cmbRole.Location = new System.Drawing.Point(376, 100);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(324, 24);
            this.cmbRole.SelectedIndexChanged += new System.EventHandler(this.CmbRole_SelectedIndexChanged);
           
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmail.Location = new System.Drawing.Point(28, 144);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "Email Address *";
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtEmail.Location = new System.Drawing.Point(28, 166);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(320, 24);
            
            this.lblPass.AutoSize = true;
            this.lblPass.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPass.Location = new System.Drawing.Point(376, 144);
            this.lblPass.Name = "lblPass";
            this.lblPass.Text = "Password (Min 6 chars) *";
            this.txtPass.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPass.Location = new System.Drawing.Point(376, 166);
            this.txtPass.Name = "txtPass";
            this.txtPass.Size = new System.Drawing.Size(324, 24);
            this.txtPass.UseSystemPasswordChar = true;
           
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPhone.Location = new System.Drawing.Point(28, 210);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Text = "Phone Number *";
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPhone.Location = new System.Drawing.Point(28, 232);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(320, 24);
            
            this.lblArea.AutoSize = true;
            this.lblArea.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblArea.Location = new System.Drawing.Point(376, 210);
            this.lblArea.Name = "lblArea";
            this.lblArea.Text = "Service Area *";
            this.cmbArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbArea.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbArea.Items.AddRange(new object[] { "Mirpur", "Dhanmondi", "Gulshan", "Banani", "Uttara", "Bashundhara", "Mohammadpur" });
            this.cmbArea.Location = new System.Drawing.Point(376, 232);
            this.cmbArea.Name = "cmbArea";
            this.cmbArea.Size = new System.Drawing.Size(324, 24);
            
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAddress.Location = new System.Drawing.Point(28, 276);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Text = "Street Address *";
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtAddress.Location = new System.Drawing.Point(28, 298);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(320, 24);
            
            this.lblBizName.AutoSize = true;
            this.lblBizName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBizName.Location = new System.Drawing.Point(376, 276);
            this.lblBizName.Name = "lblBizName";
            this.lblBizName.Text = "Business Name (if Admin)";
            this.txtBizName.Enabled = false;
            this.txtBizName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBizName.Location = new System.Drawing.Point(376, 298);
            this.txtBizName.Name = "txtBizName";
            this.txtBizName.Size = new System.Drawing.Size(324, 24);
           
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCategory.Location = new System.Drawing.Point(28, 342);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Text = "Primary Category (if Admin)";
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Enabled = false;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbCategory.Location = new System.Drawing.Point(28, 364);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(320, 24);
            
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNote.Location = new System.Drawing.Point(376, 366);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(324, 34);
            this.lblNote.Text = "Note: Admin accounts start as 'Pending' until approved by Super Admin.";
            
            this.lblValidation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblValidation.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblValidation.Location = new System.Drawing.Point(28, 408);
            this.lblValidation.Name = "lblValidation";
            this.lblValidation.Size = new System.Drawing.Size(450, 36);
            
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(490, 406);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(210, 42);
            this.btnRegister.Text = "Register Account";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.BtnRegister_Click);
            
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(784, 581);
            this.Controls.Add(this.card);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmSignUp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ShebaHub (.NET Framework 4.8) — frmSignUp";
            this.card.ResumeLayout(false);
            this.card.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
