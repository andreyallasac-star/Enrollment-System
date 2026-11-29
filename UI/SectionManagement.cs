using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class SectionManagement : Form
    {
        private readonly SectionController _sectionController = new SectionController();
        private readonly SettingsController _settingsController = new SettingsController();
        private readonly string _userRole;
        private string _selectedCode = "";

        public SectionManagement(string userRole = "Admin")
        {
            _userRole = userRole;
            InitializeComponent();

            dgvInfo.DefaultCellStyle.ForeColor = Color.Black;
            dgvInfo.DefaultCellStyle.BackColor = Color.White;
            dgvInfo.RowsDefaultCellStyle.ForeColor = Color.Black;
            dgvInfo.RowsDefaultCellStyle.BackColor = Color.White;
            dgvInfo.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
            dgvInfo.AlternatingRowsDefaultCellStyle.BackColor = Color.White;

            cmbGradeLevel.Items.Clear();
            cmbGradeLevel.Items.AddRange(new string[] { "Grade 7", "Grade 8", "Grade 9", "Grade 10" });

            btnFeesAndSettings.Visible = (_userRole == "Admin");

            txtAdviser.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != '.' && e.KeyChar != '-' && e.KeyChar != '\'')
                    e.Handled = true;
            };
        }

        private void SectionManagement_Load(object sender, EventArgs e)
        {
            RefreshGrid();
            ClearForm();
        }

        private void SetAddMode(bool isAddMode, string selectedStatus = "")
        {
            btnAdd.Enabled = isAddMode;
            btnUpdate.Enabled = !isAddMode;
            btnActivate.Enabled = !isAddMode && selectedStatus == "Inactive";
            btnDeactivate.Enabled = !isAddMode && selectedStatus == "Active";
            txtSectionCode.Enabled = isAddMode;
        }

        private bool IsValidSchoolYear(string input, out string errorMessage)
        {
            errorMessage = "";
            if (string.IsNullOrWhiteSpace(input))
            {
                errorMessage = "School Year is required (e.g. 2026-2027).";
                return false;
            }
            if (!Regex.IsMatch(input.Trim(), @"^\d{4}-\d{4}$"))
            {
                errorMessage = "Invalid School Year format. Please use YYYY-YYYY (e.g. 2026-2027).";
                return false;
            }
            string[] parts = input.Trim().Split('-');
            if (int.Parse(parts[1]) != int.Parse(parts[0]) + 1)
            {
                errorMessage = "The end year must be exactly one year after the start year.";
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsValidSchoolYear(txtSchoolYear.Text, out string yearError))
                {
                    MessageBox.Show(yearError, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!int.TryParse(txtCapacity.Text.Trim(), out int capacity) || capacity <= 0)
                {
                    MessageBox.Show("Please enter a valid positive whole number for Capacity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var section = new Section
                {
                    SectionCode = txtSectionCode.Text.Trim(),
                    SectionName = txtSectionName.Text.Trim(),
                    GradeLevel = cmbGradeLevel.SelectedItem?.ToString(),
                    SchoolYear = txtSchoolYear.Text.Trim(),
                    Capacity = capacity,
                    AdviserName = txtAdviser.Text.Trim()
                };

                if (MessageBox.Show($"Are you sure you want to add Section {section.SectionCode} ({section.SectionName})?", "Confirm Add Section", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                string result = _sectionController.CreateSection(section);
                if (result == "Success")
                {
                    MessageBox.Show("Section added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    RefreshGrid();
                }
                else
                {
                    MessageBox.Show(result, "Add Section", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding section: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_selectedCode))
                {
                    MessageBox.Show("Please select a section from the grid to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!IsValidSchoolYear(txtSchoolYear.Text, out string yearError))
                {
                    MessageBox.Show(yearError, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!int.TryParse(txtCapacity.Text.Trim(), out int capacity) || capacity <= 0)
                {
                    MessageBox.Show("Please enter a valid positive whole number for Capacity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"Are you sure you want to update Section {_selectedCode}?", "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                var section = new Section
                {
                    SectionCode = _selectedCode,
                    SectionName = txtSectionName.Text.Trim(),
                    GradeLevel = cmbGradeLevel.SelectedItem?.ToString(),
                    SchoolYear = txtSchoolYear.Text.Trim(),
                    Capacity = capacity,
                    AdviserName = txtAdviser.Text.Trim()
                };

                string result = _sectionController.UpdateSection(section);
                if (result == "Success")
                {
                    MessageBox.Show("Section updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    RefreshGrid();
                }
                else
                {
                    MessageBox.Show(result, "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating section: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_selectedCode)) return;
                if (MessageBox.Show($"Are you sure you want to deactivate Section {_selectedCode}?", "Confirm Deactivation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                string result = _sectionController.DeactivateSection(_selectedCode);
                if (result == "Success")
                {
                    MessageBox.Show("Section deactivated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    RefreshGrid();
                }
                else
                {
                    MessageBox.Show(result, "Deactivation Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deactivating section: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActivate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_selectedCode)) return;
                if (MessageBox.Show($"Are you sure you want to activate Section {_selectedCode}?", "Confirm Activation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                string result = _sectionController.ActivateSection(_selectedCode);
                if (result == "Success")
                {
                    MessageBox.Show("Section activated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    RefreshGrid();
                }
                else
                {
                    MessageBox.Show(result, "Activation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error activating section: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(_selectedCode) || !string.IsNullOrWhiteSpace(txtSectionCode.Text))
            {
                if (MessageBox.Show("Clear fields and switch back to Add Section mode?", "Confirm Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
            }
            ClearForm();
        }

        private void btnFeesAndSettings_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dlg = new FeesAndSettingsForm())
                {
                    dlg.ShowDialog(this);
                }
                if (string.IsNullOrWhiteSpace(_selectedCode))
                    txtSchoolYear.Text = _settingsController.GetCurrentSchoolYear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Fees & Settings: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvInfo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;
                var row = dgvInfo.Rows[e.RowIndex];
                if (row.IsNewRow || row.Cells[0].Value == null) return;

                _selectedCode = row.Cells[0].Value?.ToString();
                txtSectionCode.Text = _selectedCode;
                txtSectionName.Text = row.Cells[1].Value?.ToString();
                cmbGradeLevel.SelectedItem = row.Cells[2].Value?.ToString();
                txtSchoolYear.Text = row.Cells[3].Value?.ToString();
                string status = row.Cells[4].Value?.ToString() ?? "Active";
                txtCapacity.Text = row.Cells[5].Value?.ToString();
                txtAdviser.Text = row.Cells[6].Value?.ToString();

                SetAddMode(false, status);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting section: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshGrid()
        {
            try
            {
                dgvInfo.Rows.Clear();
                foreach (var s in _sectionController.GetAllSections())
                {
                    dgvInfo.Rows.Add(s.SectionCode, s.SectionName, s.GradeLevel, s.SchoolYear, s.Status, s.Capacity, s.AdviserName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sections: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            _selectedCode = "";
            txtSectionCode.Clear();
            txtSectionName.Clear();
            cmbGradeLevel.SelectedIndex = -1;
            txtSchoolYear.Text = _settingsController.GetCurrentSchoolYear();
            txtCapacity.Text = "40";
            txtAdviser.Clear();
            dgvInfo.ClearSelection();
            SetAddMode(true);
        }
    }
}