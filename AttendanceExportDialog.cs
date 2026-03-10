using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Windows.Forms;

namespace Siticone_hrms.AppUserControl
{
    public class AttendanceExportDialog : Form
    {
        // ── Company / System constants ────────────────────────────────
        private const string COMPANY_NAME = "Jeff and Jess Hardware and Construction Supplies";
        private const string COMPANY_ADDRESS = "Block 1 Lot 7 EVR Road, Brgy. Lawang Pari, CSJDM, Bulacan";
        private const string SYSTEM_NAME = "Human Resource Management System";
        private const string REPORT_TITLE = "Attendance Records";

        // ── data passed in ────────────────────────────────────────────
        private readonly DataTable _data;
        private readonly DateTime _date;

        // ── UI controls ───────────────────────────────────────────────
        private Panel _pnlCSV, _pnlXLSX, _pnlPDF, _pnlDOCX;
        private Panel _selected;
        private Button _btnExport, _btnCancel;
        private Label _lblPreview;
        private string _format = "XLSX";

        public AttendanceExportDialog(DataTable data, DateTime date)
        {
            _data = data;
            _date = date;
            BuildUI();
        }

        // ─────────────────────────────────────────────────────────────
        //  UI BUILD
        // ─────────────────────────────────────────────────────────────
        private void BuildUI()
        {
            Text = "Export Attendance";
            Size = new Size(520, 420);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            BackColor = Color.FromArgb(248, 250, 252);
            Font = new Font("Segoe UI", 9.5f);

            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 60 };
            pnlHeader.Paint += (s, pe) =>
            {
                using (var br = new LinearGradientBrush(pnlHeader.ClientRectangle,
                    Color.FromArgb(99, 102, 241), Color.FromArgb(139, 92, 246),
                    LinearGradientMode.Horizontal))
                    pe.Graphics.FillRectangle(br, pnlHeader.ClientRectangle);
            };
            pnlHeader.Controls.Add(new Label
            {
                Text = "Export Attendance Report",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Location = new Point(18, 10),
                AutoSize = false,
                Size = new Size(400, 24)
            });
            pnlHeader.Controls.Add(new Label
            {
                Text = $"Date: {_date:MMMM dd, yyyy}  —  {_data.Rows.Count} record(s)",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(220, 220, 255),
                BackColor = Color.Transparent,
                Location = new Point(20, 36),
                AutoSize = false,
                Size = new Size(400, 16)
            });
            Controls.Add(pnlHeader);

            Controls.Add(new Label
            {
                Text = "Select export format:",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(20, 74),
                AutoSize = true
            });

            int cardW = 212, cardH = 80, gap = 12, startX = 20, startY = 96;
            _pnlXLSX = MakeFormatCard("Excel (.xlsx)", "Best for spreadsheets & pivot tables",
                Color.FromArgb(33, 115, 70), "XLSX", startX, startY, cardW, cardH);
            _pnlCSV = MakeFormatCard("CSV (.csv)", "Plain text, universally compatible",
                Color.FromArgb(30, 100, 180), "CSV", startX + cardW + gap, startY, cardW, cardH);
            _pnlPDF = MakeFormatCard("PDF (.pdf)", "Print-ready, non-editable format",
                Color.FromArgb(180, 50, 50), "PDF", startX, startY + cardH + gap, cardW, cardH);
            _pnlDOCX = MakeFormatCard("Word (.docx)", "Editable report with table layout",
                Color.FromArgb(40, 90, 160), "DOCX", startX + cardW + gap, startY + cardH + gap, cardW, cardH);
            Controls.AddRange(new Control[] { _pnlXLSX, _pnlCSV, _pnlPDF, _pnlDOCX });
            SelectCard(_pnlXLSX);

            _lblPreview = new Label
            {
                Text = GetPreviewText(),
                Font = new Font("Segoe UI", 8f, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 116, 139),
                BackColor = Color.FromArgb(241, 245, 249),
                Location = new Point(20, 278),
                Size = new Size(462, 36),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };
            Controls.Add(_lblPreview);

            var pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 56, BackColor = Color.White };
            pnlFooter.Paint += (s, pe) =>
            {
                using (var pen = new Pen(Color.FromArgb(226, 232, 240)))
                    pe.Graphics.DrawLine(pen, 0, 0, pnlFooter.Width, 0);
            };

