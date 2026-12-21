using System;
using System.Windows.Forms;
using ShebaHub.BLL;
using ShebaHub.Models;

namespace ShebaHub.UI
{
    public partial class frmLogin : Form
    {
        private readonly AuthService _authService = new AuthService();

        public frmLogin()
        {
            InitializeComponent();
        }

        private void BtnDemoSA_Click(object sender, EventArgs e)
        {
            QuickLogin("superadmin@shebahub.bd", "hash_sa_123");
        }

        private void BtnDemoAdm_Click(object sender, EventArgs e)
        {
            QuickLogin("rafiq@dhakacool.bd", "hash_adm_101");
        }

        private void BtnDemoCus_Click(object sender, EventArgs e)
        {
            QuickLogin("tanvir@customer.bd", "hash_cus_201");
        }

        private void ChkShow_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShow.Checked;
        }

        private void BtnSignUp_Click(object sender, EventArgs e)
        {
            var signUp = new frmSignUp();
            Hide();
            signUp.FormClosed += (s2, e2) => Show();
            signUp.Show();
        }

        private void QuickLogin(string email, string pass)
        {
            txtEmail.Text = email;
            txtPassword.Text = pass;
            BtnLogin_Click(this, EventArgs.Empty);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            try
            {
                User user = _authService.Login(txtEmail.Text, txtPassword.Text);
                Form nextForm;
                if (user is SuperAdminUser sa)
                    nextForm = new frmSuperAdminDashboard(sa);
                else if (user is AdminUser adm)
                    nextForm = new frmAdminDashboard(adm);
                else
                    nextForm = new frmCustomerHome((CustomerUser)user);

                Hide();
                nextForm.FormClosed += (s, args) =>
                {
                    txtPassword.Clear();
                    Show();
                };
                nextForm.Show();
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
            }
        }
    }
}
