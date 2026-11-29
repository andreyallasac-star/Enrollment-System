using System;
using System.Drawing;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class StudentEnrollment : Form
    {
        private readonly StudentSearchController _searchController = new StudentSearchController();
        private readonly EnrollmentController _enrollmentController = new EnrollmentController();
        private readonly AcademicRecordController _academicController = new AcademicRecordController();

        private StudentProfileDTO _currentProfile;
        private Enrollment _activeEnrollment;

        public StudentEnrollment()
        {
            InitializeComponent();
        }

        private void StudentEnrollment_Load(object sender, EventArgs e) => ClearForm();

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtStudentId.Text.Trim();
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    MessageBox.Show("Please enter a Student ID, LRN, or Name to search.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var profile = _searchController.SearchStudent(keyword);
                if (profile == null)
                {
                    MessageBox.Show("Student not found.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    return;
                }

                LoadStudentState(profile.StudentId, profile);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching student: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStudentState(string studentId, StudentProfileDTO profile = null)
        {
            if (profile == null) profile = _searchController.SearchStudent(studentId);
            if (profile == null) return;

            _currentProfile = profile;
            txtStudentId.Text = profile.StudentId;

            lblStudentId.Text = profile.StudentId;
            lblStudentName.Text = profile.FullName;
            lblDateOfBirth.Text = profile.DateOfBirth;
            lblGender.Text = profile.Gender;
            lblGradeLevel.Text = profile.GradeLevel;
            lblSection.Text = profile.Section;

            var elig = _enrollmentController.CheckEnrollmentEligibility(profile.StudentId);
            _activeEnrollment = _enrollmentController.GetActiveEnrollment(profile.StudentId);

            if (elig.Assessment != null)
            {
                lblAssessmentStatus.Text = $"Assessed (SY {elig.Assessment.SchoolYear}) — {elig.Assessment.PaymentPlan} | ₱{elig.Assessment.TotalAssessment:N2}";
                lblAssessmentStatus.ForeColor = Color.DarkBlue;
            }
            else
            {
                lblAssessmentStatus.Text = "NOT ASSESSED — Go to Assessment first";
                lblAssessmentStatus.ForeColor = Color.Crimson;
            }

            if (_activeEnrollment != null)
            {
                lblPaymentClearance.Text = $"ENROLLED (SY {_activeEnrollment.SchoolYear}) — {elig.StatusText}";
                lblPaymentClearance.ForeColor = Color.ForestGreen;

                chkPSA.Checked = _activeEnrollment.HasPSA;
                chkForm138.Checked = _activeEnrollment.HasForm138;
                chkGoodMoral.Checked = _activeEnrollment.HasGoodMoral;
                chkForm137.Checked = _activeEnrollment.HasForm137;
                chkConditional.Checked = _activeEnrollment.RequirementsStatus == "Conditional";

                SetRequirementsEnabled(false);
                btnEnroll.Enabled = false;
                btnCancelEnrollment.Enabled = true;
                btnPrintCOR.Enabled = true;
            }
            else
            {
                lblPaymentClearance.Text = elig.StatusText;
                lblPaymentClearance.ForeColor = elig.Eligible ? Color.ForestGreen : Color.Crimson;

                chkPSA.Checked = false;
                chkForm138.Checked = false;
                chkGoodMoral.Checked = false;
                chkForm137.Checked = false;
                chkConditional.Checked = false;

                SetRequirementsEnabled(elig.Eligible);
                btnEnroll.Enabled = elig.Eligible;
                btnCancelEnrollment.Enabled = false;
                btnPrintCOR.Enabled = false;
            }
        }

        private void SetRequirementsEnabled(bool enabled)
        {
            chkPSA.Enabled = enabled;
            chkForm138.Enabled = enabled;
            chkGoodMoral.Enabled = enabled;
            chkForm137.Enabled = enabled;
            chkConditional.Enabled = enabled;
        }

        private void btnEnroll_Click(object sender, EventArgs e)
        {
            try
            {
                if (_currentProfile == null)
                {
                    MessageBox.Show("Please search for a student first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!_currentProfile.HasGuardian)
                {
                    MessageBox.Show("Guardian information is missing for this student. Please complete Guardian details in Student Management first.", "Missing Guardian", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool allDocs = chkPSA.Checked && chkForm138.Checked && chkGoodMoral.Checked && chkForm137.Checked;
                if (!allDocs && !chkConditional.Checked)
                {
                    MessageBox.Show(
                        "Not all enrollment requirements are checked.\n\nEither submit all 4 documents (PSA, Form 138, Good Moral, Form 137) OR check 'Allow Conditional Enrollment' for pending documents.",
                        "Incomplete Requirements", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string reqStatus = allDocs ? "Complete" : "Conditional";

                DialogResult confirm = MessageBox.Show(
                    $"Finalize enrollment for {_currentProfile.FullName} ({_currentProfile.StudentId})?\n\n" +
                    $"School Year: {_currentProfile.SchoolYear}\n" +
                    $"Grade & Section: {_currentProfile.GradeLevel} - {_currentProfile.Section}\n" +
                    $"Requirements: {reqStatus}\n" +
                    $"Total Paid: ₱{_currentProfile.TotalPaid:N2} / ₱{_currentProfile.TotalAssessment:N2}",
                    "Confirm Final Enrollment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes) return;

                var enrollment = new Enrollment
                {
                    StudentId = _currentProfile.StudentId,
                    HasPSA = chkPSA.Checked,
                    HasForm138 = chkForm138.Checked,
                    HasGoodMoral = chkGoodMoral.Checked,
                    HasForm137 = chkForm137.Checked,
                    RequirementsStatus = reqStatus
                };

                string result = _enrollmentController.EnrollStudent(enrollment);
                if (result == "Success")
                {
                    MessageBox.Show("Student officially enrolled!", "Enrollment Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadStudentState(_currentProfile.StudentId);

                    var printPrompt = MessageBox.Show(
                        "Would you like to preview / print the Certificate of Enrollment (Registration Form / COR) now?",
                        "Print Registration Form", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (printPrompt == DialogResult.Yes) PreviewCor();
                }
                else
                {
                    MessageBox.Show(result, "Enrollment Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error finalizing enrollment: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrintCOR_Click(object sender, EventArgs e)
        {
            try
            {
                if (_currentProfile == null || _activeEnrollment == null)
                {
                    MessageBox.Show("Only officially enrolled students can print a Certificate of Registration (COR).", "Print COR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"Preview and print Certificate of Registration (COR) for {_currentProfile.FullName}?", "Confirm Print COR", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                PreviewCor();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error printing COR: " + ex.Message, "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PreviewCor()
        {
            if (_currentProfile == null || _activeEnrollment == null) return;

            var subjects = _academicController.GetSubjectsByGrade(_currentProfile.GradeLevel);
            var schedule = InstallmentHelper.BuildSchedule(
                _currentProfile.SchoolYear,
                _currentProfile.TotalAssessment,
                _currentProfile.PaymentPlan,
                _currentProfile.EnrollmentFee,
                _currentProfile.InstallmentCount,
                _currentProfile.InstallmentAmount);

            PrintHelper.PreviewRegistrationForm(new CorData
            {
                Profile = _currentProfile,
                EnrollmentDate = _activeEnrollment.EnrollmentDate,
                Subjects = subjects,
                Schedule = schedule
            });
        }

        private void btnCancelEnrollment_Click(object sender, EventArgs e)
        {
            try
            {
                if (_currentProfile == null || _activeEnrollment == null)
                {
                    MessageBox.Show("No active enrollment found for this student.", "Cancel Enrollment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string reason = PromptCancelReason(_currentProfile.FullName);
                if (string.IsNullOrWhiteSpace(reason)) return;

                DialogResult confirm = MessageBox.Show(
                    $"Are you sure you want to CANCEL / VOID enrollment for {_currentProfile.FullName} (SY {_activeEnrollment.SchoolYear})?\n\n" +
                    $"Reason: {reason}",
                    "Confirm Cancel Enrollment", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes) return;

                var res = _enrollmentController.CancelEnrollment(_currentProfile.StudentId, reason);
                if (res.Success)
                {
                    MessageBox.Show(res.Message, "Enrollment Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadStudentState(_currentProfile.StudentId);
                }
                else
                {
                    MessageBox.Show(res.Message, "Cannot Cancel Enrollment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cancelling enrollment: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string PromptCancelReason(string studentName)
        {
            using (Form prompt = new Form())
            {
                prompt.Width = 440;
                prompt.Height = 200;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.Text = $"Cancel Enrollment - {studentName}";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;

                Label lbl = new Label { Left = 18, Top = 16, Width = 390, Text = "Enter reason for cancelling enrollment (e.g., Withdrawn / Transferred Out):" };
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
                        MessageBox.Show("A cancellation reason is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return null;
                    }
                    return txt.Text.Trim();
                }
                return null;
            }
        }

        private void btnCancelEnrollment_Click(object sender, EventArgs e)
        {
            if (lblStudentId.Text == "---")
            {
                MessageBox.Show("Please search for an enrolled student first.", "Cancel Enrollment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to CANCEL / VOID the active enrollment of {lblStudentName.Text} ({lblStudentId.Text})?\n\n" +
                "This will release their section slot and void any unpaid assessment for this school year.",
                "Confirm Cancel / Void Enrollment",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            var res = _enrollmentController.CancelEnrollment(lblStudentId.Text, "Cancelled / Student withdrew enrollment");
            if (res.Success)
            {
                MessageBox.Show(res.Message, "Enrollment Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
            }
            else
            {
                MessageBox.Show(res.Message, "Cancellation Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                if (_currentProfile != null)
                {
                    if (MessageBox.Show("Clear the current student from the enrollment screen?", "Confirm Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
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
            _currentProfile = null;
            _activeEnrollment = null;

            txtStudentId.Clear();
            lblStudentId.Text = "---";
            lblStudentName.Text = "---";
            lblDateOfBirth.Text = "---";
            lblGender.Text = "---";
            lblGradeLevel.Text = "---";
            lblSection.Text = "---";
            lblAssessmentStatus.Text = "---";
            lblAssessmentStatus.ForeColor = Color.Black;
            lblPaymentClearance.Text = "---";
            lblPaymentClearance.ForeColor = Color.Black;

            chkPSA.Checked = false;
            chkForm138.Checked = false;
            chkGoodMoral.Checked = false;
            chkForm137.Checked = false;
            chkConditional.Checked = false;
            SetRequirementsEnabled(false);

            btnEnroll.Enabled = false;
            btnCancelEnrollment.Enabled = false;
            btnPrintCOR.Enabled = false;
        }
    }
}