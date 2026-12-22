using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ShebaHub.DAL;
using ShebaHub.Models;

namespace ShebaHub.UI
{
    public partial class frmSuperAdminDashboard : Form
    {
        private readonly SuperAdminUser _user;
        private readonly UserRepository _userRepo = new UserRepository();
        private readonly MarketplaceRepository _mktRepo = new MarketplaceRepository();

        private Panel pDash, pProv, pUsers, pSales, pLow, pCat, pRev;
        private Button[] navBtns;
        private Label lblKpiRev, lblKpiComm, lblKpiPend, lblKpiLow, lblSalesSummary;
        private DataGridView dgvRecent, dgvProviders, dgvUsers, dgvSales, dgvLowRated, dgvCategories, dgvReviews;
        private TextBox txtSearchProv, txtCommRate, txtSearchUser, txtCatName, txtCatDesc;

        private void lblKpiVal0_Click(object sender, EventArgs e)
        {

        }

        private ComboBox cmbStatusFilter, cmbUserTypeFilter, cmbRevFilter;

        public frmSuperAdminDashboard()
        {
            InitializeComponent();
        }

        public frmSuperAdminDashboard(SuperAdminUser user)
        {
            _user = user;
            Text = "ShebaHub (.NET Framework 4.8) — frmSuperAdminDashboard";
            Size = new Size(1200, 740);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UiTheme.PageBg;
            DoubleBuffered = true;
            MinimumSize = new Size(880, 560);
            InitializeComponent();
            Controls.Clear();
            BuildUi();
            LoadAllData();
            SwitchView(0);
        }

        private void BuildUi()
        {
            var sidebar = new Panel { Dock = DockStyle.Left, Width = 230, BackColor = UiTheme.SidebarBg, Padding = new Padding(14), AutoScroll = true, AutoScrollMinSize = new Size(200, 680) };
            var lblBrand = new Label { Text = "ShebaHub", ForeColor = Color.White, Font = new Font("Segoe UI", 20f, FontStyle.Bold), Location = new Point(16, 18), AutoSize = true };
            var lblRole = UiTheme.CreatePill("SUPER ADMIN (DEV)", UiTheme.SuperAdminRed, Color.White, 18, 58);

            string[] names = { "Dashboard", "Manage Providers", "All Users", "Sales & Commission", "Low-Rated Alerts", "Categories", "Review Moderation" };
            navBtns = new Button[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                int idx = i;
                var b = new Button
                {
                    Text = "  " + names[i],
                    TextAlign = ContentAlignment.MiddleLeft,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.FromArgb(203, 213, 225),
                    BackColor = UiTheme.SidebarBg,
                    Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                    Location = new Point(12, 102 + i * 44),
                    Size = new Size(206, 38),
                    Cursor = Cursors.Hand
                };
                b.FlatAppearance.BorderSize = 0;
                b.Click += (s, e) => SwitchView(idx);
                navBtns[i] = b;
                sidebar.Controls.Add(b);
            }

            var btnLogout = UiTheme.CreateButton("Logout (Reset)", Color.White, 202, 38, UiTheme.TextDark);
            btnLogout.Location = new Point(14, 642);
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.Click += (s, e) => Close();

            sidebar.Controls.AddRange(new Control[] { lblBrand, lblRole, btnLogout });

            contentHost = new Panel { Dock = DockStyle.Fill, BackColor = UiTheme.PageBg, Padding = new Padding(20), AutoScroll = true };
            Controls.Add(contentHost);
            Controls.Add(sidebar);

            BuildDashboardPanel();
            BuildProvidersPanel();
            BuildUsersPanel();
            BuildSalesPanel();
            BuildLowRatedPanel();
            BuildCategoriesPanel();
            BuildReviewsPanel();
        }

        private void SwitchView(int idx)
        {
            Panel[] panels = { pDash, pProv, pUsers, pSales, pLow, pCat, pRev };
            for (int i = 0; i < panels.Length; i++)
            {
                panels[i].Visible = (i == idx);
                navBtns[i].BackColor = (i == idx) ? UiTheme.PrimaryBlue : UiTheme.SidebarBg;
                navBtns[i].ForeColor = (i == idx) ? Color.White : Color.FromArgb(203, 213, 225);
            }
        }

