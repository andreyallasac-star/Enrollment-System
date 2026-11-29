using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BusinessLogic.Controller;

namespace UI
{
    public partial class PaymentHistoryandReceiptsForm : Form
    {
        private readonly PaymentController _paymentController = new PaymentController();
        private readonly string _userRole;
        private string _selectedStatus = "Active";

        public PaymentHistoryandReceiptsForm(string userRole = "Admin")
        {
            _userRole = string.IsNullOrWhiteSpace(userRole) ? "Admin" : userRole;
            InitializeComponent();

            dataGridView1.GridColor = Color.Black;
            dataGridView1.DefaultCellStyle.ForeColor = Color.Black;
            dataGridView1.DefaultCellStyle.BackColor = Color.White;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;

            dtpDateFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDateTo.Value = DateTime.Now;

            btnVoidPayment.Visible = (_userRole == "Admin");
            ClearReceiptPanel();
        }

        private void btnSearch_Click(object sender, EventArgs e) => LoadSearchResults();

        private void LoadSearchResults()
        {
            try
            {
                string studentId = txtStudentId.Text.Trim();
                string receiptId = txtReceiptId.Text.Trim();
                DateTime dateFrom = dtpDateFrom.Value;
                DateTime dateTo = dtpDateTo.Value;

                if (dateFrom.Date > dateTo.Date)
                {
                    MessageBox.Show("'Date From' cannot be later than 'Date To'.", "Date Filter", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataTable results = _paymentController.SearchPaymentHistory(studentId, receiptId, dateFrom, dateTo);

                dataGridView1.Rows.Clear();
                ClearReceiptPanel();

                if (results != null && results.Rows.Count > 0)
                {
                    foreach (DataRow row in results.Rows)
                    {
                        string status = results.Columns.Contains("PaymentStatus") ? row["PaymentStatus"].ToString() : "Active";
                        string nameText = status == "Voided"
                            ? $"{row["StudentName"]} [VOIDED]"
                            : row["StudentName"].ToString();

                        int idx = dataGridView1.Rows.Add(
                            row["ReceiptId"].ToString(),
                            Convert.ToDateTime(row["PaymentDate"]).ToString("yyyy-MM-dd"),
                            row["StudentId"].ToString(),
                            nameText,
                            row["Section"].ToString(),
                            $"₱{Convert.ToDecimal(row["AmountPaid"]):N2}"
                        );

                        dataGridView1.Rows[idx].Tag = status;
                        if (status == "Voided")
                            dataGridView1.Rows[idx].DefaultCellStyle.ForeColor = Color.Crimson;
                    }
                }
                else
                {
                    MessageBox.Show("No payment records found for the selected filters.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching payment history: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                if (row.IsNewRow || row.Cells[0].Value == null) return;

                lblReceiptID.Text = row.Cells[0].Value?.ToString();
                lblDate.Text = row.Cells[1].Value?.ToString();
                lblStudentID.Text = row.Cells[2].Value?.ToString();
                lblStudentName.Text = row.Cells[3].Value?.ToString();
                lblSection.Text = row.Cells[4].Value?.ToString();
                lblAmountPaid.Text = row.Cells[5].Value?.ToString();

                _selectedStatus = row.Tag?.ToString() ?? "Active";
                btnVoidPayment.Enabled = (_userRole == "Admin" && _selectedStatus != "Voided");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting receipt: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.Rows.Count > 0 || !string.IsNullOrWhiteSpace(txtStudentId.Text) || !string.IsNullOrWhiteSpace(txtReceiptId.Text))
                {
                    if (MessageBox.Show("Clear search filters and results?", "Confirm Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                        return;
                }

                txtStudentId.Clear();
                txtReceiptId.Clear();
                dtpDateFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                dtpDateTo.Value = DateTime.Now;

                dataGridView1.Rows.Clear();
                ClearReceiptPanel();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error clearing filters: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (lblReceiptID.Text == "---" || !int.TryParse(lblReceiptID.Text, out int receiptId))
                {
                    MessageBox.Show("Please select a receipt from the grid first.", "Print Official Invoice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"Preview and print Official Invoice for Receipt #{receiptId}?", "Confirm Print", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                var invoice = _paymentController.GetInvoiceDetails(receiptId);
                PrintHelper.PreviewOfficialInvoice(invoice);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error printing invoice: " + ex.Message, "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVoidPayment_Click(object sender, EventArgs e)
        {
            try
            {
                if (_userRole != "Admin")
                {
                    MessageBox.Show("Only Administrators are authorized to void payments.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (lblReceiptID.Text == "---" || !int.TryParse(lblReceiptID.Text, out int receiptId))
                {
                    MessageBox.Show("Please select an active payment receipt to void.", "Void Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_selectedStatus == "Voided")
                {
                    MessageBox.Show($"Receipt #{receiptId} is already voided.", "Already Voided", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string reason = PromptVoidReason(receiptId);
                if (string.IsNullOrWhiteSpace(reason)) return;

                DialogResult confirm = MessageBox.Show(
                    $"Are you sure you want to VOID Receipt #{receiptId} ({lblAmountPaid.Text}) for {lblStudentName.Text}?\n\n" +
                    $"Reason: {reason}\n\n" +
                    "This action will recalculate the student's remaining balance and cannot be undone.",
                    "Confirm Void Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes) return;

                var res = _paymentController.VoidPayment(receiptId, reason);
                if (res.Success)
                {
                    MessageBox.Show(res.Message, "Payment Voided", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSearchResults();
                }
                else
                {
                    MessageBox.Show(res.Message, "Void Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error voiding payment: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string PromptVoidReason(int receiptId)
        {
            using (Form prompt = new Form())
            {
                prompt.Width = 440;
                prompt.Height = 200;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.Text = $"Void Payment Receipt #{receiptId}";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;

                Label lbl = new Label { Left = 18, Top = 16, Width = 390, Text = "Enter the reason for voiding this payment:" };
                TextBox txt = new TextBox { Left = 18, Top = 44, Width = 386, Height = 60, Multiline = true };
                Button btnOk = new Button { Text = "Confirm", Left = 228, Top = 116, Width = 84, DialogResult = DialogResult.OK };
                Button btnCancel = new Button { Text = "Cancel", Left = 320, Top = 116, Width = 84, DialogResult = DialogResult.Cancel };

                prompt.Controls.AddRange(new Control[] { lbl, txt, btnOk, btnCancel });
                prompt.AcceptButton = btnOk;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog(this) == DialogResult.OK)
                {
                    if (string.IsNullOrWhiteSpace(txt.Text))
                    {
                        MessageBox.Show("A void reason is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return null;
                    }
                    return txt.Text.Trim();
                }
                return null;
            }
        }

        private void ClearReceiptPanel()
        {
            lblReceiptID.Text = "---";
            lblDate.Text = "---";
            lblStudentID.Text = "---";
            lblStudentName.Text = "---";
            lblSection.Text = "---";
            lblAmountPaid.Text = "---";
            _selectedStatus = "Active";
            btnVoidPayment.Enabled = false;
        }

        private void lblStudentID_Click(object sender, EventArgs e)
        {
        }

        private void lblStudentID_Click(object sender, EventArgs e)
        {
        }

        private void btnVoidPayment_Click(object sender, EventArgs e)
        {

        }
    }
}