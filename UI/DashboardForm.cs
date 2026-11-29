using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BusinessLogic.Controller;

namespace UI
{
    public partial class DashboardForm : Form
    {
        private readonly string currentUsername;
        private readonly string currentRole;

        private readonly System.Windows.Forms.Timer timer;
        private readonly UserController _userController = new UserController();
        private Button _activeButton;
        private bool _isLoggingOut = false;

        public DashboardForm(string username, string role)
        {
            InitializeComponent();
            currentUsername = username;
            currentRole = role;

            timer = new System.Windows.Forms.Timer();
            timer.Interval = 5 * 1000;
            timer.Tick += SessionCheckTimer_Tick;
            timer.Start();
        }

        private void ApplyRolePermissions()
        {
            if (currentRole == "Admin") return;

            var allButtons = new List<Button>
            {
                btnDashboard,
                btnSectionManagement,
                btnStudentManagement,
                btnUserAccount,
                btnAssessment,
                btnPaymentCashiering,
                btnPaymentHistoryReceipts,
                btnStudentEnrollment,
                btnSearch,
                btnStudentInfoReport
            };

            var slotLocations = new List<Point>();
            foreach (var b in allButtons) slotLocations.Add(b.Location);
            foreach (var b in allButtons) b.Visible = false;

            List<Button> allowed;
            if (currentRole == "Registrar")
            {
                allowed = new List<Button>
                {
                    btnDashboard,
                    btnSectionManagement,
                    btnStudentManagement,
                    btnAssessment,
                    btnStudentEnrollment,
                    btnSearch,
                    btnStudentInfoReport
                };
            }
            else if (currentRole == "Cashier")
            {
                allowed = new List<Button>
                {
                    btnDashboard,
                    btnPaymentCashiering,
                    btnPaymentHistoryReceipts,
                    btnSearch
                };
            }
            else
            {
                allowed = new List<Button> { btnDashboard };
            }

            for (int i = 0; i < allowed.Count; i++)
            {
                allowed[i].Location = slotLocations[i];
                allowed[i].Visible = true;
            }
        }

        private void ActivateButton(object btnSender)
        {
            if (btnSender != null && _activeButton != (Button)btnSender)
            {
                if (_activeButton != null) _activeButton.Enabled = true;
                _activeButton = (Button)btnSender;
                _activeButton.Enabled = false;
                panel1.Focus();
            }
        }

        private void SessionCheckTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                var currentUser = _userController.GetByUsername(currentUsername);
                if (currentUser == null || currentUser.Status == "Inactive")
                {
                    timer.Stop();
                    _isLoggingOut = true;
                    MessageBox.Show("Your account has been deactivated. You have been logged out for security reasons.", "Session Terminated", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoginForm login = new LoginForm();
                    login.Show();
                    this.Close();
                }
            }
            catch { }
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            try
            {
                lblWelcome.Text = $"Welcome, {currentUsername}   Role: {currentRole}";
                ApplyRolePermissions();
                ActivateButton(btnDashboard);
                UserControl_Load(new AdminDashboarchUserControl());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenChildForm(Form child)
        {
            try
            {
                child.TopLevel = false;
                child.FormBorderStyle = FormBorderStyle.None;
                child.Dock = DockStyle.Fill;
                panel3.Controls.Clear();
                panel3.Controls.Add(child);
                child.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening module: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            UserControl_Load(new AdminDashboarchUserControl());
        }

        private void btnSectionManagement_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            OpenChildForm(new SectionManagement(currentRole));
        }

        private void btnStudentManagement_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            OpenChildForm(new StudentManagementForm());
        }

        private void btnUserAccount_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            OpenChildForm(new UserAccountManagement());
        }

        private void btnAssessment_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            OpenChildForm(new AssessmentForm());
        }

        private void btnPaymentCashiering_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            OpenChildForm(new PaymentandCashieringForm(currentUsername));
        }

        private void btnPaymentHistoryReceipts_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            OpenChildForm(new PaymentHistoryandReceiptsForm(currentRole));
        }

        private void btnStudentEnrollment_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            OpenChildForm(new StudentEnrollment());
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            OpenChildForm(new StudentAccountSearch());
        }

        private void btnStudentInfoReport_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            OpenChildForm(new StudentInformationReport());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to log out?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                timer.Stop();
                _isLoggingOut = true;
                LoginForm login = new LoginForm();
                login.Show();
                this.Close();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timer?.Stop();
            timer?.Dispose();
            base.OnFormClosed(e);
            if (!_isLoggingOut) Application.Exit();
        }

        private void UserControl_Load(UserControl userControl)
        {
            panel3.Controls.Clear();
            userControl.Dock = DockStyle.Fill;
            panel3.Controls.Add(userControl);
            userControl.BringToFront();
        }
    }
}