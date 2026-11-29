using BusinessLogic.Controller;
using System;
using System.Windows.Forms;
using Model;

namespace UI
{
    public partial class UserAccountManagement : Form
    {
        private readonly UserController _userController = new UserController();
        private int _selectedUserId = 0;

        public UserAccountManagement()
        {
            InitializeComponent();

            dgvStudentInfo.AllowUserToAddRows = false;
            dgvStudentInfo.ReadOnly = true;

            cmbRoles.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoles.Items.Clear();
            cmbRoles.Items.Add("Admin");
            cmbRoles.Items.Add("Registrar");
            cmbRoles.Items.Add("Cashier");
            cmbRoles.SelectedIndex = 0;
        }

        private void UserAccountManagement_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedUserId != 0)
                {
                    MessageBox.Show("An existing user is currently selected. Click Update to edit, or click the selected row again to switch back to Create mode.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string role = cmbRoles.SelectedItem?.ToString();
                if (string.IsNullOrWhiteSpace(role))
                {
                    MessageBox.Show("Please select a Role.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    $"Are you sure you want to create user '{txtUsername.Text.Trim()}' with role '{role}'?",
                    "Confirm Create User",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes) return;

                User newUser = new User
                {
                    Username = txtUsername.Text.Trim(),
                    PasswordHash = txtPassword.Text,
                    Role = role
                };

                string result = _userController.CreateUser(newUser);

                if (result == "Success")
                {
                    MessageBox.Show("User created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Error creating user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedUserId == 0)
                {
                    MessageBox.Show("Please select a user from the grid to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string role = cmbRoles.SelectedItem?.ToString();
                if (string.IsNullOrWhiteSpace(role))
                {
                    MessageBox.Show("Please select a Role.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    $"Are you sure you want to update user '{txtUsername.Text}'?",
                    "Confirm Update User",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes) return;

                User updatedUser = new User
                {
                    UserId = _selectedUserId,
                    PasswordHash = txtPassword.Text,
                    Role = role
                };

                string result = _userController.UpdateUser(updatedUser);

                if (result == "Success")
                {
                    MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Error updating user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedUserId == 0)
                {
                    MessageBox.Show("Please select a user from the grid to deactivate.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show("Are you sure you want to deactivate this user?", "Confirm Deactivation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    string result = _userController.DeactivateUser(_selectedUserId);
                    if (result == "Success")
                    {
                        MessageBox.Show("User deactivated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearForm();
                        RefreshGrid();
                    }
                    else
                    {
                        MessageBox.Show(result, "Deactivation Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deactivating user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActivate_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedUserId == 0)
                {
                    MessageBox.Show("Please select a user from the grid to activate.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show($"Are you sure you want to activate User ID: {_selectedUserId}?", "Confirm Activation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    string result = _userController.ReactivateUser(_selectedUserId);

                    if (result == "Success")
                    {
                        MessageBox.Show("User activated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearForm();
                        RefreshGrid();
                    }
                    else
                    {
                        MessageBox.Show(result, "Activation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error activating user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvStudentInfo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;
                DataGridViewRow row = dgvStudentInfo.Rows[e.RowIndex];
                if (row.IsNewRow || row.Cells[0].Value == null) return;

                int clickedId = Convert.ToInt32(row.Cells[0].Value);
                if (clickedId == _selectedUserId)
                {
                    ClearForm();
                    dgvStudentInfo.ClearSelection();
                    return;
                }

                _selectedUserId = clickedId;
                txtUsername.Text = row.Cells[1].Value?.ToString() ?? "";
                cmbRoles.SelectedItem = row.Cells[2].Value?.ToString();
                txtPassword.Text = "";
                txtUsername.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshGrid()
        {
            try
            {
                dgvStudentInfo.Rows.Clear();
                var users = _userController.GetAllUsers();

                foreach (var u in users)
                {
                    dgvStudentInfo.Rows.Add(u.UserId, u.Username, u.Role, u.Status);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            _selectedUserId = 0;
            txtUsername.Clear();
            txtPassword.Clear();
            cmbRoles.SelectedIndex = 0;
            txtUsername.Enabled = true;
        }
    }
}