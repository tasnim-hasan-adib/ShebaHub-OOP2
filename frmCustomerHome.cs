using ShebaHub.DAL;
using ShebaHub.Models;
using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace ShebaHub.UI
{
    public partial class frmCustomerHome : Form
    {
        private readonly CustomerUser _user;
        private readonly MarketplaceRepository _repo = new MarketplaceRepository();
        private readonly UserRepository _userRepo = new UserRepository();

        private Panel pBrowse, pJobs, pCart, pCheckout, pOrders, pOffers, pProfile;
        private Button[] navBtns;
        private FlowLayoutPanel flpCards;
        private DataGridView dgvJobs, dgvCart, dgvCheckoutItems, dgvOrders, dgvOrderItems, dgvOffers;
        private TextBox txtSearch, txtJobTitle, txtJobDesc, txtBudgetMin, txtBudgetMax, txtServiceAddr;
        private TextBox txtProfName, txtProfPhone, txtProfAddr;
        private ComboBox cmbCat, cmbPrice, cmbArea, cmbRating, cmbPayMethod, cmbJobCat, cmbJobArea, cmbProfArea;
        private DateTimePicker dtpJobDate;
        private Label lblCartTotal, lblPayableTotal, lblInvoiceTitle, lblInvoiceMeta, lblGrandTotal;
        private decimal _currentCartTotal = 0;
        private int _lastOrderId = 0;

        public frmCustomerHome()
        {
            InitializeComponent();
        }

        public frmCustomerHome(CustomerUser user)
        {
            _user = user;
            Text = $"ShebaHub (.NET Framework 4.8) — {_user.FullName}";
            Size = new Size(1200, 740);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UiTheme.PageBg;
            DoubleBuffered = true;
            MinimumSize = new Size(880, 560);
            InitializeComponent();
            Controls.Clear();
            BuildUi();
            LoadAll();
            SwitchView(0);
        }

        private void BuildUi()
        {
            var sidebar = new Panel { Dock = DockStyle.Left, Width = 230, BackColor = UiTheme.SidebarBg, Padding = new Padding(14), AutoScroll = true, AutoScrollMinSize = new Size(200, 680) };
            var lblBrand = new Label { Text = "ShebaHub", ForeColor = Color.White, Font = new Font("Segoe UI", 20f, FontStyle.Bold), Location = new Point(16, 18), AutoSize = true };
            var lblRole = UiTheme.CreatePill("CUSTOMER", UiTheme.CustomerGreen, Color.White, 18, 58);

            string[] names = { "Browse Services", "Post Open Job", "My Cart", "Order History", "Special Offers", "My Profile" };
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

            BuildBrowsePanel();
            BuildJobsPanel();
            BuildCartPanel();
            BuildCheckoutPanel();
            BuildOrdersPanel();
            BuildOffersPanel();
            BuildProfilePanel();
        }

        private void SwitchView(int idx)
        {
            Panel[] panels = { pBrowse, pJobs, pCart, pOrders, pOffers, pProfile };
            pCheckout.Visible = false;
            for (int i = 0; i < panels.Length; i++)
            {
                panels[i].Visible = (i == idx);
                navBtns[i].BackColor = (i == idx) ? UiTheme.PrimaryBlue : UiTheme.SidebarBg;
                navBtns[i].ForeColor = (i == idx) ? Color.White : Color.FromArgb(203, 213, 225);
            }
        }

        private void ShowCheckoutView()
        {
            Panel[] panels = { pBrowse, pJobs, pCart, pOrders, pOffers, pProfile };
            foreach (var p in panels) p.Visible = false;
            for (int i = 0; i < navBtns.Length; i++)
            {
                navBtns[i].BackColor = (i == 2) ? UiTheme.PrimaryBlue : UiTheme.SidebarBg;
                navBtns[i].ForeColor = (i == 2) ? Color.White : Color.FromArgb(203, 213, 225);
            }
            pCheckout.Visible = true;
            RefreshCheckoutPreview();
        }

        private void AddHeader(Panel target, string title, string backText = "← Back to Browse", Action onBack = null)
        {
            var top = new Panel { Dock = DockStyle.Top, Height = 46 };
            top.Controls.Add(new Label { Text = title, Font = UiTheme.TitleFont, ForeColor = UiTheme.TextDark, AutoSize = true, Location = new Point(0, 4) });
            if (onBack != null)
            {
                var btnBack = UiTheme.CreateButton(backText, Color.White, 160, 32, UiTheme.TextDark);
                btnBack.FlatAppearance.BorderSize = 1;
                btnBack.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
                btnBack.Location = new Point(752, 4);
                btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                btnBack.Click += (s, e) => onBack();
                top.Controls.Add(btnBack);
            }
            target.Controls.Add(top);
        }

        private void BuildBrowsePanel()
        {
            pBrowse = UiTheme.CreateScrollPage();
            pBrowse.Controls.Add(new Label { Text = "Find Trusted Freelancers & Home Services", Font = UiTheme.TitleFont, ForeColor = UiTheme.TextDark, AutoSize = true, Location = new Point(0, 4) });
            var btnQuickJob = UiTheme.CreateButton("Post an Open Job", UiTheme.CustomerGreen, 165, 34);
            btnQuickJob.Location = new Point(747, 4);
            btnQuickJob.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnQuickJob.Click += (s, e) => SwitchView(1);

            var filterBar = UiTheme.CreateCard(0, 48, 912, 52);
            filterBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            txtSearch = new TextBox { Location = new Point(12, 13), Width = 195, Font = UiTheme.BodyFont };
            cmbCat = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(216, 13), Width = 148, Font = UiTheme.BodyFont };
            cmbPrice = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(372, 13), Width = 122, Font = UiTheme.BodyFont };
            cmbPrice.Items.AddRange(new object[] { "Max ৳10,000", "Max ৳3,000", "Max ৳1,500" });
            cmbPrice.SelectedIndex = 0;

            cmbArea = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(502, 13), Width = 120, Font = UiTheme.BodyFont };
            cmbArea.Items.AddRange(new object[] { "All", "Mirpur", "Dhanmondi", "Gulshan", "Banani", "Uttara", "Bashundhara", "Mohammadpur" });
            cmbArea.SelectedIndex = 0;

            cmbRating = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(630, 13), Width = 92, Font = UiTheme.BodyFont };
            cmbRating.Items.AddRange(new object[] { "All ★", "4 ★ +", "4.5 ★ +" });
            cmbRating.SelectedIndex = 0;

            var btnFilter = UiTheme.CreateButton("Filter", UiTheme.PrimaryBlue, 85, 30);
            btnFilter.Location = new Point(732, 11);
            btnFilter.Click += (s, e) => ApplyFilter();

            var btnClear = UiTheme.CreateButton("Reset", Color.White, 75, 30, UiTheme.TextDark);
            btnClear.FlatAppearance.BorderSize = 1;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnClear.Location = new Point(824, 11);
            btnClear.Click += (s, e) =>
            {
                txtSearch.Clear();
                cmbCat.SelectedIndex = 0;
                cmbPrice.SelectedIndex = 0;
                cmbArea.SelectedIndex = 0;
                cmbRating.SelectedIndex = 0;
                ApplyFilter();
            };

            filterBar.Controls.AddRange(new Control[] { txtSearch, cmbCat, cmbPrice, cmbArea, cmbRating, btnFilter, btnClear });

            flpCards = new FlowLayoutPanel
            {
                Location = new Point(0, 112),
                Size = new Size(920, 520),
                AutoScroll = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            pBrowse.Controls.AddRange(new Control[] { btnQuickJob, filterBar, flpCards });
            contentHost.Controls.Add(pBrowse);
        }

        private void ApplyFilter()
        {
            decimal maxP = cmbPrice.SelectedIndex == 1 ? 3000 : (cmbPrice.SelectedIndex == 2 ? 1500 : 10000);
            double minR = cmbRating.SelectedIndex == 1 ? 4.0 : (cmbRating.SelectedIndex == 2 ? 4.5 : 0.0);
            DataTable dt = _repo.SearchServices(txtSearch.Text.Trim(), cmbCat.SelectedItem?.ToString() ?? "All", maxP, cmbArea.SelectedItem.ToString(), minR);

            flpCards.Controls.Clear();
            foreach (DataRow r in dt.Rows)
            {
                int sid = Convert.ToInt32(r["ServiceId"]);
                int pid = Convert.ToInt32(r["ProviderId"]);
                string title = r["ServiceTitle"].ToString();
                string desc = r["Description"]?.ToString() ?? "";
                string cat = r["CategoryName"].ToString();
                string prov = r["BusinessName"].ToString();
                string area = r["ServiceArea"].ToString();
                decimal price = Convert.ToDecimal(r["BasePrice"]);
                int slots = Convert.ToInt32(r["DailySlots"]);
                string rating = r["AvgRating"].ToString();

                var card = UiTheme.CreateCard(0, 0, 288, 212);
                card.Margin = new Padding(0, 0, 14, 14);
                card.Controls.Add(UiTheme.CreatePill(cat, Color.FromArgb(220, 252, 231), Color.FromArgb(22, 101, 52), 14, 14));
                card.Controls.Add(UiTheme.CreatePill($"{slots} slots", Color.FromArgb(239, 246, 255), UiTheme.PrimaryBlue, 200, 14));
                card.Controls.Add(new Label { Text = title, Font = UiTheme.SubTitleFont, ForeColor = UiTheme.TextDark, Location = new Point(14, 46), Size = new Size(260, 44) });
                card.Controls.Add(new Label { Text = $"by {prov} · {area} · {rating} ★", Font = new Font("Segoe UI", 8.5f), ForeColor = UiTheme.TextMuted, Location = new Point(14, 94), AutoSize = true });
                card.Controls.Add(new Label { Text = $"৳ {price:N0}", Font = new Font("Segoe UI", 15f, FontStyle.Bold), ForeColor = UiTheme.CustomerGreen, Location = new Point(14, 122), AutoSize = true });

                var btnBook = UiTheme.CreateButton("Details & Add to Cart", UiTheme.PrimaryBlue, 260, 34);
                btnBook.Location = new Point(14, 162);
                btnBook.Click += (s, e) => OpenServiceDetailsModal(sid, pid, title, desc, prov, area, price, slots, rating);
                card.Controls.Add(btnBook);

                flpCards.Controls.Add(card);
            }
        }

        private void OpenServiceDetailsModal(int sid, int pid, string title, string desc, string prov, string area, decimal price, int slots, string rating)
        {
            using (var modal = new Form { Text = $"frmServiceDetails — {title}", Size = new Size(700, 560), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, BackColor = UiTheme.PageBg, AutoScroll = true })
            {
                var topCard = UiTheme.CreateCard(18, 16, 646, 138);
                topCard.Controls.Add(new Label { Text = title, Font = UiTheme.TitleFont, Location = new Point(16, 12), Size = new Size(440, 32) });
                topCard.Controls.Add(new Label { Text = $"Provider: {prov} ({area}) · Rating: {rating} ★ · Available Slots: {slots}", Font = UiTheme.BodyFont, ForeColor = UiTheme.TextMuted, Location = new Point(16, 46), AutoSize = true });
                topCard.Controls.Add(new Label { Text = desc, Font = new Font("Segoe UI", 9f), ForeColor = UiTheme.TextDark, Location = new Point(16, 72), Size = new Size(420, 52) });
                topCard.Controls.Add(new Label { Text = $"৳ {price:N0}", Font = new Font("Segoe UI", 16f, FontStyle.Bold), ForeColor = UiTheme.CustomerGreen, Location = new Point(510, 14), AutoSize = true });

                var nudQty = new NumericUpDown { Minimum = 1, Maximum = Math.Max(1, slots), Value = 1, Location = new Point(458, 56), Width = 60, Font = UiTheme.BodyFont };
                var btnCart = UiTheme.CreateButton("+ Add Cart", UiTheme.CustomerGreen, 110, 32);
                btnCart.Location = new Point(524, 52);
                btnCart.Click += (s, e) => { _repo.AddToCart(_user.UserId, sid, (int)nudQty.Value); LoadCart(); MessageBox.Show("Added to Cart!"); modal.Close(); };
                topCard.Controls.AddRange(new Control[] { nudQty, btnCart });

                var revCard = UiTheme.CreateCard(18, 166, 646, 338);
                revCard.Controls.Add(new Label { Text = $"Customer Reviews ({rating} ★ Average)", Font = UiTheme.SubTitleFont, Location = new Point(16, 14), AutoSize = true });

                var dgvSvcRev = new DataGridView { Location = new Point(16, 44), Size = new Size(614, 165) };
                UiTheme.StyleGrid(dgvSvcRev);
                dgvSvcRev.DataSource = _repo.GetServiceReviews(sid);

                revCard.Controls.Add(new Label { Text = "Leave a Review:", Font = UiTheme.SmallBold, Location = new Point(16, 222), AutoSize = true });
                var cmbStars = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(16, 244), Width = 80 };
                cmbStars.Items.AddRange(new object[] { "5", "4", "3", "2", "1" });
                cmbStars.SelectedIndex = 0;
                var tbCmt = new TextBox { Location = new Point(106, 244), Width = 360, Height = 64, Multiline = true };
                var btnRev = UiTheme.CreateButton("Submit Review", UiTheme.PrimaryBlue, 152, 36);
                btnRev.Location = new Point(478, 244);
                btnRev.Click += (s, e) =>
                {
                    _repo.AddReview(_user.UserId, sid, pid, int.Parse(cmbStars.SelectedItem.ToString()), tbCmt.Text.Trim());
                    dgvSvcRev.DataSource = _repo.GetServiceReviews(sid);
                    tbCmt.Clear();
                    ApplyFilter();
                    MessageBox.Show("Review saved!");
                };
                revCard.Controls.AddRange(new Control[] { dgvSvcRev, cmbStars, tbCmt, btnRev });

                modal.Controls.AddRange(new Control[] { topCard, revCard });
                modal.ShowDialog(this);
            }
        }

        private void BuildJobsPanel()
        {
            pJobs = UiTheme.CreateScrollPage();
            AddHeader(pJobs, "Post an Open Job & Compare Freelancer Bids", "← Back to Browse", () => SwitchView(0));

            var formCard = UiTheme.CreateCard(0, 56, 344, 575);
            formCard.Controls.Add(new Label { Text = "Job Title *", Location = new Point(16, 16), AutoSize = true, Font = UiTheme.SmallBold });
            txtJobTitle = new TextBox { Location = new Point(16, 38), Width = 310, Text = "AC Repair Needed" };

            formCard.Controls.Add(new Label { Text = "Category & Area", Location = new Point(16, 78), AutoSize = true, Font = UiTheme.SmallBold });
            cmbJobCat = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(16, 100), Width = 172 };
            cmbJobArea = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(196, 100), Width = 130 };
            cmbJobArea.Items.AddRange(new object[] { "Mirpur", "Dhanmondi", "Gulshan", "Banani", "Uttara", "Bashundhara", "Mohammadpur" });
            cmbJobArea.SelectedIndex = 0;

            formCard.Controls.Add(new Label { Text = "Min Budget (৳)             Max Budget (৳)", Location = new Point(16, 140), AutoSize = true, Font = UiTheme.SmallBold });
            txtBudgetMin = new TextBox { Location = new Point(16, 162), Width = 148, Text = "1500" };
            txtBudgetMax = new TextBox { Location = new Point(178, 162), Width = 148, Text = "4000" };

            formCard.Controls.Add(new Label { Text = "Preferred Date", Location = new Point(16, 202), AutoSize = true, Font = UiTheme.SmallBold });
            dtpJobDate = new DateTimePicker { Location = new Point(16, 224), Width = 310, MinDate = DateTime.Today, Value = DateTime.Today.AddDays(2) };

            formCard.Controls.Add(new Label { Text = "Job Description", Location = new Point(16, 264), AutoSize = true, Font = UiTheme.SmallBold });
            txtJobDesc = new TextBox { Location = new Point(16, 286), Width = 310, Height = 96, Multiline = true, Text = "Describe your job requirements..." };

            var btnPost = UiTheme.CreateButton("Publish Open Job", UiTheme.CustomerGreen, 310, 40);
            btnPost.Location = new Point(16, 402);
            btnPost.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtJobTitle.Text) || !decimal.TryParse(txtBudgetMin.Text, out decimal minB) || !decimal.TryParse(txtBudgetMax.Text, out decimal maxB) || maxB < minB)
                { MessageBox.Show("Enter valid Title & Budget (Max >= Min)."); return; }
                _repo.PostOpenJob(_user.UserId, Convert.ToInt32(cmbJobCat.SelectedValue), txtJobTitle.Text.Trim(), txtJobDesc.Text.Trim(), cmbJobArea.SelectedItem.ToString(), minB, maxB, dtpJobDate.Value);
                dgvJobs.DataSource = _repo.GetCustomerJobsWithBids(_user.UserId);
                MessageBox.Show("Open Job published!");
            };
            formCard.Controls.AddRange(new Control[] { txtJobTitle, cmbJobCat, cmbJobArea, txtBudgetMin, txtBudgetMax, dtpJobDate, txtJobDesc, btnPost });

            var bidsCard = UiTheme.CreateCard(360, 56, 552, 575);
            bidsCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            bidsCard.Controls.Add(new Label { Text = "Incoming Provider Bids", Font = UiTheme.SubTitleFont, Location = new Point(16, 16), AutoSize = true });
            var btnAcc = UiTheme.CreateButton("Accept Selected Bid", UiTheme.CustomerGreen, 180, 32);
            btnAcc.Location = new Point(356, 12);
            btnAcc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAcc.Click += (s, e) =>
            {
                if (dgvJobs.SelectedRows.Count == 0 || dgvJobs.SelectedRows[0].Cells["BidId"].Value == DBNull.Value) return;
                _repo.AcceptBid(Convert.ToInt32(dgvJobs.SelectedRows[0].Cells["BidId"].Value), Convert.ToInt32(dgvJobs.SelectedRows[0].Cells["JobId"].Value));
                dgvJobs.DataSource = _repo.GetCustomerJobsWithBids(_user.UserId);
                MessageBox.Show("Bid accepted!");
            };
            dgvJobs = new DataGridView { Location = new Point(16, 54), Size = new Size(520, 504), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            UiTheme.StyleGrid(dgvJobs);
            bidsCard.Controls.AddRange(new Control[] { btnAcc, dgvJobs });

            pJobs.Controls.AddRange(new Control[] { formCard, bidsCard });
            contentHost.Controls.Add(pJobs);
        }

        private void BuildCartPanel()
        {
            pCart = UiTheme.CreateScrollPage();
            AddHeader(pCart, "My Service Booking Cart", "← Continue Browsing", () => SwitchView(0));

            var tblCard = UiTheme.CreateCard(0, 56, 912, 480);
            tblCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCart = new DataGridView { Location = new Point(12, 12), Size = new Size(888, 456), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            UiTheme.StyleGrid(dgvCart);
            tblCard.Controls.Add(dgvCart);

            lblCartTotal = new Label { Text = "Cart Total: ৳ 0.00", Font = UiTheme.TitleFont, ForeColor = UiTheme.CustomerGreen, Location = new Point(0, 560), AutoSize = true, Anchor = AnchorStyles.Bottom | AnchorStyles.Left };

            var btnMinus = UiTheme.CreateButton("-1 Qty", Color.White, 80, 38, UiTheme.TextDark);
            btnMinus.FlatAppearance.BorderSize = 1; btnMinus.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnMinus.Location = new Point(352, 556);
            btnMinus.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnMinus.Click += (s, e) => { if (dgvCart.SelectedRows.Count > 0) { _repo.UpdateCartQuantity(Convert.ToInt32(dgvCart.SelectedRows[0].Cells["CartId"].Value), -1); LoadCart(); } };

            var btnPlus = UiTheme.CreateButton("+1 Qty", Color.White, 80, 38, UiTheme.TextDark);
            btnPlus.FlatAppearance.BorderSize = 1; btnPlus.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnPlus.Location = new Point(440, 556);
            btnPlus.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnPlus.Click += (s, e) => { if (dgvCart.SelectedRows.Count > 0) { _repo.UpdateCartQuantity(Convert.ToInt32(dgvCart.SelectedRows[0].Cells["CartId"].Value), 1); LoadCart(); } };

            var btnRemove = UiTheme.CreateButton("Remove Item", UiTheme.SuperAdminRed, 130, 38);
            btnRemove.Location = new Point(530, 556);
            btnRemove.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRemove.Click += (s, e) => { if (dgvCart.SelectedRows.Count > 0) { _repo.RemoveFromCart(Convert.ToInt32(dgvCart.SelectedRows[0].Cells["CartId"].Value)); LoadCart(); } };

            var btnProceed = UiTheme.CreateButton("Proceed to Checkout →", UiTheme.CustomerGreen, 232, 38);
            btnProceed.Location = new Point(672, 556);
            btnProceed.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnProceed.Click += (s, e) =>
            {
                if (_currentCartTotal <= 0) { MessageBox.Show("Your cart is empty."); return; }
                ShowCheckoutView();
            };

            pCart.Controls.AddRange(new Control[] { tblCard, lblCartTotal, btnMinus, btnPlus, btnRemove, btnProceed });
            contentHost.Controls.Add(pCart);
        }

        private void BuildCheckoutPanel()
        {
            pCheckout = UiTheme.CreateScrollPage();
            AddHeader(pCheckout, "Checkout & Printable Service Invoice", "← Back to Cart", () => SwitchView(2));

            var leftCard = UiTheme.CreateCard(0, 56, 372, 550);
            leftCard.Controls.Add(new Label { Text = "Select Payment Method", Font = UiTheme.SubTitleFont, Location = new Point(18, 18), AutoSize = true });
            leftCard.Controls.Add(new Label { Text = "Payment Gateway", Font = UiTheme.SmallBold, Location = new Point(18, 58), AutoSize = true });
            cmbPayMethod = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(18, 80), Width = 334, Font = UiTheme.BodyFont };
            cmbPayMethod.Items.AddRange(new object[] { "bKash", "Nagad", "Card", "CashOnService" });
            cmbPayMethod.SelectedIndex = 0;

            leftCard.Controls.Add(new Label { Text = "Service Address", Font = UiTheme.SmallBold, Location = new Point(18, 126), AutoSize = true });
            txtServiceAddr = new TextBox { Location = new Point(18, 148), Width = 334, Font = UiTheme.BodyFont, Text = _user.Address };

            lblPayableTotal = new Label { Text = "Payable Total: ৳ 0", Font = UiTheme.TitleFont, ForeColor = UiTheme.TextDark, Location = new Point(18, 200), AutoSize = true };

            var btnPay = UiTheme.CreateButton("Confirm & Pay Now", UiTheme.CustomerGreen, 334, 42);
            btnPay.Location = new Point(18, 252);
            btnPay.Click += (s, e) =>
            {
                try
                {
                    int oid = _repo.CheckoutCart(_user.UserId, cmbPayMethod.SelectedItem.ToString());
                    _lastOrderId = oid;
                    lblInvoiceTitle.Text = $"INVOICE #INV-2026-{oid}";
                    lblInvoiceMeta.Text = $"Customer: {_user.FullName} · Payment: {cmbPayMethod.SelectedItem} · Status: Confirmed";
                    dgvCheckoutItems.DataSource = _repo.GetOrderItems(oid);
                    MessageBox.Show($"Order #INV-2026-{oid} Confirmed!", "Payment Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAll();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            };
            leftCard.Controls.AddRange(new Control[] { cmbPayMethod, txtServiceAddr, lblPayableTotal, btnPay });

            var invCard = UiTheme.CreateCard(390, 56, 522, 550, Color.FromArgb(240, 253, 244), UiTheme.CustomerGreen, true);
            invCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblInvoiceTitle = new Label { Text = "INVOICE PREVIEW", Font = UiTheme.TitleFont, ForeColor = UiTheme.CustomerGreen, Location = new Point(18, 18), AutoSize = true };
            var btnPrint = UiTheme.CreateButton("Print / Save PDF", UiTheme.PrimaryBlue, 155, 32);
            btnPrint.Location = new Point(348, 18);
            btnPrint.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPrint.Click += BtnPrintPdf_Click;
            lblInvoiceMeta = new Label { Text = $"Customer: {_user.FullName} · Pending Checkout", Font = UiTheme.BodyFont, ForeColor = UiTheme.TextMuted, Location = new Point(18, 54), Size = new Size(486, 24) };

            dgvCheckoutItems = new DataGridView { Location = new Point(18, 90), Size = new Size(486, 365), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            UiTheme.StyleGrid(dgvCheckoutItems);

            lblGrandTotal = new Label { Text = "Grand Total: ৳ 0", Font = UiTheme.TitleFont, ForeColor = UiTheme.TextDark, Location = new Point(280, 482), AutoSize = true, Anchor = AnchorStyles.Bottom | AnchorStyles.Right };

            invCard.Controls.AddRange(new Control[] { lblInvoiceTitle, btnPrint, lblInvoiceMeta, dgvCheckoutItems, lblGrandTotal });
            pCheckout.Controls.AddRange(new Control[] { leftCard, invCard });
            contentHost.Controls.Add(pCheckout);
        }

        private void BtnPrintPdf_Click(object sender, EventArgs e)
        {
            if (dgvCheckoutItems.Rows.Count == 0)
            {
                MessageBox.Show("No invoice items to print.");
                return;
            }

            string invNo = _lastOrderId > 0 ? $"INV-2026-{_lastOrderId}" : "PREVIEW";
            var pd = new PrintDocument();
            pd.DocumentName = $"ShebaHub_Invoice_{invNo}";
            pd.DefaultPageSettings.Margins = new Margins(45, 45, 45, 45);

            pd.PrintPage += (s, ev) =>
            {
                Graphics g = ev.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                int left = ev.MarginBounds.Left;
                int width = ev.MarginBounds.Width;
                int y = ev.MarginBounds.Top;

                using (var navyBrush = new SolidBrush(UiTheme.NavyDark))
                    g.FillRectangle(navyBrush, left, y, width, 96);

                using (var fBrand = new Font("Segoe UI", 22f, FontStyle.Bold))
                using (var fTag = new Font("Segoe UI", 9.5f, FontStyle.Regular))
                using (var fInv = new Font("Segoe UI", 14f, FontStyle.Bold))
                using (var blueBrush = new SolidBrush(Color.FromArgb(147, 197, 253)))
                {
                    g.DrawString("ShebaHub", fBrand, Brushes.White, left + 22, y + 18);
                    g.DrawString("Freelancers & Open Jobs Service Marketplace", fTag, blueBrush, left + 24, y + 58);

                    var sfRight = new StringFormat { Alignment = StringAlignment.Far };
                    g.DrawString("SERVICE INVOICE", fTag, blueBrush, left + width - 22, y + 22, sfRight);
                    g.DrawString($"#{invNo}", fInv, Brushes.White, left + width - 22, y + 44, sfRight);
                }
                y += 116;

                using (var cardBg = new SolidBrush(Color.FromArgb(248, 250, 252)))
                using (var cardPen = new Pen(Color.FromArgb(226, 232, 240), 1))
                {
                    g.FillRectangle(cardBg, left, y, width, 92);
                    g.DrawRectangle(cardPen, left, y, width, 92);
                }

                using (var fLbl = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                using (var fVal = new Font("Segoe UI", 10f, FontStyle.Regular))
                using (var muted = new SolidBrush(UiTheme.TextMuted))
                using (var dark = new SolidBrush(UiTheme.TextDark))
                {
                    g.DrawString("BILLED TO", fLbl, muted, left + 18, y + 14);
                    g.DrawString(_user.FullName, fVal, dark, left + 18, y + 32);
                    g.DrawString("Address: " + txtServiceAddr.Text, fVal, dark, left + 18, y + 54);

                    int mid = left + width / 2 + 20;
                    g.DrawString("PAYMENT & STATUS", fLbl, muted, mid, y + 14);
                    g.DrawString($"Method: {cmbPayMethod.SelectedItem}   |   Date: {DateTime.Now:yyyy-MM-dd}", fVal, dark, mid, y + 32);

                    using (var greenBg = new SolidBrush(Color.FromArgb(220, 252, 231)))
                    using (var greenFg = new SolidBrush(Color.FromArgb(22, 101, 52)))
                    {
                        g.FillRectangle(greenBg, mid, y + 56, 115, 22);
                        g.DrawString(_lastOrderId > 0 ? "CONFIRMED" : "PREVIEW", fLbl, greenFg, mid + 14, y + 59);
                    }
                }
                y += 114;

                using (var hdrBg = new SolidBrush(Color.FromArgb(30, 58, 95)))
                    g.FillRectangle(hdrBg, left, y, width, 34);

                using (var fTh = new Font("Segoe UI", 9.5f, FontStyle.Bold))
                {
                    g.DrawString("Service Description", fTh, Brushes.White, left + 14, y + 8);
                    g.DrawString("Provider", fTh, Brushes.White, left + 290, y + 8);
                    g.DrawString("Qty", fTh, Brushes.White, left + 470, y + 8);
                    g.DrawString("Unit Price", fTh, Brushes.White, left + 530, y + 8);
                    g.DrawString("Subtotal", fTh, Brushes.White, left + 635, y + 8);
                }
                y += 34;

                decimal computedTotal = 0;
                using (var fTd = new Font("Segoe UI", 9.5f, FontStyle.Regular))
                using (var altBg = new SolidBrush(Color.FromArgb(248, 250, 252)))
                using (var rowPen = new Pen(Color.FromArgb(226, 232, 240), 1))
                using (var dark = new SolidBrush(UiTheme.TextDark))
                {
                    int rIdx = 0;
                    foreach (DataGridViewRow row in dgvCheckoutItems.Rows)
                    {
                        if (rIdx % 2 == 1) g.FillRectangle(altBg, left, y, width, 32);
                        string svc = row.Cells["ServiceTitle"].Value?.ToString() ?? "";
                        string prov = row.Cells["BusinessName"].Value?.ToString() ?? "";
                        int qty = Convert.ToInt32(row.Cells["Quantity"].Value);
                        string unitCol = dgvCheckoutItems.Columns.Contains("UnitPrice") ? "UnitPrice" : "BasePrice";
                        decimal unit = Convert.ToDecimal(row.Cells[unitCol].Value);
                        decimal sub = dgvCheckoutItems.Columns.Contains("Subtotal")
                            ? Convert.ToDecimal(row.Cells["Subtotal"].Value)
                            : (dgvCheckoutItems.Columns.Contains("LineTotal") ? Convert.ToDecimal(row.Cells["LineTotal"].Value) : unit * qty);
                        computedTotal += sub;

                        g.DrawString(svc, fTd, dark, left + 14, y + 7);
                        g.DrawString(prov, fTd, dark, left + 290, y + 7);
                        g.DrawString(qty.ToString(), fTd, dark, left + 474, y + 7);
                        g.DrawString($"BDT {unit:N0}", fTd, dark, left + 530, y + 7);
                        g.DrawString($"BDT {sub:N0}", fTd, dark, left + 635, y + 7);
                        g.DrawLine(rowPen, left, y + 32, left + width, y + 32);
                        y += 32;
                        rIdx++;
                    }
                }
                y += 24;

                int boxW = 280;
                int boxX = left + width - boxW;
                using (var sumBg = new SolidBrush(Color.FromArgb(240, 253, 244)))
                using (var sumPen = new Pen(UiTheme.CustomerGreen, 1.5f))
                using (var fTotLbl = new Font("Segoe UI", 10f, FontStyle.Bold))
                using (var fTotVal = new Font("Segoe UI", 15f, FontStyle.Bold))
                using (var greenBrush = new SolidBrush(UiTheme.CustomerGreen))
                {
                    g.FillRectangle(sumBg, boxX, y, boxW, 64);
                    g.DrawRectangle(sumPen, boxX, y, boxW, 64);
                    g.DrawString("GRAND TOTAL", fTotLbl, greenBrush, boxX + 16, y + 10);
                    g.DrawString($"BDT {computedTotal:N2}", fTotVal, greenBrush, boxX + 16, y + 30);
                }
                y += 100;

                using (var fFoot = new Font("Segoe UI", 8.5f, FontStyle.Italic))
                using (var muted = new SolidBrush(UiTheme.TextMuted))
                {
                    g.DrawString("Thank you for choosing ShebaHub! Verified Dhaka Freelancers & Home Services Marketplace.", fFoot, muted, left, y);
                    g.DrawString("Generated by ShebaHub (.NET Framework 4.8)", fFoot, muted, left, y + 18);
                }
            };

            bool hasPdfPrinter = false;
            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
                if (printer.IndexOf("Microsoft Print to PDF", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    pd.PrinterSettings.PrinterName = printer;
                    hasPdfPrinter = true;
                    break;
                }
            }

            if (hasPdfPrinter)
            {
                using (var sfd = new SaveFileDialog { Filter = "PDF Invoice (*.pdf)|*.pdf", FileName = $"ShebaHub_Invoice_{invNo}.pdf" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        pd.PrinterSettings.PrintToFile = true;
                        pd.PrinterSettings.PrintFileName = sfd.FileName;
                        pd.PrintController = new StandardPrintController();
                        pd.Print();
                        MessageBox.Show($"PDF Invoice saved to:\n{sfd.FileName}", "PDF Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        try { Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true }); } catch { }
                    }
                }
            }
            else
            {
                using (var preview = new PrintPreviewDialog { Document = pd, Width = 900, Height = 700 })
                {
                    preview.ShowDialog(this);
                }
            }
        }

        private void RefreshCheckoutPreview()
        {
            DataTable dt = _repo.GetCart(_user.UserId);
            dgvCheckoutItems.DataSource = dt;
            lblPayableTotal.Text = $"Payable Total: ৳ {_currentCartTotal:N0}";
            lblGrandTotal.Text = $"Grand Total: ৳ {_currentCartTotal:N0}";
            lblInvoiceTitle.Text = "INVOICE PREVIEW";
            lblInvoiceMeta.Text = $"Customer: {_user.FullName} · Payment: {cmbPayMethod.SelectedItem} · Ready to Confirm";
        }

        private void BuildOrdersPanel()
        {
            pOrders = UiTheme.CreateScrollPage();
            AddHeader(pOrders, "My Order & Booking History", "← Back to Browse", () => SwitchView(0));

            var ordCard = UiTheme.CreateCard(0, 56, 912, 290);
            ordCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            ordCard.Controls.Add(new Label { Text = "Orders (Select a row to view booked services below)", Font = UiTheme.SubTitleFont, Location = new Point(14, 12), AutoSize = true });
            dgvOrders = new DataGridView { Location = new Point(14, 42), Size = new Size(884, 234), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            UiTheme.StyleGrid(dgvOrders);
            dgvOrders.SelectionChanged += (s, e) =>
            {
                if (dgvOrders.SelectedRows.Count == 0) return;
                int oid = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["OrderId"].Value);
                dgvOrderItems.DataSource = _repo.GetOrderItems(oid);
            };
            ordCard.Controls.Add(dgvOrders);

            var itemsCard = UiTheme.CreateCard(0, 358, 912, 272);
            itemsCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            itemsCard.Controls.Add(new Label { Text = "Selected Order Line Items", Font = UiTheme.SubTitleFont, Location = new Point(14, 12), AutoSize = true });
            dgvOrderItems = new DataGridView { Location = new Point(14, 42), Size = new Size(884, 216), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            UiTheme.StyleGrid(dgvOrderItems);
            itemsCard.Controls.Add(dgvOrderItems);

            pOrders.Controls.AddRange(new Control[] { ordCard, itemsCard });
            contentHost.Controls.Add(pOrders);
        }

        private void BuildOffersPanel()
        {
            pOffers = UiTheme.CreateScrollPage();
            AddHeader(pOffers, "Special Promotional Offers & Discounts", "← Back to Browse", () => SwitchView(0));

            var btnClaim = UiTheme.CreateButton("+ Add Selected Offer Service to Cart", UiTheme.CustomerGreen, 265, 36);
            btnClaim.Location = new Point(0, 56);
            btnClaim.Click += (s, e) =>
            {
                if (dgvOffers.SelectedRows.Count == 0) return;
                int sid = Convert.ToInt32(dgvOffers.SelectedRows[0].Cells["ServiceId"].Value);
                _repo.AddToCart(_user.UserId, sid, 1);
                LoadCart();
                MessageBox.Show("Promotional service added to Cart!");
            };

            var tblCard = UiTheme.CreateCard(0, 102, 912, 530);
            tblCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOffers = new DataGridView { Location = new Point(12, 12), Size = new Size(888, 506), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            UiTheme.StyleGrid(dgvOffers);
            tblCard.Controls.Add(dgvOffers);

            pOffers.Controls.AddRange(new Control[] { btnClaim, tblCard });
            contentHost.Controls.Add(pOffers);
        }

        private void BuildProfilePanel()
        {
            pProfile = UiTheme.CreateScrollPage();
            AddHeader(pProfile, "My Customer Profile", "← Back to Browse", () => SwitchView(0));

            var card = UiTheme.CreateCard(0, 56, 540, 390);
            card.Controls.Add(new Label { Text = "Full Name", Location = new Point(22, 20), AutoSize = true, Font = UiTheme.SmallBold });
            txtProfName = new TextBox { Location = new Point(22, 42), Width = 490, Font = UiTheme.BodyFont, Text = _user.FullName };

            card.Controls.Add(new Label { Text = "Phone Number", Location = new Point(22, 86), AutoSize = true, Font = UiTheme.SmallBold });
            txtProfPhone = new TextBox { Location = new Point(22, 108), Width = 490, Font = UiTheme.BodyFont, Text = _user.Phone };

            card.Controls.Add(new Label { Text = "Street Address", Location = new Point(22, 152), AutoSize = true, Font = UiTheme.SmallBold });
            txtProfAddr = new TextBox { Location = new Point(22, 174), Width = 490, Font = UiTheme.BodyFont, Text = _user.Address };

            card.Controls.Add(new Label { Text = "Service Area", Location = new Point(22, 218), AutoSize = true, Font = UiTheme.SmallBold });
            cmbProfArea = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(22, 240), Width = 490, Font = UiTheme.BodyFont };
            cmbProfArea.Items.AddRange(new object[] { "Mirpur", "Dhanmondi", "Gulshan", "Banani", "Uttara", "Bashundhara", "Mohammadpur" });
            cmbProfArea.SelectedItem = cmbProfArea.Items.Contains(_user.Area) ? _user.Area : "Mirpur";

            var btnSave = UiTheme.CreateButton("Save Profile", UiTheme.CustomerGreen, 170, 38);
            btnSave.Location = new Point(342, 315);
            btnSave.Click += (s, e) =>
            {
                _userRepo.UpdateUserProfile(_user.UserId, txtProfName.Text.Trim(), txtProfPhone.Text.Trim(), txtProfAddr.Text.Trim(), cmbProfArea.SelectedItem.ToString());
                _user.FullName = txtProfName.Text.Trim();
                _user.Phone = txtProfPhone.Text.Trim();
                _user.Address = txtProfAddr.Text.Trim();
                _user.Area = cmbProfArea.SelectedItem.ToString();
                MessageBox.Show("Profile updated!");
            };
            card.Controls.AddRange(new Control[] { txtProfName, txtProfPhone, txtProfAddr, cmbProfArea, btnSave });
            pProfile.Controls.Add(card);
            contentHost.Controls.Add(pProfile);
        }

        private void LoadCart()
        {
            DataTable dt = _repo.GetCart(_user.UserId);
            dgvCart.DataSource = dt;
            decimal sum = 0;
            foreach (DataRow r in dt.Rows) sum += Convert.ToDecimal(r["LineTotal"]);
            _currentCartTotal = sum;
            lblCartTotal.Text = $"Cart Total: ৳ {sum:N2}";
            navBtns[2].Text = $"  My Cart ({dt.Rows.Count})";
        }

        private void LoadAll()
        {
            try
            {
                var cats = _repo.GetCategories();
                cmbCat.Items.Clear(); cmbCat.Items.Add("All");
                foreach (DataRow r in cats.Rows) cmbCat.Items.Add(r["CategoryName"].ToString());
                cmbCat.SelectedIndex = 0;

                cmbJobCat.DisplayMember = "CategoryName";
                cmbJobCat.ValueMember = "CategoryId";
                cmbJobCat.DataSource = cats;

                ApplyFilter();
                LoadCart();
                dgvJobs.DataSource = _repo.GetCustomerJobsWithBids(_user.UserId);
                dgvOrders.DataSource = _repo.GetOrderHistory(_user.UserId);
                dgvOffers.DataSource = _repo.GetActiveOffers();
            }
            catch (Exception ex) { MessageBox.Show("Database Error: " + ex.Message); }
        }
    }
}
