namespace UI
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardForm));
            label1 = new Label();
            panel1 = new Panel();
            panel3 = new Panel();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            btnLogout = new Button();
            btnStudentInfoReport = new Button();
            btnPaymentHistoryReceipts = new Button();
            btnPaymentCashiering = new Button();
            btnAssessment = new Button();
            btnStudentEnrollment = new Button();
            btnSectionManagement = new Button();
            btnStudentManagement = new Button();
            btnUserAccount = new Button();
            btnSearch = new Button();
            btnDashboard = new Button();
            lblWelcome = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 35F, FontStyle.Bold);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(124, 21);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(595, 78);
            label1.TabIndex = 0;
            label1.Text = "ANIC HIGH SCHOOL";
            // 
            // panel1
            // 
            panel1.BackColor = Color.RoyalBlue;
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(lblWelcome);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(-2, -4);
            panel1.Margin = new Padding(2, 4, 2, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(2425, 1500);
            panel1.TabIndex = 1;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel3.AutoScroll = true;
            panel3.AutoSize = true;
            panel3.BackColor = Color.White;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Location = new Point(359, 114);
            panel3.Margin = new Padding(2, 4, 2, 4);
            panel3.Name = "panel3";
            panel3.Size = new Size(1620, 1100);
            panel3.TabIndex = 3;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(18, 15);
            pictureBox1.Margin = new Padding(4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 92);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.RoyalBlue;
            panel2.Controls.Add(btnLogout);
            panel2.Controls.Add(btnStudentInfoReport);
            panel2.Controls.Add(btnPaymentHistoryReceipts);
            panel2.Controls.Add(btnPaymentCashiering);
            panel2.Controls.Add(btnAssessment);
            panel2.Controls.Add(btnStudentEnrollment);
            panel2.Controls.Add(btnSectionManagement);
            panel2.Controls.Add(btnStudentManagement);
            panel2.Controls.Add(btnUserAccount);
            panel2.Controls.Add(btnSearch);
            panel2.Controls.Add(btnDashboard);
            panel2.Location = new Point(2, 90);
            panel2.Margin = new Padding(2, 4, 2, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(353, 1188);
            panel2.TabIndex = 2;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.Crimson;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold);
            btnLogout.ForeColor = Color.Black;
            btnLogout.Location = new Point(14, 909);
            btnLogout.Margin = new Padding(2, 4, 2, 4);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(329, 68);
            btnLogout.TabIndex = 12;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnStudentInfoReport
            // 
            btnStudentInfoReport.BackColor = Color.RoyalBlue;
            btnStudentInfoReport.FlatStyle = FlatStyle.Flat;
            btnStudentInfoReport.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold);
            btnStudentInfoReport.ForeColor = Color.Black;
            btnStudentInfoReport.Location = new Point(14, 815);
            btnStudentInfoReport.Margin = new Padding(2, 4, 2, 4);
            btnStudentInfoReport.Name = "btnStudentInfoReport";
            btnStudentInfoReport.Size = new Size(329, 68);
            btnStudentInfoReport.TabIndex = 11;
            btnStudentInfoReport.Text = "Student Information Report";
            btnStudentInfoReport.UseVisualStyleBackColor = false;
            btnStudentInfoReport.Click += btnStudentInfoReport_Click;
            // 
            // btnPaymentHistoryReceipts
            // 
            btnPaymentHistoryReceipts.BackColor = Color.RoyalBlue;
            btnPaymentHistoryReceipts.FlatStyle = FlatStyle.Flat;
            btnPaymentHistoryReceipts.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold);
            btnPaymentHistoryReceipts.ForeColor = Color.Black;
            btnPaymentHistoryReceipts.Location = new Point(14, 556);
            btnPaymentHistoryReceipts.Margin = new Padding(2, 4, 2, 4);
            btnPaymentHistoryReceipts.Name = "btnPaymentHistoryReceipts";
            btnPaymentHistoryReceipts.Size = new Size(329, 68);
            btnPaymentHistoryReceipts.TabIndex = 10;
            btnPaymentHistoryReceipts.Text = "Payment History/ Receipts";
            btnPaymentHistoryReceipts.UseVisualStyleBackColor = false;
            btnPaymentHistoryReceipts.Click += btnPaymentHistoryReceipts_Click;
            // 
            // btnPaymentCashiering
            // 
            btnPaymentCashiering.BackColor = Color.RoyalBlue;
            btnPaymentCashiering.FlatStyle = FlatStyle.Flat;
            btnPaymentCashiering.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPaymentCashiering.ForeColor = Color.Black;
            btnPaymentCashiering.Location = new Point(14, 468);
            btnPaymentCashiering.Margin = new Padding(2, 4, 2, 4);
            btnPaymentCashiering.Name = "btnPaymentCashiering";
            btnPaymentCashiering.Size = new Size(329, 68);
            btnPaymentCashiering.TabIndex = 9;
            btnPaymentCashiering.Text = "Payment/Cashiering";
            btnPaymentCashiering.UseVisualStyleBackColor = false;
            btnPaymentCashiering.Click += btnPaymentCashiering_Click;
            // 
            // btnAssessment
            // 
            btnAssessment.BackColor = Color.RoyalBlue;
            btnAssessment.FlatStyle = FlatStyle.Flat;
            btnAssessment.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAssessment.ForeColor = Color.Black;
            btnAssessment.Location = new Point(14, 380);
            btnAssessment.Margin = new Padding(2, 4, 2, 4);
            btnAssessment.Name = "btnAssessment";
            btnAssessment.Size = new Size(329, 68);
            btnAssessment.TabIndex = 6;
            btnAssessment.Text = "Student Assessment";
            btnAssessment.UseVisualStyleBackColor = false;
            btnAssessment.Click += btnAssessment_Click;
            // 
            // btnStudentEnrollment
            // 
            btnStudentEnrollment.BackColor = Color.RoyalBlue;
            btnStudentEnrollment.FlatStyle = FlatStyle.Flat;
            btnStudentEnrollment.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStudentEnrollment.ForeColor = Color.Black;
            btnStudentEnrollment.Location = new Point(14, 644);
            btnStudentEnrollment.Margin = new Padding(2, 4, 2, 4);
            btnStudentEnrollment.Name = "btnStudentEnrollment";
            btnStudentEnrollment.Size = new Size(329, 68);
            btnStudentEnrollment.TabIndex = 7;
            btnStudentEnrollment.Text = "Student Enrollment";
            btnStudentEnrollment.UseVisualStyleBackColor = false;
            btnStudentEnrollment.Click += btnStudentEnrollment_Click;
            // 
            // btnSectionManagement
            // 
            btnSectionManagement.BackColor = Color.RoyalBlue;
            btnSectionManagement.FlatStyle = FlatStyle.Flat;
            btnSectionManagement.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSectionManagement.ForeColor = Color.Black;
            btnSectionManagement.Location = new Point(14, 112);
            btnSectionManagement.Margin = new Padding(2, 4, 2, 4);
            btnSectionManagement.Name = "btnSectionManagement";
            btnSectionManagement.Size = new Size(329, 68);
            btnSectionManagement.TabIndex = 6;
            btnSectionManagement.Text = "Section Management";
            btnSectionManagement.UseVisualStyleBackColor = false;
            btnSectionManagement.Click += btnSectionManagement_Click;
            // 
            // btnStudentManagement
            // 
            btnStudentManagement.BackColor = Color.RoyalBlue;
            btnStudentManagement.FlatStyle = FlatStyle.Flat;
            btnStudentManagement.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStudentManagement.ForeColor = Color.Black;
            btnStudentManagement.Location = new Point(14, 202);
            btnStudentManagement.Margin = new Padding(2, 4, 2, 4);
            btnStudentManagement.Name = "btnStudentManagement";
            btnStudentManagement.Size = new Size(329, 68);
            btnStudentManagement.TabIndex = 5;
            btnStudentManagement.Text = "Student Management";
            btnStudentManagement.UseVisualStyleBackColor = false;
            btnStudentManagement.Click += btnStudentManagement_Click;
            // 
            // btnUserAccount
            // 
            btnUserAccount.BackColor = Color.RoyalBlue;
            btnUserAccount.FlatStyle = FlatStyle.Flat;
            btnUserAccount.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold);
            btnUserAccount.ForeColor = Color.Black;
            btnUserAccount.Location = new Point(14, 292);
            btnUserAccount.Margin = new Padding(2, 4, 2, 4);
            btnUserAccount.Name = "btnUserAccount";
            btnUserAccount.Size = new Size(329, 68);
            btnUserAccount.TabIndex = 5;
            btnUserAccount.Text = "User Account Management";
            btnUserAccount.UseVisualStyleBackColor = false;
            btnUserAccount.Click += btnUserAccount_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.RoyalBlue;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.Black;
            btnSearch.Location = new Point(14, 730);
            btnSearch.Margin = new Padding(2, 4, 2, 4);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(329, 68);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Student Account Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.RoyalBlue;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.Black;
            btnDashboard.Location = new Point(14, 24);
            btnDashboard.Margin = new Padding(2, 4, 2, 4);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(329, 68);
            btnDashboard.TabIndex = 3;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.BackColor = Color.RoyalBlue;
            lblWelcome.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.Black;
            lblWelcome.Location = new Point(910, 34);
            lblWelcome.Margin = new Padding(2, 0, 2, 0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(218, 46);
            lblWelcome.TabIndex = 4;
            lblWelcome.Text = "Welcome ---";
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1732, 985);
            Controls.Add(panel1);
            ForeColor = SystemColors.ControlLightLight;
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(2, 4, 2, 4);
            MaximizeBox = false;
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DashboardForm";
            WindowState = FormWindowState.Maximized;
            Load += DashboardForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Panel panel2;
        private Button btnDashboard;
        private Button btnStudentEnrollment;
        private Button btnSectionManagement;
        private Button btnStudentManagement;
        private Button btnUserAccount;
        private Button btnSearch;
        private Button btnStudentInfoReport;
        private Button btnPaymentHistoryReceipts;
        private Button btnPaymentCashiering;
        private Button btnAssessment;
        private Panel panel3;
        private Label lblWelcome;
        private PictureBox pictureBox1;
        private Button btnLogout;
    }
}