        private void CreatePageHeader(string title, Panel target, bool showBack = true, Button extraRightBtn = null)
        {
            var top = new Panel { Dock = DockStyle.Top, Height = 48 };
            top.Controls.Add(new Label { Text = title, Font = UiTheme.TitleFont, ForeColor = UiTheme.TextDark, AutoSize = true, Location = new Point(0, 6) });
            if (extraRightBtn != null)
            {
                extraRightBtn.Location = new Point(755, 6);
                extraRightBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                top.Controls.Add(extraRightBtn);
            }
            if (showBack)
            {
                var btnBack = UiTheme.CreateButton("← Back to Dashboard", Color.White, 160, 32, UiTheme.TextDark);
                btnBack.FlatAppearance.BorderSize = 1;
                btnBack.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
                btnBack.Location = new Point(755, 6);
                btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                btnBack.Click += (s, e) => SwitchView(0);
                top.Controls.Add(btnBack);
            }
            target.Controls.Add(top);
        }

        private Label AddKpiCard(Panel parent, string label, int x, Color valColor)
        {
            var card = UiTheme.CreateCard(x, 60, 216, 88);
            card.Controls.Add(new Label { Text = label.ToUpper(), Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = UiTheme.TextMuted, Location = new Point(16, 14), AutoSize = true });
            var val = new Label { Text = "—", Font = new Font("Segoe UI", 16f, FontStyle.Bold), ForeColor = valColor, Location = new Point(16, 40), AutoSize = true };
            card.Controls.Add(val);
            parent.Controls.Add(card);
            return val;
        }

