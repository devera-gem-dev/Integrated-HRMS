// Dashboard.Designer.cs
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Siticone_hrms.AppUserControl
{
    partial class Dashboard
    {
        private System.ComponentModel.IContainer components = null;

        // ── Fields ──────────────────────────────────────────────────────────
        private Label lblDateTime;
        private Label lblLastRefresh;

        // Stat card value labels
        private Label lblValTotal;
        private Label lblValPresent;
        private Label lblValAbsent;
        private Label lblValLate;
        private Label lblValOnTime;

        // Attendance card
        private DateTimePicker dtpAttendanceDate;   // picks which date attendance shows
        private Label lblAttDateDisplay;   // "Today — Friday, March 06 2026"
        private Label lblTodayBadge;
        private Label lblGridTitle;
        private Guna.UI2.WinForms.Guna2TextBox txtSearch;
        private Label lblAutoRefresh;
        private Button btnRefresh;
        private Guna.UI2.WinForms.Guna2DataGridView dgvAttendance;

        // Chart card date range (beside Attendance Overview title)
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private Button btnApplyRange;
        private Label lblChartRangeBadge;

        // Charts
        private Panel pnlDonut;
        private Panel pnlBarChart;

        // Side panels
        private FlowLayoutPanel flpHolidays;
        private FlowLayoutPanel flpBirthdays;

        // Timers
        private System.Windows.Forms.Timer timerClock;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.Dock = DockStyle.Fill;
            this.AutoScroll = false;
            this.Load += new EventHandler(this.Dashboard_Load);

            timerClock = new System.Windows.Forms.Timer(this.components) { Interval = 1000, Enabled = true };
            timerClock.Tick += new EventHandler(this.timerClock_Tick);

            // ── HEADER ───────────────────────────────────────────────────────
            var pnlHeader = new GradientPanel
            {
                Height = 68,
                Dock = DockStyle.Top,
                GradColor1 = Color.FromArgb(94, 148, 255),
                GradColor2 = Color.FromArgb(120, 80, 220),
                GradAngle = 130f
            };
            this.Controls.Add(pnlHeader);

            pnlHeader.Controls.Add(new Label
            {
                Text = "Dashboard Overview",
                Font = new Font("Segoe UI", 17f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Location = new Point(24, 10),
                AutoSize = true
            });
            lblDateTime = new Label
            {
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(210, 225, 255),
                BackColor = Color.Transparent,
                Location = new Point(26, 44),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblDateTime);

            // Avatar + user
            var pnlAv = new Panel { Width = 40, Height = 40, BackColor = Color.Transparent };
            pnlAv.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var br = new SolidBrush(Color.FromArgb(60, 255, 255, 255))) e.Graphics.FillEllipse(br, 0, 0, 39, 39);
                using (var p2 = new Pen(Color.FromArgb(90, 255, 255, 255), 1.5f)) e.Graphics.DrawEllipse(p2, 1, 1, 37, 37);
                using (var f = new Font("Segoe UI", 17f)) using (var b = new SolidBrush(Color.White)) e.Graphics.DrawString("👤", f, b, 2, 3);
            };
            var lblUser = new Label { Text = "Admin User", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent, AutoSize = true };
            lblLastRefresh = new Label { Text = "", Font = new Font("Courier New", 7f), ForeColor = Color.FromArgb(180, 205, 245), BackColor = Color.Transparent, AutoSize = true };
            pnlHeader.Controls.AddRange(new Control[] { pnlAv, lblUser, lblLastRefresh });
            pnlHeader.Resize += (s, e) =>
            {
                pnlAv.Location = new Point(pnlHeader.Width - 56, 14);
                lblUser.Location = new Point(pnlHeader.Width - 62 - lblUser.PreferredWidth, 14);
                lblLastRefresh.Location = new Point(pnlHeader.Width - 62 - lblLastRefresh.PreferredWidth, 38);
            };

            // ── SCROLL BODY ──────────────────────────────────────────────────
            var pnlScroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.FromArgb(240, 242, 245) };
            this.Controls.Add(pnlScroll);

            // ── STAT CARDS ───────────────────────────────────────────────────
            var pnlStats = new Panel { Height = 106, BackColor = Color.Transparent };
            pnlScroll.Controls.Add(pnlStats);

            // Card factory
            Panel CardFactory(string caption, string icon, Color accent, string statusTag, out Label vLbl)
            {
                var card = new Panel { BackColor = Color.White, Cursor = Cursors.Hand, Tag = statusTag };
                card.Paint += (s, e) =>
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    card.Region = Rounded(card, 10);
                    using (var p2 = new Pen(Color.FromArgb(228, 230, 234)))
                        e.Graphics.DrawRectangle(p2, 0, 0, card.Width - 1, card.Height - 1);
                };
                var ib = new Panel { Width = 46, Height = 46, BackColor = accent, Tag = statusTag };
                ib.Paint += (s, e) =>
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; ib.Region = Rounded(ib, 10);
                    using (var f = new Font("Segoe UI", 18f)) using (var b = new SolidBrush(Color.White))
                    { var sz = e.Graphics.MeasureString(icon, f); e.Graphics.DrawString(icon, f, b, ib.Width / 2f - sz.Width / 2f, ib.Height / 2f - sz.Height / 2f); }
                };
                var vl = new Label { Text = "0", Font = new Font("Segoe UI", 26f, FontStyle.Bold), ForeColor = accent, BackColor = Color.Transparent, Location = new Point(14, 10), AutoSize = true, Tag = statusTag };
                var cl = new Label { Text = caption, Font = new Font("Segoe UI", 8.5f), ForeColor = Color.FromArgb(122, 128, 153), BackColor = Color.Transparent, Location = new Point(14, 78), AutoSize = true, Tag = statusTag };
                // Click hint label bottom-right
                var hint = new Label { Text = "Click to filter ›", Font = new Font("Segoe UI", 7f), ForeColor = Color.FromArgb(190, 195, 210), BackColor = Color.Transparent, AutoSize = true, Tag = statusTag };
                card.Controls.AddRange(new Control[] { ib, vl, cl, hint });
                card.Resize += (_, __) => { ib.Location = new Point(card.Width - 60, 10); hint.Location = new Point(card.Width - hint.PreferredWidth - 8, card.Height - hint.PreferredHeight - 4); };
                // Wire clicks — card and all children
                card.Click += new EventHandler(this.CardPanel_Click);
                foreach (Control ch in card.Controls) ch.Click += new EventHandler(this.CardPanel_Click);
                vLbl = vl; return card;
            }

            var c1 = CardFactory("Total Employees", "👥", Color.FromArgb(94, 148, 255), "", out lblValTotal);
            var c2 = CardFactory("Present Today", "✓", Color.FromArgb(46, 204, 113), "Present", out lblValPresent);
            var c3 = CardFactory("Absent Today", "✗", Color.FromArgb(231, 76, 60), "Absent", out lblValAbsent);
            var c4 = CardFactory("Late Today", "⏰", Color.FromArgb(241, 196, 15), "Late", out lblValLate);
            var c5 = CardFactory("On-Time Today", "⭐", Color.FromArgb(155, 89, 182), "OnTime", out lblValOnTime);
            pnlStats.Controls.AddRange(new Control[] { c1, c2, c3, c4, c5 });

            // Register cards for highlighting
            statCards[""] = c1;
            statCards["Present"] = c2;
            statCards["Absent"] = c3;
            statCards["Late"] = c4;
            statCards["OnTime"] = c5;

            void LayoutCards()
            {
                int gap = 14, w = (pnlStats.Width - gap * 4) / 5;
                var cards = new[] { c1, c2, c3, c4, c5 };
                for (int i = 0; i < 5; i++) { cards[i].Width = w; cards[i].Height = 98; cards[i].Location = new Point(i * (w + gap), 4); }
            }
            LayoutCards();
            pnlStats.Resize += (_, __) => LayoutCards();

            // ── CONTENT GRID ─────────────────────────────────────────────────
            var pnlGrid = new Panel { BackColor = Color.Transparent };
            var pnlLeft = new Panel { BackColor = Color.Transparent };
            var pnlRight = new Panel { Width = 292, BackColor = Color.Transparent };
            pnlGrid.Controls.AddRange(new Control[] { pnlLeft, pnlRight });
            pnlGrid.Resize += (_, __) =>
            {
                pnlRight.Width = 292;
                pnlRight.Location = new Point(pnlGrid.Width - 292, 0);
                pnlLeft.Width = pnlGrid.Width - 292 - 16;
                pnlLeft.Location = new Point(0, 0);
                pnlLeft.Height = pnlRight.Height = pnlGrid.Height;
            };
            pnlScroll.Controls.Add(pnlGrid);

            // ════════════════════════════════════════════════════════════════
            // ATTENDANCE CARD
            // ════════════════════════════════════════════════════════════════
            var pnlAtt = new Panel { BackColor = Color.White };
            pnlAtt.Paint += (s, e) => PaintCard(e, pnlAtt);
            pnlLeft.Controls.Add(pnlAtt);

            // — Header row with date picker ——————————————————————————————————
            var pnlAH = new Panel { Height = 56, BackColor = Color.White, Location = new Point(0, 0) };
            pnlAH.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Color.FromArgb(230, 231, 235)), 0, pnlAH.Height - 1, pnlAH.Width, pnlAH.Height - 1);

            pnlAH.Controls.Add(new Label
            {
                Text = "Attendance Record",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 55, 70),
                BackColor = Color.Transparent,
                Location = new Point(18, 10),
                AutoSize = true
            });

            lblAttDateDisplay = new Label
            {
                Text = "Today  —  " + DateTime.Today.ToString("dddd, MMMM dd, yyyy"),
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(46, 204, 113),
                BackColor = Color.Transparent,
                Location = new Point(18, 34),
                AutoSize = true
            };
            pnlAH.Controls.Add(lblAttDateDisplay);

            // Date picker — clean, professional
            var lblPickDate = new Label
            {
                Text = "View Date:",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 108, 130),
                BackColor = Color.Transparent,
                AutoSize = true
            };
            dtpAttendanceDate = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "  MMM dd, yyyy",
                Height = 32,
                Width = 148,
                Font = new Font("Segoe UI", 9.5f),
                Value = DateTime.Today,
                CalendarForeColor = Color.FromArgb(50, 55, 70),
                CalendarMonthBackground = Color.White,
                CalendarTitleBackColor = Color.FromArgb(94, 148, 255),
                CalendarTitleForeColor = Color.White
            };
            dtpAttendanceDate.ValueChanged += new EventHandler(this.dtpAttendanceDate_ValueChanged);

            pnlAH.Controls.AddRange(new Control[] { lblPickDate, dtpAttendanceDate });
            pnlAH.Resize += (s, e) =>
            {
                dtpAttendanceDate.Location = new Point(pnlAH.Width - dtpAttendanceDate.Width - 16, 12);
                lblPickDate.Location = new Point(dtpAttendanceDate.Left - lblPickDate.PreferredWidth - 8, 16);
            };
            pnlAtt.Controls.Add(pnlAH);

            // — Toolbar: search + refresh ————————————————————————————————————
            var pnlTb = new Panel { Height = 50, BackColor = Color.White, Location = new Point(0, 56) };
            pnlTb.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Color.FromArgb(230, 231, 235)), 0, pnlTb.Height - 1, pnlTb.Width, pnlTb.Height - 1);

            lblGridTitle = new Label
            {
                Text = "All Employees",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 108, 130),
                BackColor = Color.Transparent,
                Location = new Point(18, 15),
                AutoSize = true
            };
            pnlTb.Controls.Add(lblGridTitle);

            txtSearch = new Guna.UI2.WinForms.Guna2TextBox
            {
                PlaceholderText = "  🔍  Search employee...",
                Width = 220,
                Height = 30,
                Font = new Font("Segoe UI", 9.5f),
                BorderRadius = 6
            };
            txtSearch.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearch.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearch.TextChanged += new EventHandler(this.txtSearch_TextChanged);

            lblAutoRefresh = new Label
            {
                Text = "Auto-refresh 30s",
                Font = new Font("Courier New", 7f),
                ForeColor = Color.FromArgb(175, 180, 195),
                BackColor = Color.Transparent,
                AutoSize = true
            };
            btnRefresh = new Button
            {
                Text = "↺  Refresh",
                Width = 100,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(94, 148, 255),
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Paint += (s, e) => btnRefresh.Region = Rounded(btnRefresh, 7);
            btnRefresh.Click += new EventHandler(this.btnRefresh_Click);
            pnlTb.Controls.AddRange(new Control[] { txtSearch, lblAutoRefresh, btnRefresh });
            pnlTb.Resize += (s, e) =>
            {
                btnRefresh.Location = new Point(pnlTb.Width - btnRefresh.Width - 14, 10);
                txtSearch.Location = new Point(pnlTb.Width - btnRefresh.Width - txtSearch.Width - 24, 10);
                lblAutoRefresh.Location = new Point(txtSearch.Left - lblAutoRefresh.PreferredWidth - 10, 16);
            };
            pnlAtt.Controls.Add(pnlTb);

            // — DataGridView ——————————————————————————————————————————————————
            dgvAttendance = new Guna.UI2.WinForms.Guna2DataGridView
            {
                Location = new Point(0, 106),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Segoe UI", 9f),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvAttendance.RowTemplate.Height = 34;
            dgvAttendance.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(247, 248, 250);
            dgvAttendance.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(100, 108, 130);
            dgvAttendance.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
            dgvAttendance.ColumnHeadersHeight = 36;
            dgvAttendance.DefaultCellStyle.BackColor = Color.White;
            dgvAttendance.DefaultCellStyle.ForeColor = Color.FromArgb(40, 45, 60);
            dgvAttendance.GridColor = Color.FromArgb(240, 241, 245);
            dgvAttendance.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.LightGrid;
            pnlAtt.Controls.Add(dgvAttendance);

            pnlAtt.Resize += (s, e) =>
            {
                int w = pnlAtt.Width;
                pnlAH.Width = w; pnlTb.Width = w;
                dgvAttendance.Width = w;
                dgvAttendance.Height = Math.Max(60, pnlAtt.Height - 106);
            };

            // ════════════════════════════════════════════════════════════════
            // CHART CARD  — date range picker is BESIDE the title
            // ════════════════════════════════════════════════════════════════
            var pnlChart = new Panel { BackColor = Color.White };
            pnlChart.Paint += (s, e) => PaintCard(e, pnlChart);
            pnlLeft.Controls.Add(pnlChart);

            // Chart header with inline date range
            var pnlCH = new Panel { Height = 52, BackColor = Color.White, Location = new Point(0, 0) };
            pnlCH.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Color.FromArgb(230, 231, 235)), 0, pnlCH.Height - 1, pnlCH.Width, pnlCH.Height - 1);

            pnlCH.Controls.Add(new Label
            {
                Text = "Attendance Overview",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 55, 70),
                BackColor = Color.Transparent,
                Location = new Point(18, 14),
                AutoSize = true
            });

            // "Week:" label + from DTP + "→" + to DTP + Apply button — all inline right-aligned
            var lblW = new Label
            {
                Text = "Week:",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 108, 130),
                BackColor = Color.Transparent,
                AutoSize = true
            };
            dtpFrom = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "  MMM dd, yyyy",
                Height = 30,
                Width = 138,
                Font = new Font("Segoe UI", 9f),
                Value = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek),
                CalendarTitleBackColor = Color.FromArgb(94, 148, 255),
                CalendarTitleForeColor = Color.White
            };
            var lblArrow = new Label
            {
                Text = "–",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(150, 155, 175),
                BackColor = Color.Transparent,
                AutoSize = true
            };
            dtpTo = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "  MMM dd, yyyy",
                Height = 30,
                Width = 138,
                Font = new Font("Segoe UI", 9f),
                Value = DateTime.Today.AddDays(6 - (int)DateTime.Today.DayOfWeek),
                CalendarTitleBackColor = Color.FromArgb(94, 148, 255),
                CalendarTitleForeColor = Color.White
            };
            btnApplyRange = new Button
            {
                Text = "Apply",
                Width = 62,
                Height = 28,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(94, 148, 255),
                Cursor = Cursors.Hand
            };
            btnApplyRange.FlatAppearance.BorderSize = 0;
            btnApplyRange.Paint += (s, e) => btnApplyRange.Region = Rounded(btnApplyRange, 6);
            btnApplyRange.Click += new EventHandler(this.btnApplyRange_Click);

            lblChartRangeBadge = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 8f),
                ForeColor = Color.FromArgb(122, 128, 153),
                BackColor = Color.Transparent,
                AutoSize = true
            };

            pnlCH.Controls.AddRange(new Control[] { lblW, dtpFrom, lblArrow, dtpTo, btnApplyRange, lblChartRangeBadge });
            pnlCH.Resize += (s, e) =>
            {
                int rx = pnlCH.Width - 14;
                btnApplyRange.Location = new Point(rx - btnApplyRange.Width, 11); rx = btnApplyRange.Left - 6;
                dtpTo.Location = new Point(rx - dtpTo.Width, 11); rx = dtpTo.Left - 4;
                lblArrow.Location = new Point(rx - lblArrow.PreferredWidth, 16); rx = lblArrow.Left - 4;
                dtpFrom.Location = new Point(rx - dtpFrom.Width, 11); rx = dtpFrom.Left - 8;
                lblW.Location = new Point(rx - lblW.PreferredWidth, 16);
                lblChartRangeBadge.Location = new Point(18, 36);
            };

            // Chart split: donut (left) | bar (right)
            var pnlCG = new Panel { BackColor = Color.White, Location = new Point(0, 52) };

            var pnlDS = new Panel { BackColor = Color.White, Location = new Point(0, 0) };
            pnlDS.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Color.FromArgb(232, 233, 238)), pnlDS.Width - 1, 12, pnlDS.Width - 1, pnlDS.Height - 12);
            pnlDS.Controls.Add(new Label
            {
                Text = "OVERALL WEEK STATUS DISTRIBUTION",
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(150, 155, 175),
                BackColor = Color.Transparent,
                Location = new Point(16, 12),
                AutoSize = true
            });
            pnlDonut = new Panel { Location = new Point(10, 30), BackColor = Color.White };
            pnlDonut.Paint += new PaintEventHandler(this.pnlDonut_Paint);
            pnlDS.Controls.Add(pnlDonut);

            var pnlBS = new Panel { BackColor = Color.White };
            pnlBS.Controls.Add(new Label
            {
                Text = "DAILY ATTENDANCE RATE",
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(150, 155, 175),
                BackColor = Color.Transparent,
                Location = new Point(16, 12),
                AutoSize = true
            });
            pnlBarChart = new Panel { Location = new Point(10, 30), BackColor = Color.White };
            pnlBarChart.Paint += new PaintEventHandler(this.pnlBarChart_Paint);

            var pnlLeg = new Panel { BackColor = Color.White, Height = 22 };
            void Leg(Color col, string txt, int lx)
            {
                var dot = new Panel { Width = 10, Height = 10, BackColor = col, Location = new Point(lx, 6) };
                dot.Paint += (s, e) => dot.Region = Rounded(dot, 2);
                pnlLeg.Controls.AddRange(new Control[] { dot, new Label { Text = txt, Font = new Font("Segoe UI", 8f), ForeColor = Color.FromArgb(122, 128, 153), BackColor = Color.Transparent, Location = new Point(lx + 13, 3), AutoSize = true } });
            }
            Leg(Color.FromArgb(46, 204, 113), "Present", 0);
            Leg(Color.FromArgb(241, 196, 15), "Late", 72);
            Leg(Color.FromArgb(221, 232, 244), "Holiday", 118);
            pnlBS.Controls.AddRange(new Control[] { pnlBarChart, pnlLeg });
            pnlCG.Controls.AddRange(new Control[] { pnlDS, pnlBS });
            pnlChart.Controls.AddRange(new Control[] { pnlCH, pnlCG });

            pnlChart.Resize += (s, e) =>
            {
                const int CH = 228;
                int w = pnlChart.Width;
                pnlCH.Width = w; pnlCG.Width = w; pnlCG.Height = CH;
                int half = w / 2;
                pnlDS.Width = half; pnlDS.Height = CH;
                pnlDonut.Width = half - 16; pnlDonut.Height = CH - 36;
                pnlBS.Width = w - half; pnlBS.Height = CH; pnlBS.Location = new Point(half, 0);
                pnlBarChart.Width = pnlBS.Width - 24; pnlBarChart.Height = CH - 58;
                pnlLeg.Width = pnlBS.Width - 24; pnlLeg.Location = new Point(12, pnlBarChart.Bottom + 4);
                pnlChart.Height = 52 + CH + 4;
                pnlDonut.Invalidate(); pnlBarChart.Invalidate();
            };

            void LayoutLeft()
            {
                int w = pnlLeft.Width;
                pnlAtt.Width = w; pnlAtt.Height = 420; pnlAtt.Location = new Point(0, 0);
                pnlChart.Width = w; pnlChart.Location = new Point(0, 436);
                pnlGrid.Height = 436 + (pnlChart.Height > 52 ? pnlChart.Height : 290) + 20;
            }
            pnlLeft.Resize += (_, __) => LayoutLeft();

            // ════════════════════════════════════════════════════════════════
            // RIGHT — HOLIDAYS
            // ════════════════════════════════════════════════════════════════
            var pnlHolCard = new Panel { BackColor = Color.White, Location = new Point(0, 0) };
            pnlHolCard.Paint += (s, e) => PaintCard(e, pnlHolCard);
            pnlRight.Controls.Add(pnlHolCard);

            var pnlHH = new Panel { Height = 54, BackColor = Color.White, Location = new Point(0, 0) };
            pnlHH.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Color.FromArgb(230, 231, 235)), 0, pnlHH.Height - 1, pnlHH.Width, pnlHH.Height - 1);
            pnlHH.Controls.AddRange(new Control[]{
                new Label{Text="📅  Upcoming Holidays",Font=new Font("Segoe UI",12f,FontStyle.Bold),ForeColor=Color.FromArgb(50,55,70),BackColor=Color.Transparent,Location=new Point(16,10),AutoSize=true},
                new Label{Text="Philippine Public Holidays",Font=new Font("Segoe UI",8f),ForeColor=Color.FromArgb(150,155,175),BackColor=Color.Transparent,Location=new Point(16,32),AutoSize=true}
            });
            flpHolidays = new FlowLayoutPanel { AutoScroll = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Color.White, Location = new Point(0, 54), Padding = new Padding(2, 2, 2, 2) };
            pnlHolCard.Controls.AddRange(new Control[] { pnlHH, flpHolidays });
            pnlHolCard.Resize += (s, e) => { pnlHH.Width = pnlHolCard.Width; flpHolidays.Width = pnlHolCard.Width; flpHolidays.Height = pnlHolCard.Height - 54; };

            // ════════════════════════════════════════════════════════════════
            // RIGHT — BIRTHDAYS
            // ════════════════════════════════════════════════════════════════
            var pnlBdCard = new Panel { BackColor = Color.White };
            pnlBdCard.Paint += (s, e) => PaintCard(e, pnlBdCard);
            pnlRight.Controls.Add(pnlBdCard);

            var pnlBH = new Panel { Height = 54, BackColor = Color.White, Location = new Point(0, 0) };
            pnlBH.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Color.FromArgb(230, 231, 235)), 0, pnlBH.Height - 1, pnlBH.Width, pnlBH.Height - 1);
            pnlBH.Controls.AddRange(new Control[]{
                new Label{Text="🎂  Upcoming Birthdays",Font=new Font("Segoe UI",12f,FontStyle.Bold),ForeColor=Color.FromArgb(50,55,70),BackColor=Color.Transparent,Location=new Point(16,10),AutoSize=true},
                new Label{Text="Celebrate with your team!",Font=new Font("Segoe UI",8f),ForeColor=Color.FromArgb(150,155,175),BackColor=Color.Transparent,Location=new Point(16,32),AutoSize=true}
            });
            flpBirthdays = new FlowLayoutPanel { AutoScroll = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Color.White, Location = new Point(0, 54), Padding = new Padding(2, 2, 2, 2) };
            pnlBdCard.Controls.AddRange(new Control[] { pnlBH, flpBirthdays });
            pnlBdCard.Resize += (s, e) => { pnlBH.Width = pnlBdCard.Width; flpBirthdays.Width = pnlBdCard.Width; flpBirthdays.Height = pnlBdCard.Height - 54; };

            void LayoutRight()
            {
                int w = pnlRight.Width;
                pnlHolCard.Width = w; pnlHolCard.Height = 300; pnlHolCard.Location = new Point(0, 0);
                pnlBdCard.Width = w; pnlBdCard.Height = 310; pnlBdCard.Location = new Point(0, 316);
            }
            pnlRight.Resize += (_, __) => LayoutRight();
            LayoutRight();

            // ── SCROLL MASTER LAYOUT ─────────────────────────────────────────
            void LayoutScroll()
            {
                int pad = 18;
                int w = Math.Max(200, pnlScroll.ClientSize.Width - pad * 2);
                int y = pad;
                pnlStats.Location = new Point(pad, y); pnlStats.Width = w; y += pnlStats.Height + 14;
                pnlGrid.Location = new Point(pad, y); pnlGrid.Width = w;
            }
            pnlScroll.Resize += (_, __) => LayoutScroll();
            this.Load += (s, e2) => { LayoutScroll(); UpdateAttendanceDateLabel(); };
        }

        // ── PAINT HELPERS ────────────────────────────────────────────────────
        private static Region Rounded(Control c, int r)
        {
            if (c.Width < 1 || c.Height < 1) return new Region(new Rectangle(0, 0, 1, 1));
            var gp = new GraphicsPath();
            gp.AddArc(0, 0, r * 2, r * 2, 180, 90);
            gp.AddArc(c.Width - r * 2, 0, r * 2, r * 2, 270, 90);
            gp.AddArc(c.Width - r * 2, c.Height - r * 2, r * 2, r * 2, 0, 90);
            gp.AddArc(0, c.Height - r * 2, r * 2, r * 2, 90, 90);
            gp.CloseFigure();
            return new Region(gp);
        }

        private static void PaintCard(PaintEventArgs e, Panel card)
        {
            if (card.Width < 1 || card.Height < 1) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            card.Region = Rounded(card, 10);
            using (var p2 = new Pen(Color.FromArgb(228, 230, 234)))
                e.Graphics.DrawRectangle(p2, 0, 0, card.Width - 1, card.Height - 1);
        }
    }

    public class GradientPanel : Panel
    {
        public Color GradColor1 { get; set; } = Color.FromArgb(94, 148, 255);
        public Color GradColor2 { get; set; } = Color.FromArgb(128, 128, 255);
        public float GradAngle { get; set; } = 135f;
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (ClientRectangle.Width == 0 || ClientRectangle.Height == 0) return;
            using (var br = new LinearGradientBrush(ClientRectangle, GradColor1, GradColor2, GradAngle))
                e.Graphics.FillRectangle(br, ClientRectangle);
        }
    }
}