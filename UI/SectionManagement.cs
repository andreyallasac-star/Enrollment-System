using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class SectionManagement : Form
    {
        private readonly SectionController _sectionController = new SectionController();
        private string _selectedCode = "";

        public SectionManagement()
        {
            InitializeComponent();
            dgvInfo.DefaultCellStyle.ForeColor = Color.Black;
            dgvInfo.DefaultCellStyle.BackColor = Color.White;

            dgvInfo.RowsDefaultCellStyle.ForeColor = Color.Black;
            dgvInfo.RowsDefaultCellStyle.BackColor = Color.White;

            dgvInfo.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
            dgvInfo.AlternatingRowsDefaultCellStyle.BackColor = Color.White;

            cmbGradeLevel.Items.AddRange(new string[] { "Grade 7", "Grade 8", "Grade 9", "Grade 10" });
            txtCapacity.Text = "40";
        }

        private void SectionManagement_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private bool IsValidSchoolYear(string input, out string errorMessage)
        {
            errorMessage = "";

            if (string.IsNullOrWhiteSpace(input))
            {
                errorMessage = "School Year is required. Please enter in format: YYYY-YYYY (e.g. 2026-2027).";
                return false;
            }

            if (!Regex.IsMatch(input.Trim(), @"^\d{4}-\d{4}$"))
            {
                errorMessage = "Invalid School Year format. Please use YYYY-YYYY (e.g. 2026-2027).";
                return false;
            }

            string[] parts = input.Trim().Split('-');
            int startYear = int.Parse(parts[0]);
            int endYear = int.Parse(parts[1]);

            if (endYear != startYear + 1)
            {
                errorMessage = "The end year must be exactly one year after the start year (e.g. 2026-2027).";
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!IsValidSchoolYear(txtSchoolYear.Text, out string yearError))
            {
                MessageBox.Show(yearError, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtCapacity.Text.Trim(), out int capacity) || capacity <= 0)
            {
                MessageBox.Show("Please enter a valid positive whole number for Capacity (e.g. 40).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var section = new Section
            {
                SectionCode = txtSectionCode.Text.Trim(),
                SectionName = txtSectionName.Text.Trim(),
                GradeLevel = cmbGradeLevel.SelectedItem?.ToString(),
                SchoolYear = txtSchoolYear.Text.Trim(),
                Capacity = capacity
            };

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to add Section: {section.SectionCode} ({section.SectionName}) with Capacity {section.Capacity}?",
                "Confirm Add Section",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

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

        private void btnUpdate_Click(object sender, EventArgs e)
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
                MessageBox.Show("Please enter a valid positive whole number for Capacity (e.g. 40).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to update Section: {_selectedCode}?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            var section = new Section
            {
                SectionCode = _selectedCode,
                SectionName = txtSectionName.Text.Trim(),
                GradeLevel = cmbGradeLevel.SelectedItem?.ToString(),
                SchoolYear = txtSchoolYear.Text.Trim(),
                Capacity = capacity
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
                MessageBox.Show("Failed to update: " + result, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_selectedCode))
            {
                MessageBox.Show("Please select a section from the grid to deactivate.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to deactivate Section: {_selectedCode}?",
                "Confirm Deactivation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            string result = _sectionController.DeactivateSection(_selectedCode);
            if (result == "Success")
            {
                MessageBox.Show("Section deactivated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                RefreshGrid();
            }
            else
            {
                MessageBox.Show(result, "Deactivation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActivate_Click(object sender, EventArgs e)
        {
            if (dgvInfo.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a section from the grid to activate.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedSectionCode = dgvInfo.SelectedRows[0].Cells[0].Value?.ToString();

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to activate Section: {selectedSectionCode}?",
                "Confirm Activation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                string result = _sectionController.ActivateSection(selectedSectionCode);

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
        }

        private void dgvInfo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvInfo.Rows[e.RowIndex];
                _selectedCode = row.Cells[0].Value?.ToString();
                txtSectionCode.Text = _selectedCode;
                txtSectionName.Text = row.Cells[1].Value?.ToString();
                cmbGradeLevel.SelectedItem = row.Cells[2].Value?.ToString();
                txtSchoolYear.Text = row.Cells[3].Value?.ToString();
                txtCapacity.Text = row.Cells[5].Value?.ToString();
                txtSectionCode.Enabled = false;
            }
        }

        private void RefreshGrid()
        {
            try
            {
                dgvInfo.Rows.Clear();
                foreach (var s in _sectionController.GetAllSections())
                {
                    dgvInfo.Rows.Add(s.SectionCode, s.SectionName, s.GradeLevel, s.SchoolYear, s.Status, s.Capacity);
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
            txtSchoolYear.Clear();
            txtCapacity.Text = "40";
            txtSectionCode.Enabled = true;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {

        }

        private void btnFeesAndSettings_Click(object sender, EventArgs e)
        {

        }
    }
}