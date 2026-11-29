using System;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class FeesAndSettingsForm : Form
    {
        private readonly SettingsController _settingsController = new SettingsController();
        private int _selectedDiscountId = 0;

        public FeesAndSettingsForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;

            cmbGradeCompleted.Items.Clear();
            cmbGradeCompleted.Items.AddRange(new string[] { "Grade 7", "Grade 8", "Grade 9", "Grade 10" });
            cmbGradeCompleted.SelectedIndex = 0;

            dgvFees.CellClick += dgvFees_CellClick;
            dgvDiscounts.CellClick += dgvDiscounts_CellClick;

            LoadAllSettings();
        }

        private void LoadAllSettings()
        {
            try
            {
                string currentSY = _settingsController.GetCurrentSchoolYear();
                txtCurrentSchoolYear.Text = currentSY;
                txtFeeSchoolYear.Text = currentSY;

                RefreshFeesGrid();
                RefreshDiscountsGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading settings: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshFeesGrid()
        {
            dgvFees.Rows.Clear();
            foreach (var f in _settingsController.GetAllFees())
            {
                dgvFees.Rows.Add(f.FeeId, f.GradeLevel, f.SchoolYear, $"₱{f.TuitionFee:N2}", $"₱{f.MiscFee:N2}");
            }
        }

        private void RefreshDiscountsGrid()
        {
            dgvDiscounts.Rows.Clear();
            foreach (var d in _settingsController.GetAllDiscounts())
            {
                dgvDiscounts.Rows.Add(d.DiscountId, d.DiscountName, $"{d.DiscountPercent:0.##}%", d.IsActive ? "Active" : "Inactive");
            }
        }

        private void btnSaveSchoolYear_Click(object sender, EventArgs e)
        {
            try
            {
                string sy = txtCurrentSchoolYear.Text.Trim();
                if (MessageBox.Show($"Set '{sy}' as the system's Current School Year?", "Confirm School Year", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                string res = _settingsController.SetCurrentSchoolYear(sy);
                if (res == "Success")
                {
                    MessageBox.Show($"Current School Year updated to {sy}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtFeeSchoolYear.Text = sy;
                }
                else
                {
                    MessageBox.Show(res, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving school year: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveFee_Click(object sender, EventArgs e)
        {
            try
            {
                if (!decimal.TryParse(txtTuition.Text.Replace("₱", "").Replace(",", "").Trim(), out decimal tuition) || tuition < 0)
                {
                    MessageBox.Show("Please enter a valid Tuition Fee amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!decimal.TryParse(txtMiscFee.Text.Replace("₱", "").Replace(",", "").Trim(), out decimal misc) || misc < 0)
                {
                    MessageBox.Show("Please enter a valid Miscellaneous Fee amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string grade = cmbGradeCompleted.SelectedItem?.ToString();
                string sy = txtFeeSchoolYear.Text.Trim();

                if (MessageBox.Show($"Save fees for {grade} (SY {sy})?\n\nTuition: ₱{tuition:N2}\nMisc. Fee: ₱{misc:N2}", "Confirm Save Fee", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                string res = _settingsController.SaveFee(new GradeLevelFee
                {
                    GradeLevel = grade,
                    SchoolYear = sy,
                    TuitionFee = tuition,
                    MiscFee = misc
                });

                if (res == "Success")
                {
                    MessageBox.Show("Grade Level Fee saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshFeesGrid();
                }
                else
                {
                    MessageBox.Show(res, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving fee: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveDiscount_Click(object sender, EventArgs e)
        {
            try
            {
                if (!decimal.TryParse(txtDiscountPercent.Text.Replace("%", "").Trim(), out decimal pct) || pct < 0 || pct > 100)
                {
                    MessageBox.Show("Please enter a valid Discount Percent (0 to 100).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string name = txtDiscountName.Text.Trim();
                bool active = chkDiscountActive.Checked;

                if (MessageBox.Show($"Save discount '{name}' ({pct:0.##}%, {(active ? "Active" : "Inactive")})?", "Confirm Save Discount", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                string res = _settingsController.SaveDiscount(new Discount
                {
                    DiscountId = _selectedDiscountId,
                    DiscountName = name,
                    DiscountPercent = pct,
                    IsActive = active
                });

                if (res == "Success")
                {
                    MessageBox.Show("Discount saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _selectedDiscountId = 0;
                    txtDiscountName.Clear();
                    txtDiscountPercent.Clear();
                    chkDiscountActive.Checked = true;
                    RefreshDiscountsGrid();
                }
                else
                {
                    MessageBox.Show(res, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving discount: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvFees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;
                var row = dgvFees.Rows[e.RowIndex];
                cmbGradeCompleted.SelectedItem = row.Cells["colGrade"].Value?.ToString();
                txtFeeSchoolYear.Text = row.Cells["colSY"].Value?.ToString();
                txtTuition.Text = row.Cells["colTuition"].Value?.ToString().Replace("₱", "").Replace(",", "");
                txtMiscFee.Text = row.Cells["colMisc"].Value?.ToString().Replace("₱", "").Replace(",", "");
            }
            catch { }
        }

        private void dgvDiscounts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;
                var row = dgvDiscounts.Rows[e.RowIndex];
                _selectedDiscountId = Convert.ToInt32(row.Cells["colDiscId"].Value);
                txtDiscountName.Text = row.Cells["colDiscName"].Value?.ToString();
                txtDiscountPercent.Text = row.Cells["colDiscPercent"].Value?.ToString().Replace("%", "");
                chkDiscountActive.Checked = row.Cells["colDiscActive"].Value?.ToString() == "Active";
            }
            catch { }
        }

        private void dgvFees_CellContentClick(object sender, DataGridViewCellEventArgs e) => dgvFees_CellClick(sender, e);
        private void dgvDiscounts_CellContentClick(object sender, DataGridViewCellEventArgs e) => dgvDiscounts_CellClick(sender, e);
        private void btnBack_Click(object sender, EventArgs e) => this.Close();
    }
}