        private void BuildDashboardPanel()
        {
            pDash = UiTheme.CreateScrollPage();
            var btnSearchAll = UiTheme.CreateButton("Search All Records", Color.White, 160, 34, UiTheme.TextDark);
            btnSearchAll.FlatAppearance.BorderSize = 1;
            btnSearchAll.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnSearchAll.Click += (s, e) => SwitchView(1);

            CreatePageHeader("Platform Owner Control Center", pDash, false, btnSearchAll);
            lblKpiRev = AddKpiCard(pDash, "Total Revenue", 0, UiTheme.TextDark);
            lblKpiComm = AddKpiCard(pDash, "Platform Commission (10%)", 232, UiTheme.CustomerGreen);
            lblKpiPend = AddKpiCard(pDash, "Pending Approvals", 464, UiTheme.AdminAmber);
            lblKpiLow = AddKpiCard(pDash, "Low-Rated Alerts (<2.5)", 696, UiTheme.SuperAdminRed);

            var cardTable = UiTheme.CreateCard(0, 164, 912, 470);
            cardTable.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cardTable.Controls.Add(new Label { Text = "Recent Platform Bookings & Open Job Activity", Font = UiTheme.SubTitleFont, ForeColor = UiTheme.TextDark, Location = new Point(16, 14), AutoSize = true });
            dgvRecent = new DataGridView { Location = new Point(16, 46), Size = new Size(880, 408), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            UiTheme.StyleGrid(dgvRecent);
            cardTable.Controls.Add(dgvRecent);
            pDash.Controls.Add(cardTable);
            contentHost.Controls.Add(pDash);
        }

        private void BuildProvidersPanel()
        {
            pProv = UiTheme.CreateScrollPage();
            CreatePageHeader("Manage Service Providers & Approvals", pProv);

            var bar = UiTheme.CreateCard(0, 56, 912, 54);
            bar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            txtSearchProv = new TextBox { Location = new Point(12, 14), Width = 200, Font = UiTheme.BodyFont };
            cmbStatusFilter = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(220, 14), Width = 115, Font = UiTheme.BodyFont };
            cmbStatusFilter.Items.AddRange(new object[] { "All", "Pending", "Approved", "Suspended" });
            cmbStatusFilter.SelectedIndex = 0;

            var btnSearch = UiTheme.CreateButton("Search", UiTheme.PrimaryBlue, 82, 30);
            btnSearch.Location = new Point(342, 12);
            btnSearch.Click += (s, e) => dgvProviders.DataSource = _userRepo.GetAllProviders(txtSearchProv.Text.Trim(), cmbStatusFilter.SelectedItem.ToString());

            var btnApprove = UiTheme.CreateButton("Approve", UiTheme.CustomerGreen, 88, 30);
            btnApprove.Location = new Point(432, 12);
            btnApprove.Click += (s, e) => ChangeProviderStatus("Approved");

            var btnSuspend = UiTheme.CreateButton("Suspend", UiTheme.SuperAdminRed, 88, 30);
            btnSuspend.Location = new Point(528, 12);
            btnSuspend.Click += (s, e) => ChangeProviderStatus("Suspended");

            bar.Controls.Add(new Label { Text = "Comm %:", Location = new Point(630, 17), AutoSize = true, Font = UiTheme.SmallBold });
            txtCommRate = new TextBox { Location = new Point(692, 14), Width = 55, Font = UiTheme.BodyFont, Text = "10.00" };
            var btnSetComm = UiTheme.CreateButton("Set %", UiTheme.AdminAmber, 75, 30);
            btnSetComm.Location = new Point(756, 12);
            btnSetComm.Click += (s, e) =>
            {
                if (dgvProviders.SelectedRows.Count == 0) return;
                if (!decimal.TryParse(txtCommRate.Text, out decimal rate) || rate < 0 || rate > 50)
                { MessageBox.Show("Commission rate must be 0–50%."); return; }
                int pid = Convert.ToInt32(dgvProviders.SelectedRows[0].Cells["ProviderId"].Value);
                _userRepo.UpdateProviderCommission(pid, rate);
                LoadAllData();
                MessageBox.Show($"Commission updated to {rate}%!");
            };

            bar.Controls.AddRange(new Control[] { txtSearchProv, cmbStatusFilter, btnSearch, btnApprove, btnSuspend, txtCommRate, btnSetComm });

            var tblCard = UiTheme.CreateCard(0, 122, 912, 510);
            tblCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProviders = new DataGridView { Location = new Point(12, 12), Size = new Size(888, 486), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            UiTheme.StyleGrid(dgvProviders);
            tblCard.Controls.Add(dgvProviders);

            pProv.Controls.AddRange(new Control[] { bar, tblCard });
            contentHost.Controls.Add(pProv);
        }

        private void BuildUsersPanel()
        {
            pUsers = UiTheme.CreateScrollPage();
            CreatePageHeader("All Registered Platform Users", pUsers);

            var bar = UiTheme.CreateCard(0, 56, 912, 54);
            bar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearchUser = new TextBox { Location = new Point(12, 14), Width = 240, Font = UiTheme.BodyFont };
            cmbUserTypeFilter = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(262, 14), Width = 140, Font = UiTheme.BodyFont };
            cmbUserTypeFilter.Items.AddRange(new object[] { "All", "SuperAdmin", "Admin", "Customer" });
            cmbUserTypeFilter.SelectedIndex = 0;

            var btnFilterU = UiTheme.CreateButton("Filter Users", UiTheme.PrimaryBlue, 110, 30);
            btnFilterU.Location = new Point(412, 12);
            btnFilterU.Click += (s, e) => dgvUsers.DataSource = _userRepo.GetAllUsers(cmbUserTypeFilter.SelectedItem.ToString(), txtSearchUser.Text.Trim());

            var btnActivateU = UiTheme.CreateButton("Activate", UiTheme.CustomerGreen, 100, 30);
            btnActivateU.Location = new Point(540, 12);
            btnActivateU.Click += (s, e) => ChangeUserStatus("Active");

            var btnSuspendU = UiTheme.CreateButton("Suspend", UiTheme.SuperAdminRed, 100, 30);
            btnSuspendU.Location = new Point(648, 12);
            btnSuspendU.Click += (s, e) => ChangeUserStatus("Suspended");

            bar.Controls.AddRange(new Control[] { txtSearchUser, cmbUserTypeFilter, btnFilterU, btnActivateU, btnSuspendU });

            var tblCard = UiTheme.CreateCard(0, 122, 912, 510);
            tblCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUsers = new DataGridView { Location = new Point(12, 12), Size = new Size(888, 486), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            UiTheme.StyleGrid(dgvUsers);
            tblCard.Controls.Add(dgvUsers);

            pUsers.Controls.AddRange(new Control[] { bar, tblCard });
            contentHost.Controls.Add(pUsers);
        }

        private void BuildSalesPanel()
        {
            pSales = UiTheme.CreateScrollPage();
            CreatePageHeader("Platform Sales & Commission Report", pSales);

            var sumCard = UiTheme.CreateCard(0, 56, 912, 54, Color.FromArgb(239, 246, 255), Color.FromArgb(191, 219, 254));
            sumCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSalesSummary = new Label { Text = "Loading summary...", Font = UiTheme.SubTitleFont, ForeColor = UiTheme.PrimaryBlue, Location = new Point(16, 15), AutoSize = true };
            sumCard.Controls.Add(lblSalesSummary);

            var tblCard = UiTheme.CreateCard(0, 122, 912, 510);
            tblCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSales = new DataGridView { Location = new Point(12, 12), Size = new Size(888, 486), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            UiTheme.StyleGrid(dgvSales);
            tblCard.Controls.Add(dgvSales);

            pSales.Controls.AddRange(new Control[] { sumCard, tblCard });
            contentHost.Controls.Add(pSales);
        }

        private void BuildLowRatedPanel()
        {
            pLow = UiTheme.CreateScrollPage();
            CreatePageHeader("Low-Rated Providers Alert (AVG < 2.5 ★)", pLow);

            var btnSuspLow = UiTheme.CreateButton("Suspend Selected Flagged Provider", UiTheme.SuperAdminRed, 250, 34);
            btnSuspLow.Location = new Point(0, 58);
            btnSuspLow.Click += (s, e) =>
            {
                if (dgvLowRated.SelectedRows.Count == 0) return;
                int pid = Convert.ToInt32(dgvLowRated.SelectedRows[0].Cells["ProviderId"].Value);
                _userRepo.UpdateProviderStatus(pid, "Suspended");
                LoadAllData();
                MessageBox.Show($"Provider #{pid} suspended.");
            };

            var tblCard = UiTheme.CreateCard(0, 102, 912, 530);
            tblCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvLowRated = new DataGridView { Location = new Point(12, 12), Size = new Size(888, 506), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            UiTheme.StyleGrid(dgvLowRated);
            tblCard.Controls.Add(dgvLowRated);

            pLow.Controls.AddRange(new Control[] { btnSuspLow, tblCard });
            contentHost.Controls.Add(pLow);
        }

        private void BuildCategoriesPanel()
        {
            pCat = UiTheme.CreateScrollPage();
            CreatePageHeader("Manage Master Service Categories", pCat);

            var bar = UiTheme.CreateCard(0, 56, 912, 54);
            bar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCatName = new TextBox { Location = new Point(12, 14), Width = 200, Font = UiTheme.BodyFont };
            txtCatDesc = new TextBox { Location = new Point(222, 14), Width = 310, Font = UiTheme.BodyFont };
            var btnAddCat = UiTheme.CreateButton("+ Add Category", UiTheme.PrimaryBlue, 140, 30);
            btnAddCat.Location = new Point(544, 12);
            btnAddCat.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtCatName.Text)) { MessageBox.Show("Category name is required."); return; }
                _mktRepo.AddCategory(txtCatName.Text.Trim(), txtCatDesc.Text.Trim());
                txtCatName.Clear(); txtCatDesc.Clear();
                LoadAllData();
            };

            var btnToggleCat = UiTheme.CreateButton("Toggle Active/Inactive", UiTheme.AdminAmber, 180, 30);
            btnToggleCat.Location = new Point(696, 12);
            btnToggleCat.Click += (s, e) =>
            {
                if (dgvCategories.SelectedRows.Count == 0) return;
                _mktRepo.ToggleCategory(Convert.ToInt32(dgvCategories.SelectedRows[0].Cells["CategoryId"].Value));
                LoadAllData();
            };

            bar.Controls.AddRange(new Control[] { txtCatName, txtCatDesc, btnAddCat, btnToggleCat });

            var tblCard = UiTheme.CreateCard(0, 122, 912, 510);
            tblCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCategories = new DataGridView { Location = new Point(12, 12), Size = new Size(888, 486), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            UiTheme.StyleGrid(dgvCategories);
            tblCard.Controls.Add(dgvCategories);

            pCat.Controls.AddRange(new Control[] { bar, tblCard });
            contentHost.Controls.Add(pCat);
        }

        private void BuildReviewsPanel()
        {
            pRev = UiTheme.CreateScrollPage();
            CreatePageHeader("Customer Review Moderation", pRev);

            cmbRevFilter = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(0, 60), Width = 180, Font = UiTheme.BodyFont };
            cmbRevFilter.Items.AddRange(new object[] { "All Reviews", "Low Rating (<= 2 ★)" });
            cmbRevFilter.SelectedIndex = 0;
            cmbRevFilter.SelectedIndexChanged += (s, e) => dgvReviews.DataSource = _mktRepo.GetAllReviews(cmbRevFilter.SelectedIndex == 1 ? 2 : 0);

            var btnDelRev = UiTheme.CreateButton("Delete Selected Review", UiTheme.SuperAdminRed, 195, 32);
            btnDelRev.Location = new Point(195, 58);
            btnDelRev.Click += (s, e) =>
            {
                if (dgvReviews.SelectedRows.Count == 0) return;
                int id = Convert.ToInt32(dgvReviews.SelectedRows[0].Cells["ReviewId"].Value);
                _mktRepo.DeleteReview(id);
                LoadAllData();
            };

            var tblCard = UiTheme.CreateCard(0, 102, 912, 530);
            tblCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReviews = new DataGridView { Location = new Point(12, 12), Size = new Size(888, 506), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            UiTheme.StyleGrid(dgvReviews);
            tblCard.Controls.Add(dgvReviews);

            pRev.Controls.AddRange(new Control[] { cmbRevFilter, btnDelRev, tblCard });
            contentHost.Controls.Add(pRev);
        }

        private void ChangeProviderStatus(string status)
        {
            if (dgvProviders.SelectedRows.Count == 0) return;
            int pid = Convert.ToInt32(dgvProviders.SelectedRows[0].Cells["ProviderId"].Value);
            if (MessageBox.Show($"Set Provider #{pid} status to '{status}'?", "Confirm Action", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _userRepo.UpdateProviderStatus(pid, status);
                LoadAllData();
            }
        }

        private void ChangeUserStatus(string status)
        {
            if (dgvUsers.SelectedRows.Count == 0) return;
            int uid = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["UserId"].Value);
            _userRepo.UpdateUserStatus(uid, status);
            LoadAllData();
        }

        private void LoadAllData()
        {
            try
            {
                var sales = _mktRepo.GetPlatformSalesSummary();
                var provs = _userRepo.GetAllProviders();
                var low = _userRepo.GetLowRatedProviders(2.5);

                decimal totRev = 0, totComm = 0;
                foreach (DataRow r in sales.Rows)
                {
                    totRev += Convert.ToDecimal(r["GrossSales"]);
                    totComm += Convert.ToDecimal(r["CommissionEarned"]);
                }
                int pendCount = 0;
                foreach (DataRow r in provs.Rows)
                    if (r["Status"].ToString() == "Pending") pendCount++;

                lblKpiRev.Text = $"৳ {totRev:N0}";
                lblKpiComm.Text = $"৳ {totComm:N0}";
                lblKpiPend.Text = $"{pendCount} Provider(s)";
                lblKpiLow.Text = $"{low.Rows.Count} Flagged";
                lblSalesSummary.Text = $"Total Gross Sales: ৳ {totRev:N2}   |   Total Platform Commission Earned: ৳ {totComm:N2}   |   Active Providers: {provs.Rows.Count}";

                dgvRecent.DataSource = _mktRepo.GetRecentPlatformBookings();
                dgvProviders.DataSource = provs;
                dgvUsers.DataSource = _userRepo.GetAllUsers();
                dgvSales.DataSource = sales;
                dgvLowRated.DataSource = low;
                dgvCategories.DataSource = _mktRepo.GetAllCategories();
                dgvReviews.DataSource = _mktRepo.GetAllReviews();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }
    }
}
