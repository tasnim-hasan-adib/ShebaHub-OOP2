using System;
using System.Windows.Forms;
using ShebaHub.BLL;
using ShebaHub.DAL;

namespace ShebaHub.UI
{
    public partial class frmSignUp : Form
    {
        private readonly UserRepository _repo = new UserRepository();
        private readonly MarketplaceRepository _mktRepo = new MarketplaceRepository();

        public frmSignUp()
        {
            InitializeComponent();
            cmbRole.SelectedIndex = 0;
            cmbArea.SelectedIndex = 0;
            try
            {
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryId";
                cmbCategory.DataSource = _mktRepo.GetCategories();
            }
            catch { }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void CmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isAdmin = cmbRole.SelectedItem?.ToString() == "Admin";
            txtBizName.Enabled = isAdmin;
            cmbCategory.Enabled = isAdmin;
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            lblValidation.Text = "";
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text) || string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                lblValidation.Text = "All required fields (*) must be filled.";
                return;
            }
            if (!AuthService.IsValidEmail(txtEmail.Text))
            {
                lblValidation.Text = "Please enter a valid email address (e.g. name@domain.com).";
                return;
            }
            if (!AuthService.IsValidPassword(txtPass.Text))
            {
                lblValidation.Text = "Password must be at least 6 characters long.";
                return;
            }

            try
            {
                string role = cmbRole.SelectedItem.ToString();
                int catId = cmbCategory.SelectedValue != null ? Convert.ToInt32(cmbCategory.SelectedValue) : 1;
                _repo.RegisterUser(txtName.Text.Trim(), txtEmail.Text.Trim(), txtPass.Text, txtPhone.Text.Trim(),
                    txtAddress.Text.Trim(), cmbArea.SelectedItem.ToString(), role, txtBizName.Text.Trim(), catId);

                string msg = role == "Admin"
                    ? "Provider account created! Status is 'Pending' until approved by Super Admin."
                    : "Customer account created! You can now log in.";
                MessageBox.Show(msg, "Registration Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                lblValidation.Text = "Error: " + ex.Message;
            }
        }
    }
}
