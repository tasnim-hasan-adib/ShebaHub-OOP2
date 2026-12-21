using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ShebaHub.UI
{
    public class RoundedPanel : Panel
    {
        public int CornerRadius { get; set; } = 10;
        public Color BorderColor { get; set; } = Color.FromArgb(226, 232, 240);
        public Color FillColor { get; set; } = Color.White;
        public int BorderThickness { get; set; } = 1;
        public bool DashedBorder { get; set; } = false;

        public RoundedPanel()
        {
            DoubleBuffered = true;
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = UiTheme.GetRoundedPath(rect, CornerRadius))
            using (var fill = new SolidBrush(FillColor))
            using (var pen = new Pen(BorderColor, BorderThickness))
            {
                if (DashedBorder) pen.DashStyle = DashStyle.Dash;
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(pen, path);
            }
            base.OnPaint(e);
        }
    }

    public static class UiTheme
    {
        public static readonly Color NavyDark = Color.FromArgb(15, 23, 42);
        public static readonly Color SidebarBg = Color.FromArgb(20, 30, 48);
        public static readonly Color PageBg = Color.FromArgb(241, 245, 249);
        public static readonly Color CardBorder = Color.FromArgb(226, 232, 240);
        public static readonly Color PrimaryBlue = Color.FromArgb(37, 99, 235);
        public static readonly Color SuperAdminRed = Color.FromArgb(220, 38, 38);
        public static readonly Color AdminAmber = Color.FromArgb(217, 119, 6);
        public static readonly Color CustomerGreen = Color.FromArgb(5, 150, 105);
        public static readonly Color TextDark = Color.FromArgb(15, 23, 42);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);

        public static Font TitleFont = new Font("Segoe UI", 16f, FontStyle.Bold);
        public static Font SubTitleFont = new Font("Segoe UI", 11f, FontStyle.Bold);
        public static Font BodyFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        public static Font SmallBold = new Font("Segoe UI", 9f, FontStyle.Bold);

        public static GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static Panel CreateScrollPage()
        {
            return new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                AutoScrollMinSize = new Size(940, 700),
                AutoScrollMargin = new Size(16, 24),
                BackColor = PageBg
            };
        }

        public static RoundedPanel CreateCard(int x, int y, int w, int h, Color? fill = null, Color? border = null, bool dashed = false)
        {
            return new RoundedPanel
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                FillColor = fill ?? Color.White,
                BorderColor = border ?? CardBorder,
                DashedBorder = dashed
            };
        }

        public static Button CreateButton(string text, Color bg, int w = 140, int h = 36, Color? fg = null)
        {
            var btn = new Button
            {
                Text = text,
                BackColor = bg,
                ForeColor = fg ?? Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = SmallBold,
                Width = w,
                Height = h,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        public static Label CreatePill(string text, Color bg, Color fg, int x, int y)
        {
            return new Label
            {
                Text = "  " + text + "  ",
                BackColor = bg,
                ForeColor = fg,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Location = new Point(x, y),
                AutoSize = true,
                Padding = new Padding(4, 3, 4, 3)
            };
        }

        public static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(226, 232, 240);
            dgv.ScrollBars = ScrollBars.Both;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 58, 95);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = SmallBold;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgv.ColumnHeadersHeight = 36;
            dgv.RowTemplate.Height = 34;
            dgv.DefaultCellStyle.Font = BodyFont;
            dgv.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.DefaultCellStyle.SelectionForeColor = TextDark;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;

            dgv.CellFormatting += (s, e) =>
            {
                if (e.Value == null) return;
                string col = dgv.Columns[e.ColumnIndex].Name;
                if (col.Contains("Status") || col == "UserType")
                {
                    string val = e.Value.ToString();
                    if (val == "Approved" || val == "Active" || val == "Healthy" || val == "Confirmed" || val == "Completed" || val == "Accepted")
                    {
                        e.CellStyle.ForeColor = Color.FromArgb(22, 101, 52);
                        e.CellStyle.BackColor = Color.FromArgb(220, 252, 231);
                        e.CellStyle.Font = SmallBold;
                    }
                    else if (val == "Pending" || val == "Assigned" || val == "InProgress")
                    {
                        e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14);
                        e.CellStyle.BackColor = Color.FromArgb(254, 243, 199);
                        e.CellStyle.Font = SmallBold;
                    }
                    else if (val == "Suspended" || val == "Rejected" || val == "Cancelled" || val == "Low Slot Alert!")
                    {
                        e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                        e.CellStyle.BackColor = Color.FromArgb(254, 226, 226);
                        e.CellStyle.Font = SmallBold;
                    }
                }
            };
        }
    }
}
