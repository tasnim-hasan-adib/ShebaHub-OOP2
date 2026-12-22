using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ShebaHub.DAL;
using ShebaHub.Models;

namespace ShebaHub.UI
{
    public partial class frmAdminDashboard : Form
    {
        private readonly AdminUser _user;
        private readonly MarketplaceRepository _repo = new MarketplaceRepository();
        private readonly UserRepository _userRepo = new UserRepository();

        private Panel pDash, pCrud, pJobs, pSlots, pEarn, pReviews, pProfile;
        private Button[] navBtns;
        private Label lblKpiSvc, lblKpiJobs, lblKpiLow, lblKpiEarn, lblSvcError;
        private Label lblGrossSales, lblPlatformFee, lblNetEarn, lblRevSummary;
        private DataGridView dgvDashSvc, dgvServices, dgvOpenJobs, dgvMyBids, dgvSlots, dgvEarnings, dgvOffers, dgvReviews;
        private TextBox txtSvcTitle, txtSvcPrice, txtSvcSlots, txtSvcDesc;

        private void lblKpiVal2_Click(object sender, EventArgs e)
        {

        }

        private void btnNav2_Click(object sender, EventArgs e)
        {

        }

        private void btnNav6_Click(object sender, EventArgs e)
        {

        }

        private void kpiCard2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblRoleBadge_Click(object sender, EventArgs e)
        {

        }

        private void btnNav1_Click(object sender, EventArgs e)
        {

        }

        private TextBox txtSlotQty, txtSlotMin, txtProfName, txtProfBiz, txtProfPhone, txtProfAddr;
        private ComboBox cmbCat, cmbJobAreaFilter, cmbProfArea;

        public frmAdminDashboard()
        {
            InitializeComponent();
        }

        public frmAdminDashboard(AdminUser user)
        {
            InitializeComponent();
            _user = user;
            Text = $"ShebaHub (.NET Framework 4.8) — {_user.BusinessName}";
            Size = new Size(1200, 740);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UiTheme.PageBg;
            DoubleBuffered = true;
            MinimumSize = new Size(880, 560);
            Controls.Clear();
            BuildUi();
            LoadData();
            SwitchView(0);
        }

        private void BuildUi()
        {
            var sidebar = new Panel { Dock = DockStyle.Left, Width = 230, BackColor = UiTheme.SidebarBg, Padding = new Padding(14), AutoScroll = true, AutoScrollMinSize = new Size(200, 680) };
            var lblBrand = new Label { Text = "ShebaHub", ForeColor = Color.White, Font = new Font("Segoe UI", 20f, FontStyle.Bold), Location = new Point(16, 18), AutoSize = true };
            var lblRole = UiTheme.CreatePill("ADMIN (PROVIDER)", UiTheme.AdminAmber, Color.White, 18, 58);

            string[] names = { "Dashboard", "Service CRUD", "Open Jobs & Bids", "Slot Capacity", "Earnings & Offers", "Customer Reviews", "My Profile" };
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

            BuildDashPanel();
            BuildCrudPanel();
            BuildOpenJobsPanel();
            BuildSlotCapacityPanel();
            BuildEarningsOffersPanel();
            BuildReviewsPanel();
            BuildProfilePanel();
        }

        private void SwitchView(int idx)
        {
            Panel[] panels = { pDash, pCrud, pJobs, pSlots, pEarn, pReviews, pProfile };
            for (int i = 0; i < panels.Length; i++)
            {
                panels[i].Visible = (i == idx);
                navBtns[i].BackColor = (i == idx) ? UiTheme.PrimaryBlue : UiTheme.SidebarBg;
                navBtns[i].ForeColor = (i == idx) ? Color.White : Color.FromArgb(203, 213, 225);
            }
        }

        private void AddHeader(Panel target, string title, bool showBack = true, Control badge = null)
        {
            var top = new Panel { Dock = DockStyle.Top, Height = 48 };
            top.Controls.Add(new Label { Text = title, Font = UiTheme.TitleFont, ForeColor = UiTheme.TextDark, AutoSize = true, Location = new Point(0, 6) });
            if (badge != null)
            {
                badge.Location = new Point(695, 10);
                badge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                top.Controls.Add(badge);
            }
            if (showBack)
            {
                var btnBack = UiTheme.CreateButton("← Back", Color.White, 100, 32, UiTheme.TextDark);
                btnBack.FlatAppearance.BorderSize = 1;
                btnBack.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
                btnBack.Location = new Point(812, 6);
                btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                btnBack.Click += (s, e) => SwitchView(0);
                top.Controls.Add(btnBack);
            }
            target.Controls.Add(top);
        }

