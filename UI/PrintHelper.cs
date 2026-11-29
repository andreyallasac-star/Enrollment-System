using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using Model;

namespace UI
{
    public static class PrintHelper
    {
        public static void PreviewOfficialInvoice(InvoiceData invoice)
        {
            try
            {
                if (invoice == null)
                {
                    MessageBox.Show("Unable to load invoice details for this receipt.", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                PrintDocument doc = new PrintDocument();
                doc.DocumentName = $"Official_Invoice_{invoice.InvoiceNumber}";
                doc.PrintPage += (s, e) => DrawOfficialInvoice(e, invoice);

                using (PrintPreviewDialog preview = new PrintPreviewDialog())
                {
                    preview.Document = doc;
                    preview.WindowState = FormWindowState.Maximized;
                    preview.Text = $"Official Receipt / Billing Invoice - {invoice.InvoiceNumber}";
                    preview.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening print preview: " + ex.Message, "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void PreviewStatementOfAccount(SoaData soa)
        {
            try
            {
                if (soa == null || soa.Profile == null)
                {
                    MessageBox.Show("Please search for a student first before printing Statement of Account.", "Print SOA", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                PrintDocument doc = new PrintDocument();
                doc.DocumentName = $"SOA_{soa.Profile.StudentId}";
                doc.PrintPage += (s, e) => DrawStatementOfAccount(e, soa);

                using (PrintPreviewDialog preview = new PrintPreviewDialog())
                {
                    preview.Document = doc;
                    preview.WindowState = FormWindowState.Maximized;
                    preview.Text = $"Statement of Account (SOA) - {soa.Profile.StudentId}";
                    preview.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening SOA preview: " + ex.Message, "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void PreviewRegistrationForm(CorData cor)
        {
            try
            {
                if (cor == null || cor.Profile == null)
                {
                    MessageBox.Show("No active enrollment found to print Registration Form.", "Print Registration Form", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                PrintDocument doc = new PrintDocument();
                doc.DocumentName = $"COR_{cor.Profile.StudentId}";
                doc.PrintPage += (s, e) => DrawRegistrationForm(e, cor);

                using (PrintPreviewDialog preview = new PrintPreviewDialog())
                {
                    preview.Document = doc;
                    preview.WindowState = FormWindowState.Maximized;
                    preview.Text = $"Certificate of Registration - {cor.Profile.StudentId}";
                    preview.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Registration Form preview: " + ex.Message, "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void DrawOfficialInvoice(PrintPageEventArgs e, InvoiceData inv)
        {
            Graphics g = e.Graphics;
            int left = e.MarginBounds.Left;
            int right = e.MarginBounds.Right;
            int width = right - left;
            int y = e.MarginBounds.Top;

            using var fSchool = new Font("Segoe UI", 16, FontStyle.Bold);
            using var fSub = new Font("Segoe UI", 9.5f);
            using var fTitle = new Font("Segoe UI", 14, FontStyle.Bold);
            using var fBold = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            using var fReg = new Font("Segoe UI", 10.5f);
            using var fTotal = new Font("Segoe UI", 12, FontStyle.Bold);
            using var fSmall = new Font("Segoe UI", 8.5f, FontStyle.Italic);
            using var penDark = new Pen(Color.Black, 1.5f);
            using var penGray = new Pen(Color.Gray, 1f);

            var centerFmt = new StringFormat { Alignment = StringAlignment.Center };
            var rightFmt = new StringFormat { Alignment = StringAlignment.Far };

            g.DrawString(SchoolConfig.SchoolName, fSchool, Brushes.Black, new RectangleF(left, y, width, 30), centerFmt);
            y += 28;
            g.DrawString(SchoolConfig.SchoolAddress, fSub, Brushes.DimGray, new RectangleF(left, y, width, 20), centerFmt);
            y += 18;
            g.DrawString(SchoolConfig.SchoolContact, fSub, Brushes.DimGray, new RectangleF(left, y, width, 20), centerFmt);
            y += 26;
            g.DrawLine(penDark, left, y, right, y);
            y += 12;

            string title = inv.Status == "Voided"
                ? "OFFICIAL RECEIPT / BILLING INVOICE [VOIDED]"
                : "OFFICIAL RECEIPT / BILLING INVOICE";
            g.DrawString(title, fTitle, inv.Status == "Voided" ? Brushes.Crimson : Brushes.Black, new RectangleF(left, y, width, 28), centerFmt);
            y += 34;

            if (inv.Status == "Voided" && !string.IsNullOrWhiteSpace(inv.VoidReason))
            {
                g.DrawString($"VOID REASON: {inv.VoidReason}", fBold, Brushes.Crimson, new RectangleF(left, y, width, 22), centerFmt);
                y += 26;
            }

            g.DrawString($"Invoice / OR No.: {inv.InvoiceNumber} (OR #{inv.ReceiptId})", fBold, Brushes.Black, left, y);
            g.DrawString($"Date: {inv.PaymentDate:MMMM dd, yyyy hh:mm tt}", fReg, Brushes.Black, new RectangleF(left, y, width, 22), rightFmt);
            y += 28;

            g.DrawRectangle(penGray, left, y, width, 96);
            int bx = left + 12, by = y + 10;
            g.DrawString($"Student ID:   {inv.StudentId}", fBold, Brushes.Black, bx, by);
            g.DrawString($"School Year:  {inv.SchoolYear}", fReg, Brushes.Black, left + width / 2, by);
            by += 26;
            g.DrawString($"Student Name: {inv.StudentName}", fReg, Brushes.Black, bx, by);
            by += 26;
            g.DrawString($"Grade Level:  {inv.GradeLevel}", fReg, Brushes.Black, bx, by);
            g.DrawString($"Section:      {inv.Section}", fReg, Brushes.Black, left + width / 2, by);
            y += 112;

            g.FillRectangle(Brushes.Gainsboro, left, y, width, 28);
            g.DrawRectangle(penGray, left, y, width, 28);
            g.DrawString("Description", fBold, Brushes.Black, left + 10, y + 5);
            g.DrawString("Payment Method", fBold, Brushes.Black, left + (int)(width * 0.50), y + 5);
            g.DrawString("Amount (₱)", fBold, Brushes.Black, new RectangleF(left, y + 5, width - 10, 22), rightFmt);
            y += 28;

            g.DrawRectangle(penGray, left, y, width, 34);
            g.DrawString($"Tuition & Miscellaneous Fees (SY {inv.SchoolYear})", fReg, Brushes.Black, left + 10, y + 8);
            g.DrawString(inv.PaymentMethod, fReg, Brushes.Black, left + (int)(width * 0.50), y + 8);
            g.DrawString($"₱{inv.AmountPaid:N2}", fBold, Brushes.Black, new RectangleF(left, y + 8, width - 10, 24), rightFmt);
            y += 48;

            int labelX = left + (int)(width * 0.45);
            void DrawRow(string lbl, string val, Font f, Brush b = null)
            {
                g.DrawString(lbl, f, b ?? Brushes.Black, labelX, y);
                g.DrawString(val, f, b ?? Brushes.Black, new RectangleF(left, y, width - 10, 24), rightFmt);
                y += 24;
            }

            DrawRow("Total Assessment:", $"₱{inv.TotalAssessment:N2}", fReg);
            DrawRow("Amount Paid (This Invoice):", $"₱{inv.AmountPaid:N2}", fBold);
            DrawRow("Cash Tendered:", $"₱{inv.AmountTendered:N2}", fReg);
            DrawRow("Change (Sukli):", $"₱{inv.ChangeAmount:N2}", fBold, Brushes.DarkBlue);
            DrawRow("Total Paid to Date:", $"₱{inv.TotalPaidToDate:N2}", fReg);
            y += 4;
            g.DrawLine(penDark, labelX, y, right, y);
            y += 8;

            string balLabel = inv.RemainingBalance <= 0 ? "FULLY PAID (₱0.00)" : $"₱{inv.RemainingBalance:N2}";
            DrawRow("Remaining Balance:", balLabel, fTotal, inv.RemainingBalance <= 0 ? Brushes.DarkGreen : Brushes.Black);
            y += 40;

            g.DrawString($"Processed By: {inv.ProcessedBy}", fBold, Brushes.Black, left, y);
            y += 40;
            g.DrawLine(penGray, left, y, left + 220, y);
            y += 6;
            g.DrawString("Cashier / Authorized Signature", fSmall, Brushes.DimGray, left, y);
            y += 30;
            g.DrawString("This Official Receipt / Billing Invoice serves as valid proof of payment.", fSmall, Brushes.DimGray, new RectangleF(left, y, width, 20), centerFmt);
        }

        private static void DrawStatementOfAccount(PrintPageEventArgs e, SoaData soa)
        {
            Graphics g = e.Graphics;
            var p = soa.Profile;
            int left = e.MarginBounds.Left;
            int right = e.MarginBounds.Right;
            int width = right - left;
            int y = e.MarginBounds.Top;

            using var fSchool = new Font("Segoe UI", 15, FontStyle.Bold);
            using var fSub = new Font("Segoe UI", 9f);
            using var fTitle = new Font("Segoe UI", 13, FontStyle.Bold);
            using var fSection = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            using var fBold = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            using var fReg = new Font("Segoe UI", 9.5f);
            using var fTotal = new Font("Segoe UI", 11.5f, FontStyle.Bold);
            using var fSmall = new Font("Segoe UI", 8.5f, FontStyle.Italic);
            using var penDark = new Pen(Color.Black, 1.5f);
            using var penGray = new Pen(Color.Gray, 1f);

            var centerFmt = new StringFormat { Alignment = StringAlignment.Center };
            var rightFmt = new StringFormat { Alignment = StringAlignment.Far };

            g.DrawString(SchoolConfig.SchoolName, fSchool, Brushes.Black, new RectangleF(left, y, width, 28), centerFmt);
            y += 26;
            g.DrawString($"{SchoolConfig.SchoolAddress} | {SchoolConfig.SchoolContact}", fSub, Brushes.DimGray, new RectangleF(left, y, width, 18), centerFmt);
            y += 20;
            g.DrawLine(penDark, left, y, right, y);
            y += 8;

            g.DrawString("STATEMENT OF ACCOUNT (SOA)", fTitle, Brushes.Black, new RectangleF(left, y, width, 24), centerFmt);
            y += 22;
            g.DrawString($"Generated On: {DateTime.Now:MMMM dd, yyyy hh:mm tt}", fSub, Brushes.DimGray, new RectangleF(left, y, width, 18), centerFmt);
            y += 22;

            g.DrawRectangle(penGray, left, y, width, 98);
            int bx = left + 10, by = y + 8;
            g.DrawString($"Student ID:   {p.StudentId}", fBold, Brushes.Black, bx, by);
            g.DrawString($"LRN:          {(string.IsNullOrWhiteSpace(p.LRN) ? "N/A" : p.LRN)}", fReg, Brushes.Black, left + width / 2, by);
            by += 22;
            g.DrawString($"Student Name: {p.FullName}", fBold, Brushes.Black, bx, by);
            g.DrawString($"School Year:  {p.SchoolYear}", fReg, Brushes.Black, left + width / 2, by);
            by += 22;
            g.DrawString($"Grade/Sec:    {p.GradeLevel} - {p.Section}", fReg, Brushes.Black, bx, by);
            g.DrawString($"Payment Plan: {p.PaymentPlan}", fBold, Brushes.Black, left + width / 2, by);
            by += 22;
            g.DrawString($"Enrollment:   {p.EnrollmentStatus}", fReg, Brushes.Black, bx, by);
            g.DrawString($"Billing Status: {p.AssessmentStatus}", fBold, Brushes.Black, left + width / 2, by);
            y += 110;

            g.DrawString("I. ASSESSMENT BREAKDOWN", fSection, Brushes.Black, left, y);
            y += 20;

            void DrawLineItem(string desc, string amount, bool bold = false)
            {
                var font = bold ? fBold : fReg;
                g.DrawString(desc, font, Brushes.Black, left + 10, y);
                g.DrawString(amount, font, Brushes.Black, new RectangleF(left, y, width - 10, 20), rightFmt);
                y += 20;
            }

            DrawLineItem("Tuition Fee", $"₱{p.TuitionFee:N2}");
            DrawLineItem("Miscellaneous Fee (Applicable to All)", $"₱{p.OtherFee:N2}");
            DrawLineItem($"Less: Discount ({p.DiscountName})", $"- ₱{p.DiscountAmount:N2}");
            g.DrawLine(penGray, left, y, right, y);
            y += 4;
            DrawLineItem("NET TOTAL ASSESSMENT", $"₱{p.TotalAssessment:N2}", bold: true);
            y += 10;

            if (soa.Schedule != null && soa.Schedule.Count > 0)
            {
                g.DrawString($"II. PAYMENT SCHEDULE ({p.PaymentPlan.ToUpper()})", fSection, Brushes.Black, left, y);
                y += 20;
                g.FillRectangle(Brushes.Gainsboro, left, y, width, 22);
                g.DrawRectangle(penGray, left, y, width, 22);
                g.DrawString("Installment / Item", fBold, Brushes.Black, left + 8, y + 3);
                g.DrawString("Due Date", fBold, Brushes.Black, left + 320, y + 3);
                g.DrawString("Amount (₱)", fBold, Brushes.Black, new RectangleF(left, y + 3, width - 8, 18), rightFmt);
                y += 22;

                foreach (var sItem in soa.Schedule)
                {
                    g.DrawRectangle(penGray, left, y, width, 20);
                    g.DrawString(sItem.Label, fReg, Brushes.Black, left + 8, y + 2);
                    g.DrawString(sItem.DueDate, fReg, Brushes.Black, left + 320, y + 2);
                    g.DrawString($"₱{sItem.Amount:N2}", fReg, Brushes.Black, new RectangleF(left, y + 2, width - 8, 18), rightFmt);
                    y += 20;
                }
                y += 10;
            }

            g.DrawString("III. PAYMENTS RECORDED", fSection, Brushes.Black, left, y);
            y += 20;
            g.FillRectangle(Brushes.Gainsboro, left, y, width, 22);
            g.DrawRectangle(penGray, left, y, width, 22);
            g.DrawString("Invoice / OR #", fBold, Brushes.Black, left + 8, y + 3);
            g.DrawString("Date", fBold, Brushes.Black, left + 135, y + 3);
            g.DrawString("Method / Status", fBold, Brushes.Black, left + 250, y + 3);
            g.DrawString("Cashier", fBold, Brushes.Black, left + 440, y + 3);
            g.DrawString("Amount (₱)", fBold, Brushes.Black, new RectangleF(left, y + 3, width - 8, 18), rightFmt);
            y += 22;

            if (soa.Payments == null || soa.Payments.Count == 0)
            {
                g.DrawRectangle(penGray, left, y, width, 22);
                g.DrawString("No payments recorded yet.", fSmall, Brushes.DimGray, left + 10, y + 3);
                y += 22;
            }
            else
            {
                foreach (var pay in soa.Payments)
                {
                    string methodText = pay.Status == "Voided" ? $"{pay.PaymentMethod} [VOIDED]" : pay.PaymentMethod;
                    Brush rowBrush = pay.Status == "Voided" ? Brushes.Crimson : Brushes.Black;
                    g.DrawRectangle(penGray, left, y, width, 20);
                    g.DrawString($"INV-{pay.ReceiptId:D6}", fReg, rowBrush, left + 8, y + 2);
                    g.DrawString(pay.PaymentDate.ToString("yyyy-MM-dd"), fReg, rowBrush, left + 135, y + 2);
                    g.DrawString(methodText, fReg, rowBrush, left + 250, y + 2);
                    g.DrawString(pay.ProcessedBy, fReg, rowBrush, left + 440, y + 2);
                    g.DrawString($"₱{pay.AmountPaid:N2}", fReg, rowBrush, new RectangleF(left, y + 2, width - 8, 18), rightFmt);
                    y += 20;
                }
            }

            y += 12;
            g.DrawLine(penDark, left, y, right, y);
            y += 8;

            DrawLineItem("Total Assessment:", $"₱{p.TotalAssessment:N2}");
            DrawLineItem("Less: Total Active Payments:", $"₱{p.TotalPaid:N2}");
            y += 2;
            g.DrawString("OUTSTANDING BALANCE DUE:", fTotal, Brushes.Black, left + 10, y);
            string dueText = p.RemainingBalance <= 0 && p.TotalAssessment > 0 ? "FULLY PAID (₱0.00)" : $"₱{p.RemainingBalance:N2}";
            g.DrawString(dueText, fTotal, p.RemainingBalance <= 0 ? Brushes.DarkGreen : Brushes.DarkRed, new RectangleF(left, y, width - 10, 24), rightFmt);
            y += 42;

            g.DrawLine(penGray, left, y, left + 220, y);
            y += 5;
            g.DrawString("Prepared By (Cashier / Registrar)", fSmall, Brushes.DimGray, left, y);
        }

        private static void DrawRegistrationForm(PrintPageEventArgs e, CorData cor)
        {
            Graphics g = e.Graphics;
            var p = cor.Profile;
            int left = e.MarginBounds.Left;
            int right = e.MarginBounds.Right;
            int width = right - left;
            int y = e.MarginBounds.Top;

            using var fSchool = new Font("Segoe UI", 16, FontStyle.Bold);
            using var fSub = new Font("Segoe UI", 9.5f);
            using var fTitle = new Font("Segoe UI", 13.5f, FontStyle.Bold);
            using var fSection = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            using var fBold = new Font("Segoe UI", 10f, FontStyle.Bold);
            using var fReg = new Font("Segoe UI", 10f);
            using var fSmall = new Font("Segoe UI", 8.5f, FontStyle.Italic);
            using var penDark = new Pen(Color.Black, 1.5f);
            using var penGray = new Pen(Color.Gray, 1f);

            var centerFmt = new StringFormat { Alignment = StringAlignment.Center };
            var rightFmt = new StringFormat { Alignment = StringAlignment.Far };

            g.DrawString(SchoolConfig.SchoolName, fSchool, Brushes.Black, new RectangleF(left, y, width, 30), centerFmt);
            y += 28;
            g.DrawString($"{SchoolConfig.SchoolAddress} | {SchoolConfig.SchoolContact}", fSub, Brushes.DimGray, new RectangleF(left, y, width, 20), centerFmt);
            y += 22;
            g.DrawLine(penDark, left, y, right, y);
            y += 10;

            g.DrawString("CERTIFICATE OF ENROLLMENT / REGISTRATION FORM", fTitle, Brushes.Black, new RectangleF(left, y, width, 26), centerFmt);
            y += 30;

            g.DrawRectangle(penGray, left, y, width, 118);
            int bx = left + 12, by = y + 8;
            g.DrawString($"Student ID:     {p.StudentId}", fBold, Brushes.Black, bx, by);
            g.DrawString($"School Year:   {p.SchoolYear}", fBold, Brushes.Black, left + width / 2, by);
            by += 24;
            g.DrawString($"LRN:            {(string.IsNullOrWhiteSpace(p.LRN) ? "N/A" : p.LRN)}", fReg, Brushes.Black, bx, by);
            g.DrawString($"Grade Level:   {p.GradeLevel}", fBold, Brushes.Black, left + width / 2, by);
            by += 24;
            g.DrawString($"Student Name:   {p.FullName}", fBold, Brushes.Black, bx, by);
            g.DrawString($"Section:       {p.Section}", fReg, Brushes.Black, left + width / 2, by);
            by += 24;
            g.DrawString($"Date Enrolled:  {cor.EnrollmentDate:MMMM dd, yyyy}", fReg, Brushes.Black, bx, by);
            g.DrawString($"Class Adviser: {p.AdviserName}", fReg, Brushes.Black, left + width / 2, by);
            y += 132;

            g.DrawString($"ENROLLED SUBJECTS ({p.GradeLevel.ToUpper()})", fSection, Brushes.Black, left, y);
            y += 22;
            g.FillRectangle(Brushes.Gainsboro, left, y, width, 24);
            g.DrawRectangle(penGray, left, y, width, 24);
            g.DrawString("Subject Code", fBold, Brushes.Black, left + 10, y + 4);
            g.DrawString("Subject Title", fBold, Brushes.Black, left + 160, y + 4);
            g.DrawString("Grade Level", fBold, Brushes.Black, new RectangleF(left, y + 4, width - 10, 20), rightFmt);
            y += 24;

            foreach (var sub in cor.Subjects)
            {
                g.DrawRectangle(penGray, left, y, width, 22);
                g.DrawString(sub.SubjectCode, fReg, Brushes.Black, left + 10, y + 3);
                g.DrawString(sub.SubjectName, fReg, Brushes.Black, left + 160, y + 3);
                g.DrawString(sub.GradeLevel, fReg, Brushes.Black, new RectangleF(left, y + 3, width - 10, 20), rightFmt);
                y += 22;
            }
            y += 16;

            g.DrawString($"BILLING SUMMARY ({p.PaymentPlan})", fSection, Brushes.Black, left, y);
            y += 22;
            g.DrawString($"Tuition Fee: ₱{p.TuitionFee:N2}   |   Misc. Fee: ₱{p.OtherFee:N2}   |   Discount ({p.DiscountName}): -₱{p.DiscountAmount:N2}", fReg, Brushes.Black, left + 6, y);
            y += 22;
            g.DrawString($"Total Assessment: ₱{p.TotalAssessment:N2}   |   Total Paid: ₱{p.TotalPaid:N2}   |   Balance: ₱{p.RemainingBalance:N2}", fBold, Brushes.Black, left + 6, y);
            y += 32;

            g.DrawString($"Requirements Status: {p.RequirementsStatus}", fReg, Brushes.Black, left + 6, y);
            y += 45;

            g.DrawLine(penGray, left, y, left + 220, y);
            g.DrawLine(penGray, right - 220, y, right, y);
            y += 6;
            g.DrawString("School Registrar Signature", fSmall, Brushes.DimGray, left, y);
            g.DrawString("Student / Parent Signature", fSmall, Brushes.DimGray, right - 220, y);
        }
    }
}