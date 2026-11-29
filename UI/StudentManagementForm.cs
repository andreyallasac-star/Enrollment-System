using BusinessLogic.Controller;
using Model;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    public partial class StudentManagementForm : Form
    {
        private readonly StudentController _studentController = new StudentController();
        private string _selectedStudentId = "";

        public StudentManagementForm()
        {
            InitializeComponent();
            dgvStudentRecords.DefaultCellStyle.ForeColor = Color.Black;
            dgvStudentRecords.DefaultCellStyle.BackColor = Color.White;
            dgvStudentRecords.RowsDefaultCellStyle.ForeColor = Color.Black;
            dgvStudentRecords.RowsDefaultCellStyle.BackColor = Color.White;
            dgvStudentRecords.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
            dgvStudentRecords.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            dgvStudentRecords.ReadOnly = true;
            dgvStudentRecords.AllowUserToAddRows = false;

            txtStudentID.PlaceholderText = "Auto-generated or previous campus ID";
            txtLRN.PlaceholderText = "12-digit LRN";

            txtFirstName.KeyPress += NameLettersOnly_KeyPress;
            txtMiddleName.KeyPress += NameLettersOnly_KeyPress;
            txtLastName.KeyPress += NameLettersOnly_KeyPress;
            txtGfname.KeyPress += NameLettersOnly_KeyPress;
            txtGmname.KeyPress += NameLettersOnly_KeyPress;
            txtGlname.KeyPress += NameLettersOnly_KeyPress;
            txtLRN.KeyPress += DigitsOnly_KeyPress;

            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGgender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStudentType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGrelationship.DropDownStyle = ComboBoxStyle.DropDownList;

            dtpDateofBirth.Format = DateTimePickerFormat.Short;
            dtpDateofBirth.MinDate = new DateTime(1920, 1, 1);
            dtpDateofBirth.Value = new DateTime(2013, 1, 1);
            dtpDateofBirth.MaxDate = new DateTime(2014, 12, 31);

            cmbGender.Items.Clear();
            cmbGender.Items.AddRange(new string[] { "Male", "Female" });

            cmbGgender.Items.Clear();
            cmbGgender.Items.AddRange(new string[] { "Male", "Female" });

            cmbGrelationship.Items.Clear();
            cmbGrelationship.Items.AddRange(new string[]
            {
                "Mother", "Father", "Grandmother", "Grandfather",
                "Aunt", "Uncle", "Sister", "Brother", "Legal Guardian"
            });
            cmbGrelationship.SelectedIndexChanged += cmbGrelationship_SelectedIndexChanged;

            cmbStudentType.Items.Clear();
            cmbStudentType.Items.AddRange(new string[] { "New", "Old", "Transferee" });
            cmbStudentType.SelectedIndexChanged += cmbStudentType_SelectedIndexChanged;
        }

        private void NameLettersOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != '.' && e.KeyChar != '-' && e.KeyChar != '\'')
                e.Handled = true;
        }

        private void DigitsOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void StudentManagementForm_Load(object sender, EventArgs e)
        {
            RefreshGrid();
            ClearForm();
        }

        private void cmbGrelationship_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string rel = cmbGrelationship.SelectedItem?.ToString() ?? "";
                if (rel == "Mother" || rel == "Grandmother" || rel == "Aunt" || rel == "Sister")
                {
                    cmbGgender.SelectedItem = "Female";
                    cmbGgender.Enabled = false;
                }
                else if (rel == "Father" || rel == "Grandfather" || rel == "Uncle" || rel == "Brother")
                {
                    cmbGgender.SelectedItem = "Male";
                    cmbGgender.Enabled = false;
                }
                else
                {
                    cmbGgender.Enabled = true;
                }
            }
            catch { }
        }

        private void cmbStudentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(_selectedStudentId)) return;

            string selectedType = cmbStudentType.SelectedItem?.ToString();
            if (selectedType == "Transferee")
            {
                txtStudentID.Clear();
                txtStudentID.Enabled = true;
                txtStudentID.Focus();
            }
            else if (!string.IsNullOrWhiteSpace(selectedType) && string.IsNullOrWhiteSpace(txtStudentID.Text))
            {
                txtStudentID.Text = _studentController.GetNextStudentId();
                txtStudentID.Enabled = true;
            }
        }

        private Student BuildStudentFromForm(string studentId)
        {
            return new Student
            {
                StudentId = studentId,
                LRN = txtLRN.Text.Trim(),
                FirstName = txtFirstName.Text.Trim(),
                MiddleName = txtMiddleName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                DateOfBirth = dtpDateofBirth.Value,
                Gender = cmbGender.SelectedItem?.ToString(),
                StudentType = cmbStudentType.SelectedItem?.ToString(),

                HouseNo = txtHouseNo.Text.Trim(),
                Barangay = txtBarangay.Text.Trim(),
                Municipality = txtMunicipality.Text.Trim(),
                Province = txtProvince.Text.Trim(),
                PostalCode = txtPostal.Text.Trim(),

                GuardianRelationship = cmbGrelationship.SelectedItem?.ToString(),
                GuardianGender = cmbGgender.SelectedItem?.ToString(),
                GuardianFirstName = txtGfname.Text.Trim(),
                GuardianMiddleName = txtGmname.Text.Trim(),
                GuardianLastName = txtGlname.Text.Trim(),
                GuardianContact = txtGcontact.Text.Trim(),

                GuardianHouseNo = txtGhouseno.Text.Trim(),
                GuardianBarangay = txtGbarangay.Text.Trim(),
                GuardianMunicipality = txtGmunicipality.Text.Trim(),
                GuardianProvince = txtGprovince.Text.Trim(),
                GuardianPostalCode = txtGpostal.Text.Trim()
            };
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(_selectedStudentId))
                {
                    MessageBox.Show($"Student '{_selectedStudentId}' is selected. Click Update to edit.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string studentId = txtStudentID.Text.Trim();
                if (string.IsNullOrWhiteSpace(studentId))
                {
                    MessageBox.Show("Please enter a Student ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"Are you sure you want to add student {txtFirstName.Text.Trim()} {txtLastName.Text.Trim()} ({studentId})?", "Confirm Add Student", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                string result = _studentController.CreateStudent(BuildStudentFromForm(studentId));
                if (result == "Success")
                {
                    MessageBox.Show("Student created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    RefreshGrid();
                }
                else
                {
                    MessageBox.Show(result, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding student: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_selectedStudentId))
                {
                    MessageBox.Show("Please select a student from the grid to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"Are you sure you want to update Student ID: {_selectedStudentId}?", "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                string result = _studentController.UpdateStudent(BuildStudentFromForm(_selectedStudentId));
                if (result == "Success")
                {
                    MessageBox.Show("Student updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    RefreshGrid();
                }
                else
                {
                    MessageBox.Show(result, "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating student: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_selectedStudentId))
                {
                    MessageBox.Show("Please select a student from the grid to deactivate.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"Are you sure you want to deactivate Student ID: {_selectedStudentId}?", "Confirm Deactivation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                string result = _studentController.DeactivateStudent(_selectedStudentId);
                if (result == "Success")
                {
                    MessageBox.Show("Student deactivated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    RefreshGrid();
                }
                else
                {
                    MessageBox.Show(result, "Deactivation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deactivating student: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActivate_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvStudentRecords.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a student from the grid to activate.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string selectedStudentId = dgvStudentRecords.SelectedRows[0].Cells[0].Value?.ToString();
                if (MessageBox.Show($"Are you sure you want to activate Student ID: {selectedStudentId}?", "Confirm Activation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                string result = _studentController.ActivateStudent(selectedStudentId);
                if (result == "Success")
                {
                    MessageBox.Show("Student activated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Error activating student: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvStudentRecords_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                DataGridViewRow row = dgvStudentRecords.Rows[e.RowIndex];
                if (row.IsNewRow || row.Cells[0].Value == null) return;

                _selectedStudentId = row.Cells[0].Value?.ToString();
                Student s = _studentController.GetStudentById(_selectedStudentId);

                if (s != null)
                {
                    txtStudentID.Text = s.StudentId;
                    txtLRN.Text = s.LRN;
                    txtFirstName.Text = s.FirstName;
                    txtMiddleName.Text = s.MiddleName;
                    txtLastName.Text = s.LastName;
                    dtpDateofBirth.Value = (s.DateOfBirth >= dtpDateofBirth.MinDate && s.DateOfBirth <= dtpDateofBirth.MaxDate) ? s.DateOfBirth : new DateTime(2013, 1, 1);
                    cmbGender.SelectedItem = s.Gender;
                    cmbStudentType.SelectedItem = s.StudentType;

                    txtHouseNo.Text = s.HouseNo;
                    txtBarangay.Text = s.Barangay;
                    txtMunicipality.Text = s.Municipality;
                    txtProvince.Text = s.Province;
                    txtPostal.Text = s.PostalCode;

                    if (!string.IsNullOrWhiteSpace(s.GuardianRelationship) && cmbGrelationship.Items.Contains(s.GuardianRelationship))
                        cmbGrelationship.SelectedItem = s.GuardianRelationship;
                    else
                        cmbGrelationship.SelectedItem = "Legal Guardian";

                    cmbGgender.SelectedItem = s.GuardianGender;
                    txtGfname.Text = s.GuardianFirstName;
                    txtGmname.Text = s.GuardianMiddleName;
                    txtGlname.Text = s.GuardianLastName;
                    txtGcontact.Text = s.GuardianContact;

                    txtGhouseno.Text = s.GuardianHouseNo;
                    txtGbarangay.Text = s.GuardianBarangay;
                    txtGmunicipality.Text = s.GuardianMunicipality;
                    txtGprovince.Text = s.GuardianProvince;
                    txtGpostal.Text = s.GuardianPostalCode;
                }

                txtStudentID.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading student details: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshGrid()
        {
            try
            {
                dgvStudentRecords.Rows.Clear();
                foreach (var s in _studentController.GetAllStudents())
                {
                    string fullName = $"{s.FirstName} {s.MiddleName} {s.LastName}".Replace("  ", " ").Trim();
                    string guardianName = $"{s.GuardianFirstName} {s.GuardianLastName}".Trim();

                    dgvStudentRecords.Rows.Add(
                        s.StudentId, fullName, s.DateOfBirth.ToString("yyyy-MM-dd"),
                        s.Gender, s.Status, s.EnrollmentStatus, guardianName, s.GuardianContact);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            try
            {
                _selectedStudentId = "";
                cmbStudentType.SelectedIndex = -1;
                cmbGender.SelectedIndex = -1;
                cmbGrelationship.SelectedIndex = -1;
                cmbGgender.SelectedIndex = -1;
                cmbGgender.Enabled = true;

                txtStudentID.Text = _studentController.GetNextStudentId();
                txtStudentID.Enabled = true;
                txtLRN.Clear();
                dtpDateofBirth.Value = new DateTime(2013, 1, 1);

                txtFirstName.Clear();
                txtMiddleName.Clear();
                txtLastName.Clear();

                txtHouseNo.Clear();
                txtBarangay.Clear();
                txtMunicipality.Clear();
                txtProvince.Clear();
                txtPostal.Clear();

                txtGfname.Clear();
                txtGmname.Clear();
                txtGlname.Clear();
                txtGcontact.Clear();

                txtGhouseno.Clear();
                txtGbarangay.Clear();
                txtGmunicipality.Clear();
                txtGprovince.Clear();
                txtGpostal.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error clearing form: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}