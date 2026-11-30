using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class AssessmentForm : Form
    {
        private readonly StudentSearchController _searchController = new StudentSearchController();
        private readonly AssessmentController _assessmentController = new AssessmentController();
        private readonly SectionController _sectionController = new SectionController();
        private readonly AcademicRecordController _academicController = new AcademicRecordController();
        private readonly SettingsController _settingsController = new SettingsController();
        private readonly PaymentController _paymentController = new PaymentController();

        private StudentProfileDTO _currentProfile;
        private AcademicStandingDTO _currentStanding;
        private List<Discount> _discounts = new List<Discount>();
        private List<Section> _filteredSections = new List<Section>();

        private decimal _tuitionFee = 0m;
        private decimal _miscFee = 2500.00m;
        private decimal _discountAmount = 0m;
        private decimal _totalAssessment = 0m;
        private decimal _enrollmentFee = 0m;
        private int _installmentCount = 0;
        private decimal _installmentAmount = 0m;
        private bool _isLoadingControls = false;

        public AssessmentForm()
        {
            InitializeComponent();
            dateTimePicker1.Enabled = false;
            InitializeFormControls();
        }

        private void InitializeFormControls()
        {
            try
            {
                _isLoadingControls = true;

                cmbSchoolYear.Items.Clear();
                string currentSY = _settingsController.GetCurrentSchoolYear();
                var years = _sectionController.GetDistinctSchoolYears();
                if (!years.Contains(currentSY)) years.Insert(0, currentSY);
                foreach (var y in years) cmbSchoolYear.Items.Add(y);
                if (cmbSchoolYear.Items.Count > 0) cmbSchoolYear.SelectedItem = currentSY;

                cmbGradeLevel.Items.Clear();
                cmbGradeLevel.Items.AddRange(new object[] { "Grade 7", "Grade 8", "Grade 9", "Grade 10" });

                cmbPaymentPlan.Items.Clear();
                cmbPaymentPlan.Items.AddRange(new object[]
                {
                    "Full Payment",
                    "Installment - Quarterly",
                    "Installment - Monthly"
                });
                cmbPaymentPlan.SelectedIndex = 0;

                LoadDiscounts();

                cmbSchoolYear.SelectedIndexChanged += (s, e) => { if (!_isLoadingControls) OnGradeOrYearChanged(); };
                cmbGradeLevel.SelectedIndexChanged += (s, e) => { if (!_isLoadingControls) OnGradeOrYearChanged(); };
                cmbSection.SelectedIndexChanged += (s, e) => { if (!_isLoadingControls) UpdateSectionCapacityLabel(); };
                cmbDiscount.SelectedIndexChanged += (s, e) => { if (!_isLoadingControls) RecomputeTotals(); };
                cmbPaymentPlan.SelectedIndexChanged += (s, e) => { if (!_isLoadingControls) RecomputeTotals(); };

                ResetDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing Assessment form: " + ex.Message, "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingControls = false;
            }
        }

        private void LoadDiscounts()
        {
            _discounts = _assessmentController.GetActiveDiscounts();
            cmbDiscount.Items.Clear();
            foreach (var d in _discounts)
                cmbDiscount.Items.Add($"{d.DiscountName} ({d.DiscountPercent:0.##}%)");
            if (cmbDiscount.Items.Count > 0) cmbDiscount.SelectedIndex = 0;
        }

        private void ResetDisplay()
        {
            _currentProfile = null;
            _currentStanding = null;

            lblStudentName.Text = "---";
            lblGrade.Text = "---";
            lblSection.Text = "---";
            lblStatus.Text = "---";
            lblStudentType.Text = "---";

            cmbSection.Items.Clear();
            _filteredSections.Clear();
            lblSectionCapacity.Text = "Capacity: ---";
            lblSectionCapacity.ForeColor = Color.Black;

            lstFailedSubjects.Items.Clear();
            lblPrereqStatus.Text = "Search a student to check standing";
            lblPrereqStatus.ForeColor = Color.DimGray;

            _tuitionFee = 0m;
            _miscFee = 0m;
            _discountAmount = 0m;
            _totalAssessment = 0m;

            txtTuitionFee.Text = "₱0.00";
            txtOtherFee.Text = "₱0.00";
            lblDiscountAmount.Text = "₱0.00";
            lblTotalAssessment.Text = "₱0.00";
            lblInstallmentSummary.Text = "Select student, grade, and payment plan";

            btnEncodeGrades.Enabled = false;
            btnSave.Enabled = false;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtStudentId.Text.Trim();
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    MessageBox.Show("Please enter a Student ID, LRN, or Name to search.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var profile = _searchController.SearchStudent(keyword);
                if (profile == null)
                {
                    MessageBox.Show("Student not found.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ResetDisplay();
                    return;
                }

                LoadStudentIntoForm(profile);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching student: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStudentIntoForm(StudentProfileDTO profile)
        {
            _isLoadingControls = true;
            try
            {
                _currentProfile = profile;
                txtStudentId.Text = profile.StudentId;

                lblStudentName.Text = profile.FullName;
                lblGrade.Text = profile.GradeLevel;
                lblSection.Text = profile.Section;
                lblStatus.Text = profile.EnrollmentStatus;
                lblStudentType.Text = string.IsNullOrWhiteSpace(profile.StudentType) ? "N/A" : profile.StudentType;

                btnEncodeGrades.Enabled = true;

                _currentStanding = _academicController.GetLatestAcademicStanding(profile.StudentId);
                lstFailedSubjects.Items.Clear();
                if (_currentStanding.FailedSubjects != null)
                {
                    foreach (var fs in _currentStanding.FailedSubjects)
                        lstFailedSubjects.Items.Add(fs);
                }

                cmbGradeLevel.Items.Clear();
                bool canSave = true;
                string sType = (profile.StudentType ?? "").Trim();

                if (sType.Equals("New", StringComparison.OrdinalIgnoreCase))
                {
                    cmbGradeLevel.Items.Add("Grade 7");
                    cmbGradeLevel.SelectedIndex = 0;
                    cmbGradeLevel.Enabled = false;
                    lblPrereqStatus.Text = "ELIGIBLE — New Student (Grade 7)";
                    lblPrereqStatus.ForeColor = Color.ForestGreen;
                }
                else if (sType.Equals("Old", StringComparison.OrdinalIgnoreCase))
                {
                    if (!_currentStanding.HasRecords)
                    {
                        cmbGradeLevel.Items.AddRange(new object[] { "Grade 8", "Grade 9", "Grade 10" });
                        cmbGradeLevel.SelectedIndex = 0;
                        cmbGradeLevel.Enabled = true;
                        lblPrereqStatus.Text = "No prior grades encoded —\n click Encode Grades";
                        lblPrereqStatus.ForeColor = Color.DarkOrange;
                    }
                    else if (_currentStanding.PromotionStatus == "Promoted")
                    {
                        cmbGradeLevel.Items.Add(_currentStanding.EligibleGradeLevel);
                        cmbGradeLevel.SelectedIndex = 0;
                        cmbGradeLevel.Enabled = false;
                        lblPrereqStatus.Text = $"PROMOTED — Eligible for {_currentStanding.EligibleGradeLevel} \n(Avg: {_currentStanding.GeneralAverage:0.##})";
                        lblPrereqStatus.ForeColor = Color.ForestGreen;
                    }
                    else if (_currentStanding.PromotionStatus == "For Remedial")
                    {
                        cmbGradeLevel.Items.Add(_currentStanding.LastGradeLevel);
                        cmbGradeLevel.SelectedIndex = 0;
                        cmbGradeLevel.Enabled = false;
                        lblPrereqStatus.Text = $"BLOCKED: For Remedial \n({_currentStanding.FailedCount} failed subject/s)";
                        lblPrereqStatus.ForeColor = Color.Crimson;
                        canSave = false;
                    }
                    else if (_currentStanding.PromotionStatus == "Retained")
                    {
                        cmbGradeLevel.Items.Add(_currentStanding.EligibleGradeLevel);
                        cmbGradeLevel.SelectedIndex = 0;
                        cmbGradeLevel.Enabled = false;
                        lblPrereqStatus.Text = $"RETAINED — Must repeat {_currentStanding.EligibleGradeLevel} \n({_currentStanding.FailedCount} failed)";
                        lblPrereqStatus.ForeColor = Color.DarkOrange;
                    }
                    else if (_currentStanding.PromotionStatus == "Graduate")
                    {
                        cmbGradeLevel.Items.Add("Grade 10");
                        cmbGradeLevel.SelectedIndex = 0;
                        cmbGradeLevel.Enabled = false;
                        lblPrereqStatus.Text = "GRADUATED — Completed Junior High School (Grade 10)";
                        lblPrereqStatus.ForeColor = Color.DarkBlue;
                        canSave = false;
                    }
                }
                else
                {
                    if (_currentStanding.HasRecords && _currentStanding.PromotionStatus == "For Remedial")
                    {
                        cmbGradeLevel.Items.Add(_currentStanding.LastGradeLevel);
                        cmbGradeLevel.SelectedIndex = 0;
                        cmbGradeLevel.Enabled = false;
                        lblPrereqStatus.Text = $"BLOCKED: For Remedial \n({_currentStanding.FailedCount} failed subject/s)";
                        lblPrereqStatus.ForeColor = Color.Crimson;
                        canSave = false;
                    }
                    else if (_currentStanding.HasRecords && _currentStanding.PromotionStatus == "Graduate")
                    {
                        cmbGradeLevel.Items.Add("Grade 10");
                        cmbGradeLevel.SelectedIndex = 0;
                        cmbGradeLevel.Enabled = false;
                        lblPrereqStatus.Text = "GRADUATED — Completed Grade 10";
                        lblPrereqStatus.ForeColor = Color.DarkBlue;
                        canSave = false;
                    }
                    else if (_currentStanding.HasRecords && (_currentStanding.PromotionStatus == "Promoted" || _currentStanding.PromotionStatus == "Retained"))
                    {
                        cmbGradeLevel.Items.Add(_currentStanding.EligibleGradeLevel);
                        cmbGradeLevel.SelectedIndex = 0;
                        cmbGradeLevel.Enabled = false;
                        lblPrereqStatus.Text = $"{_currentStanding.PromotionStatus.ToUpper()} — Eligible for {_currentStanding.EligibleGradeLevel}";
                        lblPrereqStatus.ForeColor = _currentStanding.PromotionStatus == "Promoted" ? Color.ForestGreen : Color.DarkOrange;
                    }
                    else
                    {
                        cmbGradeLevel.Items.AddRange(new object[] { "Grade 7", "Grade 8", "Grade 9", "Grade 10" });
                        cmbGradeLevel.SelectedIndex = 0;
                        cmbGradeLevel.Enabled = true;
                        lblPrereqStatus.Text = "Transferee — \nSelect Grade or Encode Prior Grades";
                        lblPrereqStatus.ForeColor = Color.DarkOrange;
                    }
                }

                btnSave.Enabled = canSave;
            }
            finally
            {
                _isLoadingControls = false;
            }

            OnGradeOrYearChanged();
        }

        private void OnGradeOrYearChanged()
        {
            try
            {
                string schoolYear = cmbSchoolYear.SelectedItem?.ToString() ?? "";
                string gradeLevel = cmbGradeLevel.SelectedItem?.ToString() ?? "";

                cmbSection.Items.Clear();
                var matchingSections = _sectionController.GetAllSections()
                    .Where(s => s.Status == "Active"
                             && s.SchoolYear == schoolYear
                             && s.GradeLevel == gradeLevel)
                    .OrderBy(s => s.SectionName)
                    .ToList();

                _filteredSections = matchingSections
                    .Where(s => !_assessmentController.GetSectionCapacity(s.SectionCode).IsFull)
                    .ToList();

                foreach (var sec in _filteredSections)
                    cmbSection.Items.Add($"{sec.SectionName} ({sec.SectionCode})");

                if (cmbSection.Items.Count > 0)
                {
                    cmbSection.SelectedIndex = 0;
                    UpdateSectionCapacityLabel();
                }
                else if (matchingSections.Count > 0)
                {
                    lblSectionCapacity.Text = "All sections for this Grade & SY are FULL";
                    lblSectionCapacity.ForeColor = Color.Crimson;
                }
                else
                {
                    lblSectionCapacity.Text = "No active sections for this Grade & SY";
                    lblSectionCapacity.ForeColor = Color.Crimson;
                }

                if (!string.IsNullOrWhiteSpace(gradeLevel) && !string.IsNullOrWhiteSpace(schoolYear))
                {
                    var fees = _assessmentController.GetGradeFees(gradeLevel, schoolYear);
                    _tuitionFee = fees.TuitionFee;
                    _miscFee = fees.MiscFee;
                }
                else
                {
                    _tuitionFee = 0m;
                    _miscFee = 0m;
                }

                RecomputeTotals();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sections or fees: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateSectionCapacityLabel()
        {
            try
            {
                if (cmbSection.SelectedIndex < 0 || cmbSection.SelectedIndex >= _filteredSections.Count)
                {
                    lblSectionCapacity.Text = "Capacity: ---";
                    lblSectionCapacity.ForeColor = Color.Black;
                    return;
                }

                var sec = _filteredSections[cmbSection.SelectedIndex];
                var cap = _assessmentController.GetSectionCapacity(sec.SectionCode);

                if (cap.IsFull)
                {
                    lblSectionCapacity.Text = $"Slots: {cap.CurrentCount}/{cap.Capacity} (FULL) | Adviser: {sec.AdviserName}";
                    lblSectionCapacity.ForeColor = Color.Crimson;
                }
                else
                {
                    lblSectionCapacity.Text = $"Slots: {cap.CurrentCount}/{cap.Capacity} | Adviser: {sec.AdviserName}";
                    lblSectionCapacity.ForeColor = Color.ForestGreen;
                }
            }
            catch
            {
                lblSectionCapacity.Text = "Capacity: N/A";
            }
        }

        private void RecomputeTotals()
        {
            try
            {
                decimal discountPercent = 0m;
                if (cmbDiscount.SelectedIndex >= 0 && cmbDiscount.SelectedIndex < _discounts.Count)
                    discountPercent = _discounts[cmbDiscount.SelectedIndex].DiscountPercent;

                _discountAmount = Math.Round(_tuitionFee * (discountPercent / 100m), 2);
                _totalAssessment = Math.Max(0m, (_tuitionFee + _miscFee) - _discountAmount);

                string plan = cmbPaymentPlan.SelectedItem?.ToString() ?? "Full Payment";
                var planResult = InstallmentHelper.ComputePlan(_totalAssessment, plan);

                _enrollmentFee = planResult.EnrollmentFee;
                _installmentCount = planResult.InstallmentCount;
                _installmentAmount = planResult.InstallmentAmount;

                txtTuitionFee.Text = $"₱{_tuitionFee:N2}";
                txtOtherFee.Text = $"₱{_miscFee:N2}";
                lblDiscountAmount.Text = $"₱{_discountAmount:N2}";
                lblTotalAssessment.Text = $"₱{_totalAssessment:N2}";
                lblInstallmentSummary.Text = planResult.SummaryText;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error computing assessment totals: " + ex.Message, "Computation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEncodeGrades_Click(object sender, EventArgs e)
        {
            try
            {
                if (_currentProfile == null)
                {
                    MessageBox.Show("Please search for a student first.", "Academic Records", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var frm = new AcademicRecordsForm(_currentProfile.StudentId))
                {
                    frm.ShowDialog(this);
                }

                var refreshed = _searchController.SearchStudent(_currentProfile.StudentId);
                if (refreshed != null) LoadStudentIntoForm(refreshed);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Academic Records: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                if (_currentProfile == null)
                {
                    MessageBox.Show("Please search for a student first.", "Compute Fees", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                OnGradeOrYearChanged();
                MessageBox.Show(
                    $"Assessment Computed for {_currentProfile.FullName}:\n\n" +
                    $"Tuition Fee: ₱{_tuitionFee:N2}\n" +
                    $"Misc. Fee: ₱{_miscFee:N2}\n" +
                    $"Discount: -₱{_discountAmount:N2}\n" +
                    $"Net Total Assessment: ₱{_totalAssessment:N2}\n" +
                    $"Plan: {lblInstallmentSummary.Text}",
                    "Fee Computation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error computing fees: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (_currentProfile == null)
                {
                    MessageBox.Show("Please search for a student first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbSchoolYear.SelectedItem == null || cmbGradeLevel.SelectedItem == null)
                {
                    MessageBox.Show("Please select a valid School Year and Grade Level.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbSection.SelectedIndex < 0 || cmbSection.SelectedIndex >= _filteredSections.Count)
                {
                    MessageBox.Show("Please select an available Section.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                RecomputeTotals();

                var selectedSection = _filteredSections[cmbSection.SelectedIndex];
                string discountName = (cmbDiscount.SelectedIndex >= 0 && cmbDiscount.SelectedIndex < _discounts.Count)
                    ? _discounts[cmbDiscount.SelectedIndex].DiscountName
                    : "None";
                string paymentPlan = cmbPaymentPlan.SelectedItem?.ToString() ?? "Full Payment";
                string schoolYear = cmbSchoolYear.SelectedItem.ToString();
                string gradeLevel = cmbGradeLevel.SelectedItem.ToString();
                string promoStatus = (_currentStanding != null && _currentStanding.HasRecords)
                    ? _currentStanding.PromotionStatus
                    : "Eligible";

                DialogResult confirm = MessageBox.Show(
                    $"Save Assessment for {_currentProfile.FullName} ({_currentProfile.StudentId})?\n\n" +
                    $"School Year: {schoolYear}\n" +
                    $"Grade & Section: {gradeLevel} - {selectedSection.SectionName}\n" +
                    $"Tuition Fee: ₱{_tuitionFee:N2}\n" +
                    $"Misc. Fee: ₱{_miscFee:N2}\n" +
                    $"Discount ({discountName}): -₱{_discountAmount:N2}\n" +
                    $"NET TOTAL ASSESSMENT: ₱{_totalAssessment:N2}\n" +
                    $"Payment Plan: {paymentPlan}\n" +
                    $"{lblInstallmentSummary.Text}",
                    "Confirm Save Assessment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes) return;

                var assessment = new Assessment
                {
                    StudentId = _currentProfile.StudentId,
                    SchoolYear = schoolYear,
                    GradeLevel = gradeLevel,
                    SectionCode = selectedSection.SectionCode,
                    TuitionFee = _tuitionFee,
                    OtherFee = _miscFee,
                    DiscountName = discountName,
                    DiscountAmount = _discountAmount,
                    TotalAssessment = _totalAssessment,
                    PaymentPlan = paymentPlan,
                    EnrollmentFee = _enrollmentFee,
                    InstallmentCount = _installmentCount,
                    InstallmentAmount = _installmentAmount,
                    PromotionStatus = promoStatus,
                    AssessmentDate = dateTimePicker1.Value
                };

                string result = _assessmentController.SaveAssessment(assessment);
                if (result == "Success")
                {
                    MessageBox.Show(
                        "Assessment saved successfully!\n\nThe student can now proceed to the Cashier to pay before final enrollment.",
                        "Assessment Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    var printPrompt = MessageBox.Show(
                        "Would you like to preview / print the Statement of Account (SOA) now?",
                        "Print Statement of Account", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (printPrompt == DialogResult.Yes)
                    {
                        var updatedProfile = _searchController.SearchStudent(_currentProfile.StudentId);
                        if (updatedProfile != null)
                        {
                            var schedule = InstallmentHelper.BuildSchedule(
                                updatedProfile.SchoolYear,
                                updatedProfile.TotalAssessment,
                                updatedProfile.PaymentPlan,
                                updatedProfile.EnrollmentFee,
                                updatedProfile.InstallmentCount,
                                updatedProfile.InstallmentAmount);

                            var payments = _paymentController.GetPaymentsForAssessment(updatedProfile.StudentId, updatedProfile.AssessmentId);
                            PrintHelper.PreviewStatementOfAccount(new SoaData
                            {
                                Profile = updatedProfile,
                                Payments = payments,
                                Schedule = schedule
                            });
                        }
                    }

                    OnGradeOrYearChanged();
                }
                else
                {
                    MessageBox.Show(result, "Assessment Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving assessment: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}