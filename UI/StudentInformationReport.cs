using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BusinessLogic.Controller;

namespace UI
{
    public partial class StudentInformationReport : Form
    {
        private readonly ReportController _reportController = new ReportController();
        private readonly SectionController _sectionController = new SectionController();
        private readonly SettingsController _settingsController = new SettingsController();

        public StudentInformationReport()
        {
            InitializeComponent();

            dataGridView1.GridColor = Color.Black;
            dataGridView1.DefaultCellStyle.ForeColor = Color.Black;
            dataGridView1.DefaultCellStyle.BackColor = Color.White;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
        }

        private void StudentInformationReport_Load(object sender, EventArgs e)
        {
            try
            {
                string currentSY = _settingsController.GetCurrentSchoolYear();

                cmbSchoolYear.Items.Clear();
                cmbSchoolYear.Items.Add("All");
                var years = _sectionController.GetDistinctSchoolYears();
                if (!years.Contains(currentSY)) years.Insert(0, currentSY);
                foreach (var year in years)
                    cmbSchoolYear.Items.Add(year);

                cmbSchoolYear.SelectedItem = currentSY;
                if (cmbSchoolYear.SelectedIndex < 0) cmbSchoolYear.SelectedIndex = 0;

                cmbGradeLevel.Items.Clear();
                cmbGradeLevel.Items.Add("All");
                cmbGradeLevel.Items.AddRange(new string[] { "Grade 7", "Grade 8", "Grade 9", "Grade 10" });
                cmbGradeLevel.SelectedIndex = 0;

                cmbSection.Items.Clear();
                cmbSection.Items.Add("All");
                cmbSection.SelectedIndex = 0;

                cmbGradeLevel.SelectedIndexChanged += FilterSections;
                cmbSchoolYear.SelectedIndexChanged += FilterSections;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading report filters: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FilterSections(object sender, EventArgs e)
        {
            try
            {
                cmbSection.Items.Clear();
                cmbSection.Items.Add("All");

                string selectedGrade = cmbGradeLevel.SelectedItem?.ToString();
                string selectedYear = cmbSchoolYear.SelectedItem?.ToString();

                if (selectedGrade == "All" || string.IsNullOrWhiteSpace(selectedGrade))
                {
                    cmbSection.SelectedIndex = 0;
                    return;
                }

                var sections = _sectionController.GetAllSections()
                    .Where(s => s.GradeLevel == selectedGrade &&
                                s.Status == "Active" &&
                                (string.IsNullOrWhiteSpace(selectedYear) || selectedYear == "All" || s.SchoolYear == selectedYear))
                    .ToList();

                foreach (var sec in sections)
                    cmbSection.Items.Add(sec.SectionCode);

                cmbSection.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error filtering sections: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            try
            {
                string gradeLevel = cmbGradeLevel.SelectedItem?.ToString();
                string sectionCode = cmbSection.SelectedItem?.ToString();
                string selectedYear = cmbSchoolYear.SelectedItem?.ToString();
                string schoolYear = (string.IsNullOrWhiteSpace(selectedYear) || selectedYear == "All") ? null : selectedYear;

                DataTable reportData = _reportController.GenerateStudentReport(gradeLevel, sectionCode, schoolYear);

                dataGridView1.Rows.Clear();

                if (reportData != null && reportData.Rows.Count > 0)
                {
                    foreach (DataRow row in reportData.Rows)
                    {
                        dataGridView1.Rows.Add(
                            row["StudentId"].ToString(),
                            row["FullName"].ToString(),
                            row["GradeLevel"].ToString(),
                            row["Section"].ToString(),
                            Convert.ToDateTime(row["DateEnrolled"]).ToString("yyyy-MM-dd")
                        );
                    }
                }
                else
                {
                    MessageBox.Show("No enrolled students found for the selected filters.", "Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating report: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.Rows.Count == 0)
                {
                    MessageBox.Show("Please generate a report with at least one student record before exporting.", "Export to CSV", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"Export {dataGridView1.Rows.Count} student record(s) to an Excel CSV file?", "Confirm Export", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                string syTag = (cmbSchoolYear.SelectedItem?.ToString() ?? "All").Replace(" ", "");
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel CSV File (*.csv)|*.csv";
                    sfd.Title = "Export Student Information Report";
                    sfd.FileName = $"StudentReport_{syTag}_{DateTime.Now:yyyyMMdd}.csv";

                    if (sfd.ShowDialog(this) != DialogResult.OK) return;

                    var sb = new StringBuilder();
                    sb.AppendLine("Student ID,Full Name,Grade Level,Section,Date Enrolled");

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow) continue;
                        sb.AppendLine(string.Join(",",
                            EscapeCsv(row.Cells[0].Value?.ToString()),
                            EscapeCsv(row.Cells[1].Value?.ToString()),
                            EscapeCsv(row.Cells[2].Value?.ToString()),
                            EscapeCsv(row.Cells[3].Value?.ToString()),
                            EscapeCsv(" " + row.Cells[4].Value?.ToString())));
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));

                    MessageBox.Show($"Report exported successfully to:\n{sfd.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting CSV report: " + ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
                return $"\"{value.Replace("\"", "\"\"")}\"";
            return value;
        }
    }
}