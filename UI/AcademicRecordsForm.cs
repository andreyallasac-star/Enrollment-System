using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class AcademicRecordsForm : Form
    {
        private readonly StudentSearchController _searchController = new StudentSearchController();
        private readonly AcademicRecordController _academicController = new AcademicRecordController();
        private readonly SettingsController _settingsController = new SettingsController();
        private string _currentStudentId = "";

        public AcademicRecordsForm(string preloadedStudentId = "")
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
            PopulateDropdowns();
            dgvGrades.CellEndEdit += dgvGrades_CellEndEdit;

            if (!string.IsNullOrWhiteSpace(preloadedStudentId))
            {
                txtStudentId.Text = preloadedStudentId;
                SearchStudent();
            }
        }

        private void PopulateDropdowns()
        {
            try
            {
                cmbGradeCompleted.Items.Clear();
                cmbGradeCompleted.Items.AddRange(new string[] { "Grade 7", "Grade 8", "Grade 9", "Grade 10" });
                cmbGradeCompleted.SelectedIndex = 0;

                cmbSchoolYear.Items.Clear();
                string currentSY = _settingsController.GetCurrentSchoolYear();
                int startYr = DateTime.Now.Year;
                if (currentSY.Contains("-")) int.TryParse(currentSY.Split('-')[0], out startYr);

                for (int y = startYr; y >= startYr - 4; y--)
                    cmbSchoolYear.Items.Add($"{y}-{y + 1}");

                cmbSchoolYear.SelectedIndex = cmbSchoolYear.Items.Count > 1 ? 1 : 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing dropdowns: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e) => SearchStudent();

        private void SearchStudent()
        {
            try
            {
                string keyword = txtStudentId.Text.Trim();
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    MessageBox.Show("Please enter a Student ID, LRN, or Name.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var profile = _searchController.SearchStudent(keyword);
                if (profile == null)
                {
                    MessageBox.Show("Student not found.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    return;
                }

                _currentStudentId = profile.StudentId;
                txtStudentId.Text = profile.StudentId;
                lblStudentName.Text = $"Name: {profile.FullName}";
                lblStudentType.Text = $"Type: {profile.StudentType}";

                var standing = _academicController.GetLatestAcademicStanding(_currentStudentId);
                if (standing.HasRecords)
                {
                    if (cmbSchoolYear.Items.Contains(standing.LastSchoolYear))
                        cmbSchoolYear.SelectedItem = standing.LastSchoolYear;
                    if (cmbGradeCompleted.Items.Contains(standing.LastGradeLevel))
                        cmbGradeCompleted.SelectedItem = standing.LastGradeLevel;
                }

                LoadSubjectsGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching student: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoadSubjects_Click(object sender, EventArgs e) => LoadSubjectsGrid();

        private void LoadSubjectsGrid()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_currentStudentId))
                {
                    MessageBox.Show("Please search for a student first.", "Academic Records", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string gradeLevel = cmbGradeCompleted.SelectedItem?.ToString();
                string schoolYear = cmbSchoolYear.SelectedItem?.ToString();
                if (string.IsNullOrWhiteSpace(gradeLevel) || string.IsNullOrWhiteSpace(schoolYear)) return;

                var grades = _academicController.GetGradesForStudent(_currentStudentId, gradeLevel, schoolYear);
                dgvGrades.Rows.Clear();

                foreach (var g in grades)
                {
                    dgvGrades.Rows.Add(
                        g.SubjectId,
                        g.SubjectCode,
                        g.SubjectName,
                        g.FinalRating > 0 ? g.FinalRating.ToString("0.##") : "",
                        g.RemedialRating.HasValue ? g.RemedialRating.Value.ToString("0.##") : "",
                        g.Remarks
                    );
                }

                RecalculateLiveStanding();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading subjects: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvGrades_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;
                var row = dgvGrades.Rows[e.RowIndex];
                bool hasFinal = decimal.TryParse(row.Cells["colFinalRating"].Value?.ToString(), out decimal finalVal);
                bool hasRem = decimal.TryParse(row.Cells["colRemedialRating"].Value?.ToString(), out decimal remVal);

                if (hasFinal)
                {
                    decimal effective = hasRem ? Math.Max(finalVal, remVal) : finalVal;
                    row.Cells["colRemarks"].Value = effective >= 75m ? "Passed" : "Failed";
                }
                else
                {
                    row.Cells["colRemarks"].Value = "";
                }

                RecalculateLiveStanding();
            }
            catch { }
        }

        private List<StudentGrade> CollectGradesFromGrid(out string error)
        {
            error = null;
            var list = new List<StudentGrade>();
            string gradeLevel = cmbGradeCompleted.SelectedItem?.ToString() ?? "";
            string sy = cmbSchoolYear.SelectedItem?.ToString() ?? "";

            foreach (DataGridViewRow row in dgvGrades.Rows)
            {
                if (row.IsNewRow) continue;
                string subName = row.Cells["colSubjectName"].Value?.ToString() ?? "Subject";
                string finalText = row.Cells["colFinalRating"].Value?.ToString()?.Trim() ?? "";
                string remText = row.Cells["colRemedialRating"].Value?.ToString()?.Trim() ?? "";

                if (!decimal.TryParse(finalText, out decimal finalRating))
                {
                    error = $"Please enter a valid numeric Final Rating (60-100) for {subName}.";
                    return null;
                }

                decimal? remedialRating = null;
                if (!string.IsNullOrWhiteSpace(remText))
                {
                    if (!decimal.TryParse(remText, out decimal rVal))
                    {
                        error = $"Invalid Remedial Rating for {subName}.";
                        return null;
                    }
                    remedialRating = rVal;
                }

                var sg = new StudentGrade
                {
                    StudentId = _currentStudentId,
                    SubjectId = Convert.ToInt32(row.Cells["colSubjectId"].Value),
                    SubjectCode = row.Cells["colSubjectCode"].Value?.ToString() ?? "",
                    SubjectName = subName,
                    GradeLevel = gradeLevel,
                    SchoolYear = sy,
                    FinalRating = finalRating,
                    RemedialRating = remedialRating
                };
                sg.Remarks = sg.EffectiveRating >= 75m ? "Passed" : "Failed";
                list.Add(sg);
            }
            return list;
        }

        private void RecalculateLiveStanding()
        {
            var partial = new List<StudentGrade>();
            foreach (DataGridViewRow row in dgvGrades.Rows)
            {
                if (row.IsNewRow) continue;
                if (decimal.TryParse(row.Cells["colFinalRating"].Value?.ToString(), out decimal f) && f > 0)
                {
                    decimal? rem = decimal.TryParse(row.Cells["colRemedialRating"].Value?.ToString(), out decimal r) ? r : (decimal?)null;
                    partial.Add(new StudentGrade
                    {
                        SubjectCode = row.Cells["colSubjectCode"].Value?.ToString() ?? "",
                        SubjectName = row.Cells["colSubjectName"].Value?.ToString() ?? "",
                        FinalRating = f,
                        RemedialRating = rem
                    });
                }
            }

            var standing = _academicController.EvaluateGrades(partial, cmbGradeCompleted.SelectedItem?.ToString(), cmbSchoolYear.SelectedItem?.ToString());
            if (!standing.HasRecords)
            {
                lblGeneralAverage.Text = "General Average: ---";
                lblPromotionStatus.Text = "Promotion Status: ---";
                lblPromotionStatus.ForeColor = Color.Black;
                return;
            }

            lblGeneralAverage.Text = $"General Average: {standing.GeneralAverage:F2}";
            lblPromotionStatus.Text = $"Promotion Status: {standing.PromotionStatus}" +
                (standing.PromotionStatus == "Promoted" ? $" → {standing.EligibleGradeLevel}" : "");
            lblPromotionStatus.ForeColor = standing.PromotionStatus == "Promoted" || standing.PromotionStatus == "Graduate"
                ? Color.ForestGreen
                : (standing.PromotionStatus == "For Remedial" ? Color.DarkOrange : Color.Crimson);
        }

        private void btnSaveGrades_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_currentStudentId))
                {
                    MessageBox.Show("Please search for a student first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dgvGrades.Rows.Count == 0)
                {
                    MessageBox.Show("Please click 'Load Subjects' first before saving grades.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                dgvGrades.EndEdit();
                var grades = CollectGradesFromGrid(out string parseError);
                if (parseError != null)
                {
                    MessageBox.Show(parseError, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string sy = cmbSchoolYear.SelectedItem?.ToString();
                string gl = cmbGradeCompleted.SelectedItem?.ToString();
                var standing = _academicController.EvaluateGrades(grades, gl, sy);

                DialogResult confirm = MessageBox.Show(
                    $"Confirm saving {grades.Count} subject ratings for {_currentStudentId} ({gl}, SY {sy})?\n\n" +
                    $"General Average: {standing.GeneralAverage:F2}\nPromotion Status: {standing.PromotionStatus}",
                    "Confirm Save Grades", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes) return;

                string result = _academicController.SaveStudentGrades(_currentStudentId, sy, grades);
                if (result == "Success")
                {
                    MessageBox.Show("Academic grades saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSubjectsGrid();
                }
                else
                {
                    MessageBox.Show(result, "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving grades: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(_currentStudentId))
            {
                if (MessageBox.Show("Clear the loaded academic record?", "Confirm Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
            }
            ClearForm();
        }

        private void ClearForm()
        {
            _currentStudentId = "";
            txtStudentId.Clear();
            lblStudentName.Text = "---";
            lblStudentType.Text = "---";
            lblGeneralAverage.Text = "General Average: ---";
            lblPromotionStatus.Text = "Promotion Status: ---";
            lblPromotionStatus.ForeColor = Color.Black;
            dgvGrades.Rows.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e) => this.Close();
    }
}