            _btnCancel = new Button
            {
                Text = "Cancel",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 41, 59),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Size = new Size(90, 32),
                Location = new Point(290, 12),
                DialogResult = DialogResult.Cancel,
                Cursor = Cursors.Hand
            };
            _btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);

            _btnExport = new Button
            {
                Text = "Export Now →",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(99, 102, 241),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Size = new Size(116, 32),
                Location = new Point(390, 12),
                Cursor = Cursors.Hand
            };
            _btnExport.FlatAppearance.BorderSize = 0;
            _btnExport.Click += BtnExport_Click;

            pnlFooter.Controls.AddRange(new Control[] { _btnCancel, _btnExport });
            Controls.Add(pnlFooter);
            AcceptButton = _btnExport;
            CancelButton = _btnCancel;
        }

        private Panel MakeFormatCard(string title, string desc, Color accent,
                                     string format, int x, int y, int w, int h)
        {
            var card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                Tag = format
            };
            card.Paint += (s, pe) =>
            {
                bool sel = card == _selected;
                pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(sel ? accent : Color.FromArgb(226, 232, 240), sel ? 2 : 1))
                    pe.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                if (sel)
                    using (var br = new SolidBrush(Color.FromArgb(20, accent)))
                        pe.Graphics.FillRectangle(br, 0, 0, card.Width, card.Height);
                using (var br = new SolidBrush(accent))
                    pe.Graphics.FillRectangle(br, 0, 0, 5, card.Height);
            };
            var lTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                BackColor = Color.Transparent,
                Location = new Point(14, 14),
                AutoSize = false,
                Size = new Size(w - 18, 22),
                TextAlign = ContentAlignment.MiddleLeft
            };
            var lDesc = new Label
            {
                Text = desc,
                Font = new Font("Segoe UI", 8f),
                ForeColor = Color.FromArgb(100, 116, 139),
                BackColor = Color.Transparent,
                Location = new Point(14, 38),
                AutoSize = false,
                Size = new Size(w - 18, 18),
                TextAlign = ContentAlignment.MiddleLeft
            };
            card.Controls.AddRange(new Control[] { lTitle, lDesc });
            Action sel2 = () => SelectCard(card);
            card.Click += (s, e) => sel2();
            lTitle.Click += (s, e) => sel2();
            lDesc.Click += (s, e) => sel2();
            return card;
        }

        private void SelectCard(Panel card)
        {
            _selected = card;
            _format = card.Tag?.ToString() ?? "XLSX";
            _pnlCSV.Invalidate(); _pnlXLSX.Invalidate();
            _pnlPDF.Invalidate(); _pnlDOCX.Invalidate();
            if (_lblPreview != null) _lblPreview.Text = GetPreviewText();
        }

        private string GetPreviewText()
        {
            switch (_format)
            {
                case "CSV": return "ℹ  Saves as Attendance_YYYYMMDD.csv — open with Excel, Google Sheets, or any text editor.";
                case "XLSX": return "ℹ  Saves as Attendance_YYYYMMDD.xlsx — opens directly in Microsoft Excel.";
                case "PDF": return "ℹ  Saves as Attendance_YYYYMMDD.pdf — print-ready, view with any PDF reader.";
                case "DOCX": return "ℹ  Saves as Attendance_YYYYMMDD.docx — opens in Microsoft Word for editing.";
                default: return "";
            }
        }

        // ─────────────────────────────────────────────────────────────
        //  EXPORT DISPATCH
        // ─────────────────────────────────────────────────────────────
        private void BtnExport_Click(object sender, EventArgs e)
        {
            string baseName = $"Attendance_{_date:yyyyMMdd}";
            switch (_format)
            {
                case "CSV": ExportCSV(baseName); break;
                case "XLSX": ExportXLSX(baseName); break;
                case "PDF": ExportPDF(baseName); break;
                case "DOCX": ExportDOCX(baseName); break;
            }
        }

        // ─────────────────────────────────────────────────────────────
        //  CSV
        // ─────────────────────────────────────────────────────────────
        private void ExportCSV(string baseName)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Save CSV File";
                sfd.Filter = "CSV File (*.csv)|*.csv";
                sfd.FileName = baseName + ".csv";
                if (sfd.ShowDialog() != DialogResult.OK) return;
                try
                {
                    var sb = new StringBuilder();

                    // ── Company header — each line is a single merged-looking row ──
                    // We write each info line as ONE quoted cell occupying the full row,
                    // then pad it with spaces so it appears centred at ~80 chars width.
                    const int csvWidth = 80;
                    string CsvCentre(string text)
                    {
                        int pad = Math.Max(0, (csvWidth - text.Length) / 2);
                        return "\"" + new string(' ', pad) + text + "\"";
                    }
                    sb.AppendLine(CsvCentre(COMPANY_NAME));
                    sb.AppendLine(CsvCentre(COMPANY_ADDRESS));
                    sb.AppendLine(CsvCentre(SYSTEM_NAME));
                    sb.AppendLine(CsvCentre(REPORT_TITLE));
                    sb.AppendLine(CsvCentre($"Date: {_date:MMMM dd, yyyy}"));
                    sb.AppendLine(CsvCentre($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}"));
                    sb.AppendLine();

                    // Friendly column names
                    var displayNames = new Dictionary<string, string>
                    {
                        { "EmployeeID",       "Emp ID"        },
                        { "EmployeeName",     "Employee Name" },
                        { "TimeIn",           "Time In"       },
                        { "TimeOut",          "Time Out"      },
                        { "TotalHoursWorked", "Total Hours"   },
                        { "Status",           "Status"        },
                        { "Remarks",          "Remarks"       }
                    };
                    var headers = new List<string>();
                    foreach (DataColumn col in _data.Columns)
                    {
                        string friendly = displayNames.ContainsKey(col.ColumnName)
                            ? displayNames[col.ColumnName] : col.ColumnName;
                        headers.Add($"\"{friendly}\"");
                    }
                    sb.AppendLine(string.Join(",", headers));

                    foreach (DataRow row in _data.Rows)
                    {
                        var cells = new List<string>();
                        foreach (DataColumn col in _data.Columns)
                        {
                            string val = row[col]?.ToString() ?? "";
                            val = val.Replace("\"", "\"\"");
                            cells.Add($"\"{val}\"");
                        }
                        sb.AppendLine(string.Join(",", cells));
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    ShowSuccess(sfd.FileName, "CSV");
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex) { ShowError(ex); }
            }
        }

        // ─────────────────────────────────────────────────────────────
        //  XLSX — professional, no colour fills on column headers
        // ─────────────────────────────────────────────────────────────
        private void ExportXLSX(string baseName)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Save Excel File";
                sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                sfd.FileName = baseName + ".xlsx";
                if (sfd.ShowDialog() != DialogResult.OK) return;
                try
                {
                    var wb = new ClosedXML.Excel.XLWorkbook();
                    var ws = wb.Worksheets.Add("Attendance");
                    int totalCols = _data.Columns.Count;

                    // ── Helper: merged centred header row ────────────
                    // We use columns 1..totalCols and set WrapText=false so text
                    // stays on one line and centres properly inside the merged range.
                    void HeaderRow(int row, string text, int fontSize, bool bold, string hexColor)
                    {
                        ws.Cell(row, 1).Value = text;
                        var rng = ws.Range(row, 1, row, totalCols);
                        rng.Merge();
                        rng.Style.Font.Bold = bold;
                        rng.Style.Font.FontSize = fontSize;
                        rng.Style.Font.FontColor = ClosedXML.Excel.XLColor.FromHtml(hexColor);
                        rng.Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
                        rng.Style.Alignment.Vertical = ClosedXML.Excel.XLAlignmentVerticalValues.Center;
                        rng.Style.Alignment.WrapText = false;
                    }

                    // Company header — no background fill, clean text only
                    // Add top padding row
                    ws.Row(1).Height = 8;
                    HeaderRow(2, COMPANY_NAME, 13, true, "#1E293B");
                    ws.Row(2).Height = 22;
                    HeaderRow(3, COMPANY_ADDRESS, 9, false, "#64748B");
                    ws.Row(3).Height = 16;
                    HeaderRow(4, SYSTEM_NAME, 10, true, "#334155");
                    ws.Row(4).Height = 18;
                    HeaderRow(5, REPORT_TITLE, 12, true, "#1E293B");
                    ws.Row(5).Height = 22;
                    HeaderRow(6, $"Date: {_date:MMMM dd, yyyy}   |   Generated: {DateTime.Now:yyyy-MM-dd HH:mm}",
                              9, false, "#64748B");
                    ws.Row(6).Height = 16;

                    // Thin divider under header + bottom padding
                    var divider = ws.Range(6, 1, 6, totalCols);
                    divider.Style.Border.BottomBorder =
                        ClosedXML.Excel.XLBorderStyleValues.Thin;
                    divider.Style.Border.BottomBorderColor =
                        ClosedXML.Excel.XLColor.FromArgb(203, 213, 225);

                    ws.Row(7).Height = 6; // spacer

                    // ── Column header row — no fill, bold dark text ──
                    int headerRow = 8;
                    var colDisplayNames = new[]
                    {
                        "Emp ID", "Employee Name", "Time In", "Time Out",
                        "Total Hours", "Status", "Remarks"
                    };
                    var colDataKeys = new[]
                    {
                        "EmployeeID", "EmployeeName", "TimeIn", "TimeOut",
                        "TotalHoursWorked", "Status", "Remarks"
                    };

                    for (int c = 0; c < _data.Columns.Count; c++)
                    {
                        string colName = _data.Columns[c].ColumnName;
                        string display = colName;
                        for (int k = 0; k < colDataKeys.Length; k++)
                            if (colDataKeys[k] == colName) { display = colDisplayNames[k]; break; }

                        var cell = ws.Cell(headerRow, c + 1);
                        cell.Value = display;
                        cell.Style.Font.Bold = true;
                        cell.Style.Font.FontSize = 10;
                        cell.Style.Font.FontColor =
                            ClosedXML.Excel.XLColor.FromArgb(30, 41, 59);
                        cell.Style.Alignment.Horizontal =
                            ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
                        // Bottom rule only — no fill
                        cell.Style.Border.BottomBorder =
                            ClosedXML.Excel.XLBorderStyleValues.Medium;
                        cell.Style.Border.BottomBorderColor =
                            ClosedXML.Excel.XLColor.FromArgb(30, 41, 59);
                        cell.Style.Border.TopBorder =
                            ClosedXML.Excel.XLBorderStyleValues.Thin;
                        cell.Style.Border.TopBorderColor =
                            ClosedXML.Excel.XLColor.FromArgb(203, 213, 225);
                    }

                    // ── Data rows ────────────────────────────────────
                    for (int r = 0; r < _data.Rows.Count; r++)
                    {
                        for (int c = 0; c < _data.Columns.Count; c++)
                        {
                            var cell = ws.Cell(headerRow + 1 + r, c + 1);
                            string val = _data.Rows[r][c]?.ToString() ?? "";
                            cell.Value = val;
                            cell.Style.Alignment.Horizontal =
                                ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
                            cell.Style.Border.BottomBorder =
                                ClosedXML.Excel.XLBorderStyleValues.Hair;
                            cell.Style.Border.BottomBorderColor =
                                ClosedXML.Excel.XLColor.FromArgb(226, 232, 240);

                            if (r % 2 == 1)
                                cell.Style.Fill.BackgroundColor =
                                    ClosedXML.Excel.XLColor.FromArgb(248, 250, 252);

                            if (_data.Columns[c].ColumnName == "Status")
                            {
                                switch (val)
                                {
                                    case "Present": cell.Style.Font.FontColor = ClosedXML.Excel.XLColor.FromArgb(22, 163, 74); break;
                                    case "Absent": cell.Style.Font.FontColor = ClosedXML.Excel.XLColor.FromArgb(220, 38, 38); break;
                                    case "Late": cell.Style.Font.FontColor = ClosedXML.Excel.XLColor.FromArgb(180, 130, 0); break;
                                    case "Half Day": cell.Style.Font.FontColor = ClosedXML.Excel.XLColor.FromArgb(20, 184, 166); break;
                                }
                                cell.Style.Font.Bold = true;
                            }
                        }
                    }

                    // ── Auto-fit columns FIRST so merged header centres correctly ──
                    ws.Columns().AdjustToContents(8, headerRow + _data.Rows.Count);
                    int[] minW = { 8, 22, 10, 10, 12, 10, 32 };
                    for (int c = 0; c < Math.Min(minW.Length, totalCols); c++)
                        if (ws.Column(c + 1).Width < minW[c])
                            ws.Column(c + 1).Width = minW[c];

                    // Re-apply centre alignment on header rows now that column widths are final
                    for (int r = 2; r <= 6; r++)
                    {
                        var rng = ws.Range(r, 1, r, totalCols);
                        rng.Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
                        rng.Style.Alignment.WrapText = false;
                    }

                    // ── Footer ───────────────────────────────────────
                    int footerRow = headerRow + _data.Rows.Count + 2;
                    ws.Cell(footerRow, 1).Value =
                        $"Total Records: {_data.Rows.Count}   |   {COMPANY_NAME}";
                    var footRange = ws.Range(footerRow, 1, footerRow, totalCols);
                    footRange.Merge();
                    footRange.Style.Font.Italic = true;
                    footRange.Style.Font.FontSize = 8;
                    footRange.Style.Font.FontColor =
                        ClosedXML.Excel.XLColor.FromArgb(100, 116, 139);
                    footRange.Style.Alignment.Horizontal =
                        ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
                    footRange.Style.Border.TopBorder =
                        ClosedXML.Excel.XLBorderStyleValues.Thin;
                    footRange.Style.Border.TopBorderColor =
                        ClosedXML.Excel.XLColor.FromArgb(203, 213, 225);

                    // Page margins (in inches): wider left/right
                    ws.PageSetup.Margins.Left = 1.0;
                    ws.PageSetup.Margins.Right = 1.0;
                    ws.PageSetup.Margins.Top = 0.75;
                    ws.PageSetup.Margins.Bottom = 0.75;

                    wb.SaveAs(sfd.FileName);
                    ShowSuccess(sfd.FileName, "Excel");
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex) { ShowError(ex); }
            }
        }

        // ─────────────────────────────────────────────────────────────
        //  PDF — raw PDF writer using Tm for absolute text positioning
        // ─────────────────────────────────────────────────────────────
        private void ExportPDF(string baseName)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Save PDF File";
                sfd.Filter = "PDF Document (*.pdf)|*.pdf";
                sfd.FileName = baseName + ".pdf";
                if (sfd.ShowDialog() != DialogResult.OK) return;
                try
                {
                    WritePdfManually(sfd.FileName);
                    ShowSuccess(sfd.FileName, "PDF");
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex) { ShowError(ex); }
            }
        }

        /// <summary>
        /// Each text cell uses a separate BT...ET block with the Tm operator for
        /// absolute positioning — this is the only reliable way to place text in
        /// arbitrary positions in raw PDF without using external libraries.
        /// Page: A4 Landscape 842 × 595 pt. Y = 0 at page BOTTOM.
        /// </summary>
        private void WritePdfManually(string path)
        {
            // ── Column layout ─────────────────────────────────────────
            var colDataKeys = new[] { "EmployeeID", "EmployeeName", "TimeIn", "TimeOut",
                                        "TotalHoursWorked", "Status", "Remarks" };
            var colHdrLabels = new[] { "Emp ID", "Employee Name", "Time In", "Time Out",
                                        "Total Hrs", "Status", "Remarks" };
            double[] colRatios = { 0.07, 0.18, 0.09, 0.09, 0.09, 0.09, 0.39 };

            const double pageW = 842, pageH = 595;
            const double mL = 60, mR = 60, mT = 36, mB = 28;
            double contentW = pageW - mL - mR;   // 722 pt

            // Pre-compute absolute column left-X positions
            var colWidths = new double[colRatios.Length];
            var colX = new double[colRatios.Length];
            double xAcc = mL;
            for (int i = 0; i < colRatios.Length; i++)
            {
                colWidths[i] = Math.Round(contentW * colRatios[i], 2);
                colX[i] = xAcc;
                xAcc += colWidths[i];
            }

            const double rowH = 18;
            const double hdrRowH = 22;
            const double lineH = 16;   // increased line height for more header breathing room

            var cs = new StringBuilder();

            // ── Emit one text cell: own BT/ET + Tm for absolute XY ───
            // fontRef: "/F1" = Helvetica-Bold, "/F2" = Helvetica
            void Cell(string fontRef, double fontSize,
                      double r, double g, double b,
                      double tx, double ty, string text)
            {
                if (string.IsNullOrEmpty(text)) return;
                cs.AppendLine("BT");
                cs.AppendLine($"{fontRef} {fontSize:F1} Tf");
                cs.AppendLine($"{r:F3} {g:F3} {b:F3} rg");
                cs.AppendLine($"1 0 0 1 {tx:F2} {ty:F2} Tm");
                cs.AppendLine($"({EscPdf(text)}) Tj");
                cs.AppendLine("ET");
            }

            // ── Company header block ──────────────────────────────────
            double compBlockH = lineH * 5 + 18;  // extra top+bottom padding
            double compTopY = mT;
            double compBarPdfY = pageH - compTopY - compBlockH;

            // light grey background
            cs.AppendLine($"q 0.953 0.961 0.969 rg {mL:F2} {compBarPdfY:F2} {contentW:F2} {compBlockH:F2} re f Q");
            // thin divider under header
            cs.AppendLine($"q 0.714 0.749 0.792 RG 0.5 w {mL:F2} {compBarPdfY:F2} m {mL + contentW:F2} {compBarPdfY:F2} l S Q");

            double lY = compTopY + 10;  // more top padding inside header

            Cell("/F1", 11, 0.118, 0.141, 0.239,
                 CentreX(COMPANY_NAME, 11, pageW), pageH - lY - 11, COMPANY_NAME);
            lY += lineH;

            Cell("/F2", 8, 0.392, 0.455, 0.545,
                 CentreX(COMPANY_ADDRESS, 8, pageW), pageH - lY - 8, COMPANY_ADDRESS);
            lY += lineH;

            Cell("/F1", 9, 0.204, 0.243, 0.302,
                 CentreX(SYSTEM_NAME, 9, pageW), pageH - lY - 9, SYSTEM_NAME);
            lY += lineH;

            Cell("/F1", 11, 0.118, 0.141, 0.239,
                 CentreX(REPORT_TITLE, 11, pageW), pageH - lY - 11, REPORT_TITLE);
            lY += lineH;

            string dateLine = $"Date: {_date:MMMM dd, yyyy}   |   Generated: {DateTime.Now:yyyy-MM-dd HH:mm}";
            Cell("/F2", 7.5, 0.392, 0.455, 0.545,
                 CentreX(dateLine, 7.5, pageW), pageH - lY - 7.5, dateLine);
            lY += lineH;

            double curY = lY + 2;   // top of table (distance from page top)

            // ── Column header row — white bg, dark bold text, bottom rule ──
            double hdrPdfY = pageH - curY - hdrRowH;

            cs.AppendLine($"q 1 1 1 rg {mL:F2} {hdrPdfY:F2} {contentW:F2} {hdrRowH:F2} re f Q");
            // thick bottom rule
            cs.AppendLine($"q 0.204 0.243 0.302 RG 0.8 w {mL:F2} {hdrPdfY:F2} m {mL + contentW:F2} {hdrPdfY:F2} l S Q");
            // thin top rule
            cs.AppendLine($"q 0.714 0.749 0.792 RG 0.4 w {mL:F2} {hdrPdfY + hdrRowH:F2} m {mL + contentW:F2} {hdrPdfY + hdrRowH:F2} l S Q");

            for (int c = 0; c < colHdrLabels.Length; c++)
                Cell("/F1", 8, 0.118, 0.141, 0.239, colX[c] + 3, hdrPdfY + 7, colHdrLabels[c]);

            curY += hdrRowH;

            // ── Data rows ─────────────────────────────────────────────
            for (int r = 0; r < _data.Rows.Count; r++)
            {
                if (curY + rowH > pageH - mB) break;

                double rowPdfY = pageH - curY - rowH;

                // alternate shading
                if (r % 2 == 1)
                    cs.AppendLine($"q 0.969 0.980 0.992 rg {mL:F2} {rowPdfY:F2} {contentW:F2} {rowH:F2} re f Q");

                // bottom hairline
                cs.AppendLine($"q 0.878 0.902 0.925 RG 0.3 w {mL:F2} {rowPdfY:F2} m {mL + contentW:F2} {rowPdfY:F2} l S Q");

                for (int c = 0; c < colDataKeys.Length; c++)
                {
                    string val = _data.Columns.Contains(colDataKeys[c])
                        ? _data.Rows[r][colDataKeys[c]]?.ToString() ?? "" : "";

                    // clip to column width
                    int maxCh = Math.Max(1, (int)(colWidths[c] / 4.8));
                    if (val.Length > maxCh) val = val.Substring(0, maxCh - 1) + ".";

                    double cr = 0.059, cg = 0.090, cb = 0.161;
                    if (colDataKeys[c] == "Status")
                    {
                        switch (val)
                        {
                            case "Present": cr = 0.086; cg = 0.639; cb = 0.290; break;
                            case "Absent": cr = 0.863; cg = 0.149; cb = 0.149; break;
                            case "Late": cr = 0.706; cg = 0.510; cb = 0.000; break;
                            case "Half Day": cr = 0.078; cg = 0.722; cb = 0.651; break;
                        }
                        Cell("/F1", 7.5, cr, cg, cb, colX[c] + 3, rowPdfY + 5, val);
                    }
                    else
                    {
                        Cell("/F2", 7.5, cr, cg, cb, colX[c] + 3, rowPdfY + 5, val);
                    }
                }
                curY += rowH;
            }

            // ── Outer table border ────────────────────────────────────
            double tableTopPdfY = pageH - lY - 2 - hdrRowH;
            double tableBotPdfY = pageH - curY;
            cs.AppendLine($"q 0.714 0.749 0.792 RG 0.4 w " +
                          $"{mL:F2} {tableBotPdfY:F2} {contentW:F2} {tableTopPdfY + hdrRowH - tableBotPdfY:F2} re S Q");

            // ── Vertical column dividers ──────────────────────────────
            cs.AppendLine("q 0.878 0.902 0.925 RG 0.3 w");
            for (int c = 1; c < colHdrLabels.Length; c++)
                cs.AppendLine($"{colX[c]:F2} {tableBotPdfY:F2} m {colX[c]:F2} {tableTopPdfY + hdrRowH:F2} l S");
            cs.AppendLine("Q");

            // ── Footer line ───────────────────────────────────────────
            string footText = $"Total Records: {_data.Rows.Count}   |   {COMPANY_NAME}   |   {SYSTEM_NAME}";
            Cell("/F2", 7, 0.392, 0.455, 0.545, mL, mB - 4, footText);

            // ── Assemble PDF binary ───────────────────────────────────
            var enc = Encoding.GetEncoding(1252);
            byte[] cbytes = enc.GetBytes(cs.ToString());
            var offsets = new List<long>();

            using (var ms = new MemoryStream())
            using (var bw = new BinaryWriter(ms, enc))
            {
                void W(string s) => bw.Write(enc.GetBytes(s));
                long P() => ms.Position;

                W("%PDF-1.4\n%\xE2\xE3\xCF\xD3\n");

                offsets.Add(P());
                W("1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");

                offsets.Add(P());
                W("2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n");

                offsets.Add(P());
                W($"3 0 obj\n<< /Type /Page /Parent 2 0 R " +
                  $"/MediaBox [0 0 {pageW:F0} {pageH:F0}] " +
                  $"/Resources << /Font << /F1 4 0 R /F2 5 0 R >> >> " +
                  $"/Contents 6 0 R >>\nendobj\n");

                offsets.Add(P());
                W("4 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold >>\nendobj\n");

                offsets.Add(P());
                W("5 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>\nendobj\n");

                offsets.Add(P());
                W($"6 0 obj\n<< /Length {cbytes.Length} >>\nstream\n");
                bw.Write(cbytes);
                W("\nendstream\nendobj\n");

                long xrefPos = P();
                W($"xref\n0 {offsets.Count + 1}\n");
                W("0000000000 65535 f \n");
                foreach (var off in offsets) W($"{off:D10} 00000 n \n");
                W($"trailer\n<< /Size {offsets.Count + 1} /Root 1 0 R >>\n");
                W($"startxref\n{xrefPos}\n%%EOF\n");

                File.WriteAllBytes(path, ms.ToArray());
            }
        }

        private static double CentreX(string text, double fontSize, double pageW)
            => Math.Max(36, (pageW - fontSize * 0.54 * text.Length) / 2.0);

        private static string EscPdf(string s) =>
            s.Replace("\\", "\\\\")
             .Replace("(", "\\(")
             .Replace(")", "\\)")
             .Replace("\r", "")
             .Replace("\n", " ");

        // ─────────────────────────────────────────────────────────────
        //  DOCX — full-width table, no colour fills on column headers
        // ─────────────────────────────────────────────────────────────
        private void ExportDOCX(string baseName)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Save Word Document";
                sfd.Filter = "Word Document (*.docx)|*.docx";
                sfd.FileName = baseName + ".docx";
                if (sfd.ShowDialog() != DialogResult.OK) return;
                try
                {
                    WriteDocxManually(sfd.FileName);
                    ShowSuccess(sfd.FileName, "Word");
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex) { ShowError(ex); }
            }
        }

        private void WriteDocxManually(string path)
        {
            var body = new StringBuilder();
            body.Append(DocxHeader());

            // ── Company / report header ──────────────────────────────
            body.Append(DocxPara(COMPANY_NAME, "1E293B", "26", bold: true, center: true, spAfter: "80", spBefore: "120"));
            body.Append(DocxPara(COMPANY_ADDRESS, "64748B", "16", bold: false, center: true, spAfter: "60"));
            body.Append(DocxPara(SYSTEM_NAME, "334155", "18", bold: true, center: true, spAfter: "60"));
            body.Append(DocxPara(REPORT_TITLE, "1E293B", "24", bold: true, center: true, spAfter: "60"));
            body.Append(DocxPara(
                $"Date: {_date:MMMM dd, yyyy}   |   Generated: {DateTime.Now:yyyy-MM-dd HH:mm}",
                "64748B", "14", bold: false, center: true, spAfter: "240"));

            // ── Table — 13680 twips = A4 landscape usable width at 1080-twip margins ──
            var colKeys = new[] { "EmployeeID", "EmployeeName", "TimeIn", "TimeOut",
                                    "TotalHoursWorked", "Status", "Remarks" };
            var colNames = new[] { "Emp ID", "Employee Name", "Time In", "Time Out",
                                    "Total Hours", "Status", "Remarks" };
            var colTwips = new[] { 860, 2280, 1140, 1140, 1330, 1240, 5690 };

            body.Append("<w:tbl>");
            body.Append(@"<w:tblPr>
  <w:tblW w:w=""13680"" w:type=""dxa""/>
  <w:jc w:val=""center""/>
  <w:tblBorders>
    <w:top    w:val=""single"" w:sz=""4"" w:color=""CBD5E1""/>
    <w:left   w:val=""single"" w:sz=""4"" w:color=""CBD5E1""/>
    <w:bottom w:val=""single"" w:sz=""4"" w:color=""CBD5E1""/>
    <w:right  w:val=""single"" w:sz=""4"" w:color=""CBD5E1""/>
    <w:insideH w:val=""single"" w:sz=""4"" w:color=""E2E8F0""/>
    <w:insideV w:val=""single"" w:sz=""4"" w:color=""E2E8F0""/>
  </w:tblBorders>
  <w:tblCellMar>
    <w:top    w:w=""80""  w:type=""dxa""/>
    <w:left   w:w=""100"" w:type=""dxa""/>
    <w:bottom w:w=""80""  w:type=""dxa""/>
    <w:right  w:w=""100"" w:type=""dxa""/>
  </w:tblCellMar>
</w:tblPr>");

            // Column header row — no fill, bold dark text, thick bottom border only
            body.Append("<w:tr>");
            body.Append(@"<w:trPr>
  <w:trHeight w:val=""420""/>
  <w:tblHeader/>
</w:trPr>");
            for (int c = 0; c < colNames.Length; c++)
            {
                body.Append($@"<w:tc>
  <w:tcPr>
    <w:tcW w:w=""{colTwips[c]}"" w:type=""dxa""/>
    <w:shd w:val=""clear"" w:color=""auto"" w:fill=""FFFFFF""/>
    <w:tcBorders>
      <w:bottom w:val=""single"" w:sz=""12"" w:color=""1E293B""/>
    </w:tcBorders>
    <w:vAlign w:val=""center""/>
  </w:tcPr>
  <w:p>
    <w:pPr><w:jc w:val=""center""/><w:spacing w:before=""0"" w:after=""0""/></w:pPr>
    <w:r>
      <w:rPr><w:b/><w:color w:val=""1E293B""/><w:sz w:val=""18""/></w:rPr>
      <w:t>{XmlEsc(colNames[c])}</w:t>
    </w:r>
  </w:p>
</w:tc>");
            }
            body.Append("</w:tr>");

            // Data rows
            for (int r = 0; r < _data.Rows.Count; r++)
            {
                string fill = r % 2 == 0 ? "FFFFFF" : "F8FAFC";
                body.Append("<w:tr>");
                body.Append(@"<w:trPr><w:trHeight w:val=""380""/></w:trPr>");
                for (int c = 0; c < colKeys.Length; c++)
                {
                    string val = _data.Columns.Contains(colKeys[c])
                        ? _data.Rows[r][colKeys[c]]?.ToString() ?? "" : "";

                    string color = "0F172A";
                    bool bold = false;
                    if (colKeys[c] == "Status")
                    {
                        bold = true;
                        switch (val)
                        {
                            case "Present": color = "16A34A"; break;
                            case "Absent": color = "DC2626"; break;
                            case "Late": color = "B48200"; break;
                            case "Half Day": color = "0D9488"; break;
                        }
                    }
                    string boldTag = bold ? "<w:b/>" : "";
                    body.Append($@"<w:tc>
  <w:tcPr>
    <w:tcW w:w=""{colTwips[c]}"" w:type=""dxa""/>
    <w:shd w:val=""clear"" w:color=""auto"" w:fill=""{fill}""/>
    <w:vAlign w:val=""center""/>
  </w:tcPr>
  <w:p>
    <w:pPr><w:jc w:val=""center""/><w:spacing w:before=""0"" w:after=""0""/></w:pPr>
    <w:r>
      <w:rPr>{boldTag}<w:color w:val=""{color}""/><w:sz w:val=""16""/></w:rPr>
      <w:t>{XmlEsc(val)}</w:t>
    </w:r>
  </w:p>
</w:tc>");
                }
                body.Append("</w:tr>");
            }
            body.Append("</w:tbl>");

            body.Append(DocxPara(
                $"Total Records: {_data.Rows.Count}   |   {COMPANY_NAME}",
                "64748B", "14", bold: false, center: true,
                spAfter: "0", italic: true, spBefore: "160"));

            body.Append("</w:body></w:document>");

            // Package as ZIP
            string relsXml = @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">
  <Relationship Id=""rId1""
    Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument""
    Target=""word/document.xml""/>
</Relationships>";
            string wordRels = @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">
</Relationships>";
            string contentTypes = @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<Types xmlns=""http://schemas.openxmlformats.org/package/2006/content-types"">
  <Default Extension=""rels"" ContentType=""application/vnd.openxmlformats-package.relationships+xml""/>
  <Default Extension=""xml""  ContentType=""application/xml""/>
  <Override PartName=""/word/document.xml""
    ContentType=""application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml""/>
</Types>";

            using (var fs = new FileStream(path, FileMode.Create))
            using (var zip = new ZipArchive(fs, ZipArchiveMode.Create))
            {
                void AddEntry(string name, string content)
                {
                    var entry = zip.CreateEntry(name, CompressionLevel.Optimal);
                    using (var sw = new StreamWriter(entry.Open(), Encoding.UTF8))
                        sw.Write(content);
                }
                AddEntry("[Content_Types].xml", contentTypes);
                AddEntry("_rels/.rels", relsXml);
                AddEntry("word/document.xml", body.ToString());
                AddEntry("word/_rels/document.xml.rels", wordRels);
            }
        }

        private static string DocxPara(string text, string hexColor, string halfPtSize,
                                        bool bold, bool center, string spAfter = "200",
                                        bool italic = false, string spBefore = "0")
        {
            string jc = center ? @"<w:jc w:val=""center""/>" : "";
            string bTag = bold ? "<w:b/>" : "";
            string iTag = italic ? "<w:i/>" : "";
            return $@"<w:p>
  <w:pPr>{jc}<w:spacing w:before=""{spBefore}"" w:after=""{spAfter}""/></w:pPr>
  <w:r>
    <w:rPr>{bTag}{iTag}<w:color w:val=""{hexColor}""/><w:sz w:val=""{halfPtSize}""/></w:rPr>
    <w:t>{XmlEsc(text)}</w:t>
  </w:r>
</w:p>";
        }

        private static string DocxHeader() =>
@"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<w:document xmlns:mc=""http://schemas.openxmlformats.org/markup-compatibility/2006""
            xmlns:r=""http://schemas.openxmlformats.org/officeDocument/2006/relationships""
            xmlns:w=""http://schemas.openxmlformats.org/wordprocessingml/2006/main""
            xmlns:w14=""http://schemas.microsoft.com/office/word/2010/wordml""
            mc:Ignorable=""w14"">
<w:body>
<w:sectPr>
  <w:pgSz w:w=""15840"" w:h=""12240"" w:orient=""landscape""/>
  <w:pgMar w:top=""1080"" w:right=""1080"" w:bottom=""1080"" w:left=""1080""/>
</w:sectPr>";

        private static string XmlEsc(string s) =>
            s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
             .Replace("\"", "&quot;").Replace("'", "&apos;");

        // ─────────────────────────────────────────────────────────────
        //  ERROR HELPER  (success popup removed — OS dialog is enough)
        // ─────────────────────────────────────────────────────────────
        private void ShowSuccess(string filePath, string format)
        {
            var result = MessageBox.Show(
                $"Attendance exported successfully as {format}!\n\nFile: {Path.GetFileName(filePath)}\n\nDo you want to open the file now?",
                "Export Complete", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (result == DialogResult.Yes)
            {
                try { System.Diagnostics.Process.Start(filePath); }
                catch
                {
                    MessageBox.Show("Could not open the file automatically.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private static void ShowError(Exception ex) =>
            MessageBox.Show($"Export failed:\n\n{ex.Message}", "Export Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}