        private Label AddKpi(Panel parent, string lbl, int x, Color c, int w = 216)
        {
            var card = UiTheme.CreateCard(x, 60, w, 88);
            card.Controls.Add(new Label { Text = lbl.ToUpper(), Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = UiTheme.TextMuted, Location = new Point(16, 14), AutoSize = true });
            var v = new Label { Text = "—", Font = new Font("Segoe UI", 16f, FontStyle.Bold), ForeColor = c, Location = new Point(16, 40), AutoSize = true };
            card.Controls.Add(v);
            parent.Controls.Add(card);
            return v;
        }

        private void BuildDashPanel()
        {
            pDash = UiTheme.CreateScrollPage();
            var isoBadge = UiTheme.CreatePill($"Data Isolated: ProviderId = {_user.ProviderId}", Color.FromArgb(220, 252, 231), Color.FromArgb(22, 101, 52), 695, 10);
            AddHeader(pDash, $"{_user.BusinessName} — Provider Workspace", false, isoBadge);

            lblKpiSvc = AddKpi(pDash, "Active Services", 0, UiTheme.TextDark);
            lblKpiJobs = AddKpi(pDash, "Available Open Jobs", 232, UiTheme.PrimaryBlue);
            lblKpiLow = AddKpi(pDash, "Low-Slot Alerts", 464, UiTheme.SuperAdminRed);
            lblKpiEarn = AddKpi(pDash, "Net Earnings", 696, UiTheme.CustomerGreen);

            var cardTable = UiTheme.CreateCard(0, 164, 912, 470);
            cardTable.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cardTable.Controls.Add(new Label { Text = "Today's Scheduled Bookings & Low-Slot Warnings", Font = UiTheme.SubTitleFont, ForeColor = UiTheme.TextDark, Location = new Point(16, 14), AutoSize = true });
            dgvDashSvc = new DataGridView { Location = new Point(16, 46), Size = new Size(880, 408), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            UiTheme.StyleGrid(dgvDashSvc);
            cardTable.Controls.Add(dgvDashSvc);
            pDash.Controls.Add(cardTable);
            contentHost.Controls.Add(pDash);
        }

        private void BuildCrudPanel()
        {
            pCrud = UiTheme.CreateScrollPage();
            AddHeader(pCrud, "Manage My Services & Packages (CRUD)");

            var formCard = UiTheme.CreateCard(0, 56, 372, 575);
            formCard.Controls.Add(new Label { Text = "Service Title *", Location = new Point(16, 18), AutoSize = true, Font = UiTheme.SmallBold });
            txtSvcTitle = new TextBox { Location = new Point(16, 40), Width = 338, Font = UiTheme.BodyFont };

            formCard.Controls.Add(new Label { Text = "Category *", Location = new Point(16, 80), AutoSize = true, Font = UiTheme.SmallBold });
            cmbCat = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(16, 102), Width = 338, Font = UiTheme.BodyFont };

            formCard.Controls.Add(new Label { Text = "Base Price (BDT) *", Location = new Point(16, 142), AutoSize = true, Font = UiTheme.SmallBold });
            txtSvcPrice = new TextBox { Location = new Point(16, 164), Width = 160, Font = UiTheme.BodyFont };

            formCard.Controls.Add(new Label { Text = "Daily Slots *", Location = new Point(194, 142), AutoSize = true, Font = UiTheme.SmallBold });
            txtSvcSlots = new TextBox { Location = new Point(194, 164), Width = 160, Font = UiTheme.BodyFont };

            formCard.Controls.Add(new Label { Text = "Description", Location = new Point(16, 206), AutoSize = true, Font = UiTheme.SmallBold });
            txtSvcDesc = new TextBox { Location = new Point(16, 228), Width = 338, Height = 80, Multiline = true, Font = UiTheme.BodyFont };

            lblSvcError = new Label { ForeColor = UiTheme.SuperAdminRed, Font = UiTheme.SmallBold, Location = new Point(16, 318), Size = new Size(338, 36) };

            var btnAdd = UiTheme.CreateButton("Add", UiTheme.PrimaryBlue, 104, 38); btnAdd.Location = new Point(16, 368); btnAdd.Click += BtnAddService_Click;
            var btnUpd = UiTheme.CreateButton("Update", UiTheme.AdminAmber, 104, 38); btnUpd.Location = new Point(133, 368); btnUpd.Click += BtnUpdateService_Click;
            var btnDel = UiTheme.CreateButton("Delete", UiTheme.SuperAdminRed, 104, 38); btnDel.Location = new Point(250, 368);
            btnDel.Click += (s, e) =>
            {
                if (dgvServices.SelectedRows.Count == 0) return;
                _repo.DeleteService(Convert.ToInt32(dgvServices.SelectedRows[0].Cells["ServiceId"].Value), _user.ProviderId);
                LoadData();
            };

            formCard.Controls.AddRange(new Control[] { txtSvcTitle, cmbCat, txtSvcPrice, txtSvcSlots, txtSvcDesc, lblSvcError, btnAdd, btnUpd, btnDel });

            var tblCard = UiTheme.CreateCard(388, 56, 524, 575);
            tblCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvServices = new DataGridView { Location = new Point(12, 12), Size = new Size(500, 550), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            UiTheme.StyleGrid(dgvServices);
            dgvServices.SelectionChanged += (s, e) =>
            {
                if (dgvServices.SelectedRows.Count == 0) return;
                var row = dgvServices.SelectedRows[0];
                txtSvcTitle.Text = row.Cells["ServiceTitle"].Value?.ToString() ?? "";
                txtSvcPrice.Text = row.Cells["BasePrice"].Value?.ToString() ?? "";
                txtSvcSlots.Text = row.Cells["DailySlots"].Value?.ToString() ?? "";
                txtSvcDesc.Text = row.Cells["Description"].Value?.ToString() ?? "";
            };
            tblCard.Controls.Add(dgvServices);
            pCrud.Controls.AddRange(new Control[] { formCard, tblCard });
            contentHost.Controls.Add(pCrud);
        }

        private void BuildOpenJobsPanel()
        {
            pJobs = UiTheme.CreateScrollPage();
            AddHeader(pJobs, "Open Jobs Marketplace — Browse & Submit Bid");

            var bar = UiTheme.CreateCard(0, 56, 912, 52);
            bar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            bar.Controls.Add(new Label { Text = "Filter by Area:", Location = new Point(14, 16), AutoSize = true, Font = UiTheme.SmallBold });
            cmbJobAreaFilter = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(112, 13), Width = 160, Font = UiTheme.BodyFont };
            cmbJobAreaFilter.Items.AddRange(new object[] { "All", "Mirpur", "Dhanmondi", "Gulshan", "Banani", "Uttara", "Bashundhara", "Mohammadpur" });
            cmbJobAreaFilter.SelectedIndex = 0;
            cmbJobAreaFilter.SelectedIndexChanged += (s, e) => dgvOpenJobs.DataSource = _repo.GetOpenJobs(cmbJobAreaFilter.SelectedItem.ToString());

            var btnOpenBidModal = UiTheme.CreateButton("Submit Bid on Selected Job", UiTheme.AdminAmber, 225, 32);
            btnOpenBidModal.Location = new Point(670, 10);
            btnOpenBidModal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOpenBidModal.Click += BtnOpenBidModal_Click;
            bar.Controls.AddRange(new Control[] { cmbJobAreaFilter, btnOpenBidModal });

            var jobsCard = UiTheme.CreateCard(0, 120, 912, 265);
            jobsCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            jobsCard.Controls.Add(new Label { Text = "Available Customer Open Jobs", Font = UiTheme.SubTitleFont, Location = new Point(14, 12), AutoSize = true });
            dgvOpenJobs = new DataGridView { Location = new Point(14, 42), Size = new Size(884, 210), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            UiTheme.StyleGrid(dgvOpenJobs);
            jobsCard.Controls.Add(dgvOpenJobs);

            var myBidsCard = UiTheme.CreateCard(0, 398, 912, 232);
            myBidsCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            myBidsCard.Controls.Add(new Label { Text = "My Submitted Bids & Status", Font = UiTheme.SubTitleFont, Location = new Point(14, 12), AutoSize = true });
            dgvMyBids = new DataGridView { Location = new Point(14, 42), Size = new Size(884, 178), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            UiTheme.StyleGrid(dgvMyBids);
            myBidsCard.Controls.Add(dgvMyBids);

            pJobs.Controls.AddRange(new Control[] { bar, jobsCard, myBidsCard });
            contentHost.Controls.Add(pJobs);
        }

        private void BtnOpenBidModal_Click(object sender, EventArgs e)
        {
            if (dgvOpenJobs.SelectedRows.Count == 0) { MessageBox.Show("Select an Open Job first."); return; }
            int jobId = Convert.ToInt32(dgvOpenJobs.SelectedRows[0].Cells["JobId"].Value);
            string jobTitle = dgvOpenJobs.SelectedRows[0].Cells["JobTitle"].Value.ToString();

            using (var modal = new Form { Text = $"Submit Bid Modal — Job #{jobId}", Size = new Size(460, 330), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, BackColor = Color.FromArgb(255, 251, 235) })
            {
                modal.Controls.Add(new Label { Text = jobTitle, Font = UiTheme.SubTitleFont, Location = new Point(20, 16), Size = new Size(410, 28) });
                modal.Controls.Add(new Label { Text = "Bid Amount (BDT):", Location = new Point(20, 55), AutoSize = true, Font = UiTheme.SmallBold });
                var tbAmt = new TextBox { Location = new Point(20, 76), Width = 180, Font = UiTheme.BodyFont };
                modal.Controls.Add(new Label { Text = "Est. Hours:", Location = new Point(220, 55), AutoSize = true, Font = UiTheme.SmallBold });
                var tbHrs = new TextBox { Location = new Point(220, 76), Width = 180, Font = UiTheme.BodyFont };
                modal.Controls.Add(new Label { Text = "Proposal Note:", Location = new Point(20, 115), AutoSize = true, Font = UiTheme.SmallBold });
                var tbNote = new TextBox { Location = new Point(20, 136), Width = 380, Height = 70, Multiline = true, Font = UiTheme.BodyFont };

                var btnSend = UiTheme.CreateButton("Send Bid", UiTheme.PrimaryBlue, 140, 36);
                btnSend.Location = new Point(260, 224);
                btnSend.Click += (s2, e2) =>
                {
                    if (!decimal.TryParse(tbAmt.Text, out decimal amt) || amt <= 0 || !int.TryParse(tbHrs.Text, out int hrs) || hrs <= 0 || string.IsNullOrWhiteSpace(tbNote.Text))
                    {
                        MessageBox.Show("Enter valid Bid Amount (>0), Hours (>0), and Proposal Note.");
                        return;
                    }
                    _repo.SubmitBid(jobId, _user.ProviderId, amt, hrs, tbNote.Text.Trim());
                    MessageBox.Show("Bid submitted!");
                    modal.Close();
                    LoadData();
                };
                modal.Controls.AddRange(new Control[] { tbAmt, tbHrs, tbNote, btnSend });
                modal.ShowDialog(this);
            }
        }

        private void BuildSlotCapacityPanel()
        {
            pSlots = UiTheme.CreateScrollPage();
            AddHeader(pSlots, "Manage Daily Service Slot Capacity");

            var bar = UiTheme.CreateCard(0, 56, 912, 54);
            bar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            bar.Controls.Add(new Label { Text = "New Daily Slots:", Location = new Point(14, 17), AutoSize = true, Font = UiTheme.SmallBold });
            txtSlotQty = new TextBox { Location = new Point(125, 14), Width = 80, Font = UiTheme.BodyFont, Text = "6" };
            bar.Controls.Add(new Label { Text = "Min Alert Threshold:", Location = new Point(225, 17), AutoSize = true, Font = UiTheme.SmallBold });
            txtSlotMin = new TextBox { Location = new Point(360, 14), Width = 80, Font = UiTheme.BodyFont, Text = "2" };

            var btnSaveSlots = UiTheme.CreateButton("Update Selected Slots", UiTheme.PrimaryBlue, 190, 32);
            btnSaveSlots.Location = new Point(460, 11);
            btnSaveSlots.Click += (s, e) =>
            {
                if (dgvSlots.SelectedRows.Count == 0) return;
                if (!int.TryParse(txtSlotQty.Text, out int qty) || qty < 0 || !int.TryParse(txtSlotMin.Text, out int minA) || minA < 0)
                {
                    MessageBox.Show("Slots and Min Alert must be >= 0.");
                    return;
                }
                int sid = Convert.ToInt32(dgvSlots.SelectedRows[0].Cells["ServiceId"].Value);
                _repo.UpdateServiceSlots(sid, _user.ProviderId, qty, minA);
                LoadData();
            };
            bar.Controls.AddRange(new Control[] { txtSlotQty, txtSlotMin, btnSaveSlots });

            var tblCard = UiTheme.CreateCard(0, 122, 912, 510);
            tblCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSlots = new DataGridView { Location = new Point(12, 12), Size = new Size(888, 486), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            UiTheme.StyleGrid(dgvSlots);
            tblCard.Controls.Add(dgvSlots);

            pSlots.Controls.AddRange(new Control[] { bar, tblCard });
            contentHost.Controls.Add(pSlots);
        }

        private void BuildEarningsOffersPanel()
        {
            pEarn = UiTheme.CreateScrollPage();
            AddHeader(pEarn, "My Earnings Report & Promotional Offers");

            lblGrossSales = AddKpi(pEarn, "Gross Sales", 0, UiTheme.TextDark, 292);
            lblPlatformFee = AddKpi(pEarn, "Platform Fee (10%)", 310, UiTheme.SuperAdminRed, 292);
            lblNetEarn = AddKpi(pEarn, "Net Provider Earnings", 620, UiTheme.CustomerGreen, 292);

            var card = UiTheme.CreateCard(0, 164, 912, 470);
            card.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            card.Controls.Add(new Label { Text = "Order Earnings Breakdown & Active Discount Offers", Font = UiTheme.SubTitleFont, Location = new Point(16, 14), AutoSize = true });

            var btnNewOffer = UiTheme.CreateButton("+ Create Discount Offer", UiTheme.AdminAmber, 185, 32);
            btnNewOffer.Location = new Point(560, 10);
            btnNewOffer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNewOffer.Click += BtnNewOffer_Click;

            var btnDelOffer = UiTheme.CreateButton("Delete Offer", UiTheme.SuperAdminRed, 130, 32);
            btnDelOffer.Location = new Point(756, 10);
            btnDelOffer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelOffer.Click += (s, e) =>
            {
                if (dgvOffers.SelectedRows.Count == 0) return;
                _repo.DeleteOffer(Convert.ToInt32(dgvOffers.SelectedRows[0].Cells["OfferId"].Value));
                LoadData();
            };

            dgvEarnings = new DataGridView { Location = new Point(16, 52), Size = new Size(880, 210), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            UiTheme.StyleGrid(dgvEarnings);
            dgvOffers = new DataGridView { Location = new Point(16, 276), Size = new Size(880, 180), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            UiTheme.StyleGrid(dgvOffers);
            card.Controls.AddRange(new Control[] { btnNewOffer, btnDelOffer, dgvEarnings, dgvOffers });

            pEarn.Controls.Add(card);
            contentHost.Controls.Add(pEarn);
        }

        private void BtnNewOffer_Click(object sender, EventArgs e)
        {
            var svcs = _repo.GetProviderServices(_user.ProviderId);
            if (svcs.Rows.Count == 0) { MessageBox.Show("Add a service first before creating an offer."); return; }

            using (var modal = new Form { Text = "Create Promotional Discount Offer", Size = new Size(440, 290), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, BackColor = Color.White })
            {
                modal.Controls.Add(new Label { Text = "Select Service:", Location = new Point(20, 18), AutoSize = true, Font = UiTheme.SmallBold });
                var cmbSvc = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(20, 40), Width = 380, DataSource = svcs, DisplayMember = "ServiceTitle", ValueMember = "ServiceId" };

                modal.Controls.Add(new Label { Text = "Offer Title:", Location = new Point(20, 78), AutoSize = true, Font = UiTheme.SmallBold });
                var tbTitle = new TextBox { Location = new Point(20, 100), Width = 240, Text = "Winter Special 15% Off" };

                modal.Controls.Add(new Label { Text = "Discount %:", Location = new Point(280, 78), AutoSize = true, Font = UiTheme.SmallBold });
                var tbPct = new TextBox { Location = new Point(280, 100), Width = 120, Text = "15" };

                var btnSave = UiTheme.CreateButton("Publish Offer", UiTheme.AdminAmber, 150, 36);
                btnSave.Location = new Point(250, 165);
                btnSave.Click += (s2, e2) =>
                {
                    if (string.IsNullOrWhiteSpace(tbTitle.Text) || !decimal.TryParse(tbPct.Text, out decimal pct) || pct <= 0 || pct > 90)
                    {
                        MessageBox.Show("Enter valid Offer Title and Discount % (1-90).");
                        return;
                    }
                    _repo.CreateOffer(Convert.ToInt32(cmbSvc.SelectedValue), tbTitle.Text.Trim(), pct, DateTime.Today, DateTime.Today.AddDays(14));
                    MessageBox.Show("Promotional Offer published!");
                    modal.Close();
                    LoadData();
                };
                modal.Controls.AddRange(new Control[] { cmbSvc, tbTitle, tbPct, btnSave });
                modal.ShowDialog(this);
            }
        }

        private void BuildReviewsPanel()
        {
            pReviews = UiTheme.CreateScrollPage();
            AddHeader(pReviews, $"Customer Reviews — {_user.BusinessName}");

            var sumCard = UiTheme.CreateCard(0, 56, 912, 52, Color.FromArgb(255, 251, 235), Color.FromArgb(253, 230, 138));
            sumCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblRevSummary = new Label { Text = "Average Rating: —", Font = UiTheme.SubTitleFont, ForeColor = UiTheme.AdminAmber, Location = new Point(16, 14), AutoSize = true };
            sumCard.Controls.Add(lblRevSummary);

            var tblCard = UiTheme.CreateCard(0, 120, 912, 512);
            tblCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReviews = new DataGridView { Location = new Point(12, 12), Size = new Size(888, 488), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            UiTheme.StyleGrid(dgvReviews);
            tblCard.Controls.Add(dgvReviews);

            pReviews.Controls.AddRange(new Control[] { sumCard, tblCard });
            contentHost.Controls.Add(pReviews);
        }

        private void BuildProfilePanel()
        {
            pProfile = UiTheme.CreateScrollPage();
            AddHeader(pProfile, "My Provider Profile");

            var card = UiTheme.CreateCard(0, 56, 540, 440);
            card.Controls.Add(new Label { Text = "Owner Full Name", Location = new Point(22, 20), AutoSize = true, Font = UiTheme.SmallBold });
            txtProfName = new TextBox { Location = new Point(22, 42), Width = 490, Font = UiTheme.BodyFont, Text = _user.FullName };

            card.Controls.Add(new Label { Text = "Business Name", Location = new Point(22, 86), AutoSize = true, Font = UiTheme.SmallBold });
            txtProfBiz = new TextBox { Location = new Point(22, 108), Width = 490, Font = UiTheme.BodyFont, Text = _user.BusinessName };

            card.Controls.Add(new Label { Text = "Contact Phone", Location = new Point(22, 152), AutoSize = true, Font = UiTheme.SmallBold });
            txtProfPhone = new TextBox { Location = new Point(22, 174), Width = 490, Font = UiTheme.BodyFont, Text = _user.Phone };

            card.Controls.Add(new Label { Text = "Street Address", Location = new Point(22, 218), AutoSize = true, Font = UiTheme.SmallBold });
            txtProfAddr = new TextBox { Location = new Point(22, 240), Width = 490, Font = UiTheme.BodyFont, Text = _user.Address };

            card.Controls.Add(new Label { Text = "Service Area", Location = new Point(22, 284), AutoSize = true, Font = UiTheme.SmallBold });
            cmbProfArea = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(22, 306), Width = 490, Font = UiTheme.BodyFont };
            cmbProfArea.Items.AddRange(new object[] { "Mirpur", "Dhanmondi", "Gulshan", "Banani", "Uttara", "Bashundhara", "Mohammadpur" });
            cmbProfArea.SelectedItem = cmbProfArea.Items.Contains(_user.Area) ? _user.Area : "Mirpur";

            var btnSave = UiTheme.CreateButton("Save Profile", UiTheme.PrimaryBlue, 170, 38);
            btnSave.Location = new Point(342, 370);
            btnSave.Click += (s, e) =>
            {
                string area = cmbProfArea.SelectedItem.ToString();
                _userRepo.UpdateUserProfile(_user.UserId, txtProfName.Text.Trim(), txtProfPhone.Text.Trim(), txtProfAddr.Text.Trim(), area);
                _userRepo.UpdateProviderDetails(_user.ProviderId, txtProfBiz.Text.Trim(), area, txtProfPhone.Text.Trim());
                _user.FullName = txtProfName.Text.Trim();
                _user.BusinessName = txtProfBiz.Text.Trim();
                _user.Phone = txtProfPhone.Text.Trim();
                _user.Address = txtProfAddr.Text.Trim();
                _user.Area = area;
                MessageBox.Show("Provider profile updated!");
            };
            card.Controls.AddRange(new Control[] { txtProfName, txtProfBiz, txtProfPhone, txtProfAddr, cmbProfArea, btnSave });
            pProfile.Controls.Add(card);
            contentHost.Controls.Add(pProfile);
        }

        private void BtnAddService_Click(object sender, EventArgs e)
        {
            lblSvcError.Text = "";
            if (string.IsNullOrWhiteSpace(txtSvcTitle.Text) || !decimal.TryParse(txtSvcPrice.Text, out decimal price) || price <= 0 || !int.TryParse(txtSvcSlots.Text, out int slots) || slots < 0)
            {
                lblSvcError.Text = "✕ Title required, Base Price must be > 0, Slots >= 0.";
                return;
            }
            _repo.AddService(_user.ProviderId, Convert.ToInt32(cmbCat.SelectedValue), txtSvcTitle.Text.Trim(), price, slots, 2, txtSvcDesc.Text.Trim());
            LoadData();
        }

        private void BtnUpdateService_Click(object sender, EventArgs e)
        {
            lblSvcError.Text = "";
            if (dgvServices.SelectedRows.Count == 0) return;
            if (string.IsNullOrWhiteSpace(txtSvcTitle.Text) || !decimal.TryParse(txtSvcPrice.Text, out decimal price) || price <= 0 || !int.TryParse(txtSvcSlots.Text, out int slots) || slots < 0)
            {
                lblSvcError.Text = "✕ Title required, Base Price > 0, Slots >= 0.";
                return;
            }
            _repo.UpdateService(Convert.ToInt32(dgvServices.SelectedRows[0].Cells["ServiceId"].Value), _user.ProviderId, txtSvcTitle.Text.Trim(), price, slots, txtSvcDesc.Text.Trim());
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                cmbCat.DisplayMember = "CategoryName";
                cmbCat.ValueMember = "CategoryId";
                cmbCat.DataSource = _repo.GetCategories();

                var svcs = _repo.GetProviderServices(_user.ProviderId);
                var jobs = _repo.GetOpenJobs();
                var earn = _repo.GetProviderEarnings(_user.ProviderId);
                var revs = _repo.GetProviderReviews(_user.ProviderId);

                int lowCount = 0;
                foreach (DataRow r in svcs.Rows)
                    if (Convert.ToInt32(r["DailySlots"]) < Convert.ToInt32(r["MinSlotsAlert"])) lowCount++;

                decimal gross = 0, net = 0;
                foreach (DataRow r in earn.Rows)
                {
                    gross += Convert.ToDecimal(r["Subtotal"]);
                    net += Convert.ToDecimal(r["NetEarned"]);
                }
                decimal fee = gross - net;

                double avg = 0;
                if (revs.Rows.Count > 0)
                {
                    double sum = 0;
                    foreach (DataRow r in revs.Rows) sum += Convert.ToDouble(r["Rating"]);
                    avg = sum / revs.Rows.Count;
                }

                lblKpiSvc.Text = svcs.Rows.Count.ToString();
                lblKpiJobs.Text = jobs.Rows.Count.ToString();
                lblKpiLow.Text = $"{lowCount} Service(s)";
                lblKpiEarn.Text = $"৳ {net:N0}";

                lblGrossSales.Text = $"৳ {gross:N0}";
                lblPlatformFee.Text = $"- ৳ {fee:N0}";
                lblNetEarn.Text = $"৳ {net:N0}";
                lblRevSummary.Text = $"Average Rating: {avg:0.0} ★   ({revs.Rows.Count} Total Customer Reviews)";

                dgvDashSvc.DataSource = svcs;
                dgvServices.DataSource = svcs;
                dgvSlots.DataSource = svcs;
                dgvOpenJobs.DataSource = jobs;
                dgvMyBids.DataSource = _repo.GetProviderBids(_user.ProviderId);
                dgvEarnings.DataSource = earn;
                dgvOffers.DataSource = _repo.GetProviderOffers(_user.ProviderId);
                dgvReviews.DataSource = revs;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }
    }
}
