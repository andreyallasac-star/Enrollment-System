using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class PaymentandCashieringForm : Form
    {
        private readonly PaymentController _paymentController = new PaymentController();
        private readonly StudentSearchController _searchController = new StudentSearchController();

        private decimal _currentBalance = 0m;
        private decimal _totalAssessment = 0m;
        private decimal _totalPaid = 0m;
        private string _studentGrade = "";
        private int _currentAssessmentId = 0;
        private Assessment _activeAssessment;
        private readonly string _processedBy;
        private bool _isUpdatingMode = false;

        public PaymentandCashieringForm(string processedBy = "admin")
        {
            _processedBy = string.IsNullOrWhiteSpace(processedBy) ? "admin" : processedBy;
            InitializeComponent();
            dtpPayment.Enabled = false;

            dataGridView1.GridColor = Color.Black;
            dataGridView1.DefaultCellStyle.ForeColor = Color.Black;
            dataGridView1.DefaultCellStyle.BackColor = Color.White;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;

            cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentMethod.Items.Clear();
            cmbPaymentMethod.Items.AddRange(new string[] { "Cash (Full Payment)", "Installment" });
            txtCashTendered.TextChanged += txtCashTendered_TextChanged;
            ClearForm();
        }

        private void cmbPaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isUpdatingMode) ApplyPaymentMode();
        }

        private void ApplyPaymentMode()
        {
            try
            {
                bool canPay = _currentAssessmentId > 0 && _currentBalance > 0;
                btnConfirm.Enabled = canPay;
                txtPaymentAmount.Enabled = canPay;
                txtCashTendered.Enabled = canPay;

                if (!canPay)
                {
                    txtPaymentAmount.ReadOnly = false;
                    txtPaymentAmount.BackColor = Color.White;
                    txtPaymentAmount.Clear();
                    txtCashTendered.Clear();
                    lblChange.Text = "₱0.00";
                    lblChange.ForeColor = Color.Black;
                    return;
                }

                string selectedMode = cmbPaymentMethod.SelectedItem?.ToString();
                if (selectedMode == "Cash (Full Payment)")
                {
                    txtPaymentAmount.Text = _currentBalance.ToString("F2");
                    txtPaymentAmount.ReadOnly = true;
                    txtPaymentAmount.BackColor = SystemColors.Control;
                }
                else
                {
                    txtPaymentAmount.ReadOnly = false;
                    txtPaymentAmount.BackColor = Color.White;

                    if (_activeAssessment != null)
                    {
                        decimal suggested = _totalPaid <= 0
                            ? Math.Min(_activeAssessment.EnrollmentFee > 0 ? _activeAssessment.EnrollmentFee : InstallmentHelper.StandardEnrollmentFee, _currentBalance)
                            : Math.Min(_activeAssessment.InstallmentAmount > 0 ? _activeAssessment.InstallmentAmount : _currentBalance, _currentBalance);
                        txtPaymentAmount.Text = suggested.ToString("F2");
                    }
                    else
                    {
                        txtPaymentAmount.Clear();
                    }
                }

                UpdateLiveCalculations();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating payment mode: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearchID_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtSearchStudent.Text.Trim();
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    MessageBox.Show("Please enter a Student ID, LRN, or Name to search.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var profile = _searchController.SearchStudent(keyword);
                if (profile == null)
                {
                    MessageBox.Show("Student not found.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    return;
                }

                LoadStudentPaymentView(profile.StudentId, profile);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching student account: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStudentPaymentView(string studentId, StudentProfileDTO profile = null, bool showStatusPopup = true)
        {
            if (profile == null) profile = _searchController.SearchStudent(studentId);
            if (profile == null) return;

            lblID.Text = profile.StudentId;
            lblName.Text = profile.FullName;
            lblSection.Text = profile.Section;
            _studentGrade = profile.GradeLevel;

            int? paidLookupAssessmentId = null;
            _activeAssessment = _paymentController.GetStudentAssessment(studentId);

            if (_activeAssessment == null)
            {
                var latest = _paymentController.GetLatestAssessment(studentId);
                if (latest != null && latest.Status == "Paid")
                {
                    _currentAssessmentId = 0;
                    _totalAssessment = latest.TotalAssessment;
                    paidLookupAssessmentId = latest.AssessmentId;
                    lblPaymentPlanInfo.Text = $"SY {latest.SchoolYear} | {latest.PaymentPlan} | FULLY PAID";
                    lblPaymentPlanInfo.ForeColor = Color.ForestGreen;
                    if (showStatusPopup)
                        MessageBox.Show("This student is already fully paid.", "Fully Paid", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _currentAssessmentId = 0;
                    _totalAssessment = 0m;
                    lblPaymentPlanInfo.Text = "No active assessment found — Assess student first";
                    lblPaymentPlanInfo.ForeColor = Color.Crimson;
                    if (showStatusPopup)
                        MessageBox.Show("No active assessment found for this student. They must be assessed before paying.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                cmbPaymentMethod.Enabled = false;
            }
            else
            {
                _currentAssessmentId = _activeAssessment.AssessmentId;
                _totalAssessment = _activeAssessment.TotalAssessment;
                paidLookupAssessmentId = _activeAssessment.AssessmentId;

                decimal lockedDown = _activeAssessment.EnrollmentFee > 0
                    ? _activeAssessment.EnrollmentFee
                    : Math.Min(InstallmentHelper.StandardEnrollmentFee, _activeAssessment.TotalAssessment);
                string planSummary;
                if (_activeAssessment.PaymentPlan == "Installment - Quarterly")
                    planSummary = $"Enrollment Fee: ₱{lockedDown:N2}\n4 Quarterly: ₱{_activeAssessment.InstallmentAmount:N2}/qtr";
                else if (_activeAssessment.PaymentPlan == "Installment - Monthly")
                    planSummary = $"Enrollment Fee: ₱{lockedDown:N2}\n10 Monthly: ₱{_activeAssessment.InstallmentAmount:N2}/mo";
                else
                    planSummary = $"Full Payment Due Upon Enrollment: ₱{_activeAssessment.TotalAssessment:N2}";

                lblPaymentPlanInfo.Text = $"SY {_activeAssessment.SchoolYear} | {_activeAssessment.PaymentPlan}\n{planSummary}";
                lblPaymentPlanInfo.ForeColor = Color.DarkBlue;

                _isUpdatingMode = true;
                cmbPaymentMethod.SelectedItem = _activeAssessment.PaymentPlan.StartsWith("Installment")
                    ? "Installment"
                    : "Cash (Full Payment)";
                _isUpdatingMode = false;
                cmbPaymentMethod.Enabled = _activeAssessment.PaymentPlan.StartsWith("Installment");
            }

            _totalPaid = paidLookupAssessmentId.HasValue
                ? _paymentController.GetTotalPaid(studentId, paidLookupAssessmentId.Value)
                : 0m;
            _currentBalance = Math.Max(0m, _totalAssessment - _totalPaid);

            lblAssessment.Text = $"₱{_totalAssessment:N2}";
            lblPaid.Text = $"₱{_totalPaid:N2}";
            lblBalance.Text = $"₱{_currentBalance:N2}";
            lblRemaining.Text = $"₱{_currentBalance:N2}";
            lblRemaining.ForeColor = Color.Black;
            lblReceipt.Text = "---";
            txtCashTendered.Clear();
            lblChange.Text = "₱0.00";
            lblChange.ForeColor = Color.Black;

            ApplyPaymentMode();
            RefreshStudentPaymentsGrid(studentId);
        }

        private void RefreshStudentPaymentsGrid(string studentId)
        {
            dataGridView1.Rows.Clear();
            var history = _paymentController.GetPaymentHistory(studentId);
            if (history == null) return;

            foreach (DataRow row in history.Rows)
            {
                string status = row.Table.Columns.Contains("Status") ? row["Status"].ToString() : "Active";
                string method = status == "Voided" ? $"{row["PaymentMethod"]} [VOIDED]" : row["PaymentMethod"].ToString();

                int rowIndex = dataGridView1.Rows.Add(
                    lblName.Text,
                    _studentGrade,
                    lblSection.Text,
                    Convert.ToDateTime(row["PaymentDate"]).ToString("yyyy-MM-dd"),
                    method,
                    $"₱{Convert.ToDecimal(row["AmountPaid"]):N2}",
                    row["ReceiptId"].ToString()
                );

                if (status == "Voided")
                    dataGridView1.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.Crimson;
            }
        }

        private decimal ParseMoney(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return 0m;
            string cleaned = raw.Replace("₱", "").Replace(",", "").Trim();
            decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal value);
            return value;
        }

        private void UpdateLiveCalculations()
        {
            decimal paymentAmount = ParseMoney(txtPaymentAmount.Text);
            decimal remaining = _currentBalance - paymentAmount;
            lblRemaining.Text = $"₱{remaining:N2}";
            lblRemaining.ForeColor = remaining < 0 ? Color.Crimson : Color.Black;

            if (string.IsNullOrWhiteSpace(txtCashTendered.Text))
            {
                lblChange.Text = "₱0.00";
                lblChange.ForeColor = Color.Black;
                return;
            }

            decimal cashTendered = ParseMoney(txtCashTendered.Text);
            decimal change = cashTendered - paymentAmount;
            if (change < 0)
            {
                lblChange.Text = $"-₱{Math.Abs(change):N2} (Short)";
                lblChange.ForeColor = Color.Crimson;
            }
            else
            {
                lblChange.Text = $"₱{change:N2}";
                lblChange.ForeColor = Color.ForestGreen;
            }
        }

        private void txtPaymentAmount_TextChanged(object sender, EventArgs e) => UpdateLiveCalculations();
        private void txtCashTendered_TextChanged(object sender, EventArgs e) => UpdateLiveCalculations();

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                if (lblID.Text == "---" || lblID.Text == "<Label>")
                {
                    MessageBox.Show("Please search and select a valid student first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_currentAssessmentId <= 0 || _currentBalance <= 0)
                {
                    MessageBox.Show("This student has no unpaid balance to pay.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string method = cmbPaymentMethod.SelectedItem?.ToString();
                if (string.IsNullOrWhiteSpace(method))
                {
                    MessageBox.Show("Please select a payment method.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal paymentAmount = ParseMoney(txtPaymentAmount.Text);
                if (paymentAmount <= 0)
                {
                    MessageBox.Show("Payment amount must be greater than zero.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (paymentAmount > _currentBalance)
                {
                    MessageBox.Show($"Payment cannot exceed the current balance of ₱{_currentBalance:N2}.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (method == "Cash (Full Payment)" && paymentAmount < _currentBalance)
                {
                    MessageBox.Show($"Full Payment requires paying the full balance of ₱{_currentBalance:N2}.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (method == "Installment" && _totalPaid <= 0 && _activeAssessment != null)
                {
                    decimal minRequired = Math.Min(
                        _activeAssessment.EnrollmentFee > 0 ? _activeAssessment.EnrollmentFee : InstallmentHelper.StandardEnrollmentFee,
                        _currentBalance);
                    if (paymentAmount < minRequired)
                    {
                        MessageBox.Show(
                            $"Minimum initial Enrollment / Downpayment Fee is ₱{minRequired:N2}. Please collect at least ₱{minRequired:N2} to clear the student for enrollment.",
                            "Minimum Enrollment Fee", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                decimal cashTendered = ParseMoney(txtCashTendered.Text);
                if (cashTendered <= 0)
                {
                    MessageBox.Show("Please enter the Cash Tendered amount received from the student/parent.", "Cash Tendered Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCashTendered.Focus();
                    return;
                }

                if (cashTendered < paymentAmount)
                {
                    MessageBox.Show($"Cash Tendered (₱{cashTendered:N2}) is less than the Payment Amount (₱{paymentAmount:N2}).", "Insufficient Cash", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCashTendered.Focus();
                    return;
                }

                decimal change = Math.Max(0m, cashTendered - paymentAmount);
                decimal newRemaining = Math.Max(0m, _currentBalance - paymentAmount);

                DialogResult confirm = MessageBox.Show(
                    $"Confirm Payment for {lblName.Text} ({lblID.Text})?\n\n" +
                    $"Payment Mode: {method}\n" +
                    $"Amount to Pay: ₱{paymentAmount:N2}\n" +
                    $"Cash Tendered: ₱{cashTendered:N2}\n" +
                    $"Change (Sukli): ₱{change:N2}\n" +
                    $"New Remaining Balance: ₱{newRemaining:N2}",
                    "Confirm Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes) return;

                var payment = new Payment
                {
                    StudentId = lblID.Text,
                    AssessmentId = _currentAssessmentId,
                    AmountPaid = paymentAmount,
                    AmountTendered = cashTendered,
                    ChangeAmount = change,
                    PaymentMethod = method,
                    PaymentDate = dtpPayment.Value,
                    ProcessedBy = _processedBy
                };

                var result = _paymentController.ProcessPayment(payment, _currentBalance, _currentAssessmentId);

                if (result.Success)
                {
                    lblReceipt.Text = result.ReceiptId.ToString();
                    MessageBox.Show(
                        $"Payment recorded successfully!\n\n" +
                        $"Receipt / OR #: {result.ReceiptId}\n" +
                        $"Amount Paid: ₱{paymentAmount:N2}\n" +
                        $"Cash Tendered: ₱{cashTendered:N2}\n" +
                        $"Change (Sukli): ₱{change:N2}",
                        "Payment Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    var printPrompt = MessageBox.Show(
                        "Would you like to preview / print the Official Receipt / Billing Invoice now?",
                        "Print Official Invoice", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (printPrompt == DialogResult.Yes)
                    {
                        var invoice = _paymentController.GetInvoiceDetails(result.ReceiptId);
                        PrintHelper.PreviewOfficialInvoice(invoice);
                    }

                    string currentId = lblID.Text;
                    LoadStudentPaymentView(currentId, null, showStatusPopup: false);
                    lblReceipt.Text = result.ReceiptId.ToString();
                }
                else
                {
                    MessageBox.Show(result.Message, "Payment Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing payment: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                if (lblID.Text != "---")
                {
                    if (MessageBox.Show("Clear the current cashiering form?", "Confirm Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                        return;
                }
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error clearing form: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtSearchStudent.Clear();
            lblID.Text = "---";
            lblName.Text = "---";
            lblSection.Text = "---";
            lblReceipt.Text = "---";
            lblAssessment.Text = "₱0.00";
            lblPaid.Text = "₱0.00";
            lblBalance.Text = "₱0.00";
            lblRemaining.Text = "₱0.00";
            lblRemaining.ForeColor = Color.Black;
            lblChange.Text = "₱0.00";
            lblChange.ForeColor = Color.Black;
            lblPaymentPlanInfo.Text = "Search a student to view payment plan";
            lblPaymentPlanInfo.ForeColor = Color.DimGray;

            txtPaymentAmount.Clear();
            txtCashTendered.Clear();
            txtPaymentAmount.ReadOnly = false;
            txtPaymentAmount.BackColor = Color.White;
            txtPaymentAmount.Enabled = false;
            txtCashTendered.Enabled = false;
            btnConfirm.Enabled = false;

            _currentBalance = 0m;
            _totalAssessment = 0m;
            _totalPaid = 0m;
            _currentAssessmentId = 0;
            _activeAssessment = null;
            _studentGrade = "";

            if (cmbPaymentMethod.Items.Count > 0)
            {
                _isUpdatingMode = true;
                cmbPaymentMethod.Enabled = true;
                cmbPaymentMethod.SelectedIndex = 0;
                _isUpdatingMode = false;
            }

            dataGridView1.Rows.Clear();
        }
    }
}